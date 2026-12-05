using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface IAbyssRolePanelData : ISolarSpeedRolePanelData
{
	List<IAbyssDescData> MainDescData { get; set; }

	List<IAbyssDescData> SubDescData { get; set; }

	int LikeCount { get; set; }

	int? PlayerTitle { get; set; }

	int? PlayerTitleStarLevel { get; set; }

	int Sex { get; set; }
}
