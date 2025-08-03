using Microsoft.Extensions.Logging;

namespace MauiAppTrim
{
	public static class MauiProgram
	{
		public static MauiApp CreateMauiApp()
		{
#pragma warning disable CA1416 // Validate platform compatibility
			var builder = MauiApp.CreateBuilder();
			builder
				.UseMauiApp<App>()
				.ConfigureFonts(fonts =>
				{
					fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
					fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				})
				.ConfigureMauiHandlers(h =>
				{
					//h.AddHandler(typeof(global::Microsoft.Maui.Controls.Label), typeof(global::Microsoft.Maui.Handlers.LabelHandler));
					//h.AddHandler<global::Microsoft.Maui.Controls.Label, global::Microsoft.Maui.Handlers.LabelHandler>();
					h.MauiControlsHandlersRegistrar();
				});

#if DEBUG
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
	}
}
