using ViewOS.Services.Contracts;

using Microsoft.Extensions.DependencyInjection;

namespace ViewOS.Services.ToolPacks;

// Everything tool packs need, registered by the service itself so Core
// only has to call AddViewOSToolPacks(). Core's SystemShell reads
// IToolPackStore for "?" completion.
public static class ToolPackServiceCollectionExtensions {
	public static IServiceCollection AddViewOSToolPacks(
		this IServiceCollection services) {

		services.AddSingleton<IToolPackStore, ToolPackStore>();
		services.AddSingleton<ToolPackLearner>();
		services.AddSingleton<IServiceCommandLayer, ToolPackCommandLayer>();

		return services;
	}
}
