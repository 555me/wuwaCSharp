using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

public class MatchThreePopupInfoViewParams
{
	public List<MatchThreeInfoItemData> TileList = new List<MatchThreeInfoItemData>();

	public List<MatchThreeInfoItemData> EnvList = new List<MatchThreeInfoItemData>();

	public int FocusTileIndex = -1;

	public int FocusEnvIndex = -1;

	public bool HasTile => TileList.Count > 0;

	public bool HasEnv => EnvList.Count > 0;

	public bool HasAny
	{
		get
		{
			if (!HasTile)
			{
				return HasEnv;
			}
			return true;
		}
	}

	public bool HasFocus
	{
		get
		{
			if (FocusTileIndex < 0)
			{
				return FocusEnvIndex >= 0;
			}
			return true;
		}
	}
}
