using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiModelAnimationComponent : UiModelComponentBase
{
	private UiModelDataComponent? ModelDataComponent;

	private UiModelActorComponent? ActorComponent;

	private UAnimInstance? MainAnimInstanceInternal;

	private UAnimMontage? MontageWaitToPlay;

	private UAnimationAsset? AnimationWaitToPlay;

	private bool IsAnimationLoop = true;

	private Nullable AnimationMode;

	protected override void OnInit()
	{
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	private void OnModelLoadComplete()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		UpdateAnimInstance();
		if (MontageWaitToPlay != null)
		{
			PlayMontage(MontageWaitToPlay);
			MontageWaitToPlay = null;
		}
		if (AnimationWaitToPlay != null)
		{
			PlayAnimation(AnimationWaitToPlay, IsAnimationLoop);
			AnimationWaitToPlay = null;
		}
		if (AnimationMode.HasValue)
		{
			SetAnimationMode(AnimationMode.Value);
			AnimationMode = null;
		}
	}

	private void CheckLinkAnimInstance()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = ActorComponent?.MainMeshComponent;
		if (((val != null) ? val.GetLinkedAnimGraphInstanceByTag(FNameUtil.NONE) : null) != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			UiModelActorComponent? actorComponent = ActorComponent;
			object item;
			if (actorComponent == null)
			{
				item = null;
			}
			else
			{
				AActor? actor = actorComponent.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			buffer[1] = ("AnimInstance", (val != null) ? val.GetAnimInstance() : null);
			instance.Error((ELogModule)29, (ELogAuthor)44, "检测出该Actor有空的动画LinkGraph节点,将会影响同步,GAS等功能,请找对应策划修复", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected void UpdateAnimInstance()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = ActorComponent?.MainMeshComponent;
		if (val != null)
		{
			CheckLinkAnimInstance();
			MainAnimInstanceInternal = val.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE);
			if (MainAnimInstanceInternal == null)
			{
				MainAnimInstanceInternal = val.GetAnimInstance();
			}
		}
	}

	public bool IsMontagePlaying()
	{
		UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
		if (mainAnimInstanceInternal == null)
		{
			return false;
		}
		return mainAnimInstanceInternal.IsAnyMontagePlaying();
	}

	public void PlayMontage(UAnimMontage asset)
	{
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		if (modelDataComponent == null || modelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			MontageWaitToPlay = asset;
		}
		else
		{
			MainAnimInstanceInternal.Montage_Play(asset, 1f, (EMontagePlayReturnType)0, 0f, true);
		}
	}

	public void StopMontage(float blendOutTime = 0f)
	{
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		if (modelDataComponent == null || modelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			MontageWaitToPlay = null;
		}
		else
		{
			MainAnimInstanceInternal.Montage_Stop(blendOutTime, (UAnimMontage)null);
		}
	}

	public void JumpToSection(FName sectionName, UAnimMontage montage)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
		if (mainAnimInstanceInternal != null)
		{
			mainAnimInstanceInternal.Montage_JumpToSection(sectionName, montage);
		}
	}

	public Nullable GetCurrentSection()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
		if (mainAnimInstanceInternal == null)
		{
			return null;
		}
		return mainAnimInstanceInternal.Montage_GetCurrentSection((UAnimMontage)null);
	}

	public bool IsAnimationPlaying()
	{
		UiModelActorComponent? actorComponent = ActorComponent;
		bool? flag;
		if (actorComponent == null)
		{
			flag = null;
		}
		else
		{
			USkeletalMeshComponent? mainMeshComponent = actorComponent.MainMeshComponent;
			flag = ((mainMeshComponent != null) ? new bool?(mainMeshComponent.IsPlaying()) : ((bool?)null));
		}
		bool? flag2 = flag;
		return flag2 == true;
	}

	public void PlayAnimation(UAnimationAsset asset, bool bLoop = true)
	{
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		if (modelDataComponent == null || modelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			AnimationWaitToPlay = asset;
			IsAnimationLoop = bLoop;
		}
		else
		{
			ActorComponent.MainMeshComponent.PlayAnimation(asset, bLoop);
		}
	}

	public void StopAnimation()
	{
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		if (modelDataComponent == null || modelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			AnimationWaitToPlay = null;
		}
		else
		{
			ActorComponent.MainMeshComponent.Stop();
		}
	}

	public void SetAnimationMode(EAnimationMode animationMode)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UiModelDataComponent? modelDataComponent = ModelDataComponent;
		if (modelDataComponent == null || modelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			AnimationMode = animationMode;
		}
		else
		{
			ActorComponent.MainMeshComponent.SetAnimationMode(animationMode);
		}
	}
}
