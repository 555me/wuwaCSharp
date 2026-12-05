using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class TreasureBoxDetectorMarkItem : ServerMarkItem
{
	public int TeleportId;

	public override EMarkType MarkType => EMarkType.TreasureBoxDetector;

	public bool IsNewCustomMarkItem { get; private set; }

	public override bool EnableVerticalPointer => false;

	public TreasureBoxDetectorMarkItem(DynamicMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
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
		return EMarkItemViewType.TreasureBoxDetectorMarkItemView;
	}

	protected override TreasureBoxDetectorMarkItemView CreateView()
	{
		return new TreasureBoxDetectorMarkItemView(this);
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
		TreasureBoxDetectorMark value = MapConfig.Instance.GetTreasureBoxDetectorMarkConfig(configId).Value;
		Config = new TreasureBoxDetectorMarkConfig(value);
		OnAfterSetConfigId(new MarkItemData
		{
			MarkPic = value.MarkPic,
			Scale = value.Scale,
			ShowPriority = value.ShowPriority,
			ShowRange = value.ShowRange()
		});
	}

	public void SetIsNew(bool isNew)
	{
		IsNewCustomMarkItem = isNew;
	}

	public override string? GetTitleText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		TreasureBoxDetectorMark value = MapConfig.Instance.GetTreasureBoxDetectorMarkConfig(ConfigId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MarkTitle, (string)null);
	}

	public string? GetDescText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		TreasureBoxDetectorMark value = MapConfig.Instance.GetTreasureBoxDetectorMarkConfig(ConfigId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.MarkDesc, (string)null);
	}
}
