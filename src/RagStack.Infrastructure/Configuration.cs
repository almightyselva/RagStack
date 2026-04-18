namespace RagStack.Infrastructure;

public class AiConfiguration
{
    public const string SectionName = "AI";

    // Allowed values: Ollama, AzureOpenAI, OpenAI, NVIDIA
    public string Provider { get; set; } = "NVIDIA";

    public OllamaSettings Ollama { get; set; } = new();
    public AzureOpenAiSettings AzureOpenAI { get; set; } = new();
    public OpenAiSettings OpenAi { get; set; } = new();
    public OpenAiSettings NVIDIA { get; set; } = new();

    public OpenAiSettings GetActiveOpenAiCompatibleSettings()
    {
        return Provider.Equals("NVIDIA", StringComparison.OrdinalIgnoreCase)
            ? NVIDIA
            : OpenAi;
    }
}

public class OllamaSettings
{
    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string EmbeddingModel { get; set; } = "nomic-embed-text";
    public string ChatModel { get; set; } = "llama3.2";
    public int EmbeddingDimension { get; set; } = 768;
}

public class AzureOpenAiSettings
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string EmbeddingDeployment { get; set; } = "text-embedding-ada-002";
    public string ChatDeployment { get; set; } = "gpt-4";
    public int EmbeddingDimension { get; set; } = 1536;
    public int EmbeddingBatchSize { get; set; } = 100;
}

public class OpenAiSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.openai.com/v1";
    public string ChatModel { get; set; } = "gpt-4o-mini";
    public string EmbeddingModel { get; set; } = "text-embedding-3-small";
    public int EmbeddingDimension { get; set; } = 1536;
    public int EmbeddingBatchSize { get; set; } = 100;
}

public class VisionConfiguration
{
    public const string SectionName = "Vision";

    public bool Enabled { get; set; } = true;
    public string Model { get; set; } = "gpt-4o-mini";
    public int MaxImagesPerDocument { get; set; } = 20;
}

public class QdrantConfiguration
{
    public const string SectionName = "Qdrant";

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 6334;
    public string CollectionName { get; set; } = "documents";
    public bool UseTls { get; set; } = false;
    public string? ApiKey { get; set; }
}

public class VectorStoreConfiguration
{
    public const string SectionName = "VectorStore";

    public string Provider { get; set; } = "Qdrant";
    public AzureAiSearchSettings AzureAiSearch { get; set; } = new();
}

public class AzureAiSearchSettings
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string IndexName { get; set; } = "documents";
    public int EmbeddingDimension { get; set; } = 768;
}
