using System;
using CSharpScript.Game.Ui;

public class OpenMotorcycleDiyRootViewData : IOpenMotorcycleDiyRootViewData
{
	public EUiTabViewName? OpenTabView { get; set; }

	public int? PartTabIndex { get; set; }

	public bool? IsNeedResetMotor { get; set; }

	public MotorcycleDiyPresetData? PresetData { get; set; }

	public EMotorcycleDiyCustomMode? CustomMode { get; set; }

	public Action<int>? OnNewCustomPresetCreated { get; set; }
}
