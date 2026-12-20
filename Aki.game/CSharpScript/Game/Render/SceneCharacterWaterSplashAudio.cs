using System;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Render;

internal sealed class SceneCharacterWaterSplashAudio
{
	private enum SplashMode
	{
		None,
		Fly,
		Hover
	}

	private const string FLY_AUDIO_PATH = "/Game/Aki/Effect/EffectAudio/4_0_3C/DA_AU_play_sfx_suikai_fly_splash.DA_AU_play_sfx_suikai_fly_splash";

	private const string HOVER_AUDIO_PATH = "/Game/Aki/Effect/EffectAudio/4_0_3C/DA_AU_sfx_suikai_floatingmode_splash.DA_AU_sfx_suikai_floatingmode_splash";

	private const float RETRY_INTERVAL_SECONDS = 1f;

	private TsBaseCharacter? Owner;

	private SplashMode Mode;

	private int Handle;

	private int VisualHandle;

	private int Generation;

	private double WaterSurfaceZ;

	private float RetryRemaining;

	public void Update(TsBaseCharacter? owner, int flySplashHandle, int hoverSplashHandle, double waterSurfaceZ, float deltaSeconds)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		SplashMode mode = GetMode(owner, waterSurfaceZ);
		int num = ((mode == SplashMode.Fly) ? flySplashHandle : hoverSplashHandle);
		if (mode == SplashMode.None || !EffectSystem.Instance.IsValid(num) || !EffectSystem.Instance.IsPlaying(num) || !EffectSystem.Instance.GetEffectActor(num).HasValue)
		{
			Reset();
			return;
		}
		if (Owner != owner || Mode != mode)
		{
			Reset();
			Owner = owner;
			Mode = mode;
		}
		VisualHandle = num;
		WaterSurfaceZ = waterSurfaceZ;
		if (EffectSystem.Instance.IsValid(Handle))
		{
			UpdatePosition(Handle);
			return;
		}
		RetryRemaining = Math.Max(0f, RetryRemaining - Math.Max(0f, deltaSeconds));
		if (RetryRemaining > 0f)
		{
			return;
		}
		RetryRemaining = 1f;
		int generation = ++Generation;
		FTransformDouble value = new FTransformDouble();
		FVectorDouble val = EffectSystem.Instance.GetEffectActor(VisualHandle).D_K2_GetActorLocation();
		value.SetLocation(ref val);
		EffectSystem instance = EffectSystem.Instance;
		Nullable transform = value;
		string path = ((mode == SplashMode.Fly) ? "/Game/Aki/Effect/EffectAudio/4_0_3C/DA_AU_play_sfx_suikai_fly_splash.DA_AU_play_sfx_suikai_fly_splash" : "/Game/Aki/Effect/EffectAudio/4_0_3C/DA_AU_sfx_suikai_floatingmode_splash.DA_AU_sfx_suikai_floatingmode_splash");
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		int num2 = instance.SpawnEffect((UObject?)(object)owner, in transform, path, "[SceneCharacterWaterSplashAudio.SpawnEffect]", new EffectContext((characterActorComponent == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)characterActorComponent).Entity?)).Id, (UObject?)(object)owner), EEffectType.Scene, null, null, (int effectId) =>
		{
			if (!IsCurrentTarget(generation))
			{
				StopEffect(effectId);
			}
			else
			{
				UpdatePosition(effectId);
			}
		});
		if (IsCurrentTarget(generation) && EffectSystem.Instance.IsValid(num2))
		{
			Handle = num2;
		}
		else
		{
			StopEffect(num2);
		}
	}

	private static SplashMode GetMode(TsBaseCharacter? owner, double waterSurfaceZ)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (owner == null || !((UnrealObject)owner).IsValid() || owner != Global.BaseCharacter)
		{
			return SplashMode.None;
		}
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		BaseTagComponent tagComponent = ((val != null) ? val.GetComponent<BaseTagComponent>() : null);
		if (!SceneCharacterInteractionState.IsAdditionalMech(tagComponent))
		{
			return SplashMode.None;
		}
		if (SceneCharacterInteractionState.IsAdditionalMechFlying(tagComponent))
		{
			return SplashMode.Fly;
		}
		bool flag;
		switch ((val == null) ? ((ECharMoveState?)null) : val.GetComponent<CharacterUnifiedStateComponent>()?.MoveState)
		{
		case ECharMoveState.MechHover:
		case ECharMoveState.MechHoverMoving:
		case ECharMoveState.MechHoverMoveStop:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			return SplashMode.None;
		}
		UCapsuleComponent capsuleComponent = ((ACharacter)owner).CapsuleComponent;
		if (capsuleComponent == null || !(((AActor)owner).D_K2_GetActorLocation().Z + (double)capsuleComponent.GetScaledCapsuleHalfHeight() > waterSurfaceZ))
		{
			return SplashMode.None;
		}
		return SplashMode.Hover;
	}

	private bool IsCurrentTarget(int generation)
	{
		if (generation == Generation && Mode != SplashMode.None && GetMode(Owner, WaterSurfaceZ) == Mode && EffectSystem.Instance.IsValid(VisualHandle))
		{
			return EffectSystem.Instance.IsPlaying(VisualHandle);
		}
		return false;
	}

	private void UpdatePosition(int handle)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(VisualHandle);
		OneOf<KuroEffectActorHandle, AActor> effectActor2 = EffectSystem.Instance.GetEffectActor(handle);
		if (effectActor.HasValue && effectActor2.HasValue)
		{
			effectActor2.D_K2_SetActorLocation(effectActor.D_K2_GetActorLocation(), bSweep: false, ref PhysicsUtils.Instance.DefaultHitResult, bTeleport: true);
		}
	}

	private static void StopEffect(int handle)
	{
		if (EffectSystem.Instance.IsValid(handle))
		{
			EffectSystem.Instance.StopEffectById(handle, "[SceneCharacterWaterSplashAudio.StopEffect]", immediately: true);
		}
	}

	public void Reset()
	{
		Generation++;
		int handle = Handle;
		Handle = 0;
		VisualHandle = 0;
		Owner = null;
		Mode = SplashMode.None;
		WaterSurfaceZ = 0.0;
		RetryRemaining = 0f;
		StopEffect(handle);
	}
}
