using Aki.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class DartsMarkItem : ConfigMarkItem
{
	public override bool IsGamePlayFinishWithReward => IsGamePlayFinishRaw();

	public DartsMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override bool IsGamePlayFinishRaw()
	{
		if (!IsMarkDisabled())
		{
			return DartsController.Instance.IsMapMarkCompleted(MarkConfigId);
		}
		return false;
	}
}
