using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class CorniceMeetingMarkItem : SceneGameplayMarkItem
{
	public CorniceMeetingMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource? trackSource = null)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	public override bool CheckCanShowView()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable corniceMeetingChallengeByMarkId = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeByMarkId(MarkId);
		if (corniceMeetingChallengeByMarkId.HasValue)
		{
			ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
			if (currentActivityData == null)
			{
				return false;
			}
			CorniceChallenge value = corniceMeetingChallengeByMarkId.Value;
			return currentActivityData.GetIsShow(value.Id);
		}
		return false;
	}
}
