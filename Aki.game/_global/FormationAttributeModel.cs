using System;
using System.Collections.Generic;
using Aki.Config;

public class FormationAttributeModel : ModelBase, IFormationAttributeModel
{
	private readonly Dictionary<EFormationAttributeId, IFormationAttributeConfig> Configs = new Dictionary<EFormationAttributeId, IFormationAttributeConfig>();

	private readonly Dictionary<EFormationAttributeId, IAttributeData> AttributeSet = new Dictionary<EFormationAttributeId, IAttributeData>();

	protected readonly Dictionary<EFormationAttributeId, Dictionary<int, IBoundsLocker>> BoundsLockerMap = new Dictionary<EFormationAttributeId, Dictionary<int, IBoundsLocker>>();

	private static FormationAttributeModel? _Instance;

	public static FormationAttributeModel Instance => _Instance;

	public IFormationAttributeConfig? GetConfig(EFormationAttributeId attrId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (Configs.ContainsKey(attrId))
		{
			return Configs[attrId];
		}
		Nullable config = ConfigFormationPropertyById.GetConfig((int)attrId, true);
		FormationAttributeConfig formationAttributeConfig = new FormationAttributeConfig
		{
			RawConfig = config
		};
		int num;
		FormationProperty val;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			val = config.GetValueOrDefault();
			num = val.MarkTagLength;
		}
		formationAttributeConfig.ForbidIncreaseTags = new int?[num];
		int num2;
		if (!config.HasValue)
		{
			num2 = 0;
		}
		else
		{
			val = config.GetValueOrDefault();
			num2 = val.ResistTagLength;
		}
		formationAttributeConfig.ForbidDecreaseTags = new int?[num2];
		FormationAttributeConfig formationAttributeConfig2 = formationAttributeConfig;
		if (config.HasValue)
		{
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				val = config.Value;
				if (num4 >= val.MarkTagLength)
				{
					break;
				}
				int?[] forbidIncreaseTags = formationAttributeConfig2.ForbidIncreaseTags;
				int num5 = num3;
				val = config.Value;
				forbidIncreaseTags[num5] = GameplayTagUtils.GetTagIdByName(val.MarkTag(num3));
				num3++;
			}
		}
		if (config.HasValue)
		{
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				val = config.Value;
				if (num7 >= val.ResistTagLength)
				{
					break;
				}
				int?[] forbidDecreaseTags = formationAttributeConfig2.ForbidDecreaseTags;
				int num8 = num6;
				val = config.Value;
				forbidDecreaseTags[num8] = GameplayTagUtils.GetTagIdByName(val.ResistTag(num6));
				num6++;
			}
		}
		Configs[attrId] = formationAttributeConfig2;
		return formationAttributeConfig2;
	}

	protected override bool OnInit()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		double worldTime = Time.Instance.WorldTime;
		IReadOnlyList<FormationProperty> configList = ConfigFormationPropertyAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (FormationProperty item in configList)
			{
				FormationProperty current = item;
				AttributeSet[(EFormationAttributeId)current.Id] = new AttributeData
				{
					Max = current.InitMax,
					BaseMax = current.InitMax,
					Value = current.InitValue,
					Speed = current.InitRecoveryRate,
					BaseSpeed = current.InitRecoveryRate,
					Timestamp = worldTime
				};
			}
		}
		return true;
	}

	protected override bool OnClear()
	{
		Configs.Clear();
		AttributeSet.Clear();
		return true;
	}

	public float GetValue(EFormationAttributeId attrId)
	{
		IAttributeData data = GetData(attrId);
		if (data == null)
		{
			return 0f;
		}
		double num = GetPredictedServerStopTime() - data.Timestamp;
		float speed = data.Speed;
		if (speed == 0f || num <= 0.0)
		{
			return data.Value;
		}
		double num2 = num * 0.0010000000474974513 * (double)speed;
		return ClampValue(attrId, (float)((double)data.Value + num2), 0f, data.Max);
	}

	public float GetMax(EFormationAttributeId attrId)
	{
		return GetData(attrId)?.Max ?? 0f;
	}

	public float GetBaseMax(EFormationAttributeId attrId)
	{
		return GetData(attrId)?.BaseMax ?? 0f;
	}

	public float GetBaseRate(EFormationAttributeId attrId)
	{
		return GetData(attrId)?.BaseSpeed ?? 0f;
	}

	public float GetSpeed(EFormationAttributeId attrId)
	{
		return GetData(attrId)?.Speed ?? 0f;
	}

	public IAttributeData? GetData(EFormationAttributeId attrId)
	{
		if (!AttributeSet.ContainsKey(attrId))
		{
			Log.Instance.Error((ELogModule)147, (ELogAuthor)20, "尝试读取不存在的队伍属性。", new ReadOnlySpan<(string, object)>(("typeId", (object)attrId)));
			return null;
		}
		return AttributeSet[attrId];
	}

	public void SetData(EFormationAttributeId attrId, float max, float baseMax, float value, float speed, double timestamp)
	{
		IAttributeData data = GetData(attrId);
		if (data != null)
		{
			data.Max = max;
			data.BaseMax = baseMax;
			data.Value = value;
			data.Speed = speed;
			data.Timestamp = timestamp;
		}
	}

	public void SetSpeed(EFormationAttributeId attrId, float newSpeed)
	{
		IAttributeData data = GetData(attrId);
		if (data != null)
		{
			float value = GetValue(attrId);
			data.Timestamp = GetPredictedServerStopTime();
			data.Value = value;
			data.Speed = newSpeed;
		}
	}

	public void SetValue(EFormationAttributeId attrId, float newValue)
	{
		IAttributeData data = GetData(attrId);
		if (data != null)
		{
			data.Timestamp = GetPredictedServerStopTime();
			data.Value = ClampValue(attrId, newValue, 0f, data.Max);
		}
	}

	public void SetMax(EFormationAttributeId attrId, float newMax)
	{
		if (AttributeSet.ContainsKey(attrId))
		{
			IAttributeData attributeData = AttributeSet[attrId];
			float value = GetValue(attrId);
			attributeData.Timestamp = GetPredictedServerStopTime();
			attributeData.Value = Math.Min(value, newMax);
			attributeData.Max = newMax;
		}
	}

	public float ClampValue(EFormationAttributeId attrId, float baseValue, float minValue, float maxValue)
	{
		float val = baseValue;
		float? num = minValue;
		float val2 = maxValue;
		if (BoundsLockerMap.ContainsKey(attrId))
		{
			foreach (IBoundsLocker value in BoundsLockerMap[attrId].Values)
			{
				if (value.LockLowerBounds)
				{
					float num2 = (float)((double)value.LowerPercent * (double)maxValue / 10000.0 + (double)value.LowerOffset);
					num = Math.Max(num ?? num2, num2);
				}
				if (value.LockUpperBounds)
				{
					float val3 = (float)((double)value.UpperPercent * (double)maxValue / 10000.0 + (double)value.UpperOffset);
					val2 = Math.Min(val2, val3);
				}
			}
		}
		val = Math.Min(val2, val);
		if (num.HasValue)
		{
			val = Math.Max(num.Value, val);
		}
		return val;
	}

	public int AddBoundsLocker(EFormationAttributeId attrId, IBoundsLocker locker, int lockerHandle)
	{
		SetValue(attrId, GetValue(attrId));
		if (!BoundsLockerMap.ContainsKey(attrId))
		{
			BoundsLockerMap[attrId] = new Dictionary<int, IBoundsLocker>();
		}
		Dictionary<int, IBoundsLocker> dictionary = BoundsLockerMap[attrId];
		if (dictionary.ContainsKey(lockerHandle))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("attrId", attrId);
			buffer[1] = ("handle", lockerHandle);
			instance.Error((ELogModule)35, (ELogAuthor)20, "重复添加队伍属性锁", (ReadOnlySpan<(string, object)>)buffer);
		}
		dictionary[lockerHandle] = locker;
		SetValue(attrId, GetValue(attrId));
		return lockerHandle;
	}

	public bool RemoveBoundsLocker(EFormationAttributeId attrId, int lockerHandle)
	{
		SetValue(attrId, GetValue(attrId));
		if (!BoundsLockerMap.ContainsKey(attrId))
		{
			return false;
		}
		if (!BoundsLockerMap[attrId].Remove(lockerHandle))
		{
			return false;
		}
		SetValue(attrId, GetValue(attrId));
		return true;
	}

	public double GetPredictedServerStopTime()
	{
		return Time.Instance.ServerCombatStopTime;
	}

	public static FormationAttributeModel GetOrCreateInstance()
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
		_Instance = new FormationAttributeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FormationAttributeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
