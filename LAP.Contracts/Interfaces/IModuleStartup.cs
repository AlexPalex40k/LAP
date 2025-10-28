using Microsoft.Extensions.DependencyInjection;

namespace LAP.Contracts.Interfaces;

public interface IModuleStartup
{
    void AddImplementations(IServiceCollection services);
}