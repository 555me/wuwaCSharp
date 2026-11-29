using System;
using UnrealEngine;

public class CustomWaitMontageEnd : CustomActionBase
{
	private bool WaitLoopSectionFinish;

	private readonly BasePerformComponent? PerformComp;

	private readonly CharacterAnimationComponent AnimComp;

	private readonly bool WaitForMontage;

	private readonly bool WaitForMontageLoop;

	public CustomWaitMontageEnd(BasePerformComponent? performComp, CharacterAnimationComponent animComp, bool waitForMontage = false, bool waitForMontageLoop = false, Action? callback = null)
	{
		PerformComp = performComp;
		AnimComp = animComp;
		WaitForMontage = waitForMontage;
		WaitForMontageLoop = waitForMontageLoop;
		Callback = callback;
	}

	protected override void OnRunAction()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (AnimComp == null || PerformComp == null)
		{
			Finish(success: false);
			return;
		}
		if (!WaitForMontageLoop && !WaitForMontage)
		{
			Finish(success: true);
			return;
		}
		if (CheckInSection(CharacterNameDefines.Instance.LOOP_SECTION))
		{
			if (WaitForMontage)
			{
				if (!WaitMontageEnd())
				{
					Finish(success: true);
				}
				return;
			}
			if (WaitForMontageLoop)
			{
				if (!WaitMontageLoopFinish())
				{
					Finish(success: true);
				}
				return;
			}
		}
		if (!WaitDefaultMontageEnd())
		{
			Finish(success: true);
		}
	}

	protected override void OnCheckFinish(float deltaTime)
	{
		if (!IsFinish)
		{
			CheckLoopSection();
		}
	}

	protected override void OnFinish(bool success)
	{
		WaitLoopSectionFinish = false;
		CharacterAnimationComponent animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				((FMulticastScriptDelegate)mainAnimInstance.OnMontageEnded).Clear();
			}
		}
	}

	private bool WaitDefaultMontageEnd()
	{
		Action<UAnimMontage, bool> action = (UAnimMontage? montage, bool bInterrupt) =>
		{
			Finish(success: true);
		};
		CharacterAnimationComponent animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Add(action);
			}
		}
		return (PerformComp?.StopPerformMontage(EPerformMode.Action, new IStopMontageParam
		{
			Method = EStopMethod.WaitNextEndSection
		}) ?? 0) > 0;
	}

	private bool WaitMontageEnd()
	{
		Action<UAnimMontage, bool> action = (UAnimMontage? montage, bool bInterrupt) =>
		{
			Finish(success: true);
		};
		CharacterAnimationComponent animComp = AnimComp;
		if (animComp != null)
		{
			UAnimInstance? mainAnimInstance = animComp.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.OnMontageEnded.Add(action);
			}
		}
		return (PerformComp?.StopPerformMontage(EPerformMode.Action, new IStopMontageParam
		{
			Method = EStopMethod.WaitLoopToEnd
		}) ?? 0) > 0;
	}

	private bool WaitMontageLoopFinish()
	{
		if ((PerformComp?.StopPerformMontage(EPerformMode.Action, new IStopMontageParam
		{
			Method = EStopMethod.WaitLoopToEnd
		}) ?? 0) <= 0)
		{
			return false;
		}
		WaitLoopSectionFinish = true;
		return true;
	}

	private void CheckLoopSection()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!WaitLoopSectionFinish)
		{
			return;
		}
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (val == null)
		{
			Finish(success: true);
			return;
		}
		UAnimMontage currentActiveMontage = val.GetCurrentActiveMontage();
		if (currentActiveMontage == null || !val.Montage_IsPlaying(currentActiveMontage))
		{
			Finish(success: true);
			return;
		}
		FName val2 = val.Montage_GetCurrentSection(currentActiveMontage);
		if (!(val2 != FName.op_Implicit((string)null)) || !val2.Equals(CharacterNameDefines.Instance.LOOP_SECTION))
		{
			Finish(success: true);
		}
	}

	private bool CheckInSection(FName name)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (val == null)
		{
			return false;
		}
		UAnimMontage currentActiveMontage = val.GetCurrentActiveMontage();
		if (currentActiveMontage == null)
		{
			return false;
		}
		FName val2 = val.Montage_GetCurrentSection(currentActiveMontage);
		if (val2 != FName.op_Implicit((string)null))
		{
			return val2.Equals(name);
		}
		return false;
	}
}
