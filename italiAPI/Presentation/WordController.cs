using FastEndpoints;

namespace italiAPI.Presentation;

public class WordRequest
{
    public string Word { get; set; }
}

public class WordResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
}

public class WordEndpoint : Endpoint<WordRequest, WordResponse>
{
    public override void Configure()
    {
        Get("/word");
        AllowAnonymous();
    }

    public override async Task<WordResponse> ExecuteAsync(WordRequest req, CancellationToken ct)
    {
        return await Task.FromResult(new WordResponse
        {
            Success = true,
            Message = "Videolezioni"
        });
    }
}