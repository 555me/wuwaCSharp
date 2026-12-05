using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using UnrealEngine;

public class CharacterDitherEffectController
{
	private const float MILLISECOND_TO_SECOND = 0.001f;

	private AActor? Actor;

	private Entity? Entity;

	private CharRenderingComponent? CharRenderingComponent;

	private bool IsInAutoAnimation;

	private float CurrentDither = 1f;

	private ECharacterDitherType CurrentDitherType;

	private float DitherSpeedRate = 1f;

	private bool IsDisable;

	private int? DisableActorHandle;

	private int? DisableCollisionHandle;

	private bool HasForceUpdated;

	private bool IsHiddenInGame
	{
		get
		{
			if (Actor != null && ((UnrealObject)Actor).IsValid())
			{
				return Actor.bHidden;
			}
			return true;
		}
	}

	public double CurrentDitherValue => CurrentDither;

	public bool IsInAutoAnimationValue => IsInAutoAnimation;

	public float DitherSpeedRateValue => DitherSpeedRate;

	public bool IsDisableValue => IsDisable;

	public CharacterDitherEffectController(AActor actor, CharRenderingComponent charRenderingComponent)
	{
		Actor = actor;
		if (actor is TsBaseCharacter tsBaseCharacter)
		{
			Entity = tsBaseCharacter.GetEntityNoBlueprint();
		}
		else if (actor is TsBaseVehicle tsBaseVehicle)
		{
			Entity = tsBaseVehicle.GetEntityNoBlueprint();
		}
		CharRenderingComponent = charRenderingComponent;
		if (!ObjectUtils.IsValid((UObject)(object)CharRenderingComponent))
		{
			IsDisable = false;
		}
	}

	public void SetIsDisable(bool isDisable, ECharacterDitherType ditherType = ECharacterDitherType.Temporary)
	{
		if (IsDisable == isDisable)
		{
			return;
		}
		IsDisable = isDisable;
		if (isDisable)
		{
			SetHiddenInGame(isHiddenInGame: true, clearAnimationState: false);
			return;
		}
		if (!IsInAutoAnimation && MathUtils.Instance.IsNearlyZero((double)CurrentDither, (double?)0.0001))
		{
			SetHiddenInGame(isHiddenInGame: true, clearAnimationState: false);
		}
		else
		{
			SetHiddenInGame(isHiddenInGame: false, clearAnimationState: false);
		}
		if (CurrentDitherType != ECharacterDitherType.UnDefined)
		{
			CharRenderingComponent?.SetDitherEffect(CurrentDither, CurrentDitherType);
		}
	}

	public void EnterAppearEffect(float ditherSpeedRate = 1f, ECharacterDitherType ditherType = ECharacterDitherType.Temporary, bool replay = true)
	{
		if (IsHiddenInGame)
		{
			SetHiddenInGame(isHiddenInGame: false, clearAnimationState: true);
		}
		HasForceUpdated = false;
		IsInAutoAnimation = true;
		CurrentDitherType = ditherType;
		DitherSpeedRate = ditherSpeedRate;
		if (replay)
		{
			CurrentDither = 0f;
			CharRenderingComponent?.SetDitherEffect(CurrentDither, CurrentDitherType);
		}
	}

	public void EnterDisappearEffect(float ditherSpeedRate = 1f, ECharacterDitherType ditherType = ECharacterDitherType.Temporary, bool replay = true)
	{
		if (IsHiddenInGame)
		{
			CurrentDither = 0f;
			CurrentDitherType = ditherType;
			ForceUpdate();
			return;
		}
		IsInAutoAnimation = true;
		CurrentDitherType = ditherType;
		DitherSpeedRate = 0f - ditherSpeedRate;
		if (replay)
		{
			CurrentDither = 1f;
			CharRenderingComponent?.SetDitherEffect(CurrentDither, CurrentDitherType);
		}
	}

	public void SetDitherEffect(double dither, ECharacterDitherType ditherType = ECharacterDitherType.Temporary, bool clearAnimationState = true)
	{
		if (!IsInAutoAnimation || (int)ditherType >= (int)CurrentDitherType)
		{
			CurrentDither = (float)MathUtils.Instance.Clamp(dither, 0.0, 1.0);
			CurrentDitherType = ditherType;
			if (!IsDisable)
			{
				SetHiddenInGame(MathUtils.Instance.IsNearlyZero((double)CurrentDither, (double?)0.0001), clearAnimationState);
				CharRenderingComponent?.SetDitherEffect(CurrentDither, ditherType);
			}
		}
	}

	public void SetHiddenInGame(bool isHiddenInGame, bool clearAnimationState)
	{
		if (Actor == null)
		{
			return;
		}
		if (Entity != null)
		{
			BaseActorComponent component = Entity.GetComponent<BaseActorComponent>();
			if (component == null)
			{
				return;
			}
			if (isHiddenInGame)
			{
				if (DisableActorHandle.HasValue)
				{
					return;
				}
				DisableActorHandle = component.DisableActor("[CharacterDitherEffectController.SetHiddenInGame]");
				NpcPerformComponent component2 = Entity.GetComponent<NpcPerformComponent>();
				if (component2 == null || !component2.IsNpcOutShowRange)
				{
					DisableCollisionHandle = component.DisableCollision("[CharacterDitherEffectController.SetHiddenInGame]");
				}
			}
			else
			{
				if (DisableActorHandle.HasValue)
				{
					component.EnableActor(DisableActorHandle.Value);
					DisableActorHandle = null;
				}
				if (DisableCollisionHandle.HasValue)
				{
					component.EnableCollision(DisableCollisionHandle.Value);
					DisableCollisionHandle = null;
				}
			}
		}
		else if (((UnrealObject)Actor).IsValid())
		{
			if (IsHiddenInGame == isHiddenInGame)
			{
				return;
			}
			Actor.SetActorHiddenInGame(isHiddenInGame);
			Actor.SetActorEnableCollision(!isHiddenInGame);
		}
		if ((isHiddenInGame & clearAnimationState) && IsInAutoAnimation)
		{
			IsInAutoAnimation = false;
			CurrentDither = 0f;
		}
	}

	public void Update(float deltaTime)
	{
		if (!IsDisable && IsInAutoAnimation)
		{
			float ditherDelta = deltaTime * 0.001f * DitherSpeedRate;
			AddDitherEffectInternal(ditherDelta, CurrentDitherType);
		}
	}

	private void ForceUpdate()
	{
		if (!HasForceUpdated)
		{
			HasForceUpdated = true;
			SetHiddenInGame(MathUtils.Instance.IsNearlyZero((double)CurrentDither, (double?)0.0001), clearAnimationState: true);
			CharRenderingComponent?.SetDitherEffect(CurrentDither, CurrentDitherType);
			CharRenderingComponent?.UpdateMaterialEffectsOnly();
		}
	}

	public void ForceResetDither()
	{
		CurrentDither = 0f;
		CurrentDitherType = ECharacterDitherType.Fight;
		ForceUpdate();
	}

	private void AddDitherEffectInternal(float ditherDelta, ECharacterDitherType ditherType)
	{
		CurrentDither = MathUtils.Instance.Clamp(CurrentDither + ditherDelta, 0f, 1f);
		if (CurrentDither == 0f && ditherDelta < 0f)
		{
			IsInAutoAnimation = false;
			SetHiddenInGame(isHiddenInGame: true, clearAnimationState: true);
		}
		else if (CurrentDither == 1f && ditherDelta > 0f)
		{
			IsInAutoAnimation = false;
		}
		CharRenderingComponent?.SetDitherEffect(CurrentDither, ditherType);
	}

	public void Clear()
	{
		Actor = null;
		if (CharRenderingComponent != null)
		{
			CharRenderingComponent.ResetAllRenderingState();
		}
		CharRenderingComponent = null;
		DisableActorHandle = null;
		DisableCollisionHandle = null;
	}
}
