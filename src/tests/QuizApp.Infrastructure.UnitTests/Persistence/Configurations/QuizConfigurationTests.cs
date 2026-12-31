using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using QuizApp.Domain.Entities;
using QuizApp.Infrastructure.Identity;
using QuizApp.Infrastructure.Persistence.EntityConfiguration;

namespace QuizApp.Infrastructure.UnitTests.Persistence.EntityConfiguration;

public class QuizConfigurationTests
{
    [Fact]
    public void Configure_QuizEntity_MapsTableKeyAndRequiredPropertyLimits()
    {
        // Arrange
        var modelBuilder = new ModelBuilder();
        var entityBuilder = modelBuilder.Entity<Quiz>();

        // Act
        new QuizConfiguration().Configure(entityBuilder);
        var entityType = modelBuilder.Model.FindEntityType(typeof(Quiz));

        // Assert
        Assert.NotNull(entityType);
        Assert.Equal("Quizzes", entityType.GetTableName());
        Assert.Equal(nameof(Quiz.Id), entityType.FindPrimaryKey()?.Properties.Single().Name);
        Assert.False(entityType.FindProperty(nameof(Quiz.Title))!.IsNullable);
        Assert.Equal(200, entityType.FindProperty(nameof(Quiz.Title))!.GetMaxLength());
        Assert.False(entityType.FindProperty(nameof(Quiz.Category))!.IsNullable);
        Assert.Equal(50, entityType.FindProperty(nameof(Quiz.Category))!.GetMaxLength());
    }

    [Fact]
    public void Configure_OptionalAndPublicCodeProperties_AppliesLimitsAndUniqueIndex()
    {
        // Arrange
        var entityType = CreateConfiguredEntityType();

        // Act
        var descriptionProperty = entityType.FindProperty(nameof(Quiz.Description));
        var publicCodeProperty = entityType.FindProperty(nameof(Quiz.PublicCode));
        var publicCodeIndex = entityType.GetIndexes()
            .Single(index => index.Properties.Single().Name == nameof(Quiz.PublicCode));

        // Assert
        Assert.True(descriptionProperty!.IsNullable);
        Assert.Equal(1000, descriptionProperty.GetMaxLength());
        Assert.False(publicCodeProperty!.IsNullable);
        Assert.Equal(8, publicCodeProperty.GetMaxLength());
        Assert.True(publicCodeIndex.IsUnique);
    }

    [Fact]
    public void Configure_EnumProperties_UsesIntegerProviderTypes()
    {
        // Arrange
        var entityType = CreateConfiguredEntityType();

        // Act
        var difficultyProviderType = entityType.FindProperty(nameof(Quiz.Difficulty))!.GetProviderClrType();
        var statusProviderType = entityType.FindProperty(nameof(Quiz.Status))!.GetProviderClrType();

        // Assert
        Assert.Equal(typeof(int), difficultyProviderType);
        Assert.Equal(typeof(int), statusProviderType);
    }

    [Fact]
    public void Configure_SoftDeleteFilter_ExcludesDeletedQuizzesOnly()
    {
        // Arrange
        var entityType = CreateConfiguredEntityType();
        var queryFilter = entityType.GetDeclaredQueryFilters().Single().Expression;
        var predicate = Assert.IsAssignableFrom<Expression<Func<Quiz, bool>>>(queryFilter).Compile();
        var activeQuiz = new Quiz("Active", null, "General", default, 30, "user-1");
        var deletedQuiz = new Quiz("Deleted", null, "General", default, 30, "user-1");
        deletedQuiz.Delete();

        // Act
        var activeQuizIsIncluded = predicate(activeQuiz);
        var deletedQuizIsIncluded = predicate(deletedQuiz);

        // Assert
        Assert.True(activeQuizIsIncluded);
        Assert.False(deletedQuizIsIncluded);
    }

    [Fact]
    public void Configure_QuestionAndAttemptRelationships_UsesCascadeDelete()
    {
        // Arrange
        var entityType = CreateConfiguredEntityType();

        // Act
        var questionForeignKey = entityType.FindNavigation(nameof(Quiz.Questions))!.ForeignKey;
        var attemptForeignKey = entityType.FindNavigation(nameof(Quiz.Attempts))!.ForeignKey;

        // Assert
        Assert.Equal(DeleteBehavior.Cascade, questionForeignKey.DeleteBehavior);
        Assert.Equal(nameof(Question.QuizId), questionForeignKey.Properties.Single().Name);
        Assert.Equal(DeleteBehavior.Cascade, attemptForeignKey.DeleteBehavior);
        Assert.Equal(nameof(QuizAttempt.QuizId), attemptForeignKey.Properties.Single().Name);
    }

    [Fact]
    public void Configure_CreatorRelationship_RequiresCreatorAndRestrictsDelete()
    {
        // Arrange
        var entityType = CreateConfiguredEntityType();

        // Act
        var creatorForeignKey = entityType.GetForeignKeys()
            .Single(foreignKey => foreignKey.PrincipalEntityType.ClrType == typeof(ApplicationUser));

        // Assert
        Assert.True(creatorForeignKey.IsRequired);
        Assert.Equal(nameof(Quiz.CreatedByUserId), creatorForeignKey.Properties.Single().Name);
        Assert.Equal(DeleteBehavior.Restrict, creatorForeignKey.DeleteBehavior);
    }

    private static IMutableEntityType CreateConfiguredEntityType()
    {
        var modelBuilder = new ModelBuilder();
        new QuizConfiguration().Configure(modelBuilder.Entity<Quiz>());
        return modelBuilder.Model.FindEntityType(typeof(Quiz))!;
    }
}
