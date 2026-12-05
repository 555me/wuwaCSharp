using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class DynamicConfigMarkItem : MarkItem
{
	public readonly Nullable MarkConfig;

	protected bool ConditionShouldShow = true;

	public bool IsFogUnlock
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			DynamicMapMark value = MarkConfig.Value;
			if (value.FogShow == 1)
			{
				return true;
			}
			return MapModel.Instance.CheckFogUnlocked(value.FogHide);
		}
	}

	public override int MarkId { get; set; }

	public int MarkConfigId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			DynamicMapMark value = MarkConfig.Value;
			return value.MarkId;
		}
	}

	public override EMarkType MarkType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			DynamicMapMark value = MarkConfig.Value;
			return (EMarkType)value.ObjectType;
		}
	}

	public int? OverrideMapId { get; set; }

	public EMapGravityDirection? OverrideGravity { get; set; }

	public override EMapGravityDirection Gravity => OverrideGravity.GetValueOrDefault();

	public override int MapId
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			int? overrideMapId = OverrideMapId;
			if (!overrideMapId.HasValue)
			{
				DynamicMapMark value = MarkConfig.Value;
				return value.MapId;
			}
			return overrideMapId.GetValueOrDefault();
		}
	}

	public override int? InstanceDungeonId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			DynamicMapMark value = MarkConfig.Value;
			return value.InstanceDungeonId;
		}
	}

	public override int? TrackAreaId
	{
		get
		{
			if (TrackTarget is TTrackTarget_Int tTrackTarget_Int && (int)tTrackTarget_Int != 0)
			{
				return WorldMapModel.Instance.GetEntityAreaId(tTrackTarget_Int, MapId);
			}
			int markAreaId = MapModel.Instance.GetMarkAreaId(MarkId, MarkType);
			if (markAreaId != 0)
			{
				return markAreaId;
			}
			return null;
		}
	}

	public override bool IsMarkDisabled()
	{
		if (EntityId.HasValue)
		{
			return MapModel.Instance.IsMarkHideByServer(MapId, EntityId.Value);
		}
		return false;
	}

	public DynamicConfigMarkItem(int markId, DynamicMapMark markConfig, UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(parent, mapType, markScale, trackSource)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		MarkId = markId;
		ShowPriority = markConfig.ShowPriority;
		MarkConfig = markConfig;
		DynamicMapMark value = MarkConfig.Value;
		IconPath = value.LockMarkPic;
	}

	protected override void OnInitialize()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (MarkConfig.HasValue)
		{
			DynamicMapMark value = MarkConfig.Value;
			if (value.Scale != 0f)
			{
				value = MarkConfig.Value;
				SetConfigScale(value.Scale);
			}
		}
		InitPosition(MarkConfig.Value);
		InitShowCondition();
	}

	private void InitPosition(DynamicMapMark markConfig)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (markConfig.EntityConfigId > 0)
		{
			SetTrackData(markConfig.EntityConfigId);
			UpdateVisibleRelativeState();
		}
		else if (markConfig.MarkVector.HasValue)
		{
			IntVector value = markConfig.MarkVector.Value;
			double num = value.X;
			value = markConfig.MarkVector.Value;
			double num2 = value.Y;
			value = markConfig.MarkVector.Value;
			SetTrackData(Vector.Create(num, num2, (double)value.Z));
			UpdateVisibleRelativeState();
		}
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.DynamicConfigMarkItemView;
	}

	protected override DynamicConfigMarkItemView CreateView()
	{
		return new DynamicConfigMarkItemView(this);
	}

	public override string GetLocaleDesc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DynamicMapMark value = MarkConfig.Value;
		return value.MarkDesc;
	}

	public override string GetTitleText()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		MapConfig instance = MapConfig.Instance;
		DynamicMapMark value = MarkConfig.Value;
		return instance.GetLocalText(value.MarkTitle);
	}

	public string? GetAreaText()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (!(TrackTarget is TTrackTarget_Int))
		{
			return null;
		}
		if (TrackAreaId.HasValue)
		{
			return MapModel.Instance.GetMarkAreaTextByAreaId(TrackAreaId.Value);
		}
		Nullable configMark = MapConfig.Instance.GetConfigMark(MarkConfigId);
		object obj;
		if (!configMark.HasValue)
		{
			obj = null;
		}
		else
		{
			MapMark valueOrDefault = configMark.GetValueOrDefault();
			obj = valueOrDefault.AreaShowText();
		}
		string[] array = (string[])obj;
		if (array != null && array.Length != 0)
		{
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string textKey in array2)
			{
				list.Add(MapConfig.Instance.GetLocalText(textKey));
			}
			return string.Join("-", list);
		}
		return MapModel.Instance.GetMarkAreaText(MapId, TrackTarget as TTrackTarget_Int);
	}

	private bool CheckInShowRange(float scale)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DynamicMapMark value = MarkConfig.Value;
		if ((float)value.ShowRange(0) < scale)
		{
			return (float)value.ShowRange(1) > scale;
		}
		return false;
	}

	protected void InitShowCondition()
	{
		ConditionShouldShow = true;
	}

	public override bool CheckCanShowView()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		EMapType mapType = MapType;
		DynamicMapMark value = MarkConfig.Value;
		int mapShow = value.MapShow;
		if ((mapShow == 1 && mapType != EMapType.MiniMap) || (mapShow == 2 && mapType == EMapType.MiniMap))
		{
			return false;
		}
		if (!ConditionShouldShow)
		{
			return false;
		}
		if (!IsFogUnlock)
		{
			return false;
		}
		float currentMapShowScale = GetCurrentMapShowScale();
		bool flag = CheckInShowRange(currentMapShowScale) || IsTracked;
		if (mapType == EMapType.WorldMap)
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

	public override float GetShowScale()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		DynamicMapMark value = MarkConfig.Value;
		int num = value.ShowRange(0);
		value = MarkConfig.Value;
		return num + value.ShowRange(1) / 2;
	}
}
