using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class BlackboardController : ControllerBase
{
	public readonly Dictionary<long, Dictionary<string, BlackboardParam>> PendingBlackboardParams = new Dictionary<long, Dictionary<string, BlackboardParam>>();

	private static BlackboardController? _Instance;

	public static BlackboardController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)29270, (Action<IMessage, CallbackStatus>)WorldBlackboardNotify);
		Net.Instance.Register((ENotifyMessageId)17617, (Action<IMessage, CallbackStatus>)EntityBlackboardNotify);
		EventSystem.Instance.Add(EEventName.RemoveCreatureDataComponentCache, (Delegate)new Action<int>(OnRemoveCreatureDataComponent));
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29270);
		Net.Instance.UnRegister((ENotifyMessageId)17617);
		EventSystem.Instance.Remove(EEventName.RemoveCreatureDataComponentCache, (Delegate)new Action<int>(OnRemoveCreatureDataComponent));
		return true;
	}

	private void OnRemoveCreatureDataComponent(int entityId)
	{
		BlackboardModel.Instance.RemoveCreatureDataComponent(entityId);
	}

	private void WorldBlackboardPush(IList<BlackboardParam> blackboardFields)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		WorldBlackboardRequest val = new WorldBlackboardRequest();
		val.Params.AddRange((IEnumerable<BlackboardParam>)blackboardFields);
		Net.Instance.Call((ERequestMessageId)21911, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}

	private void WorldBlackboardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WorldBlackboardNotify val = (WorldBlackboardNotify)msg;
		SetWorldBlackboardsByProtocol((IList<BlackboardParam>?)val.Params);
	}

	private void EntityBlackboardPush(long creatureDataId, IList<BlackboardParam> blackboardFields)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (IsNetworkMode())
		{
			new EntityBlackboardRequest
			{
				EntityId = creatureDataId
			}.Params.AddRange((IEnumerable<BlackboardParam>)blackboardFields);
			if (GameModeModel.Instance.IsMulti)
			{
				PushBlackboardParam(creatureDataId, blackboardFields);
			}
		}
	}

	public void PushBlackboardParam(long creatureDataId, IList<BlackboardParam> blackboardFields)
	{
		if (!PendingBlackboardParams.TryGetValue(creatureDataId, out Dictionary<string, BlackboardParam> value))
		{
			value = new Dictionary<string, BlackboardParam>();
			PendingBlackboardParams[creatureDataId] = value;
		}
		foreach (BlackboardParam blackboardField in blackboardFields)
		{
			if (AiConfig.Instance.CheckBlackboardWhiteList(blackboardField.Key))
			{
				value[blackboardField.Key] = blackboardField;
			}
		}
	}

	public object? GetBlackboardValue(BlackboardParam blackboardParam)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected I4, but got Unknown
		ValueOneofCase valueCase = blackboardParam.ValueCase;
		return (valueCase - 3) switch
		{
			0 => (object?)blackboardParam.IntValue, 
			1 => blackboardParam.IntValues, 
			2 => blackboardParam.LongValue, 
			3 => blackboardParam.LongValues, 
			4 => blackboardParam.BooleanValue, 
			5 => blackboardParam.StringValue, 
			6 => blackboardParam.StringValues, 
			7 => blackboardParam.FloatValue, 
			8 => blackboardParam.FloatValues, 
			9 => blackboardParam.VectorValue, 
			10 => blackboardParam.VectorValues, 
			11 => blackboardParam.RotatorValue, 
			12 => blackboardParam.RotatorValues, 
			_ => null, 
		};
	}

	private void EntityBlackboardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EntityBlackboardNotify val = (EntityBlackboardNotify)msg;
		long entityId = val.EntityId;
		EntityHandle entity = CreatureModel.Instance.GetEntity(entityId);
		if (entity == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)3, "[CreatureController.EntityBlackboardNotify] 不存在实体数据CreatureData。", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)entityId)));
			return;
		}
		WorldEntity? entity2 = entity.Entity;
		((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null)?.SetBlackboardsByProtocol((IList<BlackboardParam>?)val.Params);
	}

	public int? GetIntValueByWorld(string key)
	{
		return BlackboardModel.Instance.GetIntValueByWorld(key);
	}

	public void SetIntValueByWorld(string key, int value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetIntValueByWorld(key, value);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)1;
			val.Key = key;
			val.IntValue = value;
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public IList<int>? GetIntValuesByWorld(string key)
	{
		return BlackboardModel.Instance.GetIntValuesByWorld(key);
	}

	public void SetIntValuesByWorld(string key, int[] values)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetIntValuesByWorld(key, values);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)2;
			val.Key = key;
			val.IntValues = new IntArrayBlackboard();
			val.IntValues.Values.AddRange((IEnumerable<int>)values);
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public long? GetLongValueByWorld(string key)
	{
		return BlackboardModel.Instance.GetLongValueByWorld(key);
	}

	public void SetLongValueByWorld(string key, long value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetLongValueByWorld(key, value);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)3;
			val.Key = key;
			val.LongValue = MathUtils.Instance.BigIntToLong(value);
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public IList<long>? GetLongValuesByWorld(string key)
	{
		return BlackboardModel.Instance.GetLongValuesByWorld(key);
	}

	public void SetLongValuesByWorld(string key, long[] values)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetLongValuesByWorld(key, values);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)4;
			val.Key = key;
			val.LongValues = new LongArrayBlackboard();
			for (int i = 0; i < values.Length; i++)
			{
				long num = MathUtils.Instance.BigIntToLong(values[i]);
				val.LongValues.Values.Add(num);
			}
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public bool? GetBooleanValueByWorld(string key)
	{
		return BlackboardModel.Instance.GetBooleanValueByWorld(key);
	}

	public void SetBooleanValueByWorld(string key, bool value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetBooleanValueByWorld(key, value);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)5;
			val.Key = key;
			val.BooleanValue = value;
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public float? GetFloatValueByWorld(string key)
	{
		return BlackboardModel.Instance.GetFloatValueByWorld(key);
	}

	public void SetFloatValueByWorld(string key, float value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetFloatValueByWorld(key, value);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)8;
			val.Key = key;
			val.FloatValue = value;
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public IList<float>? GetFloatValuesByWorld(string key)
	{
		return BlackboardModel.Instance.GetFloatValuesByWorld(key);
	}

	public void SetFloatValuesByWorld(string key, float[] values)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetFloatValuesByWorld(key, values);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)9;
			val.Key = key;
			val.FloatValues = new FloatArrayBlackboard();
			val.FloatValues.Values.AddRange((IEnumerable<float>)values);
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public string? GetStringValueByWorld(string key)
	{
		return BlackboardModel.Instance.GetStringValueByWorld(key);
	}

	public void SetStringValueByWorld(string key, string value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetStringValueByWorld(key, value);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)6;
			val.Key = key;
			val.StringValue = value;
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public IList<string>? GetStringValuesByWorld(string key)
	{
		return BlackboardModel.Instance.GetStringValuesByWorld(key);
	}

	public void SetStringValuesByWorld(string key, string[] values)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		BlackboardModel.Instance.SetStringValuesByWorld(key, values);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)7;
			val.Key = key;
			val.StringValues = new StringArrayBlackboard();
			val.StringValues.Values.AddRange((IEnumerable<string>)values);
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public void RemoveValueByWorld(string key)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		BlackboardModel.Instance.RemoveValueByWorld(key);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)0;
			val.Key = key;
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			WorldBlackboardPush(blackboardFields);
		}
	}

	public void SetWorldBlackboardsByProtocol(IList<BlackboardParam>? blackboards)
	{
		if (blackboards == null)
		{
			return;
		}
		foreach (BlackboardParam blackboard in blackboards)
		{
			SetWorldBlackboardByProtocol(blackboard);
		}
	}

	public void SetWorldBlackboardByProtocol(BlackboardParam? blackboard)
	{
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam blackboardParam = BlackboardMap.BlackboardParam.CreateByProtocol(blackboard);
			if (blackboardParam != null)
			{
				BlackboardModel.Instance.SetValueByWorld(blackboardParam.GetKey(), blackboardParam);
			}
		}
	}

	public int? GetIntValueByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetIntValueByEntity(entityId, key);
	}

	public void SetIntValueByEntity(int entityId, string key, int value)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetIntValueByEntity(entityId, key, value);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)1;
				val.Key = key;
				val.IntValue = value;
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public IList<int>? GetIntValuesByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetIntValuesByEntity(entityId, key);
	}

	public void SetIntValuesByEntity(int entityId, string key, IList<int> values)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetIntValuesByEntity(entityId, key, values);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)2;
				val.Key = key;
				val.IntValues = new IntArrayBlackboard();
				val.IntValues.Values.AddRange((IEnumerable<int>)values);
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public long? GetLongValueByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetLongValueByEntity(entityId, key);
	}

	public void SetLongValueByEntity(int entityId, string key, long value)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetLongValueByEntity(entityId, key, value);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)3;
				val.Key = key;
				val.LongValue = MathUtils.Instance.BigIntToLong(value);
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public IList<long>? GetLongValuesByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetLongValuesByEntity(entityId, key);
	}

	public void SetLongValuesByEntity(int entityId, string key, IList<long> values)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardModel.Instance.SetLongValuesByEntity(entityId, key, values);
		if (IsNetworkMode())
		{
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)4;
			val.Key = key;
			val.LongValues = new LongArrayBlackboard();
			for (int i = 0; i < values.Count; i++)
			{
				val.LongValues.Values.Add(values[i]);
			}
			long creatureDataId = creatureDataComponent.GetCreatureDataId();
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			EntityBlackboardPush(creatureDataId, blackboardFields);
		}
	}

	public bool? GetBooleanValueByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetBooleanValueByEntity(entityId, key);
	}

	public void SetBooleanValueByEntity(int entityId, string key, bool value)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetBooleanValueByEntity(entityId, key, value);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)5;
				val.Key = key;
				val.BooleanValue = value;
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public float? GetFloatValueByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetFloatValueByEntity(entityId, key);
	}

	public void SetFloatValueByEntity(int entityId, string key, float value)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetFloatValueByEntity(entityId, key, value);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)8;
				val.Key = key;
				val.FloatValue = value;
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public IList<float>? GetFloatValuesByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetFloatValuesByEntity(entityId, key);
	}

	public void SetFloatValuesByEntity(int entityId, string key, IList<float> values)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetFloatValuesByEntity(entityId, key, values);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)9;
				val.Key = key;
				val.FloatValues = new FloatArrayBlackboard();
				val.FloatValues.Values.AddRange((IEnumerable<float>)values);
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public string? GetStringValueByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetStringValueByEntity(entityId, key);
	}

	public void SetStringValueByEntity(int entityId, string key, string value)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetStringValueByEntity(entityId, key, value);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)6;
				val.Key = key;
				val.StringValue = value;
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public IList<string>? GetStringValuesByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetStringValuesByEntity(entityId, key);
	}

	public void SetStringValuesByEntity(int entityId, string key, IList<string> values)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetStringValuesByEntity(entityId, key, values);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)7;
				val.Key = key;
				val.StringValues = new StringArrayBlackboard();
				val.StringValues.Values.AddRange((IEnumerable<string>)values);
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public Vector? GetVectorValueByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetVectorValueByEntity(entityId, key);
	}

	public void SetVectorValueByGlobal(string key, float x, float y, float z)
	{
		BlackboardModel.Instance.SetVectorValueByWorld(key, x, y, z);
	}

	public void SetVectorValueByEntity(int entityId, string key, double x, double y, double z)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetVectorValueByEntity(entityId, key, (float)x, (float)y, (float)z);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)10;
				val.Key = key;
				val.VectorValue = Vector.Create();
				val.VectorValue.X = (float)x;
				val.VectorValue.Y = (float)y;
				val.VectorValue.Z = (float)z;
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public IList<Vector>? GetVectorValuesByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetVectorValuesByEntity(entityId, key);
	}

	public void SetVectorValuesByEntity(int entityId, string key, IList<Vector> values)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetVectorValuesByEntity(entityId, key, values);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)11;
				val.Key = key;
				val.VectorValues = new VectorArrayBlackboard();
				val.VectorValues.Values.Add((IEnumerable<Vector>)values);
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public Rotator? GetRotatorValueByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetRotatorValueByEntity(entityId, key);
	}

	public void SetRotatorValueByEntity(int entityId, string key, float pitch, float roll, float yaw)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetRotatorValueByEntity(entityId, key, pitch, roll, yaw);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)12;
				val.Key = key;
				val.RotatorValue = Rotator.Create();
				val.RotatorValue.Pitch = pitch;
				val.RotatorValue.Roll = roll;
				val.RotatorValue.Yaw = yaw;
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public IList<Rotator>? GetRotatorValuesByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetRotatorValuesByEntity(entityId, key);
	}

	public void SetRotatorValuesByEntity(int entityId, string key, IList<Rotator> values)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetRotatorValuesByEntity(entityId, key, values);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)13;
				val.Key = key;
				val.RotatorValues = new RotatorArrayBlackboard();
				val.RotatorValues.Values.AddRange((IEnumerable<Rotator>)values);
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public int? GetEntityIdByEntity(int entityId, string key)
	{
		long? entityIdByEntity = BlackboardModel.Instance.GetEntityIdByEntity(entityId, key);
		if (!entityIdByEntity.HasValue)
		{
			return null;
		}
		return CreatureModel.Instance.GetEntity(entityIdByEntity.Value)?.Id ?? 0;
	}

	public void SetEntityIdByEntity(int entityId, string key, int value)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(value);
		if (creatureDataComponent != null)
		{
			long creatureDataId = creatureDataComponent.GetCreatureDataId();
			BlackboardModel.Instance.SetEntityIdByEntity(entityId, key, creatureDataId);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)14;
				val.Key = key;
				val.LongValue = value;
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public IList<int>? GetEntityIdsByEntity(int entityId, string key)
	{
		return BlackboardModel.Instance.GetEntityIdsByEntity(entityId, key);
	}

	public void SetEntityIdsByEntity(int entityId, string key, IList<int> values)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null)
		{
			BlackboardModel.Instance.SetEntityIdsByEntity(entityId, key, values);
			if (IsNetworkMode())
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)15;
				val.Key = key;
				val.IntValues.Values.AddRange((IEnumerable<int>)values);
				long creatureDataId = creatureDataComponent.GetCreatureDataId();
				BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
				EntityBlackboardPush(creatureDataId, blackboardFields);
			}
		}
	}

	public void RemoveValueByEntity(int entityId, string key)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent != null && (creatureDataComponent.RemoveBlackboard(key) || IsNetworkMode()))
		{
			long creatureDataId = creatureDataComponent.GetCreatureDataId();
			BlackboardParam val = new BlackboardParam();
			val.Type = (BlackboardParamType)0;
			val.Key = key;
			BlackboardParam[] blackboardFields = new BlackboardParam[1] { val };
			EntityBlackboardPush(creatureDataId, blackboardFields);
		}
	}

	public bool HasValueByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return false;
		}
		return creatureDataComponent.GetBlackboard()?.HasValue(key) ?? false;
	}

	public void ClearValuesByEntity(int entityId, string key)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		CreatureDataComponent creatureDataComponent = BlackboardModel.Instance.GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (!IsNetworkMode())
		{
			blackboard?.Clear();
			return;
		}
		List<BlackboardParam> list = new List<BlackboardParam>();
		if (blackboard?.Map != null)
		{
			foreach (string key2 in blackboard.Map.Keys)
			{
				BlackboardParam val = new BlackboardParam();
				val.Type = (BlackboardParamType)0;
				val.Key = key2;
				list.Add(val);
			}
		}
		if (list.Count > 0)
		{
			long creatureDataId = CreatureModel.Instance.GetCreatureDataId(entityId);
			EntityBlackboardPush(creatureDataId, list);
		}
		blackboard?.Clear();
	}

	private bool IsNetworkMode()
	{
		return GlobalData.Networking();
	}

	public static BlackboardController GetOrCreateInstance()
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
		_Instance = new BlackboardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BlackboardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
