using Aki.Config;
using Aki.Game.Module.WantedCriminal;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class WantedCriminalMarkItem : ConfigMarkItem
{
	public bool IsFinished => WantedCriminalModel.Instance.IsWantedCriminalFinished();

	public override bool IsGamePlayFinishWithReward => IsGamePlayFinishRaw();

	public WantedCriminalMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override bool IsGamePlayFinishRaw()
	{
		if (!IsMarkDisabled())
		{
			return IsFinished;
		}
		return false;
	}
}
