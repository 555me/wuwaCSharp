using System.Collections.Generic;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TreasureHunt;

public class TreasureCompassHandle : HudUnitHandleBase
{
	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("TreasureCompassHandleTick", "", "");

	private TreasureCompassUnit? TreasureCompassUnit;

	private bool IsEnableTick;

	private int TrackingEntityId;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		IsEnableTick = TreasureHuntModel.Instance.IsCompassActive();
		TrackingEntityId = 0;
		LoadCompassView();
	}

	protected override void OnDestroyed()
	{
		if (TreasureCompassUnit != null)
		{
			DestroyHudUnit(TreasureCompassUnit);
			TreasureCompassUnit = null;
		}
		TreasureHuntController.Instance.ClearNearbyTrack();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnUpdateCompassActive, OnUpdateCompassActive);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<bool>(EEventName.OnUpdateCompassActive, OnUpdateCompassActive);
	}

	private void OnUpdateCompassActive(bool isActive)
	{
		IsEnableTick = isActive;
		if (!isActive)
		{
			TreasureCompassUnit?.SetActive(visibility: false);
		}
	}

	private void LoadCompassView()
	{
		NewHudUnitWithReturn(typeof(TreasureCompassUnit), "UiItem_ShipRing", out TreasureCompassUnit, showAfterCreate: false, (TreasureCompassUnit _) =>
		{
			TreasureCompassUnit?.InitHide();
		}, needSafeZone: true);
	}

	protected override void OnTick(float delta)
	{
		if (!IsEnableTick)
		{
			return;
		}
		List<ITreasureData> treasureList = TreasureHuntModel.Instance.GetTreasureList();
		if (treasureList == null || treasureList.Count == 0)
		{
			return;
		}
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val == null)
		{
			return;
		}
		ITreasureData treasureData = null;
		foreach (ITreasureData item in treasureList)
		{
			if (item.IsEnableCompassTracking == true)
			{
				treasureData = item;
				break;
			}
		}
		if (treasureData == null)
		{
			TrackingEntityId = 0;
			TreasureHuntController.Instance.ClearNearbyTrack();
		}
		else if (treasureData.IsNearbyTracking == true)
		{
			if (treasureData.DistSquared > treasureData.NearbyTrackHideRangeSquared)
			{
				TrackingEntityId = 0;
				TreasureHuntController.Instance.ClearNearbyTrack();
			}
		}
		else if (treasureData.DistSquared < treasureData.NearbyTrackShowRangeSquared && treasureData.EntityId != TrackingEntityId)
		{
			TrackingEntityId = treasureData.EntityId;
			TreasureHuntController.Instance.SetNearbyTrack(treasureData.EntityId);
		}
		TreasureCompassUnit?.RefreshCompass(treasureList, val);
	}
}
