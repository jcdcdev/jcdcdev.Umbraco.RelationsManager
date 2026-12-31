using Moq;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Entities;

namespace jcdcdev.Umbraco.RelationsManager.Tests;

internal static class TestHelpers
{
    public static Mock<IRelationType> CreateRelationType(
        int id = 1,
        Guid? key = null,
        string name = "Related Document",
        string alias = "relatedDocument",
        Guid? parentObjectType = null,
        Guid? childObjectType = null)
    {
        var relationType = new Mock<IRelationType>();
        relationType.SetupGet(x => x.Id).Returns(id);
        relationType.SetupGet(x => x.Key).Returns(key ?? Guid.NewGuid());
        relationType.SetupGet(x => x.Name).Returns(name);
        relationType.SetupGet(x => x.Alias).Returns(alias);
        relationType.SetupGet(x => x.ParentObjectType).Returns(parentObjectType);
        relationType.SetupGet(x => x.ChildObjectType).Returns(childObjectType);
        return relationType;
    }

    public static Mock<IContentEntitySlim> CreateContentEntity(int id = 1, string name = "Content")
    {
        var entity = new Mock<IContentEntitySlim>();
        entity.SetupGet(x => x.Id).Returns(id);
        entity.SetupGet(x => x.Name).Returns(name);
        return entity;
    }

    public static Mock<IMediaEntitySlim> CreateMediaEntity(int id = 1, string name = "Media")
    {
        var entity = new Mock<IMediaEntitySlim>();
        entity.SetupGet(x => x.Id).Returns(id);
        entity.SetupGet(x => x.Name).Returns(name);
        return entity;
    }

    public static Mock<IMemberEntitySlim> CreateMemberEntity(int id = 1, string name = "Member")
    {
        var entity = new Mock<IMemberEntitySlim>();
        entity.SetupGet(x => x.Id).Returns(id);
        entity.SetupGet(x => x.Name).Returns(name);
        return entity;
    }

    public static Mock<IRelation> CreateRelation(
        int id = 1,
        int parentId = 10,
        int childId = 20,
        int relationTypeId = 1,
        string? comment = "Comment",
        DateTime? createDate = null)
    {
        var relationType = CreateRelationType(id: relationTypeId);
        var relation = new Mock<IRelation>();
        relation.SetupGet(x => x.Id).Returns(id);
        relation.SetupGet(x => x.ParentId).Returns(parentId);
        relation.SetupGet(x => x.ChildId).Returns(childId);
        relation.SetupGet(x => x.RelationType).Returns(relationType.Object);
        relation.SetupGet(x => x.RelationTypeId).Returns(relationTypeId);
        relation.SetupGet(x => x.Comment).Returns(comment);
        relation.SetupGet(x => x.CreateDate).Returns(createDate ?? new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        return relation;
    }
}
