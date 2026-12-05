using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class AttributeConvert(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private EAttributeType ListenAttrId;

	private EAttributeType ListenAttrMaxId;

	private EAttributeType TargetAttrId;

	private bool IsPerTenThousand;

	private EAttributeConvertListenType ListenType = EAttributeConvertListenType.All;

	private bool ListenAbsoluteValue;

	private float Rate;

	private float Offset;

	private readonly Dictionary<Entity, Action<EAttributeType, float, float>> EntityListenerMap = new Dictionary<Entity, Action<EAttributeType, float, float>>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		float[] extraEffectGrowParameters = parameters.ExtraEffectGrowParameters1;
		float[] extraEffectGrowParameters2 = parameters.ExtraEffectGrowParameters2;
		int level = Level;
		ListenAttrId = (EAttributeType)int.Parse(extraEffectParameters_[0]);
		TargetAttrId = (EAttributeType)int.Parse(extraEffectParameters_[1]);
		IsPerTenThousand = int.Parse(extraEffectParameters_[2]) == 1;
		if (IsPerTenThousand)
		{
			if (CharacterAttributeTypes.attributeIdsWithMax.TryGetValue(ListenAttrId, out var value))
			{
				ListenAttrMaxId = value;
			}
			else
			{
				CombatLog instance = CombatLog.Instance;
				Entity? ownerEntity = OwnerEntity;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("handle", ActiveHandleId);
				buffer[1] = ("buff Id", BuffId);
				buffer[2] = ("instigator id", InstigatorEntityId);
				buffer[3] = ("属性Id", ListenAttrId);
				instance.Error(CombatLog.EDebugModule.Buff, ownerEntity, "属性转换额外效果监听属性为万分比时，监听属性没有对应的最大值属性", buffer);
			}
		}
		int result = 0;
		if (extraEffectParameters_.Length > 3)
		{
			int.TryParse(extraEffectParameters_[3], out result);
		}
		ListenType = (EAttributeConvertListenType)result;
		int result2 = 0;
		if (extraEffectParameters_.Length > 4)
		{
			int.TryParse(extraEffectParameters_[4], out result2);
		}
		ListenAbsoluteValue = result2 == 1;
		Rate = AbilityUtils.GetLevelValue(extraEffectGrowParameters, level, -1f) * 0.0001f;
		Offset = AbilityUtils.GetLevelValue(extraEffectGrowParameters2, level, -1f);
	}

	public override void OnCreated()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (IsPerTenThousand && (int)ListenAttrMaxId == 0)
		{
			return;
		}
		BaseBuffComponent baseBuffComponent = ExactOwnerEntity.CheckGetComponent<BaseBuffComponent>();
		foreach (BaseAttributeComponent item in baseBuffComponent?.GetTargetComponents<BaseAttributeComponent>(EComponent.BaseAttributeComponent) ?? new List<BaseAttributeComponent>())
		{
			Entity entity = ((EntityComponent)item).Entity;
			Action<EAttributeType, float, float> action = (EAttributeType attributeId, float newValue, float oldValue) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				OnAttributeChanged(entity, attributeId, newValue, oldValue);
			};
			item.AddListener(ListenAttrId, action, "ExtraEffectAttributeEvent");
			EntityListenerMap[entity] = action;
		}
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		BaseBuffComponent baseBuffComponent = ExactOwnerEntity.CheckGetComponent<BaseBuffComponent>();
		foreach (BaseAttributeComponent item in baseBuffComponent?.GetTargetComponents<BaseAttributeComponent>(EComponent.BaseAttributeComponent) ?? new List<BaseAttributeComponent>())
		{
			Entity entity = ((EntityComponent)item).Entity;
			if (EntityListenerMap.TryGetValue(entity, out Action<EAttributeType, float, float> value))
			{
				item.RemoveListener(ListenAttrId, value);
				EntityListenerMap.Remove(entity);
			}
		}
		if (EntityListenerMap.Count > 0)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Buff, (baseBuffComponent != null) ? ((EntityComponent)baseBuffComponent).Entity : null, "额外效果AttributeConvert有遗留的监听未释放", default(ReadOnlySpan<(string, object)>));
			foreach (KeyValuePair<Entity, Action<EAttributeType, float, float>> item2 in EntityListenerMap)
			{
				Entity key = item2.Key;
				Action<EAttributeType, float, float> value2 = item2.Value;
				key.CheckGetComponent<BaseAttributeComponent>()?.RemoveListener(ListenAttrId, value2);
			}
		}
		EntityListenerMap.Clear();
		if (baseBuffComponent != null && baseBuffComponent.IsTeamBuffComponent())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (parameters.Length >= 2)
		{
			object obj = parameters[0];
			Entity val = (Entity)((obj is Entity) ? obj : null);
			if (val != null)
			{
				object obj2 = parameters[1];
				float num4;
				if (!(obj2 is float num))
				{
					if (!(obj2 is double num2))
					{
						if (!(obj2 is int num3))
						{
							return null;
						}
						num4 = num3;
					}
					else
					{
						num4 = (float)num2;
					}
				}
				else
				{
					num4 = num;
				}
				BaseAttributeComponent component = val.GetComponent<BaseAttributeComponent>();
				if (component == null)
				{
					CombatLog instance = CombatLog.Instance;
					Entity? ownerEntity = OwnerEntity;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("handle", ActiveHandleId);
					buffer[1] = ("buff Id", BuffId);
					instance.Error(CombatLog.EDebugModule.Buff, ownerEntity, "属性转换额外效果没有找到属性组件", buffer);
					return null;
				}
				float num5 = (ListenAbsoluteValue ? Math.Abs(num4) : num4);
				if (IsPerTenThousand)
				{
					num5 = num5 / component.GetCurrentValue(ListenAttrMaxId) * 10000f;
				}
				float value = Rate * num5 + Offset;
				component.AddBaseValue(TargetAttrId, value);
				return null;
			}
		}
		return null;
	}

	private void OnAttributeChanged(Entity entity, EAttributeType attributeId, float newValue, float oldValue)
	{
		if (OwnerBuffComponent == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity? ownerEntity = OwnerEntity;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("handle", ActiveHandleId);
			buffer[1] = ("buff Id", BuffId);
			instance.Error(CombatLog.EDebugModule.Buff, ownerEntity, "属性转换额外效果没有找到buff组件", buffer);
		}
		else
		{
			float num = newValue - oldValue;
			if ((ListenType != EAttributeConvertListenType.IncreaseOnly || !(num <= 0f)) && (ListenType != EAttributeConvertListenType.DecreaseOnly || !(num >= 0f)))
			{
				TryExecute(new Partial_RequirementPayload(), OwnerBuffComponent, entity, num);
			}
		}
	}

	private void OnChangeTeam()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (KeyValuePair<Entity, Action<EAttributeType, float, float>> item in EntityListenerMap)
		{
			list.Add(((ObjectBase)item.Key).Id);
		}
		foreach (int newOrRemoveTeamEntityId in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(list))
		{
			CharacterModel instance = CharacterModel.Instance;
			object obj;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				EntityHandle? handle = instance.GetHandle(newOrRemoveTeamEntityId);
				if (handle == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = handle.Entity;
					obj = ((entity != null) ? ((Entity)entity).CheckGetComponent<BaseAttributeComponent>() : null);
				}
			}
			BaseAttributeComponent baseAttributeComponent = (BaseAttributeComponent)obj;
			if (baseAttributeComponent != null)
			{
				Entity entity2 = ((EntityComponent)baseAttributeComponent).Entity;
				Action<EAttributeType, float, float> action = (EAttributeType attributeId, float newValue, float oldValue) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					OnAttributeChanged(entity2, attributeId, newValue, oldValue);
				};
				baseAttributeComponent.AddListener(ListenAttrId, action, "ExtraEffectAttributeEvent");
				EntityListenerMap[entity2] = action;
			}
		}
		foreach (int newOrRemoveTeamEntityId2 in BaseBuffComponent.GetNewOrRemoveTeamEntityIds(list, newEntity: false))
		{
			CharacterModel instance2 = CharacterModel.Instance;
			object obj2;
			if (instance2 == null)
			{
				obj2 = null;
			}
			else
			{
				EntityHandle? handle2 = instance2.GetHandle(newOrRemoveTeamEntityId2);
				if (handle2 == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity3 = handle2.Entity;
					obj2 = ((entity3 != null) ? ((Entity)entity3).CheckGetComponent<BaseAttributeComponent>() : null);
				}
			}
			BaseAttributeComponent baseAttributeComponent2 = (BaseAttributeComponent)obj2;
			if (baseAttributeComponent2 != null)
			{
				Entity entity4 = ((EntityComponent)baseAttributeComponent2).Entity;
				if (EntityListenerMap.TryGetValue(entity4, out Action<EAttributeType, float, float> value))
				{
					baseAttributeComponent2.RemoveListener(ListenAttrId, value);
				}
				EntityListenerMap.Remove(entity4);
			}
		}
	}

	public override string GetDebugEffectString()
	{
		return string.Empty;
	}
}
