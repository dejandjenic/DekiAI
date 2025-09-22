using DekiAI.Models;

namespace DekiAI.Services;

public interface IFunctionService
{
    List<Tool> GetAvailableFunctions();
    Task<string> ExecuteFunctionAsync(string functionName, string arguments);
}
