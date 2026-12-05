using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class FishingPointMarkItem : ServerMarkItem
{
	public MapMark MarkConfig
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public override int MapId => ServerMarkInfo.MapId;

	public override int? InstanceDungeonId => ServerMarkInfo.InstanceDungeonId;

	public FishingPointMarkItem(FishingPointMarkCreateInfo markPointInfo, UUIItem parent, EMapType mapType, float markScale)
		: base(markPointInfo, parent, mapType, markScale)
	{
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.FishingPointMarkItemView;
	}

	protected override CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView CreateView()
	{
		return new FishingPointMarkItemView(this);
	}

	public override string GetTitleText()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int entityConfigId = EntityConfigId;
		string fishingPointNameLocalKey = FishingModel.Instance.GetFishingPointNameLocalKey(entityConfigId);
		string multiText = TextConfig.Instance.GetMultiText(fishingPointNameLocalKey);
		TextConfig instance = TextConfig.Instance;
		MapMark markConfig = MarkConfig;
		return instance.GetMultiText(markConfig.MarkTitle, multiText);
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		FishingPointMarkCreateInfo fishingPointMarkCreateInfo = ServerMarkInfo as FishingPointMarkCreateInfo;
		SetTrackData(fishingPointMarkCreateInfo.TrackTarget);
		int num = ConfigCommonParamById.GetIntConfig("FishingWherfRange") ?? 1;
		RangeSize = num;
		SetConfigId(fishingPointMarkCreateInfo.MarkConfigId);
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		MapMark config = (MarkConfig = MapConfig.Instance.GetConfigMark(configId).Value);
		Config = new MapMarkConfig(config);
		int[] array = new int[config.ShowRangeLength];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = config.ShowRange(i);
		}
		OnAfterSetConfigId(new MarkItemData
		{
			ShowRange = array,
			MarkPic = config.UnlockMarkPic,
			ShowPriority = config.ShowPriority,
			Scale = config.Scale,
			CornerScale = config.CornerScale
		});
		UpdateIconPath();
	}

	public void UpdateIconPath()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if ((ServerMarkInfo as FishingPointMarkCreateInfo).FishPointDetectSourceType == EFishPointDetectSourceType.Entrust)
		{
			TaskMark value = MapConfig.Instance.GetTaskMarkConfig(20).Value;
			IconPath = value.MarkPic;
			return;
		}
		FishingPoint value2 = FishingConfig.Instance.GetFishingPointConfigByEntityId(EntityConfigId).Value;
		int showItem = value2.ShowItem;
		FishingItem value3 = FishingConfig.Instance.GetFishingItemConfig(showItem).Value;
		switch ((EFishItemType)value3.Type)
		{
		case EFishItemType.Fish:
			IconPath = UiResourceConfig.Instance.GetResourcePath("T_IconMap_Activity_Navigation_4_UI");
			break;
		case EFishItemType.Material:
			IconPath = UiResourceConfig.Instance.GetResourcePath("T_IconMap_Activity_Navigation_6_UI");
			break;
		default:
		{
			MapMark markConfig = MarkConfig;
			IconPath = markConfig.UnlockMarkPic;
			break;
		}
		}
	}
}
