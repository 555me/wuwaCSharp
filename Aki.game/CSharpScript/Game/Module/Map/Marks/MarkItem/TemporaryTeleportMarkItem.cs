using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class TemporaryTeleportMarkItem : ServerMarkItem
{
	private bool IsNew;

	public int TeleportId => (ServerMarkInfo?.TeleportId).GetValueOrDefault();

	public override EMarkType MarkType => EMarkType.TemporaryTeleport;

	public bool IsNewCustomMarkItem => IsNew;

	public override int? TrackAreaId => (ServerMarkInfo?.AreaId).GetValueOrDefault();

	protected override void OnUpdate(Vector playerLocation)
	{
		base.OnUpdate(playerLocation);
		if (MapType == EMapType.MiniMap)
		{
			UpdateMultiMapFloorSelectedState();
		}
	}

	private void UpdateViewIcon()
	{
		if (View != null && !IsDestroy && View is TemporaryTeleportMarkItemView temporaryTeleportMarkItemView)
		{
			temporaryTeleportMarkItemView.UpdateIcon();
		}
	}

	public void UpdateMultiMapFloorSelectedState()
	{
		bool isSelectThisFloor = IsSelectThisFloor;
		IsSelectThisFloor = GetIsSelectThisFloor();
		if (isSelectThisFloor != IsSelectThisFloor)
		{
			UpdateViewIcon();
		}
	}

	public override bool ShowSecondaryUiMultiMapIcon()
	{
		return IsMultiMap();
	}

	public override int GetMultiMapId()
	{
		if (TrackAreaId == 0)
		{
			return 0;
		}
		return GetMultiMapIdSub();
	}

	public TemporaryTeleportMarkItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		DynamicMarkCreateInfo serverMarkInfo = ServerMarkInfo;
		SetTrackData(serverMarkInfo.TrackTarget);
		SetConfigId(ConfigId);
		UpdateVisibleRelativeState();
		UpdateMultiMapFloorSelectedState();
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.TemporaryTeleportMarkItemView;
	}

	protected override TemporaryTeleportMarkItemView CreateView()
	{
		return new TemporaryTeleportMarkItemView(this);
	}

	public void SetConfigId(int configId)
	{
		ServerMarkInfo.MarkConfigId = configId;
		OnSetConfigId(configId);
	}

	public void OnSetConfigId(int configId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable temporaryTeleportMarkConfigById = MapConfig.Instance.GetTemporaryTeleportMarkConfigById(configId);
		MarkItemData markItemData = new MarkItemData();
		TemporaryTeleportMark value = temporaryTeleportMarkConfigById.Value;
		markItemData.MarkPic = value.MarkPic;
		value = temporaryTeleportMarkConfigById.Value;
		markItemData.Scale = value.Scale;
		value = temporaryTeleportMarkConfigById.Value;
		markItemData.ShowPriority = value.ShowPriority;
		value = temporaryTeleportMarkConfigById.Value;
		markItemData.ShowRange = value.ShowRange();
		OnAfterSetConfigId(markItemData);
	}

	public void SetIsNew(bool isNew)
	{
		IsNew = isNew;
	}

	public override string? GetTitleText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		TemporaryTeleportMark value = MapConfig.Instance.GetTemporaryTeleportMarkConfigById(ConfigId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MarkTitle, (string)null);
	}

	public string? GetDescText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		TemporaryTeleportMark value = MapConfig.Instance.GetTemporaryTeleportMarkConfigById(ConfigId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MarkDesc, (string)null);
	}
}
