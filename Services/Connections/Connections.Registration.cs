using Microsoft.Extensions.DependencyInjection;

namespace ViewOS.Services.Connections;

// The only place the connections module's interfaces are bound to classes (compare AddViewOSNightreign).
public static class ConnectionsServiceCollectionExtensions {
	public static IServiceCollection AddViewOSConnections(this IServiceCollection services) {
		services.AddSingleton<ConnectionVault>();
		services.AddSingleton<ConnectionConfig>();
		services.AddSingleton<NetHealth>();
		services.AddSingleton<PageDataToken>();
		services.AddSingleton<PageDataStore>();
		services.AddSingleton<PageDataReceiver>();
		services.AddViewOSRouters();
		return services;
	}
}
