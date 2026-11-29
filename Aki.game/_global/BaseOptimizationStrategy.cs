using CSharpScript.Core.Framework;

[OverrideFunctionRoot]
public class BaseOptimizationStrategy
{
	public readonly bool NeedEnable;

	public readonly bool NeedTriggerMyPlayerInOutRange;

	public readonly bool NeedTriggerEntityInOutRange;

	public readonly bool NeedDisable;

	public virtual bool NeedEnableInternal => false;

	public virtual bool NeedMyPlayerInOutRangeLocalInternal => false;

	public virtual bool NeedEntityInOutRangeLocalInternal => false;

	public virtual bool NeedDisableInternal => false;

	public BaseOptimizationStrategy()
	{
		NeedEnable = NeedEnableInternal;
		NeedTriggerMyPlayerInOutRange = NeedMyPlayerInOutRangeLocalInternal;
		NeedTriggerEntityInOutRange = NeedEntityInOutRangeLocalInternal;
		NeedDisable = NeedDisableInternal;
	}

	public void Enable()
	{
		if (NeedEnable)
		{
			OnEnable();
		}
	}

	public void MyPlayerEntityInOutRange(bool isEnter)
	{
		if (NeedTriggerMyPlayerInOutRange)
		{
			OnMyPlayerInOutRangeLocal(isEnter);
		}
	}

	public void EntityInOutRange(bool isEnter, EntityHandle handle)
	{
		if (NeedTriggerEntityInOutRange)
		{
			OnEntityInOutRangeLocal(isEnter, handle);
		}
	}

	public void Disable()
	{
		if (NeedDisable)
		{
			OnDisable();
		}
	}

	[OverrideFunction]
	protected virtual void OnEnable()
	{
	}

	[OverrideFunction]
	protected virtual void OnMyPlayerInOutRangeLocal(bool isEnter)
	{
	}

	[OverrideFunction]
	protected virtual void OnEntityInOutRangeLocal(bool isEnter, EntityHandle handle)
	{
	}

	[OverrideFunction]
	protected virtual void OnDisable()
	{
	}
}
