using HashidsNet;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TestDotnetAPI;

public class HashidsModelBinder : IModelBinder
{
    private readonly IHashids _hashids;
    public HashidsModelBinder(IHashids hashids) => _hashids = hashids;

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;
        if (string.IsNullOrEmpty(value)) return Task.CompletedTask;

        var decoded = _hashids.Decode(value);
        if (decoded.Length > 0)
        {
            bindingContext.Result = ModelBindingResult.Success(decoded[0]);
        }
        return Task.CompletedTask;
    }
}