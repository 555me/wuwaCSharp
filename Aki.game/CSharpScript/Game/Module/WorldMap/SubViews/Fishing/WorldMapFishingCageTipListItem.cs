using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.WorldMap.SubViews.Common.TipList;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Fishing;

public class WorldMapFishingCageTipListItem : WorldMapSecondaryTipListItem
{
	private TimerHandle? TimerHandle;

	private long EndTime;

	public override void Refresh(IWorldMapSecondaryTipItemParam data, bool isSelected, int gridIndex)
	{
		IWorldMapFishingCageSecondaryTipItemParam worldMapFishingCageSecondaryTipItemParam = (IWorldMapFishingCageSecondaryTipItemParam)data;
		if (worldMapFishingCageSecondaryTipItemParam.TipItemType == EFishingCageSecondaryTipItemType.NextHarvestTimeStamp)
		{
			RefreshToNextHarvestTimeLayout(worldMapFishingCageSecondaryTipItemParam);
		}
		else if (worldMapFishingCageSecondaryTipItemParam.TipItemType == EFishingCageSecondaryTipItemType.Capacity)
		{
			RefreshToCapacityLayout(worldMapFishingCageSecondaryTipItemParam);
		}
	}

	protected override void OnBeforeHide()
	{
		StopTimer();
	}

	private void RefreshToNextHarvestTimeLayout(IWorldMapFishingCageSecondaryTipItemParam data)
	{
		int relativeId = data.RelativeId;
		string multiText = TextConfig.Instance.GetMultiText("Fishing_MarkText5");
		UUIText? nameTxt = GetNameTxt();
		if (nameTxt != null)
		{
			nameTxt.SetText(multiText, true);
		}
		EndTime = (long)((double)FishingModel.Instance.GetShipCageNextHarvestTimeStamp(relativeId) * TimeUtil.Instance.Millisecond);
		UpdateNextHarvestTime(data);
		StartNewTimer(data);
	}

	private void RefreshToCapacityLayout(IWorldMapFishingCageSecondaryTipItemParam data)
	{
		int relativeId = data.RelativeId;
		(int, int) shipCageCapacityInfoTuple = FishingModel.Instance.GetShipCageCapacityInfoTuple(relativeId);
		string multiText = TextConfig.Instance.GetMultiText("Fishing_MarkText1");
		string multiText2 = TextConfig.Instance.GetMultiText("Fishing_QTE_Count", shipCageCapacityInfoTuple.Item1.ToString(), shipCageCapacityInfoTuple.Item2.ToString());
		UUIText? nameTxt = GetNameTxt();
		if (nameTxt != null)
		{
			nameTxt.SetText(multiText, true);
		}
		UUIText? descTxt = GetDescTxt();
		if (descTxt != null)
		{
			descTxt.SetText(multiText2, true);
		}
	}

	private void StartNewTimer(IWorldMapFishingCageSecondaryTipItemParam data)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		StopTimer();
		int inverseMillisecond = TimeUtil.Instance.InverseMillisecond;
		TimerHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)((float _) =>
		{
			OnTimerTick(data);
		}), (float)inverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void OnTimerTick(IWorldMapFishingCageSecondaryTipItemParam data)
	{
		UpdateNextHarvestTime(data);
	}

	private void UpdateNextHarvestTime(IWorldMapFishingCageSecondaryTipItemParam data)
	{
		int relativeId = data.RelativeId;
		(int, int) shipCageCapacityInfoTuple = FishingModel.Instance.GetShipCageCapacityInfoTuple(relativeId);
		if (shipCageCapacityInfoTuple.Item1 >= shipCageCapacityInfoTuple.Item2)
		{
			LguiUtil.Instance.SetLocalTextNew(GetDescTxt(), "Fishing_MarkText6");
			return;
		}
		double remainTime = (double)EndTime - TimeUtil.Instance.GetServerTime();
		string multiText = TextConfig.Instance.GetMultiText("Fishing_MarkText6");
		string text = TimeUtil.Instance.GetRemainTimeDataFormat4(remainTime).CountDownText ?? multiText;
		UUIText? descTxt = GetDescTxt();
		if (descTxt != null)
		{
			descTxt.SetText(text, true);
		}
	}

	private void StopTimer()
	{
		if (TimerHandle != null && TimerSystem.RealTimeInstance.Has(TimerHandle))
		{
			TimerSystem.RealTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}
