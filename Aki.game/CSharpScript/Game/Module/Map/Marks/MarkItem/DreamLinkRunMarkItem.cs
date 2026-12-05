using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class DreamLinkRunMarkItem : SceneGameplayMarkItem
{
	public DreamLinkRunMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource? trackSource = null)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	public override bool CheckCanShowView()
	{
		return ActivityModel.Instance.GetActivityMapMarkState(26, MarkId);
	}
}
