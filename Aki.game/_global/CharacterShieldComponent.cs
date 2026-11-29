using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

public class CharacterShieldComponent : EntityComponent
{
	private CharacterBuffComponent? BuffComponent;

	private BaseTagComponent? TagComponent;

	private readonly Dictionary<int, CharacterShield> ShieldMap = new Dictionary<int, CharacterShield>();

	private float ShieldTotalInternal;

	public float ShieldTotal => ShieldTotalInternal;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	protected override bool OnStart()
	{
		BuffComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterBuffComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		ShieldMap.Clear();
		ShieldTotalInternal = 0f;
		EntityComponentPb? valueOrDefault = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().ComponentDataMap.GetValueOrDefault("ShieldComponentPb");
		object obj;
		if (valueOrDefault == null)
		{
			obj = null;
		}
		else
		{
			ShieldComponentPb shieldComponentPb = valueOrDefault.ShieldComponentPb;
			obj = ((shieldComponentPb != null) ? shieldComponentPb.ShieldInfoPbList : null);
		}
		RepeatedField<ShieldInfoPb> val = (RepeatedField<ShieldInfoPb>)obj;
		if (val == null)
		{
			return;
		}
		foreach (ShieldInfoPb item in val)
		{
			Add(item.Handle, item.ConfigId, item.ShieldValue);
		}
	}

	private void AddShieldTotal(float value)
	{
		if (ShieldTotalInternal == 0f && value > 0f)
		{
			TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.持有护盾"]);
		}
		else if (ShieldTotalInternal > 0f && ShieldTotalInternal + value <= 0f)
		{
			TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.持有护盾"]);
		}
		ShieldTotalInternal += value;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharShieldChange, ShieldTotalInternal);
	}

	public void Add(int handleId, int templateId, float value, EShieldUpdateType updateType = EShieldUpdateType.Add)
	{
		if (ShieldMap.ContainsKey(handleId))
		{
			ChangeValue(handleId, templateId, value, updateType);
		}
		else
		{
			CharacterShield characterShield = new CharacterShield(handleId, templateId, value);
			ShieldMap.Add(handleId, characterShield);
			AddShieldTotal(characterShield.ShieldValue);
			TriggerAbilityEvent(0f, value, updateType, templateId);
		}
		BuffComponent.TriggerEvents(EBuffTriggerType.ForWhenAppendShield, BuffComponent, new Partial_RequirementPayload());
	}

	public void Remove(int handleId, int templateId, EShieldUpdateType updateType = EShieldUpdateType.Remove)
	{
		if (ShieldMap.Remove(handleId, out CharacterShield value))
		{
			AddShieldTotal(0f - value.ShieldValue);
			OnShieldInvalid();
			TriggerAbilityEvent(value.ShieldValue, 0f, updateType, templateId);
		}
	}

	public void ChangeValue(int handleId, int templateId, float value, EShieldUpdateType updateType = EShieldUpdateType.Modify)
	{
		if (ShieldMap.TryGetValue(handleId, out CharacterShield value2))
		{
			float shieldValue = value2.ShieldValue;
			value2.ShieldValue = value;
			AddShieldTotal(value - shieldValue);
			TriggerAbilityEvent(shieldValue, value, updateType, templateId);
		}
		else
		{
			Add(handleId, templateId, value);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void OnShieldUpdateNotify(Entity? entity, ShieldUpdateNotify data, CombatCommon? combatCommon = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		CharacterShieldComponent characterShieldComponent = ((entity != null) ? entity.GetComponent<CharacterShieldComponent>() : null);
		if (characterShieldComponent == null)
		{
			return;
		}
		foreach (ShieldUpdateInfo shield in data.Shields)
		{
			EShieldUpdateType updateType = shield.UpdateType;
			if ((int)updateType == 0 && shield.ShieldValue > 0)
			{
				characterShieldComponent.Add(shield.Handle, shield.ConfigId, shield.ShieldValue);
			}
			else if ((int)updateType == 1 && shield.ShieldValue == 0)
			{
				characterShieldComponent.Remove(shield.Handle, shield.ConfigId);
			}
			else if ((int)updateType == 2 && shield.ShieldValue > 0)
			{
				characterShieldComponent.ChangeValue(shield.Handle, shield.ConfigId, shield.ShieldValue);
			}
			else
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)36, "护盾更新错误", new ReadOnlySpan<(string, object)>(("shield", (object)shield)));
			}
		}
	}

	public float GetShieldValue(int shieldCid)
	{
		if (shieldCid == 0)
		{
			return ShieldTotal;
		}
		float num = 0f;
		foreach (CharacterShield value in ShieldMap.Values)
		{
			if (value.TemplateId == shieldCid)
			{
				num += value.ShieldValue;
			}
		}
		return num;
	}

	private void OnShieldInvalid()
	{
		BuffComponent.TriggerEvents(EBuffTriggerType.ForWhenRemoveShield, BuffComponent, new Partial_RequirementPayload());
	}

	private void TriggerAbilityEvent(float oldShieldValue, float newShieldValue, EShieldUpdateType updateType, int shieldId)
	{
		SceneTeamController.Instance.EmitAbilityEvent<Entity, float, float, int, int>(((EntityComponent)this).Entity, EAbilityEventName.ShieldChange, 0L, ((EntityComponent)this).Entity, oldShieldValue, newShieldValue, (int)updateType, shieldId);
	}

	public IEnumerable<KeyValuePair<int, CharacterShield>> GetDebugShieldInfo()
	{
		return ShieldMap;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterShieldComponent characterShieldComponent = (CharacterShieldComponent)(object)componentTemplate;
		if (characterShieldComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (characterShieldComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterShieldComponent.ShieldMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ShieldMap), "ShieldMap"))
		{
			return false;
		}
		ShieldTotalInternal = characterShieldComponent.ShieldTotalInternal;
		return true;
	}
}
