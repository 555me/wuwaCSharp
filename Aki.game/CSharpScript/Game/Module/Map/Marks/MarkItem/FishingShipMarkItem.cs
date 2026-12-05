using System;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class FishingShipMarkItem : ServerMarkItem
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

	public override int? TrackAreaId => 0;

	public override int GetMultiMapId()
	{
		return 0;
	}

	public FishingShipMarkItem(FishingShipMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	public override string GetTitleText()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TextConfig instance = TextConfig.Instance;
		MapMark markConfig = MarkConfig;
		return instance.GetMultiText(markConfig.MarkTitle);
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.FishingShipMarkItemView;
	}

	protected override FishingShipMarkItemView CreateView()
	{
		return new FishingShipMarkItemView(this);
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		EnableCachePosition = false;
		FishingShipMarkCreateInfo fishingShipMarkCreateInfo = ServerMarkInfo as FishingShipMarkCreateInfo;
		SetTrackData(fishingShipMarkCreateInfo.TrackTarget);
		SetConfigId(fishingShipMarkCreateInfo.MarkConfigId);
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
		bool flag = FishingModel.Instance.IsOnShipVehicle();
		if (base.CheckCanShowView())
		{
			return !flag;
		}
		return false;
	}
}
