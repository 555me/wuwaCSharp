using System;
using System.Collections.Generic;
using Aki.Config;

public class ChatConfig : ConfigBase
{
	private static ChatConfig? _Instance;

	public static ChatConfig Instance => _Instance;

	public Nullable GetChatConfig(int configId)
	{
		return ConfigChatById.GetConfig(configId, true);
	}

	public IReadOnlyList<QuickChat>? GetAllQuickChatConfigList()
	{
		return ConfigQuickChatAll.GetConfigList(true);
	}

	public IReadOnlyList<ChatExpression>? GetAllExpressionConfigByGroupId(int expressionGroupId)
	{
		return ConfigChatExpressionByGroupId.GetConfigList(expressionGroupId, true);
	}

	public IReadOnlyList<ChatExpressionGroup>? GetAllExpressionGroupConfig()
	{
		return ConfigChatExpressionGroupAll.GetConfigList(true);
	}

	public Nullable GetExpressionGroupConfig(int groupId)
	{
		return ConfigChatExpressionGroupById.GetConfig(groupId, true);
	}

	public Nullable GetExpressionConfig(int expressionId)
	{
		return ConfigChatExpressionById.GetConfig(expressionId, true);
	}

	public IReadOnlyList<ChatExpression>? GetAllExpressionConfig()
	{
		return ConfigChatExpressionAll.GetConfigList(true);
	}

	public static ChatConfig GetOrCreateInstance()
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
		_Instance = new ChatConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChatConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
