using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapData : SolarSchoolRecordBase
{
	private readonly Dictionary<int, SolarSchoolLocationData> LocationMap = new Dictionary<int, SolarSchoolLocationData>();

	private readonly List<int> UnlockedNotifyQueue = new List<int>();

	private readonly HashSet<int> EnteredLocationIds = new HashSet<int>();

	private bool Notifying;

	public int CurrentLocationId { get; private set; }

	public void SetCurrentLocation(int locationId)
	{
		MarkLocationEntered(locationId);
		if (CurrentLocationId != locationId)
		{
			CurrentLocationId = locationId;
			EventSystem.Instance.Emit(EEventName.SolarSchoolLocationChanged, locationId);
		}
	}

	public bool HasEnteredLocation(int locationId)
	{
		return EnteredLocationIds.Contains(locationId);
	}

	public void MarkLocationEntered(int locationId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (GetLocationData(locationId) == null)
		{
			return;
		}
		Nullable location = SolarSchoolConfig.Instance.GetLocation(locationId);
		if (location.HasValue)
		{
			SolarSchoolLocation valueOrDefault = location.GetValueOrDefault();
			if (valueOrDefault.FirstRedDot)
			{
				EnteredLocationIds.Add(locationId);
			}
		}
	}

	public void InitLocations(int activityId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Clear();
		LocationMap.Clear();
		foreach (SolarSchoolLocation item in SolarSchoolConfig.Instance.GetLocationListByActivityId(activityId))
		{
			SolarSchoolLocation current = item;
			LocationMap[current.Id] = new SolarSchoolLocationData(current.Id);
		}
	}

	public void WatchLocationsUnlock()
	{
		foreach (KeyValuePair<int, SolarSchoolLocationData> item in LocationMap)
		{
			item.Value.WatchUnlock();
		}
	}

	public void NotifyLocationUnlocked(int locationId)
	{
		UnlockedNotifyQueue.Add(locationId);
		if (Notifying)
		{
			return;
		}
		Notifying = true;
		try
		{
			for (int i = 0; i < UnlockedNotifyQueue.Count; i++)
			{
				EventSystem.Instance.Emit(EEventName.SolarSchoolLocationUnlocked, UnlockedNotifyQueue[i]);
			}
		}
		finally
		{
			UnlockedNotifyQueue.Clear();
			Notifying = false;
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, SolarSchoolLocationData> item in LocationMap)
		{
			item.Value.UnwatchUnlock();
		}
		LocationMap.Clear();
		UnlockedNotifyQueue.Clear();
		EnteredLocationIds.Clear();
		Notifying = false;
		CurrentLocationId = 0;
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolLocationDataPb val = SolarSchoolLocationDataPb.Create();
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		foreach (SolarSchoolLocation item in SolarSchoolConfig.Instance.GetLocationListByActivityId(activityId))
		{
			SolarSchoolLocation current = item;
			if (current.FirstRedDot && EnteredLocationIds.Contains(current.Id))
			{
				SolarSchoolUtils.SetSaveBit(val.ViewedBit, current.BitFlag);
			}
		}
		gameData.Location = val;
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		EnteredLocationIds.Clear();
		if (gameData.Location == null)
		{
			return;
		}
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		foreach (SolarSchoolLocation item in SolarSchoolConfig.Instance.GetLocationListByActivityId(activityId))
		{
			SolarSchoolLocation current = item;
			if (current.FirstRedDot && SolarSchoolUtils.GetSaveBit(gameData.Location.ViewedBit, current.BitFlag))
			{
				EnteredLocationIds.Add(current.Id);
			}
		}
	}

	public SolarSchoolLocationData? GetLocationData(int locationId)
	{
		return LocationMap.GetValueOrDefault(locationId);
	}

	public void ClearLocationsDaily()
	{
		foreach (KeyValuePair<int, SolarSchoolLocationData> item in LocationMap)
		{
			item.Value.ClearDaily();
		}
	}

	public void ClearAllLocationRoles()
	{
		foreach (KeyValuePair<int, SolarSchoolLocationData> item in LocationMap)
		{
			item.Value.ClearRole();
		}
	}

	public void FillLocationOptions(int activityId, int instanceId)
	{
		Dictionary<int, List<SolarSchoolOptions>> dictionary = new Dictionary<int, List<SolarSchoolOptions>>();
		SolarSchoolUtils.CollectOptionRows(activityId, instanceId, ESolarSchoolOptionOwnerType.Location, dictionary);
		foreach (KeyValuePair<int, SolarSchoolLocationData> item in LocationMap)
		{
			item.Value.SetOptionRows(dictionary.GetValueOrDefault(item.Key));
		}
	}

	public bool IsLocationShowEnable(int locationId)
	{
		return GetLocationData(locationId)?.IsShowEnable ?? false;
	}

	public bool IsLocationUnlocked(int locationId)
	{
		return GetLocationData(locationId)?.IsUnlocked ?? false;
	}

	public bool IsLocationAvailable(int locationId)
	{
		if (IsLocationUnlocked(locationId))
		{
			return IsLocationShowEnable(locationId);
		}
		return false;
	}

	public List<SolarSchoolOptionInfo> GetLocationOptions(int locationId)
	{
		return GetLocationData(locationId)?.GetOptions() ?? new List<SolarSchoolOptionInfo>();
	}

	public void SetLocationRole(int locationId, int roleId, bool isResident)
	{
		SolarSchoolLocationData locationData = GetLocationData(locationId);
		if (locationData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("locationId", locationId);
			buffer[1] = ("roleId", roleId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 放置地点角色失败：地点表没有该地点", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			locationData.SetRole(roleId, isResident);
		}
	}

	public SolarSchoolLocationRole GetLocationRole(int locationId)
	{
		return GetLocationData(locationId)?.Role ?? default(SolarSchoolLocationRole);
	}
}
