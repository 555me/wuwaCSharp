using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public abstract class CameraControllerBase : ICameraControllerBase
{
	[StaticVariableRuleIgnore]
	private static readonly Stat UpdateCustomEnableConditionStat = Stat.Create("UpdateCustomEnableConditionStat", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnEnableStat = Stat.Create("OnEnableStat", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat OnDisableStat = Stat.Create("OnDisableStat", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat UpdateInternalStat = Stat.Create("UpdateInternalStat", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat UpdateDeactivateInternalStat = Stat.Create("UpdateDeactivateInternalStat", "", "");

	public readonly FightCameraLogicComponent Camera;

	private bool IsActivateInternal = true;

	private readonly HashSet<object> BlockSet = new HashSet<object>();

	private readonly Dictionary<int, float> DefaultConfigs = new Dictionary<int, float>();

	private readonly Dictionary<int, string> ConfigMap = new Dictionary<int, string>();

	private readonly Dictionary<int, CurveBase> DefaultCurveConfigs = new Dictionary<int, CurveBase>();

	private readonly Dictionary<int, string> CurveConfigMap = new Dictionary<int, string>();

	private readonly HashSet<string> DebugValueSet = new HashSet<string>();

	private readonly Dictionary<int, int> PairConfigKeySet = new Dictionary<int, int>();

	private readonly List<(int, int)> PairKeyArray = new List<(int, int)>();

	private readonly HashSet<int> NeedValueCheckPairKeySet = new HashSet<int>();

	protected CameraModelInstance? CameraModel => Camera.CameraModel;

	public virtual bool IsActivate
	{
		get
		{
			if (IsActivateInternal)
			{
				return BlockSet.Count == 0;
			}
			return false;
		}
	}

	protected CameraControllerBase(FightCameraLogicComponent camera)
	{
		Camera = camera;
		OnInit();
	}

	protected void SetConfigMap(Enum key, string value)
	{
		int key2 = Convert.ToInt32(key);
		if (ConfigMap.ContainsKey(key2))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)6, "重复注册了Key", new ReadOnlySpan<(string, object)>(("Key", (object)key)));
		}
		if (DebugValueSet.Contains(value))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)6, "重复注册了Value", new ReadOnlySpan<(string, object)>(("value", (object)value)));
		}
		ConfigMap[key2] = value;
		DebugValueSet.Add(value);
	}

	protected void SetCurveConfigMap(Enum key, string value)
	{
		int key2 = Convert.ToInt32(key);
		if (CurveConfigMap.ContainsKey(key2))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)6, "重复注册了Key", new ReadOnlySpan<(string, object)>(("Key", (object)key)));
		}
		if (DebugValueSet.Contains(value))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)6, "重复注册了Value", new ReadOnlySpan<(string, object)>(("value", (object)value)));
		}
		CurveConfigMap[key2] = value;
		DebugValueSet.Add(value);
	}

	private void SetConfigValue(string k, double value)
	{
		SetMember(k, value);
	}

	private void SetCurveConfigValue(string k, CurveBase value)
	{
		SetMember(k, value);
	}

	public void SetDefaultConfigs<TEnum>(TMap<TEnumAsByte<TEnum>, float> config, TMap<TEnumAsByte<TEnum>, SBaseCurve> curveConfig) where TEnum : struct, Enum
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<TEnumAsByte<TEnum>, float> enumerator = config.GetEnumerator();
		TEnumAsByte<TEnum> key;
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Deconstruct(out key, out var value);
				TEnumAsByte<TEnum> val = key;
				float value2 = value;
				DefaultConfigs[Convert.ToInt32(TEnumAsByte<TEnum>.op_Implicit(val))] = value2;
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		Enumerator<TEnumAsByte<TEnum>, SBaseCurve> enumerator2 = curveConfig.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				enumerator2.Current.Deconstruct(out key, out var value3);
				TEnumAsByte<TEnum> val2 = key;
				SBaseCurve curveStruct = value3;
				DefaultCurveConfigs[Convert.ToInt32(TEnumAsByte<TEnum>.op_Implicit(val2))] = CurveUtils.CreateCurveByStruct(curveStruct);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public virtual void SetConfigsCore(Dictionary<int, float> config, Dictionary<int, CurveBase> curveConfig)
	{
		int key;
		foreach (KeyValuePair<int, float> item in config)
		{
			item.Deconstruct(out key, out var value);
			int key2 = key;
			float num = value;
			if (ConfigMap.TryGetValue(key2, out string value2))
			{
				SetConfigValue(value2, num);
			}
		}
		string value3;
		object value4;
		foreach (KeyValuePair<int, string> item2 in ConfigMap)
		{
			item2.Deconstruct(out key, out value3);
			int num2 = key;
			string text = value3;
			if (!TryGetMember(text, out value4))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CameraType", GetType().Name);
				buffer[1] = ("key", num2);
				buffer[2] = ("value", text);
				instance.Error((ELogModule)28, (ELogAuthor)6, "CameraController缺少配置", (ReadOnlySpan<(string, object)>)buffer);
				SetConfigValue(text, 1.0);
			}
		}
		foreach (KeyValuePair<int, CurveBase> item3 in curveConfig)
		{
			item3.Deconstruct(out key, out var value5);
			int key3 = key;
			CurveBase value6 = value5;
			if (CurveConfigMap.TryGetValue(key3, out string value7))
			{
				SetCurveConfigValue(value7, value6);
			}
		}
		foreach (KeyValuePair<int, string> item4 in CurveConfigMap)
		{
			item4.Deconstruct(out key, out value3);
			int num3 = key;
			string text2 = value3;
			if (!TryGetMember(text2, out value4))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("CameraType", GetType().Name);
				buffer2[1] = ("key", num3);
				buffer2[2] = ("value", text2);
				instance2.Error((ELogModule)28, (ELogAuthor)6, "CameraController缺少曲线配置", (ReadOnlySpan<(string, object)>)buffer2);
				SetCurveConfigValue(text2, CurveUtils.CreateCurve(ECurveType.Linear));
			}
		}
		PostProcessConfig(config, curveConfig);
	}

	public void ResetDefaultConfig()
	{
		SetConfigsCore(DefaultConfigs, DefaultCurveConfigs);
	}

	public virtual void OnStart()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	public virtual void OnEnd()
	{
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected virtual bool UpdateCustomEnableCondition()
	{
		return true;
	}

	protected virtual void UpdateInternal(float deltaTime)
	{
	}

	protected virtual void UpdateDeactivateInternal(float deltaTime)
	{
	}

	protected virtual void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
	}

	public abstract string Name();

	public void Lock(object control)
	{
		bool isActivate = IsActivate;
		BlockSet.Add(control);
		if (!IsActivate & isActivate)
		{
			OnDisable();
		}
	}

	public void Unlock(object control)
	{
		bool isActivate = IsActivate;
		BlockSet.Remove(control);
		if (IsActivate && !isActivate)
		{
			OnEnable();
		}
	}

	public void Update(float deltaTime)
	{
		bool isActivate = IsActivate;
		IsActivateInternal = UpdateCustomEnableCondition();
		if (IsActivate != isActivate)
		{
			if (IsActivate)
			{
				OnEnable();
			}
			else
			{
				OnDisable();
			}
		}
		if (IsActivate)
		{
			UpdateInternal(deltaTime);
		}
		else
		{
			UpdateDeactivateInternal(deltaTime);
		}
	}

	public void ShowBlockSetInfo(string controllerName)
	{
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[ShowCameraBlockSet]", new ReadOnlySpan<(string, object)>(("controllerName", (object)controllerName)));
		foreach (object item in BlockSet)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("elementName", item.GetType().Name);
			buffer[1] = ("controllerName", controllerName);
			instance.Info((ELogModule)28, (ELogAuthor)58, "[ShowCameraBlockSet]", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public virtual string GetConfigMapValue(Enum key)
	{
		return GetConfigMapValue(Convert.ToInt32(key));
	}

	public virtual string GetConfigMapValue(int key)
	{
		return ConfigMap.GetValueOrDefault(key, "");
	}

	public bool GetPairConfigKey<TKey>(TKey key, out TKey pairKey) where TKey : Enum
	{
		if (PairConfigKeySet.TryGetValue(Convert.ToInt32(key), out var value))
		{
			pairKey = (TKey)Enum.ToObject(typeof(TKey), value);
			return true;
		}
		pairKey = default;
		return false;
	}

	public bool GetPairConfigKey(int key, out int pairKey)
	{
		if (PairConfigKeySet.TryGetValue(key, out var value))
		{
			pairKey = value;
			return true;
		}
		pairKey = 0;
		return false;
	}

	public virtual float GetConfigValue(string key)
	{
		if (!TryGetMember(key, out var value) || value == null)
		{
			return 0f;
		}
		object obj = value;
		if (!(obj is float result))
		{
			if (!(obj is double num))
			{
				if (!(obj is int num2))
				{
					if (obj is long num3)
					{
						return num3;
					}
					if (value is IConvertible value2)
					{
						return Convert.ToSingle(value2);
					}
					return 0f;
				}
				return num2;
			}
			return (float)num;
		}
		return result;
	}

	public virtual void PostProcessConfig(Dictionary<int, float> config, Dictionary<int, CurveBase> curveConfig)
	{
		foreach (var item3 in PairKeyArray)
		{
			int item = item3.Item1;
			int item2 = item3.Item2;
			bool flag = config.ContainsKey(item);
			bool flag2 = config.ContainsKey(item2);
			if (flag && !flag2)
			{
				SetValueFromDefaultConfig(item2);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CameraType", GetType().Name);
				buffer[1] = ("missingKey", GetConfigMapValue(item2));
				buffer[2] = ("defaultValue", GetConfigValue(GetConfigMapValue(item2)));
				instance.Warn((ELogModule)28, (ELogAuthor)104, "相机上下限缺少配对项，已使用默认值自动补齐", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (!flag & flag2)
			{
				SetValueFromDefaultConfig(item);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("CameraType", GetType().Name);
				buffer2[1] = ("missingKey", GetConfigMapValue(item));
				buffer2[2] = ("defaultValue", GetConfigValue(GetConfigMapValue(item)));
				instance2.Warn((ELogModule)28, (ELogAuthor)104, "相机上下限缺少配对项，已使用默认值自动补齐", (ReadOnlySpan<(string, object)>)buffer2);
			}
			if (NeedValueCheckPairKeySet.Contains(item))
			{
				float configValue = GetConfigValue(GetConfigMapValue(item));
				float configValue2 = GetConfigValue(GetConfigMapValue(item2));
				if (configValue > configValue2 && (flag | flag2))
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
					buffer3[0] = ("CameraType", GetType().Name);
					buffer3[1] = ("key1", GetConfigMapValue(item));
					buffer3[2] = ("key2", GetConfigMapValue(item2));
					buffer3[3] = ("value1", configValue);
					buffer3[4] = ("value2", configValue2);
					instance3.Warn((ELogModule)28, (ELogAuthor)104, "相机配置值下限大于上限，检查配置是否有误(通常为第一个报错的配置项有误)", (ReadOnlySpan<(string, object)>)buffer3);
				}
			}
		}
	}

	public void RegisterPairConfigKey(Enum key1, Enum key2, bool needCheckValue = true)
	{
		int num = Convert.ToInt32(key1);
		int num2 = Convert.ToInt32(key2);
		if (!PairConfigKeySet.ContainsKey(num) && !PairConfigKeySet.ContainsKey(num2))
		{
			PairKeyArray.Add((num, num2));
		}
		PairConfigKeySet.TryAdd(num, num2);
		PairConfigKeySet.TryAdd(num2, num);
		if (needCheckValue)
		{
			NeedValueCheckPairKeySet.Add(num);
		}
	}

	public void SetValueFromDefaultConfig(Enum key)
	{
		SetValueFromDefaultConfig(Convert.ToInt32(key));
	}

	public void SetValueFromDefaultConfig(int intKey)
	{
		if (DefaultConfigs.TryGetValue(intKey, out var value))
		{
			string configMapValue = GetConfigMapValue(intKey);
			if (TryGetMember(configMapValue, out var _))
			{
				SetMember(configMapValue, value);
			}
		}
	}

	public virtual bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "Camera":
			value = Camera;
			return true;
		case "IsActivateInternal":
			value = IsActivateInternal;
			return true;
		case "BlockSet":
			value = BlockSet;
			return true;
		case "CameraModel":
			value = CameraModel;
			return true;
		case "DefaultConfigs":
			value = DefaultConfigs;
			return true;
		case "ConfigMap":
			value = ConfigMap;
			return true;
		case "DefaultCurveConfigs":
			value = DefaultCurveConfigs;
			return true;
		case "CurveConfigMap":
			value = CurveConfigMap;
			return true;
		case "DebugValueSet":
			value = DebugValueSet;
			return true;
		case "PairConfigKeySet":
			value = PairConfigKeySet;
			return true;
		case "PairKeyArray":
			value = PairKeyArray;
			return true;
		case "NeedValueCheckPairKeySet":
			value = NeedValueCheckPairKeySet;
			return true;
		case "IsActivate":
			value = IsActivate;
			return true;
		default:
			value = null;
			return false;
		}
	}

	public virtual void SetMember(string key, object value)
	{
		if (key == "IsActivateInternal")
		{
			IsActivateInternal = (bool)value;
			return;
		}
		throw new KeyNotFoundException("设置CameraControllerBase成员属性失败" + key + ")");
	}

	public virtual IEnumerable<(string, object)> MemberIter()
	{
		yield return ("Camera", Camera);
		yield return ("IsActivateInternal", IsActivateInternal);
		yield return ("BlockSet", BlockSet);
		yield return ("CameraModel", CameraModel);
		yield return ("DefaultConfigs", DefaultConfigs);
		yield return ("ConfigMap", ConfigMap);
		yield return ("DefaultCurveConfigs", DefaultCurveConfigs);
		yield return ("CurveConfigMap", CurveConfigMap);
		yield return ("DebugValueSet", DebugValueSet);
		yield return ("PairConfigKeySet", PairConfigKeySet);
		yield return ("PairKeyArray", PairKeyArray);
		yield return ("NeedValueCheckPairKeySet", NeedValueCheckPairKeySet);
		yield return ("IsActivate", IsActivate);
	}
}
