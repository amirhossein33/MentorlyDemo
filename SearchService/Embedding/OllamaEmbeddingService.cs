using Microsoft.Extensions.AI;
using OllamaSharp;
using OllamaSharp.Models;

namespace SearchService.Embedding
{
    public class OllamaEmbeddingService(string ollamaEndpoint, string model) : IEmbeddingGenerator<string, Embedding<float>>
    {
        private readonly OllamaApiClient _ollamaApiClient = new(ollamaEndpoint, model);

        public async Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(IEnumerable<string> values, EmbeddingGenerationOptions? options = null,
            CancellationToken cancellationToken = new CancellationToken())
        {
            ArgumentNullException.ThrowIfNull(values);

            var request = new EmbedRequest()
            {
                Input = values.ToList(),
                Model = model
            };

            var response = await _ollamaApiClient.EmbedAsync(request, cancellationToken);

            return new GeneratedEmbeddings<Embedding<float>>(response.Embeddings.Select(c => new Embedding<float>(c)));
        }

        public void Dispose()
        {
            _ollamaApiClient?.Dispose();
        }

        public object? GetService(Type serviceType, object? serviceKey = null)
        {
            throw new NotImplementedException();
        }
    }
}
