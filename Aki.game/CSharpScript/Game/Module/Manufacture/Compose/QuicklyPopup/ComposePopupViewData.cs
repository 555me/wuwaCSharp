using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;

public class ComposePopupViewData : IComposePopupViewData
{
	public List<ISelectedData> SelectedItemList { get; set; } = new List<ISelectedData>();

	public Action? BeforeCompose { get; set; }

	public Action? ClickConfirm { get; set; }

	public EUiViewName? BelongView { get; set; }
}
