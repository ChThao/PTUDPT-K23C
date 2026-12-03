
using Submission.GraphqlApi.Data;
using Submission.GraphqlApi.Graphql;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Tạo dữ liệu mẫu
var assignments = AssignmentData.GetAssignments();

// Khởi tạo Executor một lần
var executor = new SimpleGraphqlExecutor(assignments);

// Endpoint kiểm tra dịch vụ
app.MapGet("/", () => new
{
    service = "Submission.GraphqlApi",
    status = "running"
});

// Endpoint GraphQL
app.MapPost("/graphql", (GraphqlRequest request) =>
{
    var response = executor.Execute(request.Query);

    if (response.HasErrors)
    {
        return Results.BadRequest(response);
    }

    return Results.Ok(response);
});

app.Run();

public record GraphqlRequest(string Query);
