
namespace Submission.GraphqlApi.Models;

public record Assignment(
    int Id,
    string Title,
    string Description,
    DateOnly DueDate,
    bool IsOpen,
    List<Submission> Submissions
);

public record Submission(
    string StudentCode,
    string Status
);
