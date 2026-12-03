
using Submission.GraphqlApi.Models;

namespace Submission.GraphqlApi.Data;

public static class AssignmentData
{
    public static List<Assignment> GetAssignments()
    {
        return new List<Assignment>
        {
            new Assignment(
                1,
                "Bai tap REST API",
                "Xay dung API quan ly bai tap va luot nop.",
                new DateOnly(2026, 3, 15),
                true,
                new List<global::Submission.GraphqlApi.Models.Submission>
                {
                    new global::Submission.GraphqlApi.Models.Submission("SV001", "received"),
                    new global::Submission.GraphqlApi.Models.Submission("SV002", "graded")
                }
            ),

            new Assignment(
                2,
                "Bai tap SignalR",
                "Xay dung ung dung giao tiep thoi gian thuc.",
                new DateOnly(2026, 3, 20),
                true,
                new List<global::Submission.GraphqlApi.Models.Submission>
                {
                    new global::Submission.GraphqlApi.Models.Submission("SV001", "processing")
                }
            ),

            new Assignment(
                3,
                "Bai tap GraphQL",
                "Xay dung API truy van du lieu bang GraphQL.",
                new DateOnly(2026, 3, 25),
                false,
                new List<global::Submission.GraphqlApi.Models.Submission>()
            )
        };
    }
}
