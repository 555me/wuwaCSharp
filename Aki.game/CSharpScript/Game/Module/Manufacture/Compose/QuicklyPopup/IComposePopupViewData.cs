using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;

public interface IComposePopupViewData
{
	List<ISelectedData> SelectedItemList { get; set; }

	Action? BeforeCompose { get; set; }

	Action? ClickConfirm { get; set; }

	EUiViewName? BelongView { get; set; }
}
