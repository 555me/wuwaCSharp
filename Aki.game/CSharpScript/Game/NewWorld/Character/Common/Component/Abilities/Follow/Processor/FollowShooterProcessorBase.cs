using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelEntityAbility;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow.Processor;

public abstract class FollowShooterProcessorBase
{
	private const int DELAY_DISAPPEAR_MAX_TIME = 5000;

	protected BP_InputBase_C? BpInputComp;

	protected EntityHandle EntityHandle;

	protected IFollowShooterConfig? Config;

	private TimerHandle? DelayDisappearTimer;

	protected FollowShooterProcessorBase(IFollowShooterConfig? config)
	{
		Config = config;
	}

	public void SetBpInputComp(BP_InputBase_C bpInputComp)
	{
		BpInputComp = bpInputComp;
	}

	public void SetEntityHandle(EntityHandle entityHandle)
	{
		EntityHandle = entityHandle;
	}

	public void Init(LevelEntityAbilityContainer abilityContainer)
	{
		OnInit(abilityContainer);
	}

	public void Process()
	{
		OnProcess();
	}

	public void UnProcess()
	{
		OnUnProcess();
	}

	public void Clear()
	{
		ClearDelayDisappearTimer();
		OnClear();
	}

	public void FollowShooterEnabled()
	{
		OnFollowShooterEnabled();
	}

	public void FollowShooterDisabled(int delayDisappearMillisecond)
	{
		OnFollowShooterDisabled(delayDisappearMillisecond);
	}

	public virtual SInputCommand? HandlePress(CSharpScript.Game.Input.EInputAction action, float time)
	{
		return null;
	}

	public virtual SInputCommand? HandleRelease(CSharpScript.Game.Input.EInputAction action, float time)
	{
		return null;
	}

	public virtual SInputCommand? HandleHold(CSharpScript.Game.Input.EInputAction action, float time)
	{
		return null;
	}

	public virtual bool IsNeedInput(CSharpScript.Game.Input.EInputAction action, EInputState state)
	{
		return true;
	}

	protected virtual void OnInit(LevelEntityAbilityContainer abilityContainer)
	{
	}

	protected virtual void OnProcess()
	{
	}

	protected virtual void OnUnProcess()
	{
	}

	protected virtual void OnClear()
	{
	}

	protected virtual void OnFollowShooterEnabled()
	{
		ClearDelayDisappearTimer();
	}

	protected virtual void OnFollowShooterDisabled(int delayDisappearMillisecond)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if (delayDisappearMillisecond > 0 && delayDisappearMillisecond <= 5000)
		{
			if (DelayDisappearTimer == null)
			{
				DelayDisappearTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					DelayDisappearTimer = null;
					DisableEntity();
				}), (float)delayDisappearMillisecond, (Stat)null, (string)null, true, 1f);
			}
		}
		else
		{
			DisableEntity();
		}
	}

	private void DisableEntity()
	{
		WorldEntity worldEntity = EntityHandle?.Entity;
		if (worldEntity != null)
		{
			CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: false, "FollowShooterComponent.SetEnable");
		}
	}

	private void ClearDelayDisappearTimer()
	{
		TimerHandle? delayDisappearTimer = DelayDisappearTimer;
		if (delayDisappearTimer != null)
		{
			delayDisappearTimer.Remove();
		}
		DelayDisappearTimer = null;
	}
}
