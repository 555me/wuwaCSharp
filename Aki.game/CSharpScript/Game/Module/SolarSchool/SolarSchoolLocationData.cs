using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLocationData
{
	private SolarSchoolLocationRole RoleSlot;

	private readonly List<SolarSchoolOptions> OptionRows = new List<SolarSchoolOptions>();

	private long UnlockHandleId;

	public int LocationId { get; }

	public bool IsUnlocked
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			Nullable location = SolarSchoolConfig.Instance.GetLocation(LocationId);
			if (!location.HasValue)
			{
				return false;
			}
			SolarSchoolLocation value = location.Value;
			if (value.ConditionGroupId != 0)
			{
				ActivityConditionCenter instance = ActivityConditionCenter.Instance;
				value = location.Value;
				return instance.CheckGroup(value.ConditionGroupId);
			}
			return true;
		}
	}

	public bool IsShowEnable
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			Nullable location = SolarSchoolConfig.Instance.GetLocation(LocationId);
			if (!location.HasValue)
			{
				return false;
			}
			SolarSchoolLocation value = location.Value;
			if (value.ShowConditionGroupId != 0)
			{
				ActivityConditionCenter instance = ActivityConditionCenter.Instance;
				value = location.Value;
				return instance.CheckGroup(value.ShowConditionGroupId);
			}
			return true;
		}
	}

	public SolarSchoolLocationRole Role => RoleSlot;

	public SolarSchoolLocationData(int locationId)
	{
		LocationId = locationId;
	}

	public void WatchUnlock()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityConditionCenter.Instance.TryGetCondition(UnlockHandleId, out ActivityConditionBase _))
		{
			return;
		}
		Nullable location = SolarSchoolConfig.Instance.GetLocation(LocationId);
		if (!location.HasValue)
		{
			return;
		}
		SolarSchoolLocation value = location.Value;
		if (value.ConditionGroupId != 0 && !IsUnlocked)
		{
			ActivityConditionCenter instance = ActivityConditionCenter.Instance;
			value = location.Value;
			long num = instance.RegisterGroup(value.ConditionGroupId, OnUnlockConditionReached);
			if (num == 0L)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("locationId", LocationId);
				ref(string, object) reference = ref buffer[1];
				value = location.Value;
				reference = ("conditionGroupId", value.ConditionGroupId);
				instance2.Error((ELogModule)352, (ELogAuthor)59, "[SolarSchool] 地点注册解锁监听失败，请检查条件是否可监听及条件构建日志", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				UnlockHandleId = num;
			}
		}
	}

	public void UnwatchUnlock()
	{
		if (UnlockHandleId != 0L)
		{
			ActivityConditionCenter.Instance.Unregister(UnlockHandleId);
			UnlockHandleId = 0L;
		}
	}

	private void OnUnlockConditionReached()
	{
		UnlockHandleId = 0L;
		SolarSchoolGamePlayModel.Instance.MapData.NotifyLocationUnlocked(LocationId);
	}

	public void SetRole(int roleId, bool isResident)
	{
		RoleSlot.RoleId = roleId;
		RoleSlot.IsResident = isResident;
	}

	public void ClearRole()
	{
		RoleSlot = default;
	}

	public void SetOptionRows(List<SolarSchoolOptions>? rows)
	{
		OptionRows.Clear();
		if (rows != null)
		{
			OptionRows.AddRange(rows);
		}
	}

	public List<SolarSchoolOptionInfo> GetOptions()
	{
		return SolarSchoolUtils.CheckOptions(OptionRows);
	}

	public void ClearDaily()
	{
		ClearRole();
		OptionRows.Clear();
	}
}
