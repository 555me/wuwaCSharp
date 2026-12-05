using System;
using CSharpScript.Game.Ui;

public interface IOpenMotorcycleDiyRootViewData
{
	EUiTabViewName? OpenTabView { get; set; }

	int? PartTabIndex { get; set; }

	bool? IsNeedResetMotor { get; set; }

	MotorcycleDiyPresetData? PresetData { get; set; }

	EMotorcycleDiyCustomMode? CustomMode { get; set; }

	Action<int>? OnNewCustomPresetCreated { get; set; }
}
