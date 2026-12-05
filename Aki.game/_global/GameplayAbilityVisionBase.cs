using System;
using AkiClient.Game.Aki.Character.Input.Enum;

public abstract class GameplayAbilityVisionBase
{
	protected readonly CharacterVisionComponent VisionComponent;

	protected Entity Entity => ((EntityComponent)VisionComponent).Entity;

	protected EntityHandle? EntityHandle => CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)VisionComponent).Entity).Id);

	protected CreatureDataComponent CreatureDataComponent => Entity.GetComponent<CreatureDataComponent>();

	protected CharacterActorComponent ActorComponent => Entity.GetComponent<CharacterActorComponent>();

	protected BaseAttributeComponent AttributeComponent => Entity.GetComponent<BaseAttributeComponent>();

	protected BaseTagComponent GameplayTagComponent => Entity.GetComponent<BaseTagComponent>();

	protected CharacterSkillComponent SkillComponent => Entity.GetComponent<CharacterSkillComponent>();

	protected CharacterBuffComponent BuffComponent => Entity.GetComponent<CharacterBuffComponent>();

	protected CharacterMoveComponent MoveComponent => Entity.GetComponent<CharacterMoveComponent>();

	protected CharacterAudioComponent AudioComponent => Entity.GetComponent<CharacterAudioComponent>();

	protected RoleTeamComponent TeamComponent => Entity.GetComponent<RoleTeamComponent>();

	protected CharacterGameplayCueComponent CueComponent => Entity.GetComponent<CharacterGameplayCueComponent>();

	protected GameplayAbilityVisionBase(CharacterVisionComponent visionComponent)
	{
		VisionComponent = visionComponent;
	}

	public static GameplayAbilityVisionBase Spawn(Func<CharacterVisionComponent, GameplayAbilityVisionBase> visionCtor, CharacterVisionComponent visionComponent)
	{
		GameplayAbilityVisionBase gameplayAbilityVisionBase = visionCtor(visionComponent);
		gameplayAbilityVisionBase.Create();
		return gameplayAbilityVisionBase;
	}

	public void Create()
	{
		OnCreate();
	}

	public void Destroy()
	{
		OnDestroy();
	}

	public void Tick(float delta)
	{
		OnTick(delta);
	}

	public bool ActivateAbility()
	{
		return OnActivateAbility();
	}

	public bool EndAbility()
	{
		return OnEndAbility();
	}

	public virtual bool HandlePress(EInputAction action, float time)
	{
		return false;
	}

	public void TeleportStart()
	{
		OnTeleportStart();
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual bool OnActivateAbility()
	{
		return true;
	}

	protected virtual bool OnEndAbility()
	{
		return true;
	}

	protected virtual void OnTeleportStart()
	{
	}
}
