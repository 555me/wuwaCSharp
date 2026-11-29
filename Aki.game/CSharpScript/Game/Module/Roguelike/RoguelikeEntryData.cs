using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeEntryData
{
	public int Id;

	public int GroupId;

	public ERoguelikeEntryType Type = ERoguelikeEntryType.Type1;

	public int OverviewId;

	public List<int> OverviewParam = new List<int>();

	public Action<bool, bool>? SetEntryToggleState;

	public RogueHotEntry GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoguelikeConfig.Instance.GetRogueHotEntryConfig(Id).Value;
	}
}
