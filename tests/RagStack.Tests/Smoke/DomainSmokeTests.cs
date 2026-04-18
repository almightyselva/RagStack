using Microsoft.VisualStudio.TestTools.UnitTesting;
using RagStack.Domain.Entities;

namespace RagStack.Tests.Smoke;

[TestClass]
public class DomainSmokeTests
{
    [TestMethod]
    public void Workspace_DefaultId_IsStable()
    {
        Assert.AreNotEqual(Guid.Empty, Workspace.DefaultWorkspaceId);
    }

    [TestMethod]
    public void Document_DefaultStatus_IsPending()
    {
        var document = new Document();
        Assert.AreEqual(DocumentStatus.Pending, document.Status);
    }
}