using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class ParkourMarkItem : SceneGameplayMarkItem
{
	public ParkourMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource? trackSource = null)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	public override bool CheckCanShowView()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigParkourChallengeByMarkId.GetConfig(MarkId, true);
		if (config.HasValue)
		{
			ActivityRunModel instance = ActivityRunModel.Instance;
			ParkourChallenge value = config.Value;
			return instance.GetActivityRunData(value.Id)?.GetIsShow() ?? false;
		}
		return false;
	}
}
