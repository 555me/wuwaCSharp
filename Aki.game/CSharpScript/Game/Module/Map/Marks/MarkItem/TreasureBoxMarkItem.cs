using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class TreasureBoxMarkItem : ServerMarkItem
{
	public int DetectorId;

	private bool IsNew;

	public override EMarkType MarkType => EMarkType.TreasureBox;

	public bool IsNewCustomMarkItem => IsNew;

	public TreasureBoxMarkItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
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
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.TreasureBoxMarkItemView;
	}

	protected override TreasureBoxMarkItemView CreateView()
	{
		return new TreasureBoxMarkItemView(this);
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
		Nullable treasureBoxMarkConfig = MapConfig.Instance.GetTreasureBoxMarkConfig(configId);
		MarkItemData markItemData = new MarkItemData();
		TreasureBoxMark value = treasureBoxMarkConfig.Value;
		markItemData.MarkPic = value.MarkPic;
		value = treasureBoxMarkConfig.Value;
		markItemData.Scale = value.Scale;
		value = treasureBoxMarkConfig.Value;
		markItemData.ShowPriority = value.ShowPriority;
		value = treasureBoxMarkConfig.Value;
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
		TreasureBoxMark value = MapConfig.Instance.GetTreasureBoxMarkConfig(ConfigId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MarkTitle, (string)null);
	}

	public string? GetDescText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		TreasureBoxMark value = MapConfig.Instance.GetTreasureBoxMarkConfig(ConfigId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MarkDesc, (string)null);
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}
}
