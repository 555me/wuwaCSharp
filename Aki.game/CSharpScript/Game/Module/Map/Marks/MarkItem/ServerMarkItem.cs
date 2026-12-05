using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class ServerMarkItem : MarkItem
{
	protected float MinShowScale;

	protected float MaxShowScale;

	protected readonly DynamicMarkCreateInfo ServerMarkInfo;

	private int? MultiMapIdInternal;

	public override int MarkId
	{
		get
		{
			return ServerMarkInfo.MarkId.GetValueOrDefault();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override EMarkType MarkType => ServerMarkInfo.MarkType;

	public int ConfigId => ServerMarkInfo.MarkConfigId;

	public TTrackTarget TrackPosition
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			if (!(ServerMarkInfo.TrackTarget is TTrackTarget_Vector) && !(ServerMarkInfo.TrackTarget is TTrackTarget_Vector2D))
			{
				return new TTrackTarget_Vector(new Vector());
			}
			return ServerMarkInfo.TrackTarget;
		}
	}

	public int EntityConfigId => ServerMarkInfo.EntityConfigId.GetValueOrDefault();

	public int RawInstanceDungeonId => ServerMarkInfo.InstanceDungeonId.GetValueOrDefault();

	public override int? TrackAreaId
	{
		get
		{
			if (EntityConfigId == 0)
			{
				return 0;
			}
			return WorldMapModel.Instance.GetEntityAreaId(EntityConfigId, MapId);
		}
	}

	public bool IsServerDisable
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)ServerMarkInfo.ServerMarkState == 1;
		}
	}

	public override int MapId => ServerMarkInfo.MapId;

	public override EMapGravityDirection Gravity => ServerMarkInfo.MapGravity;

	public override int? InstanceDungeonId => ServerMarkInfo.InstanceDungeonId;

	public override bool IsMarkDisabled()
	{
		return MapModel.Instance.IsMarkHideByServer(MapId, EntityConfigId);
	}

	public override bool IsMultiMap()
	{
		return GetMultiMapId() != 0;
	}

	public override int GetMultiMapId()
	{
		if (EntityConfigId == 0)
		{
			return 0;
		}
		return GetMultiMapIdSub();
	}

	protected int GetMultiMapIdSub()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (MultiMapIdInternal.HasValue)
		{
			return MultiMapIdInternal.Value;
		}
		int valueOrDefault = TrackAreaId.GetValueOrDefault();
		int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(valueOrDefault);
		foreach (MultiMap item in MapConfig.Instance.GetAllSubMapConfig())
		{
			MultiMap current = item;
			if (current.GetAreaBytes().Contains(levelOneAreaId) || current.GetAreaBytes().Contains(valueOrDefault))
			{
				MultiMapIdInternal = current.Id;
				break;
			}
		}
		if (!MultiMapIdInternal.HasValue)
		{
			MultiMapIdInternal = 0;
		}
		return MultiMapIdInternal.Value;
	}

	public ServerMarkItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(parent, mapType, markScale, markPointInfo.TrackSource ?? ETrackSource.MapMark)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ServerMarkInfo = markPointInfo;
		if (CSharpScript.Game.Module.Map.MapDefine.MapDefine.ServerMarkIgnoreReadConfigSet.Contains(markPointInfo.MarkType))
		{
			ShowPriority = 0;
			return;
		}
		Nullable configMark = MapConfig.Instance.GetConfigMark(markPointInfo.MarkConfigId);
		int showPriority;
		if (!configMark.HasValue)
		{
			showPriority = 0;
		}
		else
		{
			MapMark valueOrDefault = configMark.GetValueOrDefault();
			showPriority = valueOrDefault.ShowPriority;
		}
		ShowPriority = showPriority;
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.ServerMarkItemView;
	}

	protected override CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView CreateView()
	{
		return new ServerMarkItemView(this);
	}

	protected bool CheckInShowRange(float scale)
	{
		if (MapType != EMapType.WorldMap)
		{
			return true;
		}
		if (IsIgnoreScaleShow)
		{
			return true;
		}
		if (Math.Abs(MinShowScale - MaxShowScale) < 1E-08f)
		{
			return true;
		}
		if (MinShowScale < scale)
		{
			return MaxShowScale > scale;
		}
		return false;
	}

	protected virtual void OnAfterSetConfigId(IMarkItemData? markData)
	{
		if (markData != null)
		{
			int[] showRange = markData.ShowRange;
			if (showRange != null && showRange.Length >= 2)
			{
				MinShowScale = showRange[0];
				MaxShowScale = showRange[1];
			}
			IconPath = markData.MarkPic;
			View?.OnIconPathChanged(IconPath);
			if (markData.ShowPriority.HasValue && markData.ShowPriority.Value != 0)
			{
				ShowPriority = markData.ShowPriority.Value;
			}
			ConfigScale = markData.Scale ?? 1f;
			CornerScale = markData.CornerScale ?? 1f;
		}
	}

	public override bool CheckCanShowView()
	{
		float currentMapShowScale = GetCurrentMapShowScale();
		bool flag = CheckInShowRange(currentMapShowScale) || IsTracked;
		if (IsCanShowViewIntermediately != flag)
		{
			NeedPlayShowOrHideSeq = (flag ? "ShowView" : "HideView");
		}
		return flag;
	}

	public string GetAreaText()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(ConfigId);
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
		if (obj == null)
		{
			obj = Array.Empty<string>();
		}
		string[] array = (string[])obj;
		if (array.Length != 0)
		{
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string textKey in array2)
			{
				list.Add(MapConfig.Instance.GetLocalText(textKey));
			}
			return string.Join("-", list);
		}
		return MapModel.Instance.GetMarkAreaText(MapId, EntityConfigId);
	}
}
