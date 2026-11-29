using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;

public class TrackModel : ModelBase
{
	private Dictionary<int, Dictionary<int, ITrackData>>? TrackInfos;

	private Dictionary<int, Dictionary<int, ITrackData>>? ShowGroup;

	private Dictionary<int, double>? GroupMinDistance;

	private bool ForceCloseTracked;

	private static TrackModel? _Instance;

	public int DefaultTrackHideDis { get; private set; }

	public static TrackModel Instance => _Instance;

	protected override bool OnInit()
	{
		TrackInfos = new Dictionary<int, Dictionary<int, ITrackData>>();
		ShowGroup = new Dictionary<int, Dictionary<int, ITrackData>>();
		GroupMinDistance = new Dictionary<int, double>();
		DefaultTrackHideDis = int.Parse(QuestNewConfig.Instance.GetGlobalConfig("TrackMarkHideDis"));
		return true;
	}

	protected override bool OnClear()
	{
		if (TrackInfos != null)
		{
			TrackInfos.Clear();
			TrackInfos = null;
		}
		if (ShowGroup != null)
		{
			ShowGroup.Clear();
			ShowGroup = null;
		}
		if (GroupMinDistance != null)
		{
			GroupMinDistance.Clear();
			GroupMinDistance = null;
		}
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		return true;
	}

	public void AddTrackData(ITrackData data)
	{
		Dictionary<int, ITrackData> dictionary = GetTracksByType(data.TrackSource);
		if (dictionary == null)
		{
			dictionary = new Dictionary<int, ITrackData>();
			TrackInfos[(int)data.TrackSource] = dictionary;
		}
		if (data.TrackHideDis == 0f)
		{
			data.TrackHideDis = DefaultTrackHideDis;
		}
		dictionary[data.Id] = data;
		AddTrackToGroup(data);
	}

	public void RemoveTrackData(ETrackSource type, int id)
	{
		Dictionary<int, ITrackData> tracksByType = GetTracksByType(type);
		if (tracksByType != null && tracksByType.TryGetValue(id, out var value))
		{
			tracksByType.Remove(id);
			RemoveTrackFromGroup(value);
		}
	}

	public void ClearTrackData()
	{
		TrackInfos.Clear();
		ShowGroup.Clear();
		EventSystem.Instance.Emit(EEventName.ClearTrackMark);
	}

	private void AddTrackToGroup(ITrackData data)
	{
		if (data.ShowGroupId != 0)
		{
			if (!ShowGroup.TryGetValue(data.ShowGroupId.GetValueOrDefault(), out Dictionary<int, ITrackData> value))
			{
				value = new Dictionary<int, ITrackData>();
				ShowGroup[data.ShowGroupId.GetValueOrDefault()] = value;
			}
			value[data.Id] = data;
		}
	}

	private void RemoveTrackFromGroup(ITrackData data)
	{
		if (data.ShowGroupId != 0 && ShowGroup.TryGetValue(data.ShowGroupId.GetValueOrDefault(), out Dictionary<int, ITrackData> value))
		{
			value.Remove(data.Id);
		}
	}

	public ITrackData? IsTargetTracking(TTrackTarget target)
	{
		ETrackSource? eTrackSource = null;
		ITrackData result = null;
		foreach (KeyValuePair<int, Dictionary<int, ITrackData>> trackInfo in TrackInfos)
		{
			foreach (KeyValuePair<int, ITrackData> item in trackInfo.Value)
			{
				ITrackData value = item.Value;
				if (object.Equals(value.TrackTarget, target))
				{
					if (!eTrackSource.HasValue)
					{
						eTrackSource = (ETrackSource)trackInfo.Key;
						result = value;
					}
					else if (trackInfo.Key > (int)eTrackSource.Value)
					{
						result = value;
						eTrackSource = (ETrackSource)trackInfo.Key;
					}
				}
			}
		}
		return result;
	}

	public ITrackData? GetTrackData(ETrackSource type, int id)
	{
		Dictionary<int, ITrackData> tracksByType = GetTracksByType(type);
		if (tracksByType == null)
		{
			return null;
		}
		return tracksByType.GetValueOrDefault(id);
	}

	public void UpdateTrackData(ETrackSource type, int id, TTrackTarget newTrackTarget)
	{
		ITrackData trackData = GetTrackData(type, id);
		if (trackData != null)
		{
			trackData.TrackTarget = newTrackTarget;
			EventSystem.Instance.Emit(EEventName.UpdateTrackTarget, type, id, newTrackTarget);
		}
	}

	public Dictionary<int, ITrackData>? GetTracksByType(ETrackSource type)
	{
		Dictionary<int, Dictionary<int, ITrackData>>? trackInfos = TrackInfos;
		if (trackInfos == null)
		{
			return null;
		}
		return trackInfos.GetValueOrDefault((int)type);
	}

	public bool IsTracking(ETrackSource type, int id)
	{
		if (type == ETrackSource.None || id == 0)
		{
			return false;
		}
		return GetTracksByType(type)?.ContainsKey(id) ?? false;
	}

	public void UpdateGroupMinDistance(int groupId, double trackDistance)
	{
		if (GroupMinDistance == null || groupId == 0)
		{
			return;
		}
		if (GroupMinDistance.TryGetValue(groupId, out var value))
		{
			if (trackDistance <= value)
			{
				GroupMinDistance[groupId] = trackDistance;
			}
		}
		else
		{
			GroupMinDistance[groupId] = trackDistance;
		}
	}

	public bool CanShowInGroup(int groupId, double trackDistance)
	{
		if (GroupMinDistance == null || groupId == 0)
		{
			return true;
		}
		if (GroupMinDistance.TryGetValue(groupId, out var value))
		{
			if (trackDistance <= value)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public void ClearGroupMinDistance()
	{
		GroupMinDistance?.Clear();
	}

	public bool IsForceCloseTracked()
	{
		return ForceCloseTracked;
	}

	public void SetForceCloseTracked(bool close)
	{
		ForceCloseTracked = close;
	}

	public static TrackModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new TrackModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TrackModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
