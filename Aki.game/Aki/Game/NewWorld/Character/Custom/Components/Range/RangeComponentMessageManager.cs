using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public class RangeComponentMessageManager : Singleton
{
	private readonly Dictionary<Entity, Dictionary<AccessRangeResultType, MessageRegisterCallBackInfo>> RegisterInfoMap = new Dictionary<Entity, Dictionary<AccessRangeResultType, MessageRegisterCallBackInfo>>();

	private static RangeComponentMessageManager? _instance;

	public static RangeComponentMessageManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new RangeComponentMessageManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public RangeComponentMessageManager()
	{
		RegisterInfoMap.Clear();
	}

	public void RegisterMessage(Entity entity, AccessRangeType accessRangeType, AccessRangeResultType accessRangeResultType, MessageRegisterCallback callback)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected I4, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected I4, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (RegisterInfoMap.ContainsKey(entity))
		{
			Dictionary<AccessRangeResultType, MessageRegisterCallBackInfo> dictionary = RegisterInfoMap[entity];
			if (dictionary.ContainsKey(accessRangeResultType))
			{
				MessageRegisterCallBackInfo messageRegisterCallBackInfo = dictionary[accessRangeResultType];
				switch ((int)accessRangeType)
				{
				case 0:
					messageRegisterCallBackInfo.EnterCallbacks.Add(callback);
					break;
				case 1:
					messageRegisterCallBackInfo.LeaveCallback.Add(callback);
					break;
				case 2:
					messageRegisterCallBackInfo.InitCallback.Add(callback);
					break;
				}
				return;
			}
			MessageRegisterCallBackInfo messageRegisterCallBackInfo2 = new MessageRegisterCallBackInfo();
			switch ((int)accessRangeType)
			{
			case 0:
				messageRegisterCallBackInfo2.EnterCallbacks.Add(callback);
				break;
			case 1:
				messageRegisterCallBackInfo2.LeaveCallback.Add(callback);
				break;
			case 2:
				messageRegisterCallBackInfo2.InitCallback.Add(callback);
				break;
			}
			dictionary[accessRangeResultType] = messageRegisterCallBackInfo2;
		}
		else
		{
			Dictionary<AccessRangeResultType, MessageRegisterCallBackInfo> dictionary2 = new Dictionary<AccessRangeResultType, MessageRegisterCallBackInfo>();
			MessageRegisterCallBackInfo messageRegisterCallBackInfo3 = new MessageRegisterCallBackInfo();
			switch ((int)accessRangeType)
			{
			case 0:
				messageRegisterCallBackInfo3.EnterCallbacks.Add(callback);
				break;
			case 1:
				messageRegisterCallBackInfo3.LeaveCallback.Add(callback);
				break;
			case 2:
				messageRegisterCallBackInfo3.InitCallback.Add(callback);
				break;
			}
			dictionary2[accessRangeResultType] = messageRegisterCallBackInfo3;
			RegisterInfoMap[entity] = dictionary2;
		}
	}

	public void UnRegisterMessage(Entity entity, AccessRangeType accessRangeType, AccessRangeResultType accessRangeResultType, MessageRegisterCallback callback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		if (RegisterInfoMap.TryGetValue(entity, out Dictionary<AccessRangeResultType, MessageRegisterCallBackInfo> value) && value.TryGetValue(accessRangeResultType, out var value2))
		{
			switch ((int)accessRangeType)
			{
			case 0:
				RemoveCallbackInternal(value2.EnterCallbacks, callback);
				break;
			case 1:
				RemoveCallbackInternal(value2.LeaveCallback, callback);
				break;
			case 2:
				RemoveCallbackInternal(value2.InitCallback, callback);
				break;
			}
		}
	}

	private void RemoveCallbackInternal(List<MessageRegisterCallback> allCallbacks, MessageRegisterCallback needRemovedCallback)
	{
		int num = allCallbacks.IndexOf(needRemovedCallback);
		if (num != -1)
		{
			allCallbacks.RemoveAt(num);
		}
	}

	public bool HasMessage(Entity entity, AccessRangeType accessRangeType, AccessRangeResultType accessRangeResultType, MessageRegisterCallback callback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		if (RegisterInfoMap.TryGetValue(entity, out Dictionary<AccessRangeResultType, MessageRegisterCallBackInfo> value) && value.TryGetValue(accessRangeResultType, out var value2))
		{
			switch ((int)accessRangeType)
			{
			case 0:
				return value2.EnterCallbacks.Contains(callback);
			case 1:
				return value2.LeaveCallback.Contains(callback);
			case 2:
				return value2.InitCallback.Contains(callback);
			}
		}
		return false;
	}

	public void EmitMessage(Entity entity, AccessRangeType accessRangeType, AccessRangeResultType accessRangeResultType, Entity otherEntity, ErrorCode errorCode)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (!RegisterInfoMap.TryGetValue(entity, out Dictionary<AccessRangeResultType, MessageRegisterCallBackInfo> value) || !value.TryGetValue(accessRangeResultType, out var value2))
		{
			return;
		}
		switch ((int)accessRangeType)
		{
		case 0:
		{
			foreach (MessageRegisterCallback enterCallback in value2.EnterCallbacks)
			{
				enterCallback(accessRangeType, accessRangeResultType, otherEntity, errorCode);
			}
			break;
		}
		case 1:
		{
			foreach (MessageRegisterCallback item in value2.LeaveCallback)
			{
				item(accessRangeType, accessRangeResultType, otherEntity, errorCode);
			}
			break;
		}
		case 2:
		{
			foreach (MessageRegisterCallback item2 in value2.InitCallback)
			{
				item2(accessRangeType, accessRangeResultType, otherEntity, errorCode);
			}
			break;
		}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		RangeComponentMessageManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static RangeComponentMessageManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
