using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class RoleAudioComponent : CharacterAudioComponent
{
	private const string ROLE_GO_DOWN_FINISH_EVENT = "scene_role_switched_behind";

	private Nullable Config;

	private string CurrentRoleName = "chixia";

	private CharacterUnifiedStateComponent? StateComp;

	private BaseAttributeComponent? AttributeComponent;

	private string? FootstepEvent;

	private string? FoleyEvent;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInit()
	{
		base.OnInit();
		InitializeCharacterAudioState();
		LoadConfig();
		StateComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>();
		AttributeComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseAttributeComponent>();
		EventSystem.Instance.AddWithTarget<float>(((EntityComponent)this).Entity, EEventName.CharFirstEnemyAggro, OnFirstEnemyAggro);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharDodgeVoice, OnDodgeVoice);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharDeathVoice, OnDeathVoice);
		if (Config.HasValue)
		{
			EventSystem.Instance.Add(EEventName.OnRoleSkinChange, (Delegate)new Action<int>(OnRoleSkinChanged));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnBeDamage));
			EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
			EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.CharUseSkillRemote, OnUseSkillRemote);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish, OnGoDownFinish);
			EnableControlledAudioBinding();
		}
		return true;
	}

	protected override bool OnEnd()
	{
		base.OnEnd();
		PostGoDownFinishEvent();
		return true;
	}

	protected override bool OnClear()
	{
		base.OnClear();
		EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)this).Entity, EEventName.CharFirstEnemyAggro, OnFirstEnemyAggro);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharDodgeVoice, OnDodgeVoice);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharDeathVoice, OnDeathVoice);
		if (Config.HasValue)
		{
			EventSystem.Instance.Remove(EEventName.OnRoleSkinChange, (Delegate)new Action<int>(OnRoleSkinChanged));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnBeDamage));
			EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUseSkillRemote, (Delegate)new Action<int, int>(OnUseSkillRemote));
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish, OnGoDownFinish);
		}
		return true;
	}

	protected override bool OnStart()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		ref Nullable config = ref Config;
		object obj;
		RoleSkinAudio val;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			val = config.GetValueOrDefault();
			obj = val.Name;
		}
		string name;
		if (obj == null)
		{
			name = "chixia";
		}
		else
		{
			val = Config.Value;
			name = val.Name;
		}
		ChangeRoleName(name);
		SetAudioMoveState(EAudioMoveState.None);
		return true;
	}

	protected override void OnTick(float delta)
	{
		UpdatePlayerAudioEnvironment();
	}

	protected override void ApplyAudioIdentity()
	{
		if (ActorComp?.Owner != null)
		{
			AudioSystem.Instance.SetSwitch("role_name", CurrentRoleName, ActorComp.Owner);
		}
	}

	public void ChangeRoleName(string name)
	{
		if (ActorComp?.Owner != null)
		{
			CurrentRoleName = name;
			AudioSystem.Instance.SetSwitch("role_name", CurrentRoleName, ActorComp.Owner);
		}
	}

	private void LoadConfig()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent? creatureData = CreatureData;
		if (creatureData == null || !((EntityComponent)creatureData).Valid)
		{
			return;
		}
		int pbDataId = CreatureData.GetPbDataId();
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(pbDataId);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
		RoleInfo val;
		if (roleConfig.HasValue)
		{
			val = roleConfig.Value;
			if (val.RoleType != 1)
			{
				val = roleConfig.Value;
				if (val.ParentId != 0)
				{
					val = roleConfig.Value;
					baseRoleId = val.ParentId;
					roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
				}
			}
		}
		if (roleConfig.HasValue)
		{
			val = roleConfig.GetValueOrDefault();
			if (val.RoleType == 1)
			{
				int skinId = CreatureData.GetSkinId();
				if (skinId == 0)
				{
					val = roleConfig.Value;
					skinId = val.SkinId;
				}
				Config = ConfigRoleSkinAudioById.GetConfig(skinId, true);
			}
		}
		InitFoleyEvent();
		InitFootstepEvent();
	}

	private void OnRoleSkinChanged(int roleId)
	{
		if (roleId == CreatureData?.GetPbDataId())
		{
			LoadConfig();
		}
	}

	protected override EAudioMoveState? ResolveAudioMoveState(EMovementMode movementMode, byte customMode)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		if (StateComp == null)
		{
			return null;
		}
		EAudioMoveState value = EAudioMoveState.None;
		switch (movementMode - 3)
		{
		case 0:
			if (StateComp.MoveState != ECharMoveState.KnockUp && StateComp.MoveState != ECharMoveState.Captured)
			{
				value = EAudioMoveState.Fall;
			}
			break;
		case 2:
			if (StateComp.MoveState != ECharMoveState.Captured)
			{
				value = EAudioMoveState.Hook;
			}
			break;
		case 3:
			switch (customMode)
			{
			case 2:
				value = EAudioMoveState.Fly;
				break;
			case 4:
			case 12:
				value = EAudioMoveState.Slide;
				break;
			case 8:
				value = EAudioMoveState.Ski;
				break;
			default:
				value = EAudioMoveState.Fall;
				break;
			case 0:
			case 1:
			case 5:
			case 6:
			case 7:
			case 9:
				break;
			}
			break;
		}
		return value;
	}

	private void OnFirstEnemyAggro(float distance)
	{
		RoleAudioController.Instance.OnPlayerEnterFight(((EntityComponent)this).Entity, distance);
	}

	private void OnDodgeVoice()
	{
		RoleAudioController.Instance.PlayRoleAudio(((EntityComponent)this).Entity, ERoleAudioType.Dodge);
	}

	private void OnDeathVoice()
	{
		RoleAudioController.Instance.OnPlayerDies(((EntityComponent)this).Entity);
	}

	private void OnBeDamage(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (attacker == victim || damageResult.ChangeLife <= 0f || AttributeComponent == null || ((ObjectBase)victim).Id != Global.BaseCharacter?.EntityId)
		{
			return;
		}
		AActor val = ActorComp?.Owner;
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)2);
		float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)3);
		if (val == null || !Config.HasValue || currentValue == 0f)
		{
			return;
		}
		float num = 100f * (currentValue2 / currentValue);
		float num2 = 100f * ((currentValue2 + damageResult.ChangeLife) / currentValue);
		int num3 = 100;
		string text = "";
		int num4 = 0;
		while (true)
		{
			int num5 = num4;
			RoleSkinAudio value = Config.Value;
			if (num5 >= value.LostHealthEventMapLength)
			{
				break;
			}
			value = Config.Value;
			Nullable val2 = value.LostHealthEventMap(num4);
			DicIntString value2 = val2.Value;
			int key = value2.Key;
			value2 = val2.Value;
			string value3 = value2.Value;
			if (!(num > (float)key) && !(num2 < (float)key) && num3 > key)
			{
				num3 = key;
				text = value3;
			}
			num4++;
		}
		if (text != "")
		{
			AudioSystem.Instance.PostEvent(text, val, (Nullable)null);
		}
	}

	private void OnUseSkillRemote(int entityId, int skillId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (entityId != ((ObjectBase)((EntityComponent)this).Entity).Id || !RoleAudioController.Instance.CheckSkillAudioId(skillId))
		{
			return;
		}
		Nullable config = ConfigSkillAudioEventById.GetConfig(skillId, true);
		if (config.HasValue && config.HasValue)
		{
			SkillAudioEvent valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.Remote)
			{
				PlayUseSkillEvent(config);
			}
		}
	}

	private void OnUseSkill(int entityId, int skillId, bool _)
	{
		if (entityId == ((ObjectBase)((EntityComponent)this).Entity).Id && RoleAudioController.Instance.CheckSkillAudioId(skillId))
		{
			Nullable config = ConfigSkillAudioEventById.GetConfig(skillId, true);
			if (config.HasValue)
			{
				PlayUseSkillEvent(config);
			}
		}
	}

	private void PlayUseSkillEvent(Nullable skillAudioEvent)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!skillAudioEvent.HasValue)
		{
			return;
		}
		AActor val = ActorComp?.Owner;
		SkillAudioEvent value = skillAudioEvent.Value;
		string eventName = value.EventName;
		if (val != null && ((UnrealObject)val).IsValid() && eventName != null && !(eventName == ""))
		{
			GameAudioModel instance = GameAudioModel.Instance;
			int id = ((ObjectBase)((EntityComponent)this).Entity).Id;
			OneOf<int, string> eventObj = OneOf<int, string>.op_Implicit(eventName);
			AudioCoolDownWithTagInfo audioCoolDownWithTagInfo = new AudioCoolDownWithTagInfo();
			value = skillAudioEvent.Value;
			audioCoolDownWithTagInfo.DefaultCooldownTime = value.ActorColdTime;
			value = skillAudioEvent.Value;
			audioCoolDownWithTagInfo.DefaultProbability = value.PostProbability;
			if (instance.CheckAudioProbabilityInfo(id, eventObj, audioCoolDownWithTagInfo, update: true, log: true, checkMorph: false))
			{
				AudioSystem.Instance.PostEvent(eventName, val, (Nullable)null);
			}
		}
	}

	private void OnGoDownFinish()
	{
		PostGoDownFinishEvent();
	}

	private void PostGoDownFinishEvent()
	{
		AActor val = ActorComp?.Owner;
		if (((EntityComponent)this).Entity.GetComponent<BaseDeathComponent>()?.IsDead() != true && val != null && ((UnrealObject)val).IsValid())
		{
			AudioSystem.Instance.PostEvent("scene_role_switched_behind", val, (Nullable)null);
		}
	}

	public bool IsConfig()
	{
		return Config.HasValue;
	}

	public Nullable GetConfig()
	{
		return Config;
	}

	public string? GetConfigName()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		if (!config.HasValue)
		{
			return null;
		}
		RoleSkinAudio valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.Name;
	}

	public string? GetLowStrengthEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		if (!config.HasValue)
		{
			return null;
		}
		RoleSkinAudio valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.LowStrengthEvent;
	}

	public string? GetDeathEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		if (!config.HasValue)
		{
			return null;
		}
		RoleSkinAudio valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.DeathEvent;
	}

	private void InitFootstepEvent()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		object footstepEvent;
		if (!config.HasValue)
		{
			footstepEvent = null;
		}
		else
		{
			RoleSkinAudio valueOrDefault = config.GetValueOrDefault();
			footstepEvent = valueOrDefault.FootstepEvent;
		}
		FootstepEvent = (string?)footstepEvent;
		int id = CreatureData?.GetPbDataId() ?? 0;
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(id);
		AudioConfig instance = AudioConfig.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Nullable roleInfoConfig = instance.GetRoleInfoConfig(baseRoleId);
			if (!roleInfoConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleInfoAudio valueOrDefault2 = roleInfoConfig.GetValueOrDefault();
				obj = valueOrDefault2.FootstepEvent;
			}
		}
		string text = (string)obj;
		if (text != null)
		{
			FootstepEvent = text;
		}
	}

	public override string? GetFootstepEvent()
	{
		return FootstepEvent;
	}

	private void InitFoleyEvent()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		object foleyEvent;
		if (!config.HasValue)
		{
			foleyEvent = null;
		}
		else
		{
			RoleSkinAudio valueOrDefault = config.GetValueOrDefault();
			foleyEvent = valueOrDefault.FoleyEvent;
		}
		FoleyEvent = (string?)foleyEvent;
		int id = CreatureData?.GetPbDataId() ?? 0;
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(id);
		AudioConfig instance = AudioConfig.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			Nullable roleInfoConfig = instance.GetRoleInfoConfig(baseRoleId);
			if (!roleInfoConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleInfoAudio valueOrDefault2 = roleInfoConfig.GetValueOrDefault();
				obj = valueOrDefault2.FoleyEvent;
			}
		}
		string text = (string)obj;
		if (text != null)
		{
			FoleyEvent = text;
		}
	}

	public override string? GetFoleyEvent()
	{
		return FoleyEvent;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleAudioComponent roleAudioComponent = (RoleAudioComponent)(object)componentTemplate;
		Config = roleAudioComponent.Config;
		CurrentRoleName = roleAudioComponent.CurrentRoleName;
		if (roleAudioComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (roleAudioComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		FootstepEvent = roleAudioComponent.FootstepEvent;
		FoleyEvent = roleAudioComponent.FoleyEvent;
		return true;
	}
}
