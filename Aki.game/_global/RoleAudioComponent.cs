using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Audio;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class RoleAudioComponent : CharacterAudioComponent, IStaticVariableResetter
{
	private static Dictionary<E_FootstepVariant, string> FootstepVariantMap;

	private static Dictionary<E_FoleyVariant, string> FoleyVariantMap;

	private const string ROLE_GO_DOWN_FINISH_EVENT = "scene_role_switched_behind";

	private const string ROLE_INTERACT_SHR = "play_amb_role_interact_shr";

	private const string ROLE_MOVE = "role_move";

	private const int TICK_INTERVAL = 250;

	private const int LOCATION_TOLERANCE = 32;

	private EMoveState LastMoveState = EMoveState.None;

	private Nullable Config;

	private string CurrentRoleName = "chixia";

	private string CurrentFootstepTexture = "DirtSurface";

	private string CurrentFootstepVariant = "walk";

	private string CurrentFoleyVariant = "weak";

	private string CurrentWaterType = "default";

	private static double LastTickTime;

	private static Vector LocationCache;

	private CharacterUnifiedStateComponent? StateComp;

	private BaseAttributeComponent? AttributeComponent;

	protected bool IsInAudioShrubOverride;

	protected Nullable AudioShrubTagNameOverride;

	private string? FootstepEvent;

	private string? FoleyEvent;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static RoleAudioComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		FootstepVariantMap = new Dictionary<E_FootstepVariant, string>
		{
			{
				E_FootstepVariant.land,
				"land"
			},
			{
				E_FootstepVariant.run,
				"run"
			},
			{
				E_FootstepVariant.runstop,
				"runstop"
			},
			{
				E_FootstepVariant.sprint,
				"sprint"
			},
			{
				E_FootstepVariant.sprintstop,
				"sprintstop"
			},
			{
				E_FootstepVariant.walk,
				"walk"
			},
			{
				E_FootstepVariant.walkstop,
				"walkstop"
			},
			{
				E_FootstepVariant.turnback,
				"turnback"
			}
		};
		FoleyVariantMap = new Dictionary<E_FoleyVariant, string>
		{
			{
				E_FoleyVariant.bodyfall,
				"bodyfall"
			},
			{
				E_FoleyVariant.fly,
				"fly"
			},
			{
				E_FoleyVariant.run,
				"run"
			},
			{
				E_FoleyVariant.sprint,
				"sprint"
			},
			{
				E_FoleyVariant.hard,
				"hard"
			},
			{
				E_FoleyVariant.hardfast,
				"hardfast"
			},
			{
				E_FoleyVariant.weak,
				"weak"
			},
			{
				E_FoleyVariant.weakfast,
				"weakfast"
			}
		};
		LastTickTime = 0.0;
		LocationCache = Vector.Create();
	}

	public static void ResetStaticDefaultValue()
	{
		FootstepVariantMap = null;
		FoleyVariantMap = null;
		LastTickTime = 0.0;
		LocationCache = null;
	}

	protected override bool OnInit()
	{
		base.OnInit();
		LoadConfig();
		StateComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>();
		AttributeComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseAttributeComponent>();
		if (Config.HasValue)
		{
			EventSystem.Instance.Add(EEventName.OnRoleSkinChange, (Delegate)new Action<int>(OnRoleSkinChanged));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnBeDamage));
			EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
			EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.CharUseSkillRemote, OnUseSkillRemote);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish, OnGoDownFinish);
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharPossessed, (Delegate)new Action<Entity, AController>(OnCharPossessed));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUnpossessed, (Delegate)new Action<Entity, AController>(OnCharUnpossessed));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnInteractionWaterTypeChange, (Delegate)new Action<EInteractionWaterType>(OnInteractionWaterTypeChange));
			EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharacterMovementModeChanged);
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
		((EntityComponent)this).OnClear();
		if (Config.HasValue)
		{
			EventSystem.Instance.Remove(EEventName.OnRoleSkinChange, (Delegate)new Action<int>(OnRoleSkinChanged));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnBeDamage));
			EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUseSkillRemote, (Delegate)new Action<int, int>(OnUseSkillRemote));
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnRoleGoDownFinish, OnGoDownFinish);
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharPossessed, (Delegate)new Action<Entity, AController>(OnCharPossessed));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUnpossessed, (Delegate)new Action<Entity, AController>(OnCharUnpossessed));
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnInteractionWaterTypeChange, (Delegate)new Action<EInteractionWaterType>(OnInteractionWaterTypeChange));
			EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharacterMovementModeChanged);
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
		SetAudioMoveState(EMoveState.None);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (((ObjectBase)((EntityComponent)this).Entity).Id == Global.BaseCharacter?.EntityId && Time.Instance.Now - LastTickTime > 250.0)
		{
			LastTickTime = Time.Instance.Now;
			UpdateEnvironment();
		}
	}

	protected override void OnAkComponentCreated()
	{
		base.OnAkComponentCreated();
		if (ActorComp?.Owner != null)
		{
			AudioSystem.Instance.SetSwitch("role_name", CurrentRoleName, ActorComp.Owner);
			AudioSystem.Instance.SetSwitch("footstep_texture", CurrentFootstepTexture, ActorComp.Owner);
			AudioSystem.Instance.SetSwitch("footstep_variant", CurrentFootstepVariant, ActorComp.Owner);
			AudioSystem.Instance.SetSwitch("foley_variant", CurrentFoleyVariant, ActorComp.Owner);
			AudioSystem.Instance.SetSwitch("role_interact_water", CurrentWaterType, ActorComp.Owner);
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

	public void ChangeFootstepTexture(CharacterFootEffectComponent.EFootstepTexture texture)
	{
		if (ActorComp?.Owner != null)
		{
			CurrentFootstepTexture = texture.ToEnumString();
			AudioSystem.Instance.SetSwitch("footstep_texture", CurrentFootstepTexture, ActorComp.Owner);
		}
	}

	public void ChangeFootstepVariant(E_FootstepVariant variant)
	{
		if (ActorComp?.Owner != null)
		{
			if (!FootstepVariantMap.TryGetValue(variant, out string value))
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[ChangeFootstepVariant] Map里不含指定枚举类型E_FootstepVariant项,需要更新Map", new ReadOnlySpan<(string, object)>(("Variant", (object)variant)));
				return;
			}
			CurrentFootstepVariant = value;
			AudioSystem.Instance.SetSwitch("footstep_variant", CurrentFootstepVariant, ActorComp.Owner);
		}
	}

	public void ChangeFoleyVariant(E_FoleyVariant variant)
	{
		if (ActorComp?.Owner != null)
		{
			if (!FoleyVariantMap.TryGetValue(variant, out string value))
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[ChangeFoleyVariant] Map里不含指定枚举类型E_FoleyVariant项,需要更新Map", new ReadOnlySpan<(string, object)>(("Variant", (object)variant)));
				return;
			}
			CurrentFoleyVariant = value;
			AudioSystem.Instance.SetSwitch("foley_variant", CurrentFoleyVariant, ActorComp.Owner);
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

	private void UpdateEnvironment()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			return;
		}
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		if (actorLocationProxy.Equals(LocationCache, 32.0))
		{
			return;
		}
		LocationCache.DeepCopy(actorLocationProxy);
		GameAudioController.Instance.UpdatePlayerLocation(actorLocationProxy);
		FVectorDouble actorLocation = ActorComp.ActorLocation;
		if (GetInAudioShr())
		{
			FName audioShrubTag = GetAudioShrubTag();
			if (audioShrubTag != FNameUtil.NONE)
			{
				AudioSystem.Instance.PostEvent(((object)audioShrubTag/*cast due to constrained. prefix*/).ToString(), (Nullable)new FTransformDouble(ref actorLocation), (Nullable)null);
			}
			else
			{
				AudioSystem.Instance.PostEvent("play_amb_role_interact_shr", (Nullable)new FTransformDouble(ref actorLocation), (Nullable)null);
			}
		}
	}

	private void OnCharPossessed(Entity entity, AController? oldController)
	{
		if (ActorComp?.Owner != null)
		{
			GameAudioController.Instance.SetRolePriority(ERoleAudioPriorityType.PlayerControl, ActorComp.Owner);
			GameAudioController.Instance.RoleChangeController(((ObjectBase)((EntityComponent)this).Entity).Id, possessed: true);
		}
	}

	private void OnCharUnpossessed(Entity entity, AController? oldController)
	{
		if (ActorComp?.Owner != null)
		{
			GameAudioController.Instance.SetRolePriority(ERoleAudioPriorityType.PlayerBackstage, ActorComp.Owner);
			GameAudioController.Instance.RoleChangeController(((ObjectBase)((EntityComponent)this).Entity).Id, possessed: false);
		}
		SetAudioMoveState(EMoveState.None);
	}

	private void OnInteractionWaterTypeChange(EInteractionWaterType type)
	{
		if (ActorComp?.Owner != null)
		{
			if (type == EInteractionWaterType.CloudSea)
			{
				CurrentWaterType = "cloud";
			}
			else
			{
				CurrentWaterType = "default";
			}
			AudioSystem.Instance.SetSwitch("role_interact_water", CurrentWaterType, ActorComp.Owner);
		}
	}

	private void OnCharacterMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected I4, but got Unknown
		if (((ObjectBase)((EntityComponent)this).Entity).Id != Global.BaseCharacter?.EntityId || StateComp == null)
		{
			return;
		}
		EMoveState audioMoveState = EMoveState.None;
		switch (newMovementMode - 3)
		{
		case 0:
			if (StateComp.MoveState != ECharMoveState.KnockUp && StateComp.MoveState != ECharMoveState.Captured)
			{
				audioMoveState = EMoveState.Fall;
			}
			break;
		case 2:
			if (StateComp.MoveState != ECharMoveState.Captured)
			{
				audioMoveState = EMoveState.Hook;
			}
			break;
		case 3:
			switch (newCustomMode)
			{
			case 2:
				audioMoveState = EMoveState.Fly;
				break;
			case 4:
			case 12:
				audioMoveState = EMoveState.Slide;
				break;
			case 8:
				audioMoveState = EMoveState.Ski;
				break;
			default:
				audioMoveState = EMoveState.Fall;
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
		SetAudioMoveState(audioMoveState);
	}

	private void SetAudioMoveState(EMoveState moveState)
	{
		if (!(LastMoveState == moveState))
		{
			LastMoveState = moveState;
			AudioSystem.Instance.SetState("role_move", moveState.Value, true);
		}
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

	public void PostFootstepAudio(CharacterFootEffectComponent.EFootstepTexture texture)
	{
		ChangeFootstepTexture(texture);
		UAkComponent akComponent = GetAkComponent();
		string footstepEvent = GetFootstepEvent();
		if (akComponent != null && !string.IsNullOrEmpty(footstepEvent))
		{
			AudioSystem.Instance.PostEvent(footstepEvent, akComponent, (Nullable)null);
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

	public string? GetFootstepEvent()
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

	public string? GetFoleyEvent()
	{
		return FoleyEvent;
	}

	public void UpdateIsInAudioShrubEvent(bool bIsInAudioShrub, FName audioShrubTag)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		IsInAudioShrubOverride = bIsInAudioShrub;
		AudioShrubTagNameOverride = audioShrubTag;
	}

	public bool GetInAudioShr()
	{
		bool flag = IsInAudioShrubOverride;
		CharRenderingComponent charRenderingComponent = (ActorComp?.Actor)?.CharRenderingComponent;
		if (charRenderingComponent != null)
		{
			flag = flag || charRenderingComponent.GetInAudioShr();
		}
		return flag;
	}

	public FName GetAudioShrubTag()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = AudioShrubTagNameOverride;
		CharRenderingComponent charRenderingComponent = (ActorComp?.Actor)?.CharRenderingComponent;
		Nullable val2 = charRenderingComponent?.GetAudioShrTag();
		FName nONE = FNameUtil.NONE;
		if (!val2.HasValue || val2.GetValueOrDefault() != nONE)
		{
			val = charRenderingComponent.GetAudioShrTag();
		}
		if (!val.HasValue)
		{
			return FNameUtil.NONE;
		}
		return val.Value;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleAudioComponent roleAudioComponent = (RoleAudioComponent)(object)componentTemplate;
		LastMoveState = roleAudioComponent.LastMoveState;
		Config = roleAudioComponent.Config;
		CurrentRoleName = roleAudioComponent.CurrentRoleName;
		CurrentFootstepTexture = roleAudioComponent.CurrentFootstepTexture;
		CurrentFootstepVariant = roleAudioComponent.CurrentFootstepVariant;
		CurrentFoleyVariant = roleAudioComponent.CurrentFoleyVariant;
		CurrentWaterType = roleAudioComponent.CurrentWaterType;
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
		IsInAudioShrubOverride = roleAudioComponent.IsInAudioShrubOverride;
		AudioShrubTagNameOverride = roleAudioComponent.AudioShrubTagNameOverride;
		FootstepEvent = roleAudioComponent.FootstepEvent;
		FoleyEvent = roleAudioComponent.FoleyEvent;
		return true;
	}
}
