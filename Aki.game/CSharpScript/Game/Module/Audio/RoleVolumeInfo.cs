using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Audio;

public class RoleVolumeInfo
{
	private int Volume;

	private double DistSquared = RoleAudioVolumeInfo.MaxDistanceSquared;

	private readonly Dictionary<int, EventVolumeInfo> EventList = new Dictionary<int, EventVolumeInfo>();

	public bool IsCurrentRole;

	public int RoleId;

	public int EntityId;

	public double TimeValue;

	public EEventVolumePriority Priority;

	public RoleVolumeInfo(int roleId, int entityId)
	{
		RoleId = roleId;
		EntityId = entityId;
		TimeValue = Time.Instance.Now;
	}

	public double GetDistSquared()
	{
		return DistSquared;
	}

	public void UpdateDistSquared(double value)
	{
		DistSquared = Math.Min(value, RoleAudioVolumeInfo.MaxDistanceSquared);
		if (Math.Abs(DistSquared - RoleAudioVolumeInfo.MaxDistanceSquared) < 0.0001)
		{
			Priority = EEventVolumePriority.Mute;
		}
		else
		{
			Priority = ((!(DistSquared < RoleAudioVolumeInfo.SplitDistanceSquared)) ? EEventVolumePriority.Second : EEventVolumePriority.Top);
		}
	}

	public void AddEvent(int handle, EventVolumeInfo info)
	{
		EventList[handle] = info;
		info.OnChangeVolume(Volume, this);
	}

	public void RemoveEvent(int handle)
	{
		EventList.Remove(handle);
	}

	public void SetPlayEvent(bool result)
	{
		if (result)
		{
			TimeValue = Time.Instance.Now;
		}
		IsCurrentRole = result;
		ChangeVolume(result ? 1 : 0);
	}

	public bool Empty()
	{
		return EventList.Count == 0;
	}

	private void ChangeVolume(int volume)
	{
		Volume = volume;
		foreach (KeyValuePair<int, EventVolumeInfo> @event in EventList)
		{
			@event.Value.OnChangeVolume(volume, this);
		}
	}

	public static int Compare(RoleVolumeInfo a, RoleVolumeInfo b)
	{
		if (a.Priority == b.Priority)
		{
			switch (a.Priority)
			{
			case EEventVolumePriority.Top:
			{
				double num2 = b.TimeValue - a.TimeValue;
				if (num2 == 0.0)
				{
					num2--;
				}
				return Math.Sign(num2);
			}
			case EEventVolumePriority.Second:
			{
				if (a.IsCurrentRole)
				{
					return Math.Sign(a.GetDistSquared() * RoleAudioVolumeInfo.CorrectionRatio - b.GetDistSquared());
				}
				if (b.IsCurrentRole)
				{
					return Math.Sign(a.GetDistSquared() - b.GetDistSquared() * RoleAudioVolumeInfo.CorrectionRatio);
				}
				double num = a.GetDistSquared() - b.GetDistSquared();
				if (num < 0.0001)
				{
					num--;
				}
				return Math.Sign(num);
			}
			}
		}
		int num3 = b.Priority - a.Priority;
		if (num3 == 0)
		{
			num3--;
		}
		return num3;
	}
}
