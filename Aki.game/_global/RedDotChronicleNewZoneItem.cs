using System;
using Aki.Game.Module.Chronicle;
using CSharpScript.Game.Common.Event;

public class RedDotChronicleNewZoneItem : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.ChronicleNewZone;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnRefreshZones);
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdateNotify, (Action)OnRefreshZones);
		EventSystem.Instance.Add<int>(EEventName.ChronicleZoneRedDotUpdated, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnRefreshZones);
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdateNotify, (Action)OnRefreshZones);
		EventSystem.Instance.Remove<int>(EEventName.ChronicleZoneRedDotUpdated, EventCheckWithUid);
	}

	private void OnRefreshZones()
	{
		foreach (ChronicleZoneData zoneData in ChronicleModel.Instance.GetZoneDataList())
		{
			EventCheckWithUid(zoneData.ZoneId);
		}
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.Chronicle))
		{
			return ChronicleModel.Instance.GetNewZoneRedDot(uId);
		}
		return false;
	}
}
