using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class EnrichmentAreaItem : ServerMarkItem
{
	private Nullable MarkConfigInternal;

	private Nullable EnrichmentAreaConfInner;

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

	public EnrichmentAreaConfig EnrichmentAreaConf
	{
		get
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			Nullable enrichmentAreaConfInner = EnrichmentAreaConfInner;
			if (!enrichmentAreaConfInner.HasValue)
			{
				EnrichmentAreaConfInner = MapConfig.Instance.GetEnrichmentAreaConfigByEnrichmentId(EntityConfigId);
			}
			return EnrichmentAreaConfInner.Value;
		}
	}

	public override EMarkType MarkType => EMarkType.EnrichmentArea;

	public override int MapId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			EnrichmentAreaConfig enrichmentAreaConf = EnrichmentAreaConf;
			return enrichmentAreaConf.LevelId;
		}
	}

	public override int? InstanceDungeonId => ServerMarkInfo.InstanceDungeonId;

	public override bool EnableVerticalPointer => false;

	public EnrichmentAreaItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.EnrichmentAreaItemView;
	}

	protected override EnrichmentAreaItemView CreateView()
	{
		return new EnrichmentAreaItemView(this);
	}

	protected override void OnInitialize()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		base.OnInitialize();
		DynamicMarkCreateInfo serverMarkInfo = ServerMarkInfo;
		SetTrackData(serverMarkInfo.TrackTarget);
		if (MapModel.Instance.CacheEnrichmentAreaEntityId != serverMarkInfo.EntityConfigId)
		{
			EnrichmentAreaConfig enrichmentAreaConf = EnrichmentAreaConf;
			int[] array = enrichmentAreaConf.EntityIds();
			if (array != null)
			{
				List<Vector2D> list = new List<Vector2D>();
				int[] array2 = array;
				foreach (int num in array2)
				{
					Vector entityPositionByConfig = MapUtil.GetEntityPositionByConfig(num, MapId);
					if (entityPositionByConfig.Equality(Vector.ZeroVectorProxy))
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("富集区Id", serverMarkInfo.EntityConfigId);
						buffer[1] = ("采集物Id", num);
						instance.Warn((ELogModule)57, (ELogAuthor)64, "[地图系统]_富集区标记->采集物实体坐标异常，请检查配置", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						Vector val = MapUtil.WorldPosition2UiPosition(entityPositionByConfig);
						list.Add(Vector2D.Create(val.X, val.Y));
					}
				}
				Circle cacheEnrichmentAreaWorldMapCircle = MapUtil.FindMinCircle(list);
				MapModel.Instance.CacheEnrichmentAreaWorldMapCircle = cacheEnrichmentAreaWorldMapCircle;
			}
			MapModel.Instance.CacheEnrichmentAreaEntityId = serverMarkInfo.EntityConfigId.GetValueOrDefault();
		}
		Circle cacheEnrichmentAreaWorldMapCircle2 = MapModel.Instance.CacheEnrichmentAreaWorldMapCircle;
		if (cacheEnrichmentAreaWorldMapCircle2 != null)
		{
			Vector val2 = MapUtil.UiPosition2WorldPosition(Vector.Create((double)cacheEnrichmentAreaWorldMapCircle2.X, (double)cacheEnrichmentAreaWorldMapCircle2.Y, 0.0));
			float value = ConfigCommonParamById.GetFloatConfig("RichZoneExtraRadius").Value;
			RangeSize = cacheEnrichmentAreaWorldMapCircle2.R + value;
			SetTrackData(val2);
		}
		int configId = 5;
		SetConfigId(configId);
		UpdateVisibleRelativeState();
	}

	public void SetConfigId(int configId)
	{
		OnSetConfigId(configId);
	}

	public void OnSetConfigId(int configId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = MapConfig.Instance.GetConfigMark(configId).Value;
		MarkConfigInternal = value;
		OnAfterSetConfigId(new MarkItemData
		{
			ShowRange = value.ShowRange(),
			MarkPic = value.UnlockMarkPic,
			ShowPriority = value.ShowPriority,
			Scale = value.Scale,
			CornerScale = value.CornerScale
		});
	}

	public string GetEnrichmentItemNameId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig instance = ItemConfig.Instance;
		EnrichmentAreaConfig enrichmentAreaConf = EnrichmentAreaConf;
		ItemInfo value = instance.GetConfig(enrichmentAreaConf.ItemId).Value;
		return value.Name;
	}

	public bool CheckCanShowIcon()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		EMapType mapType = MapType;
		MapMark markConfig = MarkConfig;
		if (markConfig.MapShow != 1 || mapType == EMapType.MiniMap)
		{
			markConfig = MarkConfig;
			if (markConfig.MapShow != 2 || mapType != EMapType.MiniMap)
			{
				return base.CheckCanShowView();
			}
		}
		return IsTracking();
	}

	public override void SetTitleText(UUIText uiText)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		MapMark markConfig = MarkConfig;
		string markTitle = markConfig.MarkTitle;
		string localText = MapConfig.Instance.GetLocalText(GetEnrichmentItemNameId());
		LguiUtil.Instance.SetLocalTextNew(uiText, markTitle, new _003C_003Ez__ReadOnlySingleElementList<object>(localText));
	}
}
