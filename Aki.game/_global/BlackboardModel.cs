using System;
using System.Collections.Generic;
using Aki.Protocol;

[Model(0)]
public class BlackboardModel : ModelBase
{
	private readonly BlackboardMap GlobalBlackboard = new BlackboardMap();

	private readonly BlackboardMap WorldBlackboard = new BlackboardMap();

	private readonly Dictionary<int, CreatureDataComponent> CreatureDataComponentMap = new Dictionary<int, CreatureDataComponent>();

	private static BlackboardModel? _Instance;

	public static BlackboardModel Instance => _Instance;

	protected override bool OnClear()
	{
		GlobalBlackboard.Clear();
		WorldBlackboard.Clear();
		CreatureDataComponentMap.Clear();
		return true;
	}

	public CreatureDataComponent? GetCreatureDataComponent(int entityId)
	{
		if (!CreatureDataComponentMap.ContainsKey(entityId))
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			if (val == null || !((ObjectBase)val).Valid)
			{
				return null;
			}
			CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				return null;
			}
			CreatureDataComponentMap[entityId] = component;
			return component;
		}
		return CreatureDataComponentMap.GetValueOrDefault(entityId);
	}

	public void RemoveCreatureDataComponent(int entityId)
	{
		if (CreatureDataComponentMap.ContainsKey(entityId))
		{
			CreatureDataComponentMap.Remove(entityId);
		}
	}

	public int? GetIntValueByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetIntValue();
	}

	public void SetIntValueByGlobal(string key, int value)
	{
		BlackboardMap.BlackboardParam value2 = GlobalBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetIntValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)1);
		value2.SetIntValue(value);
		GlobalBlackboard.SetValue(key, value2);
	}

	public IList<int>? GetIntValuesByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetIntValues();
	}

	public void SetIntValuesByGlobal(string key, int[] values)
	{
		BlackboardMap.BlackboardParam value = GlobalBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetIntValues(values);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)2);
		value.SetIntValues(values);
		GlobalBlackboard.SetValue(key, value);
	}

	public long? GetLongValueByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetLongValue();
	}

	public void SetLongValueByGlobal(string key, long value)
	{
		BlackboardMap.BlackboardParam value2 = GlobalBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetLongValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)3);
		value2.SetLongValue(value);
		GlobalBlackboard.SetValue(key, value2);
	}

	public IList<long>? GetLongValuesByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetLongValues();
	}

	public void SetLongValuesByGlobal(string key, long[] values)
	{
		BlackboardMap.BlackboardParam value = GlobalBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetLongValues(values);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)4);
		value.SetLongValues(values);
		GlobalBlackboard.SetValue(key, value);
	}

	public bool? GetBooleanValueByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetBooleanValue();
	}

	public void SetBooleanValueByGlobal(string key, bool value)
	{
		BlackboardMap.BlackboardParam value2 = GlobalBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetBooleanValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)5);
		value2.SetBooleanValue(value);
		GlobalBlackboard.SetValue(key, value2);
	}

	public float? GetFloatValueByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetFloatValue();
	}

	public void SetFloatValueByGlobal(string key, float value)
	{
		BlackboardMap.BlackboardParam value2 = GlobalBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetFloatValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)8);
		value2.SetFloatValue(value);
		GlobalBlackboard.SetValue(key, value2);
	}

	public IList<float>? GetFloatValuesByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetFloatValues();
	}

	public void SetFloatValuesByGlobal(string key, float[] values)
	{
		BlackboardMap.BlackboardParam value = GlobalBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetFloatValues(values);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)9);
		value.SetFloatValues(values);
		GlobalBlackboard.SetValue(key, value);
	}

	public string? GetStringValueByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetStringValue();
	}

	public void SetStringValueByGlobal(string key, string value)
	{
		BlackboardMap.BlackboardParam value2 = GlobalBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetStringValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)6);
		value2.SetStringValue(value);
		GlobalBlackboard.SetValue(key, value2);
	}

	public IList<string>? GetStringValuesByGlobal(string key)
	{
		return GlobalBlackboard.GetValue(key)?.GetStringValues();
	}

	public void SetStringValuesByGlobal(string key, string[] values)
	{
		BlackboardMap.BlackboardParam value = GlobalBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetStringValues(values);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)7);
		value.SetStringValues(values);
		GlobalBlackboard.SetValue(key, value);
	}

	public void SetValueByGlobal(string key, BlackboardMap.BlackboardParam blackboard)
	{
		GlobalBlackboard.SetValue(key, blackboard);
	}

	public void RemoveValueByGlobal(string key)
	{
		GlobalBlackboard.RemoveValue(key);
	}

	public void SetWorldBlackboardByProtocol(IList<BlackboardParam> worldBlackboard)
	{
	}

	public int? GetIntValueByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetIntValue();
	}

	public void SetIntValueByWorld(string key, int value)
	{
		BlackboardMap.BlackboardParam value2 = WorldBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetIntValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)1);
		value2.SetIntValue(value);
		WorldBlackboard.SetValue(key, value2);
	}

	public IList<int>? GetIntValuesByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetIntValues();
	}

	public void SetIntValuesByWorld(string key, int[] values)
	{
		BlackboardMap.BlackboardParam value = WorldBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetIntValues(values);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)2);
		value.SetIntValues(values);
		WorldBlackboard.SetValue(key, value);
	}

	public long? GetLongValueByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetLongValue();
	}

	public void SetLongValueByWorld(string key, long value)
	{
		BlackboardMap.BlackboardParam value2 = WorldBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetLongValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)3);
		value2.SetLongValue(value);
		WorldBlackboard.SetValue(key, value2);
	}

	public IList<long>? GetLongValuesByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetLongValues();
	}

	public void SetLongValuesByWorld(string key, long[] values)
	{
		BlackboardMap.BlackboardParam value = WorldBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetLongValues(values);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)4);
		value.SetLongValues(values);
		WorldBlackboard.SetValue(key, value);
	}

	public bool? GetBooleanValueByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetBooleanValue();
	}

	public void SetBooleanValueByWorld(string key, bool value)
	{
		BlackboardMap.BlackboardParam value2 = WorldBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetBooleanValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)5);
		value2.SetBooleanValue(value);
		WorldBlackboard.SetValue(key, value2);
	}

	public float? GetFloatValueByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetFloatValue();
	}

	public void SetFloatValueByWorld(string key, float value)
	{
		BlackboardMap.BlackboardParam value2 = WorldBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetFloatValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)8);
		value2.SetFloatValue(value);
		WorldBlackboard.SetValue(key, value2);
	}

	public IList<float>? GetFloatValuesByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetFloatValues();
	}

	public void SetFloatValuesByWorld(string key, float[] values)
	{
		BlackboardMap.BlackboardParam value = WorldBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetFloatValues(values);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)9);
		value.SetFloatValues(values);
		WorldBlackboard.SetValue(key, value);
	}

	public string? GetStringValueByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetStringValue();
	}

	public void SetStringValueByWorld(string key, string value)
	{
		BlackboardMap.BlackboardParam value2 = WorldBlackboard.GetValue(key);
		if (value2 != null)
		{
			value2.SetStringValue(value);
			return;
		}
		value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)6);
		value2.SetStringValue(value);
		WorldBlackboard.SetValue(key, value2);
	}

	public IList<string>? GetStringValuesByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetStringValues();
	}

	public void SetStringValuesByWorld(string key, string[] values)
	{
		BlackboardMap.BlackboardParam value = WorldBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetStringValues(values);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)7);
		value.SetStringValues(values);
		WorldBlackboard.SetValue(key, value);
	}

	public void SetValueByWorld(string key, BlackboardMap.BlackboardParam blackboard)
	{
		WorldBlackboard.SetValue(key, blackboard);
	}

	public void RemoveValueByWorld(string key)
	{
		WorldBlackboard.RemoveValue(key);
	}

	public void SetVectorValueByWorld(string key, float x, float y, float z)
	{
		BlackboardMap.BlackboardParam value = WorldBlackboard.GetValue(key);
		if (value != null)
		{
			value.SetVectorValue(x, y, z);
			return;
		}
		value = new BlackboardMap.BlackboardParam((BlackboardParamType)10);
		value.SetVectorValue(x, y, z);
		WorldBlackboard.SetValue(key, value);
	}

	public Vector? GetVectorValueByWorld(string key)
	{
		return WorldBlackboard.GetValue(key)?.GetVectorValue();
	}

	public int? GetIntValueByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetIntValue();
	}

	public void SetIntValueByEntity(int entityId, string key, int value)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value2 = blackboard.GetValue(key);
			if (value2 != null)
			{
				BlackboardMap.CheckValueType(key, value2, (BlackboardParamType)1);
				value2.SetIntValue(value);
			}
			else
			{
				value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)1);
				value2.SetIntValue(value);
				blackboard.SetValue(key, value2);
			}
		}
	}

	public IList<int>? GetIntValuesByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetIntValues();
	}

	public void SetIntValuesByEntity(int entityId, string key, IList<int> values)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)2);
				value.SetIntValues(values);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)2);
				value.SetIntValues(values);
				blackboard.SetValue(key, value);
			}
		}
	}

	public long? GetLongValueByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetLongValue();
	}

	public void SetLongValueByEntity(int entityId, string key, long value)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value2 = blackboard.GetValue(key);
			if (value2 != null)
			{
				BlackboardMap.CheckValueType(key, value2, (BlackboardParamType)3);
				value2.SetLongValue(value);
			}
			else
			{
				value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)3);
				value2.SetLongValue(value);
				blackboard.SetValue(key, value2);
			}
		}
	}

	public IList<long>? GetLongValuesByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetLongValues();
	}

	public void SetLongValuesByEntity(int entityId, string key, IList<long> values)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)4);
				value.SetLongValues(values);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)4);
				value.SetLongValues(values);
				blackboard.SetValue(key, value);
			}
		}
	}

	public bool? GetBooleanValueByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetBooleanValue();
	}

	public void SetBooleanValueByEntity(int entityId, string key, bool value)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value2 = blackboard.GetValue(key);
			if (value2 != null)
			{
				BlackboardMap.CheckValueType(key, value2, (BlackboardParamType)5);
				value2.SetBooleanValue(value);
			}
			else
			{
				value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)5);
				value2.SetBooleanValue(value);
				blackboard.SetValue(key, value2);
			}
		}
	}

	public float? GetFloatValueByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetFloatValue();
	}

	public void SetFloatValueByEntity(int entityId, string key, float value)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value2 = blackboard.GetValue(key);
			if (value2 != null)
			{
				BlackboardMap.CheckValueType(key, value2, (BlackboardParamType)8);
				value2.SetFloatValue(value);
			}
			else
			{
				value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)8);
				value2.SetFloatValue(value);
				blackboard.SetValue(key, value2);
			}
		}
	}

	public IList<float>? GetFloatValuesByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetFloatValues();
	}

	public void SetFloatValuesByEntity(int entityId, string key, IList<float> values)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)9);
				value.SetFloatValues(values);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)9);
				value.SetFloatValues(values);
				blackboard.SetValue(key, value);
			}
		}
	}

	public string? GetStringValueByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetStringValue();
	}

	public void SetStringValueByEntity(int entityId, string key, string value)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value2 = blackboard.GetValue(key);
			if (value2 != null)
			{
				BlackboardMap.CheckValueType(key, value2, (BlackboardParamType)6);
				value2.SetStringValue(value);
			}
			else
			{
				value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)6);
				value2.SetStringValue(value);
				blackboard.SetValue(key, value2);
			}
		}
	}

	public IList<string>? GetStringValuesByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetStringValues();
	}

	public void SetStringValuesByEntity(int entityId, string key, IList<string> values)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)7);
				value.SetStringValues(values);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)7);
				value.SetStringValues(values);
				blackboard.SetValue(key, value);
			}
		}
	}

	public Vector? GetVectorValueByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetVectorValue();
	}

	public void SetVectorValueByEntity(int entityId, string key, float x, float y, float z)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)10);
				value.SetVectorValue(x, y, z);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)10);
				value.SetVectorValue(x, y, z);
				blackboard.SetValue(key, value);
			}
		}
	}

	public IList<Vector>? GetVectorValuesByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetVectorValues();
	}

	public void SetVectorValuesByEntity(int entityId, string key, IList<Vector> values)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)11);
				value.SetVectorValues(values);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)11);
				value.SetVectorValues(values);
				blackboard.SetValue(key, value);
			}
		}
	}

	public Rotator? GetRotatorValueByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetRotatorValue();
	}

	public void SetRotatorValueByEntity(int entityId, string key, float pitch, float roll, float yaw)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)12);
				value.SetRotatorValue(pitch, roll, yaw);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)12);
				value.SetRotatorValue(pitch, roll, yaw);
				blackboard.SetValue(key, value);
			}
		}
	}

	public IList<Rotator>? GetRotatorValuesByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetRotatorValues();
	}

	public void SetRotatorValuesByEntity(int entityId, string key, IList<Rotator> values)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)13);
				value.SetRotatorValues(values);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)13);
				value.SetRotatorValues(values);
				blackboard.SetValue(key, value);
			}
		}
	}

	public long? GetEntityIdByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetLongValue();
	}

	public void SetEntityIdByEntity(int entityId, string key, long value)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value2 = blackboard.GetValue(key);
			if (value2 != null)
			{
				BlackboardMap.CheckValueType(key, value2, (BlackboardParamType)14);
				value2.SetLongValue(value);
			}
			else
			{
				value2 = new BlackboardMap.BlackboardParam((BlackboardParamType)14);
				value2.SetLongValue(value);
				blackboard.SetValue(key, value2);
			}
		}
	}

	public IList<int>? GetEntityIdsByEntity(int entityId, string key)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return null;
		}
		return (creatureDataComponent.GetBlackboard()?.GetValue(key))?.GetIntValues();
	}

	public void SetEntityIdsByEntity(int entityId, string key, IList<int> values)
	{
		CreatureDataComponent creatureDataComponent = GetCreatureDataComponent(entityId);
		if (creatureDataComponent == null)
		{
			return;
		}
		BlackboardMap blackboard = creatureDataComponent.GetBlackboard();
		if (blackboard != null)
		{
			BlackboardMap.BlackboardParam value = blackboard.GetValue(key);
			if (value != null)
			{
				BlackboardMap.CheckValueType(key, value, (BlackboardParamType)15);
				value.SetIntValues(values);
			}
			else
			{
				value = new BlackboardMap.BlackboardParam((BlackboardParamType)15);
				value.SetIntValues(values);
				blackboard.SetValue(key, value);
			}
		}
	}

	public void SetValueByEntity(int entityId, string key, BlackboardMap.BlackboardParam blackboard)
	{
		GetCreatureDataComponent(entityId)?.SetBlackboard(key, blackboard);
	}

	public static BlackboardModel GetOrCreateInstance()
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
		_Instance = new BlackboardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BlackboardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
