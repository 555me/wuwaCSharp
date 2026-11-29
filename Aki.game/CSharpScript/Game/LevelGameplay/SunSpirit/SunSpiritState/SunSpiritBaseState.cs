using CSharpScript.Core.Framework;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;

[OverrideFunctionRoot]
public class SunSpiritBaseState
{
	protected ESunSpiritStateType StateTypeInternal;

	protected SunSpiritData SunSpiritData;

	public readonly bool NeedTick;

	private ESunSpiritStateStatus Status;

	public bool IsFinished;

	public ESunSpiritStateType StateType => StateTypeInternal;

	public virtual bool NeedTickInternal => false;

	protected SunSpiritBaseState(ESunSpiritStateType stateTypeInternal, SunSpiritData sunSpiritData)
	{
		StateTypeInternal = stateTypeInternal;
		SunSpiritData = sunSpiritData;
		NeedTick = NeedTickInternal;
	}

	public bool Enter()
	{
		if ((Status & ESunSpiritStateStatus.Entering) != 0)
		{
			return false;
		}
		Status |= ESunSpiritStateStatus.Entering;
		bool result = OnEnter();
		Status |= ESunSpiritStateStatus.Entered;
		return result;
	}

	protected virtual bool OnEnter()
	{
		return true;
	}

	public void Exit()
	{
		if ((Status & ESunSpiritStateStatus.Exiting) == 0)
		{
			Status |= ESunSpiritStateStatus.Exiting;
			OnExit();
			Status |= ESunSpiritStateStatus.Exited;
		}
	}

	protected virtual void OnExit()
	{
	}

	public void Tick(float deltaSeconds)
	{
		if (IsTickable())
		{
			OnTick(deltaSeconds);
		}
	}

	[OverrideFunction]
	protected virtual void OnTick(float deltaSeconds)
	{
	}

	public virtual bool IsSameState(SunSpiritBaseState otherState)
	{
		if (StateType == otherState.StateType)
		{
			return otherState.GetType() == GetType();
		}
		return false;
	}

	public bool IsTickable()
	{
		if ((Status & ESunSpiritStateStatus.Entered) != 0 && (Status & ESunSpiritStateStatus.Exited) == 0)
		{
			return NeedTick;
		}
		return false;
	}
}
