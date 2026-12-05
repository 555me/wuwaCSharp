using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class FriendConfig : ConfigBase
{
	private readonly Comparison<int> SortProcessFunctionList = (int a, int b) =>
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPersonalTipsById.GetConfig(a, true);
		Nullable config2 = ConfigPersonalTipsById.GetConfig(b, true);
		PersonalTips value = config.Value;
		int sort = value.Sort;
		value = config2.Value;
		return sort - value.Sort;
	};

	private static FriendConfig? _Instance;

	public static FriendConfig Instance => _Instance;

	public List<FriendFilter> GetAllFilterConfigDuplicate()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FriendFilter> configList = ConfigFriendFilterAll.GetConfigList(true);
		if (configList != null)
		{
			List<FriendFilter> list = new List<FriendFilter>();
			{
				foreach (FriendFilter item in configList)
				{
					list.Add(item);
				}
				return list;
			}
		}
		return new List<FriendFilter>();
	}

	public string? GetHeadIconPath(int headPhotoId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHeadIconById.GetConfig(headPhotoId, true);
		if (config.HasValue)
		{
			HeadIcon value = config.Value;
			return value.IconPath;
		}
		return null;
	}

	public int GetFriendLimitByViewType(EFriendFilter viewType)
	{
		string text = "";
		switch (viewType)
		{
		case EFriendFilter.FriendList:
			text = "friend_list_limit";
			break;
		case EFriendFilter.FriendRequest:
			text = "friend_apply_list_limit";
			break;
		case EFriendFilter.RecentMultiple:
			text = "RecentlyTeamLimit";
			break;
		}
		return ConfigCommonParamById.GetIntConfig(text).Value;
	}

	public List<int> GetProcessViewFunctionList()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PersonalTips> configList = ConfigPersonalTipsByFunctionId.GetConfigList(1, true);
		List<int> list = new List<int>();
		foreach (PersonalTips item in configList)
		{
			PersonalTips current = item;
			list.Add(current.Id);
		}
		list.Sort(SortProcessFunctionList);
		return list;
	}

	public int GetDefaultBackgroundCardId()
	{
		return ConfigCommonParamById.GetIntConfig("default_background_card").Value;
	}

	public static FriendConfig GetOrCreateInstance()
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
		_Instance = new FriendConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FriendConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
