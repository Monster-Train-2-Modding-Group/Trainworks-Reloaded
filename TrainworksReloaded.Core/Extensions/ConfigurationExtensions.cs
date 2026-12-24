using Microsoft.Extensions.Configuration;
using TrainworksReloaded.Core.Configuration;

namespace TrainworksReloaded.Core.Extensions
{
    public static class ConfigurationExtensions
    {
        /// <summary>
        /// Utility function to merge JSON files into configuration.
        /// </summary>
        /// <param name="builder">ConfigurationBuilder. This is usually Railhead.GetBuilder()</param>
        /// <param name="Paths">file path names</param>
        /// <returns>The ConfigurationBuilder</returns>
        public static IConfigurationBuilder AddMergedJsonFile(
            this IConfigurationBuilder builder,
            params List<string> Paths)
        {
            return builder.AddMergedJsonFile(xs =>
            {
                xs.FileProvider = null;
                xs.Paths = Paths;
                xs.Optional = false;
            });
        }

        internal static IConfigurationBuilder AddMergedJsonFile(this IConfigurationBuilder builder, Action<MergedJsonConfigurationSource>? configureSource)
            => builder.Add(configureSource);
    }
}