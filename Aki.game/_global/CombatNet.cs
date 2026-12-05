using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Protocol;
using Aki.Protocol.CombatMessage;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Typing;
using Google.Protobuf;

public class CombatNet : Singleton
{
	private readonly int IsWithEditor = (KuroApplication.IsWithEditor() ? 1 : 0);

	private int RequestId;

	private static CombatNet? _instance;

	public Dictionary<ENotifyMessageId, IHandler> NotifyMap { get; set; } = new Dictionary<ENotifyMessageId, IHandler>();

	public Dictionary<int, Action<IMessage>> RequestMap { get; set; } = new Dictionary<int, Action<IMessage>>();

	private Dictionary<long, Tuple<int, Action<IMessage>?, CombatSendData>> PendingCallList { get; set; } = new Dictionary<long, Tuple<int, Action<IMessage>, CombatSendData>>();

	private Stat CallStat { get; set; } = Stat.Create("CombatNet.Call", "", "");

	private Stat SendStat { get; set; } = Stat.Create("CombatNet.Send", "", "");

	public static CombatNet Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CombatNet();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[CombatListenImplement]
	public static void Listen<T>(Action<Entity?, T, CombatCommon?> callBack, ENotifyMessageId notifyId, bool needSync, bool needCache = false) where T : IMessage
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (!Instance.NotifyMap.TryGetValue(notifyId, out IHandler value))
		{
			value = new StaticHandler
			{
				IsSync = needSync,
				IsCache = needCache,
				Listener = null,
				Preprocessor = null
			};
			Instance.NotifyMap[notifyId] = value;
		}
		StaticHandler staticHandler = value as StaticHandler;
		if (value.Type == EHandlerType.Component || (staticHandler != null && staticHandler.Listener != null))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MessageKey", notifyId);
			buffer[1] = ("MessageId", notifyId);
			buffer[2] = ("FunctionName", callBack);
			instance.Error((ELogModule)143, (ELogAuthor)20, "重复注册函数监听或类型不匹配", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			staticHandler.IsSync = needSync;
			staticHandler.Listener = WrappedCallBack;
		}
		void WrappedCallBack(Entity? entity, IMessage message, CombatCommon? arg3)
		{
			callBack(entity, (T)(object)message, arg3);
		}
	}

	[CombatPreprocessImplement]
	public static void Preprocess<T>(Func<Entity?, T, CombatCommon?, bool> callBack, ENotifyMessageId notifyId) where T : IMessage
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (!Instance.NotifyMap.TryGetValue(notifyId, out IHandler value))
		{
			value = new StaticHandler
			{
				IsSync = null,
				IsCache = null,
				Listener = null,
				Preprocessor = null
			};
			Instance.NotifyMap[notifyId] = value;
		}
		StaticHandler staticHandler = value as StaticHandler;
		if (value.Type == EHandlerType.Component || (staticHandler != null && staticHandler.Preprocessor != null))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MessageKey", notifyId);
			buffer[1] = ("MessageId", notifyId);
			buffer[2] = ("FunctionName", callBack);
			instance.Error((ELogModule)143, (ELogAuthor)20, "不能为组件listener注册预处理函数或类型不匹配", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			staticHandler.Preprocessor = WrappedCallBack;
		}
		bool WrappedCallBack(Entity? entity, IMessage message, CombatCommon? arg3)
		{
			return callBack(entity, (T)(object)message, arg3);
		}
	}

	protected bool CheckHandle(object target, ECombatNotifyDataMessage notifyKey, int notifyId, string property)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!(target is Type))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MessageKey", notifyKey);
			buffer[1] = ("MessageId", notifyId);
			buffer[2] = ("FunctionName", property);
			instance.Error((ELogModule)143, (ELogAuthor)20, "CombatMessage notify callback should be static function", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	public void RemovePendingCall(long msgId)
	{
		PendingCallList.Remove(msgId);
	}

	public int GenerateRpcId()
	{
		if (RequestId < 32767)
		{
			return ++RequestId;
		}
		return RequestId = 0;
	}

	public long Call(ERequestMessageId id, Entity? entity, IMessage data, Action<IMessage>? handle = null, long? preMessageId = null, long? messageId = null, bool? isServerRequest = null, bool? isPending = null)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		if (preMessageId.HasValue && PendingCallList.ContainsKey(preMessageId.Value))
		{
			Tuple<int, Action<IMessage>?, CombatSendData> tuple = PendingCallList[preMessageId.Value];
			int item = tuple.Item1;
			Action<IMessage> item2 = tuple.Item2;
			CombatSendData item3 = tuple.Item3;
			if (item2 != null)
			{
				RequestMap[item] = item2;
			}
			CombatMessageModel.Instance.MessagePack.Data.Add(item3);
			PendingCallList.Remove(preMessageId.Value);
		}
		long valueOrDefault = ((entity == null) ? ((long?)null) : entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
		int num = GenerateRpcId();
		long num2 = messageId ?? CombatMessageModel.Instance.GenMessageId();
		CombatRequestData val = new CombatRequestData();
		val.RequestId = num;
		val.CombatCommon = CreateCombatCommon(valueOrDefault, isServerRequest, preMessageId, num2);
		CombatMessageExtension.SetRequestDataMessage(val, (ECombatRequestDataMessage)id, data);
		CombatSendData val2 = new CombatSendData();
		val2.Request = val;
		if (isPending == true)
		{
			PendingCallList[num2] = new Tuple<int, Action<IMessage>, CombatSendData>(num, WrapHandle, val2);
		}
		else
		{
			RequestMap[num] = WrapHandle;
			CombatMessageModel.Instance.MessagePack.Data.Add(val2);
		}
		return num2;
		void WrapHandle(IMessage resp)
		{
			handle?.Invoke(resp);
		}
	}

	[Conditional("DEBUG")]
	private void DataReport(ERequestMessageId id, Entity? entity, IMessage data)
	{
	}

	public long Send(EPushMessageId id, Entity entity, IMessage message, long? preMessageId = null, long? messageId = null, bool? isServerRequest = null)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		if (preMessageId.HasValue && PendingCallList.ContainsKey(preMessageId.Value))
		{
			Tuple<int, Action<IMessage>?, CombatSendData> tuple = PendingCallList[preMessageId.Value];
			int item = tuple.Item1;
			Action<IMessage> item2 = tuple.Item2;
			CombatSendData item3 = tuple.Item3;
			if (item2 != null)
			{
				RequestMap[item] = item2;
			}
			CombatMessageModel.Instance.MessagePack.Data.Add(item3);
			PendingCallList.Remove(preMessageId.Value);
		}
		CombatPushData val = new CombatPushData();
		long valueOrDefault = ((entity == null) ? ((long?)null) : entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId()).GetValueOrDefault();
		long valueOrDefault2 = messageId.GetValueOrDefault();
		if (!messageId.HasValue)
		{
			valueOrDefault2 = CombatMessageModel.Instance.GenMessageId();
			messageId = valueOrDefault2;
		}
		val.CombatCommon = CreateCombatCommon(valueOrDefault, isServerRequest, preMessageId, messageId);
		CombatMessageExtension.SetPushDataMessage(val, (ECombatPushDataMessage)id, message);
		CombatSendData val2 = new CombatSendData();
		val2.Push = val;
		CombatMessageModel.Instance.MessagePack.Data.Add(val2);
		return messageId.Value;
	}

	public CombatCommon CreateCombatCommon(long creatureDataId, bool? isServerRequest = null, long? preMessageId = null, long? messageId = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		return new CombatCommon
		{
			EntityId = creatureDataId,
			PreMessageId = preMessageId.GetValueOrDefault(),
			MessageId = (messageId ?? CombatMessageModel.Instance.GenMessageId()),
			Originator = CreatureModel.Instance.GetPlayerId(),
			TimeStamp = (float)Time.Instance.NowSeconds,
			IsServerRequest = (isServerRequest == true)
		};
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CombatNet? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CombatNet()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
