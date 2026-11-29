using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.PhoneMessage;

[Config(0)]
public class PhoneMsgConfig : ConfigBase
{
	private Dictionary<int, ShortMessage>? QuestId2ShortMessageMap;

	private static PhoneMsgConfig? _Instance;

	public static PhoneMsgConfig Instance => _Instance;

	public Nullable GetPhoneMsgConfig(int shortMessageId)
	{
		return ConfigShortMessageById.GetConfig(shortMessageId, true);
	}

	public Nullable GetShortMessageByQuestId(int questId)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (questId <= 0)
		{
			return null;
		}
		if (QuestId2ShortMessageMap == null)
		{
			QuestId2ShortMessageMap = new Dictionary<int, ShortMessage>();
			IReadOnlyList<ShortMessage> configList = ConfigShortMessageByAll.GetConfigList(true);
			if (configList != null)
			{
				foreach (ShortMessage item in configList)
				{
					ShortMessage current = item;
					if (current.QuestId > 0 && !QuestId2ShortMessageMap.ContainsKey(current.QuestId))
					{
						QuestId2ShortMessageMap[current.QuestId] = current;
					}
				}
			}
		}
		if (!QuestId2ShortMessageMap.TryGetValue(questId, out var value))
		{
			return null;
		}
		return value;
	}

	public Nullable GetChatPartnerConfig(int partnerId)
	{
		return ConfigChatPartnerById.GetConfig(partnerId, true);
	}

	public Nullable GetChatBgConfig(int bgId)
	{
		return ConfigChatBgById.GetConfig(bgId, true);
	}

	public IReadOnlyList<ChatBg>? GetAllChatBgConfigList()
	{
		return ConfigChatBgAll.GetConfigList(true);
	}

	public Nullable GetChatDialogConfig(int dialogId)
	{
		return ConfigChatDialogById.GetConfig(dialogId, true);
	}

	public IReadOnlyList<ChatDialog>? GetAllChatDialogConfigList()
	{
		return ConfigChatDialogAll.GetConfigList(true);
	}

	public Nullable GetChatThemeConfig(int themeId)
	{
		return ConfigChatThemeById.GetConfig(themeId, true);
	}

	public IReadOnlyList<ChatTheme>? GetAllChatThemeConfigList()
	{
		return ConfigChatThemeAll.GetConfigList(true);
	}

	public Nullable GetChatCharmConfig(int charmId)
	{
		return ConfigChatCharmById.GetConfig(charmId, true);
	}

	public IReadOnlyList<ChatCharm>? GetAllChatCharmConfigList()
	{
		return ConfigChatCharmAll.GetConfigList(true);
	}

	public Nullable GetPhoneInputTimeConfig(int id)
	{
		return ConfigPhoneInputTimeById.GetConfig(id, true);
	}

	public Nullable GetShortMessageConfigByPlayFlow(PlayFlow playFlow)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		string flowListName = playFlow.FlowListName;
		int flowId = playFlow.FlowId;
		int stateId = playFlow.StateId;
		IReadOnlyList<ShortMessage> configList = ConfigShortMessageByAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (ShortMessage item in configList)
			{
				ShortMessage current = item;
				string[] array = current.FlowParam();
				if (array.Length == 3)
				{
					string text = array[0];
					string text2 = array[1];
					string text3 = array[2];
					if (text.Length > 0 && text2.Length > 0 && text3.Length > 0 && text == flowListName && int.Parse(text2) == flowId && int.Parse(text3) == stateId)
					{
						return current;
					}
				}
			}
		}
		return null;
	}

	public Nullable GetChatFilterTypeConfig(int filterTypeId)
	{
		return ConfigChatFilterTypeById.GetConfig(filterTypeId, true);
	}

	public IEnumerable<ChatFilterType> GetAllChatFilterTypeConfigList()
	{
		return ConfigChatFilterTypeAll.GetConfigList(true);
	}

	public Nullable GetChatPartnerFilterConfig(int filterId)
	{
		return ConfigChatPartnerFilterById.GetConfig(filterId, true);
	}

	public IEnumerable<ChatPartnerFilter> GetChatPartnerFilterConfigListByFilterType(int filterTypeId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ChatPartnerFilter> configList = ConfigChatPartnerFilterAll.GetConfigList(true);
		if (configList == null)
		{
			return Array.Empty<ChatPartnerFilter>();
		}
		List<ChatPartnerFilter> list = new List<ChatPartnerFilter>();
		foreach (ChatPartnerFilter item in configList)
		{
			ChatPartnerFilter current = item;
			if (current.Type == filterTypeId)
			{
				list.Add(current);
			}
		}
		list.Sort((ChatPartnerFilter a, ChatPartnerFilter b) => a.SortId.CompareTo(b.SortId));
		return list;
	}

	public IEnumerable<ChatPartnerFilter> GetAllChatPartnerFilterConfigList()
	{
		return ConfigChatPartnerFilterAll.GetConfigList(true) ?? Array.Empty<ChatPartnerFilter>();
	}

	public static PhoneMsgConfig GetOrCreateInstance()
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
		_Instance = new PhoneMsgConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhoneMsgConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
