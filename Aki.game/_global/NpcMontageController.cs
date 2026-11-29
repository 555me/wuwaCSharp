using System;
using UnrealEngine;

public class NpcMontageController
{
	private readonly Entity? Entity;

	private readonly BaseAnimationComponent? AnimComp;

	public NpcMontageController(Entity entity)
	{
		Entity = entity;
		AnimComp = Entity.GetComponent<BaseAnimationComponent>();
	}

	public int LoadAsync(string path, Action<UAnimMontage?, string> callback)
	{
		throw new NotImplementedException();
	}

	public void Play(UAnimMontage asset, Action<UAnimMontage?, bool>? onEnded = null)
	{
		AnimComp.MainAnimInstance.Montage_Play(asset, 1f, (EMontagePlayReturnType)0, 0f, true);
		if (onEnded != null)
		{
			AnimComp.MainAnimInstance.OnMontageEnded.Add(onEnded);
		}
	}

	public void PlayOnce(UAnimMontage? asset, Action<UAnimMontage?, bool>? onEnded = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		AnimComp.MainAnimInstance.Montage_Play(asset, 1f, (EMontagePlayReturnType)0, 0f, true);
		AnimComp.MainAnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.END_SECTION, asset);
		if (onEnded != null)
		{
			AnimComp.MainAnimInstance.OnMontageEnded.Add(onEnded);
		}
	}

	public void PlayFromLoop(UAnimMontage asset, Action<UAnimMontage?, bool>? onEnded = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		AnimComp.MainAnimInstance.Montage_Play(asset, 1f, (EMontagePlayReturnType)0, 0f, true);
		AnimComp.MainAnimInstance.Montage_JumpToSection(CharacterNameDefines.Instance.LOOP_SECTION, asset);
		if (onEnded != null)
		{
			AnimComp.MainAnimInstance.OnMontageEnded.Add(onEnded);
		}
	}

	public void PlayFromEnd(UAnimMontage asset, Action<UAnimMontage?, bool>? onEnded = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		AnimComp.MainAnimInstance.Montage_Play(asset, 1f, (EMontagePlayReturnType)0, 0f, true);
		AnimComp.MainAnimInstance.Montage_JumpToSection(CharacterNameDefines.Instance.END_SECTION, asset);
		if (onEnded != null)
		{
			AnimComp.MainAnimInstance.OnMontageEnded.Add(onEnded);
		}
	}

	public void Stop(bool immediately = false, UAnimMontage? asset = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (immediately)
		{
			AnimComp.MainAnimInstance.Montage_JumpToSection(CharacterNameDefines.Instance.END_SECTION, asset);
		}
		else
		{
			AnimComp.MainAnimInstance.Montage_SetNextSection(CharacterNameDefines.Instance.LOOP_SECTION, CharacterNameDefines.Instance.END_SECTION, asset);
		}
	}

	public void ForceStop(float? blendOutTime = null, UAnimMontage? asset = null)
	{
		AnimComp.MainAnimInstance.Montage_Stop(blendOutTime.GetValueOrDefault(), asset);
	}

	public void ForceStopWithBlendOut(float blendOutTime, UAnimMontage asset)
	{
	}

	public void AddOnMontageEnded(Action<UAnimMontage?, bool>? onEnded)
	{
		if (onEnded != null)
		{
			UAnimInstance? mainAnimInstance = AnimComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Add(onEnded);
			}
		}
	}

	public void RemoveOnMontageEnded(Action<UAnimMontage?, bool>? onEnded)
	{
		if (onEnded != null)
		{
			UAnimInstance? mainAnimInstance = AnimComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Remove(onEnded);
			}
		}
	}
}
