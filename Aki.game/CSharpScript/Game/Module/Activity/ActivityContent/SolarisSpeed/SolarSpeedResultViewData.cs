using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedResultViewData : ISolarSpeedResultViewData
{
	public string? TitleId { get; set; }

	public List<ISolarSpeedRolePanelData> RoleDataList { get; set; }

	public Func<SolarSpeedRolePanelBase> PanelType { get; set; }

	public Action ConfirmClick { get; set; }
}
