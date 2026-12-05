using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class AbyssRolePanelData : SolarSpeedRolePanelData, IAbyssRolePanelData, ISolarSpeedRolePanelData
{
	public List<IAbyssDescData> MainDescData { get; set; }

	public List<IAbyssDescData> SubDescData { get; set; }

	public int LikeCount { get; set; }

	public int? PlayerTitle { get; set; }

	public int? PlayerTitleStarLevel { get; set; }

	public int Sex { get; set; }
}
