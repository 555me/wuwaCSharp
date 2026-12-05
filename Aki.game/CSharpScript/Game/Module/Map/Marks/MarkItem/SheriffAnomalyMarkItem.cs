using System;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.Sheriff;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class SheriffAnomalyMarkItem : ConfigMarkItem
{
	public SheriffAnomalyMarkItem(int markId, MapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(markId, markConfig, parent, mapType, markScale, trackSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.SheriffAnomalyMarkItemView;
	}

	protected override SheriffAnomalyMarkItemView CreateView()
	{
		return new SheriffAnomalyMarkItemView(this);
	}

	public override bool CheckCanShowView()
	{
		return MapModel.Instance.IsExtraUiMarkType(MapType, MarkType);
	}

	public override bool CheckCanShowViewInExtraUi()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable anomalyConfigByMarkId = SheriffConfig.Instance.GetAnomalyConfigByMarkId(MarkId);
		SheriffModel instance = SheriffModel.Instance;
		SheriffAnomaly value = anomalyConfigByMarkId.Value;
		SheriffAnomalyInfo anomalyInfo = instance.GetAnomalyInfo(value.Id);
		if (anomalyInfo.State == ESheriffAnomalyState.Lock)
		{
			return false;
		}
		if (anomalyInfo.State == ESheriffAnomalyState.Completed && LocalStorage.GetPlayer(ELocalStoragePlayerKey.SheriffHideCompletedMarkItem, defaultValue: false))
		{
			return false;
		}
		return true;
	}

	protected override bool IsTracking()
	{
		if (MapModel.Instance.IsExtraUiMarkType(MapType, MarkType))
		{
			return false;
		}
		return base.IsTracking();
	}

	protected override bool IsGamePlayFinishRaw()
	{
		return false;
	}
}
