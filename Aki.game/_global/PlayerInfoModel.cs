using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;

[Model(0)]
public class PlayerInfoModel : ModelBase
{
	private int Id;

	private int[] IconList = Array.Empty<int>();

	private int[] FrameList = Array.Empty<int>();

	private Dictionary<int, int> NumberProp = new Dictionary<int, int>();

	private Dictionary<int, string> StringProp = new Dictionary<int, string>();

	private string UserId = "";

	private string OnlineId = "";

	private string AccountId = "";

	public int RandomSeed;

	public bool NewbieGuideV2;

	private static PlayerInfoModel? _Instance;

	public static PlayerInfoModel Instance => _Instance;

	public int? GetId()
	{
		return Id;
	}

	public void SetId(int id)
	{
		Id = id;
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.RecentlyLoginUID, id);
		Log.Instance.Info((ELogModule)6, (ELogAuthor)38, "设置当前UID", new ReadOnlySpan<(string, object)>(("UID", (object)id)));
		EventSystem.Instance.Emit(EEventName.ChangePlayerInfoId, id);
	}

	public int[] GetIconList()
	{
		return IconList;
	}

	public void SetIconList(int[] iconList)
	{
		IconList = iconList;
	}

	public int[] GetFrameList()
	{
		return FrameList;
	}

	public void SetFrameList(int[] frameList)
	{
		FrameList = frameList;
	}

	public Dictionary<int, int> GetNumberProp()
	{
		return NumberProp;
	}

	public void SetNumberProp(Dictionary<int, int> numberProp)
	{
		NumberProp = numberProp;
	}

	public Dictionary<int, string> GetStringProp()
	{
		return StringProp;
	}

	public void SetStringProp(Dictionary<int, string> stringProp)
	{
		StringProp = stringProp;
	}

	public void SetPlayerName(string name)
	{
		ChangeStringProp(7, name);
		EventSystem.Instance.Emit(EEventName.OnNameChange);
	}

	public void UpdatePlayerAttributeNumberInfo(Dictionary<int, int> attrIntMap)
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int? num2 = null;
		if (attrIntMap.ContainsKey(0))
		{
			num = GetPlayerLevel().GetValueOrDefault();
		}
		if (attrIntMap.ContainsKey(1))
		{
			num2 = GetPlayerExp();
		}
		foreach (KeyValuePair<int, int> item in attrIntMap)
		{
			ChangeNumberProp(item.Key, item.Value);
		}
		int valueOrDefault = GetPlayerExp().GetValueOrDefault();
		int valueOrDefault2 = GetPlayerLevel().GetValueOrDefault();
		FunctionConfig instance = FunctionConfig.Instance;
		if (num > 0 && num < valueOrDefault2 && num2.HasValue)
		{
			IReadOnlyList<PlayerExp> rangePlayerExpConfig = instance.GetRangePlayerExpConfig(num, valueOrDefault2);
			if (rangePlayerExpConfig != null && rangePlayerExpConfig.Count >= 1)
			{
				PlayerExp val = rangePlayerExpConfig[0];
				PlayerExp val2 = rangePlayerExpConfig[rangePlayerExpConfig.Count - 1];
				int levelExp = val.LevelExp;
				int totalExp = GetTotalExp(rangePlayerExpConfig, num2.Value, valueOrDefault);
				int levelExp2 = val2.LevelExp;
				KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KUROSDKLEVEUPROLE);
				EventSystem.Instance.Emit(EEventName.OnPlayerLevelChanged, num, valueOrDefault2, valueOrDefault, num2.Value, totalExp, levelExp2, levelExp);
			}
		}
		else if (num2.HasValue && num2 < valueOrDefault)
		{
			PlayerExp value = instance.GetPlayerLevelConfig(valueOrDefault2).Value;
			int levelExp3 = value.LevelExp;
			EventSystem.Instance.Emit(EEventName.OnPlayerExpChanged, valueOrDefault, num2.Value, levelExp3);
		}
	}

	public void ChangeNumberProp(int key, int value)
	{
		if (NumberProp != null)
		{
			NumberProp[key] = value;
		}
		if (key == 13 || key == 2 || key == 3)
		{
			int? playerMoneyItemId = GetPlayerMoneyItemId((EPlayerInfoNumber)key);
			EventSystem.Instance.Emit(EEventName.OnPlayerCurrencyChange, playerMoneyItemId.Value);
		}
	}

	public void ChangeStringProp(int key, string value)
	{
		if (StringProp != null)
		{
			StringProp[key] = value;
		}
	}

	public void UpdatePlayerAttributeStringInfo(Dictionary<int, string> attrStringMap)
	{
		foreach (KeyValuePair<int, string> item in attrStringMap)
		{
			ChangeStringProp(item.Key, item.Value);
		}
	}

	private int GetTotalExp(IReadOnlyList<PlayerExp> playerExpConfigList, int sourceExp, int targetExp)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (PlayerExp playerExpConfig in playerExpConfigList)
		{
			PlayerExp current = playerExpConfig;
			num += current.LevelExp;
		}
		return num - sourceExp + targetExp;
	}

	public int? GetNumberPropById(EPlayerInfoNumber key)
	{
		if (NumberProp == null)
		{
			return null;
		}
		if (!NumberProp.TryGetValue((int)key, out var value))
		{
			return null;
		}
		return value;
	}

	public void SetNumberPropById(EPlayerInfoNumber key, int value)
	{
		if (NumberProp != null)
		{
			NumberProp[(int)key] = value;
		}
	}

	public string? GetStringPropById(EPlayerInfoNumber key)
	{
		if (StringProp == null)
		{
			return null;
		}
		if (!StringProp.TryGetValue((int)key, out string value))
		{
			return null;
		}
		return value;
	}

	public EPlayerGender GetPlayerGender()
	{
		int? numberPropById = GetNumberPropById(EPlayerInfoNumber.Sex);
		if (!numberPropById.HasValue)
		{
			return EPlayerGender.None;
		}
		return (EPlayerGender)numberPropById.Value;
	}

	public int GetPlayerMoney(int itemId)
	{
		return itemId switch
		{
			2 => GetNumberPropById(EPlayerInfoNumber.MoneyGold).GetValueOrDefault(), 
			3 => GetNumberPropById(EPlayerInfoNumber.MoneyDiamond).GetValueOrDefault(), 
			4 => GetNumberPropById(EPlayerInfoNumber.CashCoin).GetValueOrDefault(), 
			5 => PowerModel.Instance.GetPowerDataById(5).GetCurrentPower(), 
			6 => PowerModel.Instance.GetPowerDataById(6).GetCurrentPower(), 
			_ => 0, 
		};
	}

	public int? GetPlayerMoneyItemId(EPlayerInfoNumber type)
	{
		return type switch
		{
			EPlayerInfoNumber.MoneyGold => (int?)2, 
			EPlayerInfoNumber.MoneyDiamond => 3, 
			EPlayerInfoNumber.CashCoin => 4, 
			_ => null, 
		};
	}

	public string? GetAccountName(bool bCheckConfig = true)
	{
		if (StringProp == null)
		{
			return null;
		}
		if (!bCheckConfig)
		{
			return FunctionModel.Instance.GetPlayerName();
		}
		if (!PlayerInfoConfig.Instance.GetIsUseAccountName())
		{
			int playerRoleId = GetPlayerRoleId();
			return RoleModel.Instance.GetRoleInstanceById(playerRoleId).GetRoleRealName();
		}
		return FunctionModel.Instance.GetPlayerName();
	}

	public bool IsPlayerId(int roleId, int? playerId = null)
	{
		int? num = playerId ?? GetId();
		int playerRoleId = GetPlayerRoleId();
		if (num == GetId() && roleId == playerRoleId)
		{
			return true;
		}
		return false;
	}

	public int GetPlayerRoleId()
	{
		return RoleModel.Instance.GetCurSelectMainRoleId().GetValueOrDefault();
	}

	public string GetPlayerHeadIconBig()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int? numberPropById = GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		if (numberPropById.HasValue)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(numberPropById.Value);
			if (roleConfig.HasValue)
			{
				RoleInfo value = roleConfig.Value;
				return value.RoleHeadIconBig;
			}
		}
		return "";
	}

	public string GetPlayerHeadIconLarge()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int? numberPropById = GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		if (numberPropById.HasValue)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(numberPropById.Value);
			if (roleConfig.HasValue)
			{
				RoleInfo value = roleConfig.Value;
				return value.RoleHeadIconLarge;
			}
		}
		return "";
	}

	public string GetPlayerHeadIconCircle()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int? numberPropById = GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		if (numberPropById.HasValue)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(numberPropById.Value);
			if (roleConfig.HasValue)
			{
				RoleInfo value = roleConfig.Value;
				return value.RoleHeadIconCircle;
			}
		}
		return "";
	}

	public int GetHeadIconId()
	{
		int? numberPropById = GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		if (numberPropById.HasValue)
		{
			return numberPropById.Value;
		}
		return 0;
	}

	public string? GetPlayerStand()
	{
		return GetPlayerGender() switch
		{
			EPlayerGender.Male => PlayerInfoConfig.Instance.GetMaleStandPath(), 
			EPlayerGender.Female => PlayerInfoConfig.Instance.GetFemaleStandPath(), 
			_ => null, 
		};
	}

	public int? GetPlayerLevel()
	{
		return GetNumberPropById(EPlayerInfoNumber.Level);
	}

	public int? GetPlayerExp()
	{
		return GetNumberPropById(EPlayerInfoNumber.Experience);
	}

	public string? GetPlayerName()
	{
		return GetStringPropById(EPlayerInfoNumber.Name);
	}

	public int GetRandomSeed()
	{
		return RandomSeed;
	}

	public int AdvanceRandomSeed(ERandomReason reason)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int randomSeed = RandomSeed;
		RandomSeed = RandomSystem.IterateRandomSeed(randomSeed, reason);
		return randomSeed;
	}

	public void InitThirdPartyId(string userId, string onlineId, string accountId)
	{
		UserId = userId;
		OnlineId = onlineId;
		AccountId = accountId;
		EventSystem.Instance.Emit(EEventName.TsSyncThirdPartyInfo, userId, onlineId, accountId);
	}

	public string? GetThirdPartyUserId()
	{
		return UserId;
	}

	public string? GetThirdPartyOnlineId()
	{
		return OnlineId;
	}

	public string? GetThirdPartyAccountId()
	{
		return AccountId;
	}

	public static PlayerInfoModel GetOrCreateInstance()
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
		_Instance = new PlayerInfoModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PlayerInfoModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
