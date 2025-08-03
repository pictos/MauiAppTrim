using System.Collections.Generic;

namespace MauiAppTrim
{
	public static class MauiControlHandlers
	{
		public static readonly Dictionary<string, string> ControlToHandler = new()
		{
			{ "global::Microsoft.Maui.Controls.ActivityIndicator", "global::Microsoft.Maui.Handlers.ActivityIndicatorHandler" },
			{ "global::Microsoft.Maui.Controls.Border", "global::Microsoft.Maui.Handlers.BorderHandler" },
			{ "global::Microsoft.Maui.Controls.BoxView", "global::Microsoft.Maui.Handlers.BoxViewHandler" },
			{ "global::Microsoft.Maui.Controls.Button", "global::Microsoft.Maui.Handlers.ButtonHandler" },
			{ "global::Microsoft.Maui.Controls.CarouselView", "global::Microsoft.Maui.Handlers.CarouselViewHandler" },
			{ "global::Microsoft.Maui.Controls.CheckBox", "global::Microsoft.Maui.Handlers.CheckBoxHandler" },
			{ "global::Microsoft.Maui.Controls.CollectionView", "global::Microsoft.Maui.Handlers.CollectionViewHandler" },
			{ "global::Microsoft.Maui.Controls.ContentView", "global::Microsoft.Maui.Handlers.ContentViewHandler" },
			{ "global::Microsoft.Maui.Controls.DatePicker", "global::Microsoft.Maui.Handlers.DatePickerHandler" },
			{ "global::Microsoft.Maui.Controls.Editor", "global::Microsoft.Maui.Handlers.EditorHandler" },
			{ "global::Microsoft.Maui.Controls.Entry", "global::Microsoft.Maui.Handlers.EntryHandler" },
			{ "global::Microsoft.Maui.Controls.Frame", "global::Microsoft.Maui.Handlers.FrameHandler" },
			{ "global::Microsoft.Maui.Controls.Grid", "global::Microsoft.Maui.Handlers.GridHandler" },
			{ "global::Microsoft.Maui.Controls.Image", "global::Microsoft.Maui.Handlers.ImageHandler" },
			{ "global::Microsoft.Maui.Controls.Label", "global::Microsoft.Maui.Handlers.LabelHandler" },
			{ "global::Microsoft.Maui.Controls.ListView", "global::Microsoft.Maui.Handlers.ListViewHandler" },
			{ "global::Microsoft.Maui.Controls.NavigationPage", "global::Microsoft.Maui.Handlers.NavigationViewHandler" },
			{ "global::Microsoft.Maui.Controls.Picker", "global::Microsoft.Maui.Handlers.PickerHandler" },
			{ "global::Microsoft.Maui.Controls.ProgressBar", "global::Microsoft.Maui.Handlers.ProgressBarHandler" },
			{ "global::Microsoft.Maui.Controls.RadioButton", "global::Microsoft.Maui.Handlers.RadioButtonHandler" },
			{ "global::Microsoft.Maui.Controls.ScrollView", "global::Microsoft.Maui.Handlers.ScrollViewHandler" },
			{ "global::Microsoft.Maui.Controls.SearchBar", "global::Microsoft.Maui.Handlers.SearchBarHandler" },
			{ "global::Microsoft.Maui.Controls.Shell", "global::Microsoft.Maui.Handlers.ShellHandler" },
			{ "global::Microsoft.Maui.Controls.Slider", "global::Microsoft.Maui.Handlers.SliderHandler" },
			{ "global::Microsoft.Maui.Controls.StackLayout", "global::Microsoft.Maui.Handlers.StackLayoutHandler" },
			{ "global::Microsoft.Maui.Controls.Stepper", "global::Microsoft.Maui.Handlers.StepperHandler" },
			{ "global::Microsoft.Maui.Controls.Switch", "global::Microsoft.Maui.Handlers.SwitchHandler" },
			{ "global::Microsoft.Maui.Controls.TabbedPage", "global::Microsoft.Maui.Handlers.TabbedPageHandler" },
			{ "global::Microsoft.Maui.Controls.TableView", "global::Microsoft.Maui.Handlers.TableViewHandler" },
			{ "global::Microsoft.Maui.Controls.TimePicker", "global::Microsoft.Maui.Handlers.TimePickerHandler" },
			{ "global::Microsoft.Maui.Controls.ToolbarItem", "global::Microsoft.Maui.Handlers.ToolbarItemHandler" },
			{ "global::Microsoft.Maui.Controls.View", "global::Microsoft.Maui.Handlers.ViewHandler" },
			{ "global::Microsoft.Maui.Controls.WebView", "global::Microsoft.Maui.Handlers.WebViewHandler" },
            // Add more as needed from the reference
        };
	}
}
