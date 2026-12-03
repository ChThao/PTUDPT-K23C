
using System.Text.RegularExpressions;
using Submission.GraphqlApi.Models;
using Submission.GraphqlApi.Data;

namespace Submission.GraphqlApi.Graphql;

public class SimpleGraphqlExecutor
{
    private readonly List<Assignment> _assignments;

    public SimpleGraphqlExecutor(List<Assignment> assignments)
    {
        _assignments = assignments;
    }

    public GraphqlExecutionResult Execute(string query)
    {
        // 1. Kiểm tra truy vấn rỗng
        if (string.IsNullOrWhiteSpace(query))
        {
            return GraphqlExecutionResult.Fail(
                "Truy van GraphQL khong duoc rong."
            );
        }

        // 2. Tìm trường assignments
        var match = Regex.Match(
            query,
            @"assignments\s*\{([^{}]*)\}"
        );

        if (!match.Success)
        {
            return GraphqlExecutionResult.Fail(
                "Truy van can co dang: query { assignments { id title } }."
            );
        }

        // 3. Lấy danh sách trường được yêu cầu
        var fields = match.Groups[1].Value
            .Split(new[] { ' ', '\r', '\n', '\t', ',' },
                StringSplitOptions.RemoveEmptyEntries);

        if (fields.Length == 0)
        {
            return GraphqlExecutionResult.Fail(
                "Truy van can co dang: query { assignments { id title } }."
            );
        }

        // 4. Kiểm tra các trường được hỗ trợ
        var supportedFields = new HashSet<string>(
            StringComparer.Ordinal
        )
        {
            "id",
            "title",
            "description",
            "dueDate",
            "isOpen",
            "submissionCount"
        };

        foreach (var field in fields)
        {
            if (!supportedFields.Contains(field))
            {
                return GraphqlExecutionResult.Fail(
                    $"Truong khong ho tro: {field}."
                );
            }
        }

        // 5. Tạo dữ liệu theo các trường được yêu cầu
        var result = _assignments.Select(assignment =>
        {
            var item = new Dictionary<string, object>();

            foreach (var field in fields)
            {
                switch (field)
                {
                    case "id":
                        item["id"] = assignment.Id;
                        break;

                    case "title":
                        item["title"] = assignment.Title;
                        break;

                    case "description":
                        item["description"] = assignment.Description;
                        break;

                    case "dueDate":
                        item["dueDate"] =
                            assignment.DueDate.ToString("yyyy-MM-dd");
                        break;

                    case "isOpen":
                        item["isOpen"] = assignment.IsOpen;
                        break;

                    case "submissionCount":
                        item["submissionCount"] =
                            assignment.Submissions.Count;
                        break;
                }
            }

            return item;
        }).ToList();

        // 6. Trả về kết quả
        return GraphqlExecutionResult.Success(
            new Dictionary<string, object>
            {
                ["assignments"] = result
            }
        );
    }
}

public class GraphqlExecutionResult
{
    public bool HasErrors { get; private set; }

    public object? Data { get; private set; }

    public List<string>? Errors { get; private set; }

    public static GraphqlExecutionResult Success(object data)
    {
        return new GraphqlExecutionResult
        {
            HasErrors = false,
            Data = data,
            Errors = null
        };
    }

    public static GraphqlExecutionResult Fail(string error)
    {
        return new GraphqlExecutionResult
        {
            HasErrors = true,
            Data = null,
            Errors = new List<string> { error }
        };
    }
}
