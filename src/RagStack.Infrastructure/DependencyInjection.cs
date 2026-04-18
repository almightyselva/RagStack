using Azure;
using Azure.Search.Documents.Indexes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RagStack.Application.Interfaces;
using RagStack.Application.Models;
using RagStack.Application.Services;
using RagStack.Infrastructure.AI;
using RagStack.Infrastructure.Data;
using RagStack.Infrastructure.DocumentProcessing;
using RagStack.Infrastructure.HealthChecks;
using RagStack.Infrastructure.Services;
using RagStack.Infrastructure.VectorStore;

namespace RagStack.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AiConfiguration>(configuration.GetSection(AiConfiguration.SectionName));
        services.Configure<QdrantConfiguration>(configuration.GetSection(QdrantConfiguration.SectionName));
        services.Configure<SearchOptions>(configuration.GetSection(SearchOptions.SectionName));
        services.Configure<DocumentProcessingOptions>(configuration.GetSection(DocumentProcessingOptions.SectionName));
        services.Configure<VectorStoreConfiguration>(configuration.GetSection(VectorStoreConfiguration.SectionName));
        services.Configure<BatchUploadOptions>(configuration.GetSection(BatchUploadOptions.SectionName));
        services.Configure<UrlIngestionOptions>(configuration.GetSection(UrlIngestionOptions.SectionName));
        services.Configure<AudioTranscriptionOptions>(configuration.GetSection(AudioTranscriptionOptions.SectionName));

        var aiConfig = configuration.GetSection(AiConfiguration.SectionName).Get<AiConfiguration>()
            ?? new AiConfiguration();

        if (aiConfig.Provider.Equals("AzureOpenAI", StringComparison.OrdinalIgnoreCase))
        {
            services.AddHttpClient<IEmbeddingService, AzureOpenAiEmbeddingService>();
            services.AddHttpClient<IChatService, AzureOpenAiChatService>();
            services.AddHttpClient<IAudioTranscriptionService, OpenAiWhisperService>();
        }
        else if (aiConfig.Provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase)
                 || aiConfig.Provider.Equals("NVIDIA", StringComparison.OrdinalIgnoreCase))
        {
            services.AddHttpClient<IEmbeddingService, OpenAiEmbeddingService>();
            services.AddHttpClient<IChatService, OpenAiChatService>();
            services.AddHttpClient<IAudioTranscriptionService, OpenAiWhisperService>();
        }
        else
        {
            services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>();
            services.AddHttpClient<IChatService, OllamaChatService>();
            services.AddSingleton<IAudioTranscriptionService, NullAudioTranscriptionService>();
        }

        services.Configure<VisionConfiguration>(configuration.GetSection(VisionConfiguration.SectionName));
        services.Configure<VisionOptions>(configuration.GetSection(VisionOptions.SectionName));
        var visionConfig = configuration.GetSection(VisionConfiguration.SectionName)
            .Get<VisionConfiguration>() ?? new VisionConfiguration();

        if (visionConfig.Enabled && (aiConfig.Provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase)
                                     || aiConfig.Provider.Equals("NVIDIA", StringComparison.OrdinalIgnoreCase)))
        {
            services.AddHttpClient<IVisionService, OpenAIVisionService>();
        }
        else
        {
            services.AddSingleton<IVisionService, NullVisionService>();
        }

        var vectorStoreConfig = configuration.GetSection(VectorStoreConfiguration.SectionName)
            .Get<VectorStoreConfiguration>() ?? new VectorStoreConfiguration();

        if (vectorStoreConfig.Provider.Equals("AzureAiSearch", StringComparison.OrdinalIgnoreCase))
        {
            var azSettings = vectorStoreConfig.AzureAiSearch;
            services.AddSingleton(_ =>
                new SearchIndexClient(
                    new Uri(azSettings.Endpoint),
                    new AzureKeyCredential(azSettings.ApiKey)));
            services.AddSingleton<IVectorStore, AzureAiSearchVectorStore>();
        }
        else
        {
            services.AddSingleton<IVectorStore, QdrantVectorStore>();
        }

        services.Configure<OcrOptions>(configuration.GetSection("Ocr"));
        var ocrOptions = configuration.GetSection("Ocr").Get<OcrOptions>() ?? new OcrOptions();
        if (ocrOptions.Enabled)
            services.AddSingleton<IOcrService, TesseractOcrService>();
        else
            services.AddSingleton<IOcrService, NullOcrService>();

        services.AddSingleton<IDocumentProcessor, DocumentProcessor>();
        services.AddHttpClient<IUrlScraper, UrlScraper>();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required");

        services.AddDbContext<RagStackDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IWorkspaceRepository, WorkspaceRepository>();
        services.AddScoped<IWorkspaceContext, WorkspaceContext>();
        services.AddScoped<IImageStore, SqlServerImageStore>();

        services.AddScoped<RagService>();
        services.AddScoped<DocumentService>();
        services.AddScoped<ConversationService>();
        services.AddScoped<ConversationExportService>();
        services.AddScoped<WorkspaceService>();

        services.Configure<AnalyticsConfiguration>(configuration.GetSection(AnalyticsConfiguration.SectionName));
        services.AddScoped<ICostEstimationService, CostEstimationService>();
        services.AddScoped<IQueryLogRepository, QueryLogRepository>();
        services.AddScoped<IQueryLogService, QueryLogService>();

        services.Configure<RagStack.Application.Models.AgentConfiguration>(
            configuration.GetSection(RagStack.Application.Models.AgentConfiguration.SectionName));
        services.AddScoped<RagStack.Application.Services.AgentTools>();
        services.AddScoped<RagStack.Application.Services.AgentService>();

        var healthChecks = services.AddHealthChecks()
            .AddCheck<SqlServerHealthCheck>("sqlserver", tags: ["dependency"]);

        if (vectorStoreConfig.Provider.Equals("AzureAiSearch", StringComparison.OrdinalIgnoreCase))
            healthChecks.AddCheck<AzureAiSearchHealthCheck>("azure-ai-search", tags: ["dependency"]);
        else
            healthChecks.AddCheck<QdrantHealthCheck>("qdrant", tags: ["dependency"]);

        if (aiConfig.Provider.Equals("AzureOpenAI", StringComparison.OrdinalIgnoreCase))
            healthChecks.AddCheck<AzureOpenAiHealthCheck>("azure-openai", tags: ["dependency"]);
        else if (aiConfig.Provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase)
                 || aiConfig.Provider.Equals("NVIDIA", StringComparison.OrdinalIgnoreCase))
            healthChecks.AddCheck<OpenAiHealthCheck>("openai-compatible", tags: ["dependency"]);
        else
            healthChecks.AddCheck<OllamaHealthCheck>("ollama", tags: ["dependency"]);

        return services;
    }
}
