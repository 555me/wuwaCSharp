using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface ISolarSpeedResultViewData
{
	string? TitleId { get; set; }

	List<ISolarSpeedRolePanelData> RoleDataList { get; set; }

	Func<SolarSpeedRolePanelBase> PanelType { get; set; }

	Action ConfirmClick { get; set; }
}
