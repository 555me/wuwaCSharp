using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;

[Model(0)]
public class BirthdayModel : ModelBase
{
	private bool IsReset;

	public int ResetYear;

	private readonly Dictionary<int, int> BirthdayRoleMap = new Dictionary<int, int>();

	public int ThisBirthdayYear;

	public bool IsReceiveBirthdayReward;

	private const int DefaultYear = 2025;

	private const int TwoThousand = 2000;

	private static BirthdayModel? _Instance;

	public static BirthdayModel Instance => _Instance;

	public bool IsDuringBirthday()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReset)
		{
			return false;
		}
		int num = (ThisBirthdayYear = DateTimeOffset.FromUnixTimeMilliseconds((long)TimeUtil.Instance.GetServerTimeStamp()).LocalDateTime.Year);
		BirthDay value = ConfigBirthDayByYear.GetConfig(num, true).Value;
		int num2 = value.ValidDay + 1;
		double num3 = 0.0;
		if (num - 1 >= ResetYear)
		{
			DateTime birthdayDate = GetBirthdayDate(num - 1);
			num3 = CalculateDayGapBetweenNow(birthdayDate);
			if (0.0 <= num3 && num3 <= (double)num2)
			{
				ThisBirthdayYear = num - 1;
				return true;
			}
		}
		DateTime birthdayDate2 = GetBirthdayDate(num);
		num3 = CalculateDayGapBetweenNow(birthdayDate2);
		if (0.0 <= num3 && num3 <= (double)num2)
		{
			return true;
		}
		return false;
	}

	public DateTime GetBirthdayDate(int year)
	{
		int birthday = PersonalModel.Instance.GetBirthday();
		int num = birthday / 100;
		int num2 = birthday % 100;
		if (!DateTime.IsLeapYear(year) && num == 2 && num2 == 29)
		{
			num2 = 28;
		}
		return new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Local).AddMonths(num - 1).AddDays(num2 - 1);
	}

	public double CalculateDayGapBetweenNow(DateTime birthdayDate)
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		double num = new DateTimeOffset(birthdayDate).ToUnixTimeMilliseconds();
		double num2 = (serverTimeStamp - num) / (double)TimeUtil.Instance.InverseMillisecond;
		double num3 = 86400.0;
		return num2 / num3;
	}

	public void UpdateBirthdayInfo(BirthDayInfoNotify notify)
	{
		IsReset = notify.BirthDayReset;
		if (!notify.BirthDayReset)
		{
			return;
		}
		foreach (BirthRoleSelect role in notify.Roles)
		{
			BirthdayRoleMap[role.Year] = role.Role;
		}
		bool flag = IsDuringBirthday();
		if (notify.RecentRewardTime == ThisBirthdayYear)
		{
			IsReceiveBirthdayReward = true;
		}
		if (!IsReceiveBirthdayReward & flag)
		{
			BirthdayController.Instance.TryOpenBirthdayView();
		}
	}

	public List<int> GetRoleIdList()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		List<RoleBirthday> list2 = new List<RoleBirthday>(ConfigRoleBirthdayAll.GetConfigList(true) ?? new List<RoleBirthday>());
		list2.Sort((RoleBirthday roleBirthdayA, RoleBirthday roleBirthdayB) =>
		{
			int roleId = roleBirthdayA.RoleId;
			int roleId2 = roleBirthdayB.RoleId;
			int num = roleBirthdayB.Priority - roleBirthdayA.Priority;
			return (num != 0) ? num : (roleId - roleId2);
		});
		foreach (RoleBirthday item in list2)
		{
			RoleBirthday current = item;
			list.Add(current.RoleId);
		}
		return list;
	}

	public void ResetBirthday()
	{
		IsReset = true;
		if (IsDuringBirthday())
		{
			BirthdayController.Instance.TryOpenBirthdayView();
		}
	}

	public bool IsRoleSelected(int roleId)
	{
		foreach (KeyValuePair<int, int> item in BirthdayRoleMap)
		{
			int value = item.Value;
			if (roleId == value)
			{
				return true;
			}
		}
		return false;
	}

	public int GetBirthdayCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in BirthdayRoleMap)
		{
			if (item.Value != 0)
			{
				num++;
			}
		}
		return num;
	}

	public int? GetSelectedRoleId(int year)
	{
		if (BirthdayRoleMap.TryGetValue(year, out var value))
		{
			return value;
		}
		return null;
	}

	public bool GetBirthdayRedDotState()
	{
		if (!FunctionModel.Instance.IsOpen(10084))
		{
			return false;
		}
		return !IsReset;
	}

	public bool GetBirthdayIsReset()
	{
		return IsReset;
	}

	public void SetIsReceiveBirthdayReward(bool isReceiveBirthdayReward)
	{
		IsReceiveBirthdayReward = isReceiveBirthdayReward;
	}

	public void SetSelectedRole(int roleId, int year)
	{
		BirthdayRoleMap[year] = roleId;
	}

	public void SyncTsResetState(bool isReset)
	{
		IsReset = isReset;
		EventSystem.Instance.Emit(EEventName.OnBirthChange);
	}

	public string GetLetterViewResource(int year)
	{
		if (year == 2025)
		{
			return "";
		}
		return $"UiView_BirthdayLetter{year % 2000}";
	}

	public string GetRoleSelectViewResource(int year)
	{
		if (year == 2025)
		{
			return "";
		}
		return $"UiView_BirthdayRole{year % 2000}";
	}

	public string GetSelectConfirmViewResource(int year)
	{
		if (year == 2025)
		{
			return "";
		}
		return $"UiView_BirthdayConfirm{year % 2000}";
	}

	public string GetLetterViewBgm(int year)
	{
		return ConfigCommonParamById.GetStringConfig($"BirthdayLetterBGM20{year % 2000}") ?? "";
	}

	public EConfirmBoxConfigId GetLetterExitConfirmId(int year)
	{
		return (EConfirmBoxConfigId)(ConfigCommonParamById.GetIntConfig($"BirthdayLetterExitConfirmId20{year % 2000}") ?? 302);
	}

	public float GetPlayTimeOffset()
	{
		return ConfigCommonParamById.GetFloatConfig("BirthdayTextPlayTimeOffset").GetValueOrDefault();
	}

	public static BirthdayModel GetOrCreateInstance()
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
		_Instance = new BirthdayModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BirthdayModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
