using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Chronicle;

public class ChronicleChangeZoneViewParams
{
	public List<int> ZoneIdList { get; set; } = new List<int>();

	public bool ShowLockedZones { get; set; }

	public int CurrentZoneId { get; set; }

	public Action<ChronicleZoneData>? OnChangeZoneClick { get; set; }

	public UiViewBase? BlurSourceView { get; set; }
}
