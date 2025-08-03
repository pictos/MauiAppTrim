using System.Collections.Generic;

namespace TrimSG;

static class Constants
{
	public static readonly Dictionary<string, string> ControlToHandler = new()
		{
			{ "Microsoft.Maui.Controls.ActivityIndicator", "Microsoft.Maui.Handlers.ActivityIndicatorHandler" },
			{ "Microsoft.Maui.Controls.Border", "Microsoft.Maui.Handlers.BorderHandler" },
			{ "Microsoft.Maui.Controls.BoxView", "Microsoft.Maui.Handlers.BoxViewHandler" },
			{ "Microsoft.Maui.Controls.Button", "Microsoft.Maui.Handlers.ButtonHandler" },
			{ "Microsoft.Maui.Controls.CarouselView", "Microsoft.Maui.Handlers.CarouselViewHandler" },
			{ "Microsoft.Maui.Controls.CheckBox", "Microsoft.Maui.Handlers.CheckBoxHandler" },
			{ "Microsoft.Maui.Controls.CollectionView", "Microsoft.Maui.Handlers.CollectionViewHandler" },
			{ "Microsoft.Maui.Controls.ContentView", "Microsoft.Maui.Handlers.ContentViewHandler" },
			{ "Microsoft.Maui.Controls.DatePicker", "Microsoft.Maui.Handlers.DatePickerHandler" },
			{ "Microsoft.Maui.Controls.Editor", "Microsoft.Maui.Handlers.EditorHandler" },
			{ "Microsoft.Maui.Controls.Entry", "Microsoft.Maui.Handlers.EntryHandler" },
			{ "Microsoft.Maui.Controls.Frame", "Microsoft.Maui.Handlers.FrameHandler" },
			{ "Microsoft.Maui.Controls.Grid", "Microsoft.Maui.Handlers.GridHandler" },
			{ "Microsoft.Maui.Controls.Image", "Microsoft.Maui.Handlers.ImageHandler" },
			{ "Microsoft.Maui.Controls.Label", "Microsoft.Maui.Handlers.LabelHandler" },
			{ "Microsoft.Maui.Controls.ListView", "Microsoft.Maui.Handlers.ListViewHandler" },
			{ "Microsoft.Maui.Controls.NavigationPage", "Microsoft.Maui.Handlers.NavigationViewHandler" },
			{ "Microsoft.Maui.Controls.Picker", "Microsoft.Maui.Handlers.PickerHandler" },
			{ "Microsoft.Maui.Controls.ProgressBar", "Microsoft.Maui.Handlers.ProgressBarHandler" },
			{ "Microsoft.Maui.Controls.RadioButton", "Microsoft.Maui.Handlers.RadioButtonHandler" },
			{ "Microsoft.Maui.Controls.ScrollView", "Microsoft.Maui.Handlers.ScrollViewHandler" },
			{ "Microsoft.Maui.Controls.SearchBar", "Microsoft.Maui.Handlers.SearchBarHandler" },
			{ "Microsoft.Maui.Controls.Shell", "Microsoft.Maui.Controls.Handlers.ShellHandler" },
			{ "Microsoft.Maui.Controls.Slider", "Microsoft.Maui.Handlers.SliderHandler" },
			{ "Microsoft.Maui.Controls.StackLayout", "Microsoft.Maui.Handlers.StackLayoutHandler" },
			{ "Microsoft.Maui.Controls.Stepper", "Microsoft.Maui.Handlers.StepperHandler" },
			{ "Microsoft.Maui.Controls.Switch", "Microsoft.Maui.Handlers.SwitchHandler" },
			{ "Microsoft.Maui.Controls.TabbedPage", "Microsoft.Maui.Handlers.TabbedPageHandler" },
			{ "Microsoft.Maui.Controls.TableView", "Microsoft.Maui.Handlers.TableViewHandler" },
			{ "Microsoft.Maui.Controls.TimePicker", "Microsoft.Maui.Handlers.TimePickerHandler" },
			{ "Microsoft.Maui.Controls.ToolbarItem", "Microsoft.Maui.Handlers.ToolbarItemHandler" },
			{ "Microsoft.Maui.Controls.View", "Microsoft.Maui.Handlers.ViewHandler" },
			{ "Microsoft.Maui.Controls.WebView", "Microsoft.Maui.Handlers.WebViewHandler" },
			{ "Microsoft.Maui.Controls.ContentPage", "Microsoft.Maui.Handlers.PageHandler" },
            // Add more as needed from the reference
        };

	public static HashSet<string> controls = GetControlsFromDic();


	static HashSet<string> GetControlsFromDic()
	{
		var values = ControlToHandler.Keys;

		return new(values);
	}
}