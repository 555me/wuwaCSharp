using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[TickController(0)]
public class FormationAttributeController : ControllerBase
{
	protected IReadOnlyList<FormationProperty>? ConfigList;

	public Dictionary<EFormationAttributeId, Dictionary<string, ISpeedModifier>> SpeedModifiers = new Dictionary<EFormationAttributeId, Dictionary<string, ISpeedModifier>>();

	public Dictionary<EFormationAttributeId, Dictionary<string, IMaxModifier>> MaxModifiers = new Dictionary<EFormationAttributeId, Dictionary<string, IMaxModifier>>();

	protected HashSet<string> PauseLocks = new HashSet<string>();

	protected readonly Dictionary<string, float> PauseRateLocks = new Dictionary<string, float>();

	private readonly Dictionary<EFormationAttributeId, BaseTagComponent.TTagSwitchedCallback> CheckTagCallbacks = new Dictionary<EFormationAttributeId, BaseTagComponent.TTagSwitchedCallback>();

	private readonly Dictionary<EFormationAttributeId, float> AttributeCache = new Dictionary<EFormationAttributeId, float>();

	private readonly Dictionary<EFormationAttributeId, HashSet<TValueListener>> ValueListeners = new Dictionary<EFormationAttributeId, HashSet<TValueListener>>();

	private readonly Dictionary<EFormationAttributeId, List<IThresholdListenerInfo>> ThresholdListeners = new Dictionary<EFormationAttributeId, List<IThresholdListenerInfo>>();

	private readonly Dictionary<EFormationAttributeId, HashSet<TValueListener>> MaxListeners = new Dictionary<EFormationAttributeId, HashSet<TValueListener>>();

	private static FormationAttributeController? _Instance;

	public FormationAttributeModel? Model => FormationAttributeModel.Instance;

	public static FormationAttributeController Instance => _Instance;

	protected override bool OnInit()
	{
		ConfigList = ConfigFormationPropertyAll.GetConfigList(true);
		Net.Instance.Register((ENotifyMessageId)15813, (Action<IMessage, CallbackStatus>)FormationAttrNotify);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigList == null)
		{
			return;
		}
		foreach (FormationProperty config in ConfigList)
		{
			FormationProperty current = config;
			RefreshValue((EFormationAttributeId)current.Id);
		}
	}

	protected override bool OnClear()
	{
		ClearListeners();
		PauseLocks.Clear();
		PauseRateLocks.Clear();
		Net.Instance.UnRegister((ENotifyMessageId)15813);
		return true;
	}

	public void FormationAttrNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FormationAttrNotify val = (FormationAttrNotify)msg;
		long curTime = val.CurTime;
		foreach (FormationAttr formationAttr in val.FormationAttrs)
		{
			int attrId = formationAttr.AttrId;
			float max = Model.GetMax((EFormationAttributeId)formationAttr.AttrId);
			int maxValue = formationAttr.MaxValue;
			int baseMaxValue = formationAttr.BaseMaxValue;
			float value = formationAttr.CurrentValue;
			float speed = formationAttr.Ratio;
			if (HasAuthority((EFormationAttributeId)attrId))
			{
				value = GetValue((EFormationAttributeId)attrId);
				speed = GetSpeed((EFormationAttributeId)attrId);
			}
			Model.SetData((EFormationAttributeId)attrId, maxValue, baseMaxValue, value, speed, curTime);
			OnSetMax((EFormationAttributeId)attrId, maxValue, max);
		}
	}

	protected void OnFormationAttrChanged(EFormationAttributeId attrId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		IAttributeData attributeData = Model?.GetData(attrId);
		if (attributeData != null)
		{
			FormationAttrRequest val = new FormationAttrRequest();
			FormationAttr val2 = new FormationAttr();
			val.FormationAttrs.Add(val2);
			val.CurTime = (long)attributeData.Timestamp;
			val2.AttrId = (int)attrId;
			val2.CurrentValue = (int)attributeData.Value;
			val2.MaxValue = (int)attributeData.Max;
			val2.BaseMaxValue = (int)attributeData.BaseMax;
			val2.Ratio = (int)attributeData.Speed;
			Net.Instance.Call((ERequestMessageId)28614, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		}
	}

	public void SetValue(EFormationAttributeId attrId, float value)
	{
		if (HasAuthority(attrId))
		{
			float value2 = GetValue(attrId);
			Model.SetValue(attrId, value);
			RefreshValue(attrId);
			if (GetValue(attrId) != value2)
			{
				OnFormationAttrChanged(attrId);
			}
		}
	}

	public void AddValue(EFormationAttributeId attrId, float value)
	{
		if (HasAuthority(attrId))
		{
			SetValue(attrId, Model.GetValue(attrId) + value);
		}
	}

	public float GetValue(EFormationAttributeId attrId)
	{
		if (AttributeCache.ContainsKey(attrId))
		{
			return AttributeCache[attrId];
		}
		return Model.GetValue(attrId);
	}

	public float GetMax(EFormationAttributeId attrId)
	{
		return Model.GetMax(attrId);
	}

	public void AddMaxModifier(string key, EFormationAttributeId attrId, float percent, float offset)
	{
		if (!MaxModifiers.ContainsKey(attrId))
		{
			MaxModifiers[attrId] = new Dictionary<string, IMaxModifier>();
		}
		MaxModifiers[attrId][key] = new MaxModifier
		{
			Percent = percent,
			Offset = offset
		};
		RefreshMax(attrId);
	}

	public void RemoveMaxModifier(string key, EFormationAttributeId attrId)
	{
		if (MaxModifiers.ContainsKey(attrId))
		{
			Dictionary<string, IMaxModifier> dictionary = MaxModifiers[attrId];
			dictionary.Remove(key);
			if (dictionary.Count == 0)
			{
				MaxModifiers.Remove(attrId);
			}
			RefreshMax(attrId);
		}
	}

	public float GetBaseMax(EFormationAttributeId attrId)
	{
		return Model.GetBaseMax(attrId);
	}

	public float GetSpeed(EFormationAttributeId attrId)
	{
		return Model.GetSpeed(attrId);
	}

	public float GetRatio(EFormationAttributeId attrId)
	{
		return GetValue(attrId) / GetMax(attrId) * 10000f;
	}

	public void AddSpeedModifier(string key, EFormationAttributeId attrId, EModifierType type, float value, int priority = 100)
	{
		if (!SpeedModifiers.ContainsKey(attrId))
		{
			SpeedModifiers[attrId] = new Dictionary<string, ISpeedModifier>();
		}
		SpeedModifiers[attrId][key] = new SpeedModifier
		{
			Type = type,
			Value = value,
			Priority = priority
		};
		RefreshSpeed(attrId);
	}

	public void RemoveSpeedModifier(string key, EFormationAttributeId attrId)
	{
		if (SpeedModifiers.ContainsKey(attrId))
		{
			Dictionary<string, ISpeedModifier> dictionary = SpeedModifiers[attrId];
			dictionary.Remove(key);
			if (dictionary.Count == 0)
			{
				SpeedModifiers.Remove(attrId);
			}
			RefreshSpeed(attrId);
		}
	}

	public int AddBoundsLocker(EFormationAttributeId attrId, IBoundsLocker locker, int lockerHandle)
	{
		return Model?.AddBoundsLocker(attrId, locker, lockerHandle) ?? (-1);
	}

	public bool RemoveBoundsLocker(EFormationAttributeId attrId, int lockerHandle)
	{
		return Model?.RemoveBoundsLocker(attrId, lockerHandle) ?? false;
	}

	public void AddPauseLock(string key, float timeScale = 0f)
	{
		if (timeScale <= 0f)
		{
			PauseLocks.Add(key);
			PauseRateLocks.Remove(key);
		}
		else
		{
			PauseLocks.Remove(key);
			PauseRateLocks[key] = MathUtils.Instance.Clamp(timeScale, 0f, 1f);
		}
		RefreshAllSpeed();
	}

	public void RemovePauseLock(string key)
	{
		PauseLocks.Remove(key);
		PauseRateLocks.Remove(key);
		RefreshAllSpeed();
	}

	public bool IsPaused()
	{
		return PauseLocks.Count > 0;
	}

	public float GetPauseRate()
	{
		float num = 1f;
		foreach (float value in PauseRateLocks.Values)
		{
			num = Math.Min(num, value);
		}
		return num;
	}

	private bool HasAuthority(EFormationAttributeId attrId)
	{
		if (attrId != EFormationAttributeId.Strength && attrId != EFormationAttributeId.MigrationStrength && attrId != EFormationAttributeId.MotorcycleStrength && attrId != EFormationAttributeId.MotorcycleSoarStrength)
		{
			return attrId == EFormationAttributeId.LevelQuickHackRam;
		}
		return true;
	}

	private BaseTagComponent.TTagSwitchedCallback GetCheckTagCallback(EFormationAttributeId attrId)
	{
		if (!CheckTagCallbacks.ContainsKey(attrId))
		{
			CheckTagCallbacks[attrId] = (int _, bool _) =>
			{
				EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
				object obj;
				if (getCurrentEntity == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = getCurrentEntity.Entity;
					obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseTagComponent>() : null);
				}
				BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
				IFormationAttributeConfig config = Model.GetConfig(attrId);
				if (config != null && baseTagComponent != null)
				{
					if (baseTagComponent.HasAnyTag(config.ForbidIncreaseTags))
					{
						AddSpeedModifier("TagForbidIncrease", attrId, EModifierType.IncreaseModify, float.NegativeInfinity);
					}
					else
					{
						RemoveSpeedModifier("TagForbidIncrease", attrId);
					}
					if (baseTagComponent.HasAnyTag(config.ForbidDecreaseTags))
					{
						AddSpeedModifier("TagForbidDecrease", attrId, EModifierType.DecreaseModify, float.NegativeInfinity);
					}
					else
					{
						RemoveSpeedModifier("TagForbidDecrease", attrId);
					}
				}
			};
		}
		return CheckTagCallbacks[attrId];
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigList == null)
		{
			return;
		}
		foreach (FormationProperty config2 in ConfigList)
		{
			FormationProperty current = config2;
			EFormationAttributeId id = (EFormationAttributeId)current.Id;
			WorldEntity? entity = newEntityHandle.Entity;
			BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseTagComponent>() : null);
			if (baseTagComponent != null)
			{
				IFormationAttributeConfig config = Model.GetConfig(id);
				BaseTagComponent.TTagSwitchedCallback checkTagCallback = GetCheckTagCallback(id);
				int?[] array = config?.ForbidIncreaseTags;
				if (array != null)
				{
					int?[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						int? num = array2[i];
						if (num.HasValue && num.Value != 0 && !baseTagComponent.HasTagAddOrRemoveListener(num.Value, checkTagCallback))
						{
							baseTagComponent.AddTagAddOrRemoveListener(num.Value, checkTagCallback);
						}
					}
				}
				int?[] array3 = config?.ForbidDecreaseTags;
				if (array3 != null)
				{
					int?[] array2 = array3;
					for (int i = 0; i < array2.Length; i++)
					{
						int? num2 = array2[i];
						if (num2.HasValue && num2.Value != 0 && !baseTagComponent.HasTagAddOrRemoveListener(num2.Value, checkTagCallback))
						{
							baseTagComponent.AddTagAddOrRemoveListener(num2.Value, checkTagCallback);
						}
					}
				}
			}
			GetCheckTagCallback(id)(0, tagExist: false);
		}
	}

	protected void OnSetMax(EFormationAttributeId attrId, float newMax, float oldMax)
	{
		if (newMax == oldMax || !MaxListeners.ContainsKey(attrId))
		{
			return;
		}
		foreach (TValueListener item in MaxListeners[attrId])
		{
			item(attrId, newMax, oldMax);
		}
	}

	protected void RefreshAllSpeed()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigList == null)
		{
			return;
		}
		foreach (FormationProperty config in ConfigList)
		{
			FormationProperty current = config;
			RefreshSpeed((EFormationAttributeId)current.Id);
		}
	}

	protected void RefreshSpeed(EFormationAttributeId attrId)
	{
		Dictionary<string, ISpeedModifier> dictionary = (SpeedModifiers.ContainsKey(attrId) ? SpeedModifiers[attrId] : null);
		float num = Model.GetBaseRate(attrId);
		float num2 = num;
		float speed = Model.GetSpeed(attrId);
		if (IsPaused())
		{
			num2 = 0f;
		}
		else if (dictionary != null)
		{
			float num3 = 0f;
			float num4 = 0f;
			int num5 = 0;
			foreach (ISpeedModifier value in dictionary.Values)
			{
				switch (value.Type)
				{
				case EModifierType.Override:
					if (value.Priority >= num5)
					{
						num5 = value.Priority;
						num = value.Value;
					}
					break;
				case EModifierType.IncreaseModify:
					num3 += value.Value;
					break;
				case EModifierType.DecreaseModify:
					num4 += value.Value;
					break;
				}
			}
			float num6 = Math.Max(1f + ((num > 0f) ? num3 : num4) * 0.0001f, 0f);
			num2 = num * num6;
		}
		if (!IsPaused())
		{
			num2 *= GetPauseRate();
		}
		if (num2 != speed)
		{
			Model.SetSpeed(attrId, num2);
			OnFormationAttrChanged(attrId);
		}
	}

	protected void RefreshMax(EFormationAttributeId attrId)
	{
		Dictionary<string, IMaxModifier> dictionary = (MaxModifiers.ContainsKey(attrId) ? MaxModifiers[attrId] : null);
		float baseMax = Model.GetBaseMax(attrId);
		float num = baseMax;
		float max = Model.GetMax(attrId);
		if (dictionary != null)
		{
			float num2 = 0f;
			float num3 = 0f;
			foreach (IMaxModifier value in dictionary.Values)
			{
				num2 += value.Offset;
				num3 += value.Percent;
			}
			num = baseMax + num2 + baseMax * num3 * 0.0001f;
		}
		if (max != num)
		{
			Model.SetMax(attrId, num);
			RefreshValue(attrId);
			OnSetMax(attrId, num, max);
			OnFormationAttrChanged(attrId);
		}
	}

	private void RefreshValue(EFormationAttributeId attrId)
	{
		float value = Model.GetValue(attrId);
		float num = (AttributeCache.ContainsKey(attrId) ? AttributeCache[attrId] : value);
		if (!AttributeCache.ContainsKey(attrId))
		{
			AttributeCache[attrId] = value;
			num = value;
		}
		if (value == num)
		{
			return;
		}
		AttributeCache[attrId] = value;
		if (ValueListeners.ContainsKey(attrId))
		{
			HashSet<TValueListener> hashSet = ValueListeners[attrId];
			TValueListener[] array = new TValueListener[hashSet.Count];
			hashSet.CopyTo(array);
			TValueListener[] array2 = array;
			foreach (TValueListener tValueListener in array2)
			{
				if (hashSet.Contains(tValueListener))
				{
					try
					{
						tValueListener(attrId, value, num);
					}
					catch (Exception ex)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("attrId", attrId);
						buffer[1] = ("newValue", value);
						buffer[2] = ("oldValue", num);
						instance.ErrorWithStack((ELogModule)10, (ELogAuthor)20, "队伍属性回调异常", ex, (ReadOnlySpan<(string, object)>)buffer);
					}
				}
			}
		}
		if (!ThresholdListeners.ContainsKey(attrId))
		{
			return;
		}
		List<IThresholdListenerInfo> list = ThresholdListeners[attrId];
		float ratio = GetRatio(attrId);
		IThresholdListenerInfo[] array3 = new IThresholdListenerInfo[list.Count];
		list.CopyTo(array3);
		IThresholdListenerInfo[] array4 = array3;
		foreach (IThresholdListenerInfo thresholdListenerInfo in array4)
		{
			if (!list.Contains(thresholdListenerInfo))
			{
				continue;
			}
			bool flag = ratio >= thresholdListenerInfo.Min && ratio <= thresholdListenerInfo.Max;
			if (flag != thresholdListenerInfo.InInterval)
			{
				thresholdListenerInfo.InInterval = flag;
				try
				{
					thresholdListenerInfo.Func(attrId, flag, ratio);
				}
				catch (Exception ex2)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("attrId", attrId);
					buffer2[1] = ("inInterval", flag);
					buffer2[2] = ("ratio", ratio);
					instance2.ErrorWithStack((ELogModule)10, (ELogAuthor)20, "队伍属性回调异常", ex2, (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
		}
	}

	private void ClearListeners()
	{
		ValueListeners.Clear();
		ThresholdListeners.Clear();
		MaxListeners.Clear();
	}

	public void AddValueListener(EFormationAttributeId attrId, TValueListener listener, string? profileLabel = null)
	{
		if (!ValueListeners.ContainsKey(attrId))
		{
			ValueListeners[attrId] = new HashSet<TValueListener>();
		}
		ValueListeners[attrId].Add(listener);
	}

	public void RemoveValueListener(EFormationAttributeId attrId, TValueListener listener)
	{
		if (ValueListeners.ContainsKey(attrId))
		{
			HashSet<TValueListener> hashSet = ValueListeners[attrId];
			hashSet.Remove(listener);
			if (hashSet.Count == 0)
			{
				ValueListeners.Remove(attrId);
			}
		}
	}

	public void AddThresholdListener(EFormationAttributeId attrId, TThresholdListener listener, float maxLimit, float minLimit, string? profileLabel = null)
	{
		if (maxLimit < minLimit)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("attrId", attrId);
			buffer[1] = ("区间上限", maxLimit);
			buffer[2] = ("区间下限", minLimit);
			instance.Error((ELogModule)45, (ELogAuthor)20, "尝试添加的阈值监听器上限小于下限", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!ThresholdListeners.ContainsKey(attrId))
		{
			ThresholdListeners[attrId] = new List<IThresholdListenerInfo>();
		}
		List<IThresholdListenerInfo> list = ThresholdListeners[attrId];
		bool flag = false;
		foreach (IThresholdListenerInfo item in list)
		{
			if (item.Func == listener)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			float ratio = GetRatio(attrId);
			bool inInterval = ratio >= minLimit && ratio <= maxLimit;
			list.Add(new ThresholdListenerInfo
			{
				Func = listener,
				Max = maxLimit,
				Min = minLimit,
				InInterval = inInterval
			});
		}
	}

	public void RemoveThresholdListener(EFormationAttributeId attrId, TThresholdListener listener)
	{
		if (ThresholdListeners.ContainsKey(attrId))
		{
			List<IThresholdListenerInfo> list = ThresholdListeners[attrId];
			int num = list.FindIndex((IThresholdListenerInfo info) => info.Func == listener);
			if (num >= 0)
			{
				list.RemoveAt(num);
			}
		}
	}

	public void AddMaxListener(EFormationAttributeId attrId, TValueListener listener, string? profileLabel = null)
	{
		if (!MaxListeners.ContainsKey(attrId))
		{
			MaxListeners[attrId] = new HashSet<TValueListener>();
		}
		MaxListeners[attrId].Add(listener);
	}

	public void RemoveMaxListener(EFormationAttributeId attrId, TValueListener listener)
	{
		if (MaxListeners.ContainsKey(attrId))
		{
			MaxListeners[attrId].Remove(listener);
		}
	}

	public static FormationAttributeController GetOrCreateInstance()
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
		_Instance = new FormationAttributeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FormationAttributeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
