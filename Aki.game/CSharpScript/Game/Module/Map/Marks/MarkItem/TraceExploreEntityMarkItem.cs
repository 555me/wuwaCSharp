using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class TraceExploreEntityMarkItem : ServerMarkItem
{
	private Nullable MarkConfigInternal;

	public MapMark MarkConfig
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return MarkConfigInternal.Value;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			MarkConfigInternal = value;
		}
	}

	public override int MapId => ServerMarkInfo.MapId;

	public override int? InstanceDungeonId => ServerMarkInfo.InstanceDungeonId;

	public TraceExploreEntityMarkItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		DynamicMarkCreateInfo serverMarkInfo = ServerMarkInfo;
		SetTrackData(serverMarkInfo.TrackTarget);
		SetConfigId(serverMarkInfo.MarkConfigId);
		UpdateVisibleRelativeState();
	}

	public void SetConfigId(int configId)
	{
		ServerMarkInfo.MarkConfigId = configId;
		OnSetConfigId(configId);
	}

	public void OnSetConfigId(int configId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MapConfig.Instance.GetConfigMark(configId).Value;
		MarkConfigInternal = value;
		Config = new MapMarkConfig(value);
		OnAfterSetConfigId(new MarkItemData
		{
			ShowRange = value.ShowRange(),
			MarkPic = value.UnlockMarkPic,
			ShowPriority = value.ShowPriority,
			Scale = value.Scale,
			CornerScale = value.CornerScale
		});
	}

	public override bool CheckCanShowView()
	{
		if (!CanConditionShowView())
		{
			return IsTracked;
		}
		float currentMapShowScale = GetCurrentMapShowScale();
		bool flag = CheckInShowRange(currentMapShowScale) || IsTracked;
		if (MapType == EMapType.WorldMap)
		{
			bool isCanShowViewIntermediately = IsCanShowViewIntermediately;
			bool flag2 = flag || IsIgnoreScaleShow;
			if (isCanShowViewIntermediately != flag2)
			{
				NeedPlayShowOrHideSeq = (flag2 ? "ShowView" : "HideView");
			}
			return flag2;
		}
		return true;
	}

	public bool CanConditionShowView()
	{
		HashSet<int> pendingAddTempMapMarkList = MapModel.Instance.GetPendingAddTempMapMarkList();
		IsTempMapMark = pendingAddTempMapMarkList.Contains(MarkId);
		if (IsTempMapMark && IsTempMapMarkShow())
		{
			return true;
		}
		return false;
	}

	public override string GetTitleText()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		MapConfig instance = MapConfig.Instance;
		MapMark markConfig = MarkConfig;
		return instance.GetLocalText(markConfig.MarkTitle);
	}
}
