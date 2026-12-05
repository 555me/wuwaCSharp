using System.Collections.Generic;

namespace CSharpScript.Game.Capability;

public abstract class Capability(ICapabilityGameObject? ownerGameObject = null) : IGameCapability
{
	private CapabilityCommonDefine.ECapabilityState State;

	private readonly List<ICapabilityBlockEntry> BlockedBy = new List<ICapabilityBlockEntry>();

	private ICapabilityConfig? CachedConfig;

	public ICapabilityGameObject? OwnerGameObject = ownerGameObject;

	protected virtual ICapabilityConfig GetDefaultConfig()
	{
		return new CapabilityConfig
		{
			Tags = new List<int>(),
			TickGroup = null,
			TickGroupOrder = 100,
			InterruptsTags = new List<int>()
		};
	}

	public ICapabilityConfig GetConfig()
	{
		if (CachedConfig == null)
		{
			CachedConfig = GetDefaultConfig();
		}
		return CachedConfig;
	}

	public abstract void Setup();

	public abstract void PreTick(float deltaMilliseconds);

	public abstract bool ShouldActivate();

	public abstract bool ShouldDeactivate();

	public abstract void OnActivated();

	public virtual void Activate()
	{
	}

	public virtual void Deactivate()
	{
	}

	public abstract void OnDeactivated();

	public abstract void TickActive(float deltaMilliseconds);

	public bool IsActive()
	{
		return State == CapabilityCommonDefine.ECapabilityState.Active;
	}

	public bool IsBlocked()
	{
		return BlockedBy.Count > 0;
	}

	public CapabilityCommonDefine.ECapabilityState GetState()
	{
		return State;
	}

	public string GetCapabilityId()
	{
		return OwnerGameObject?.GetId() + ":" + GetType().Name;
	}

	public void InternalMarkSetupDone()
	{
		if (State == CapabilityCommonDefine.ECapabilityState.Inactive)
		{
			State = CapabilityCommonDefine.ECapabilityState.Deactivated;
		}
	}

	public void InternalSetActive()
	{
		if (State != CapabilityCommonDefine.ECapabilityState.Active)
		{
			State = CapabilityCommonDefine.ECapabilityState.Active;
		}
	}

	public void InternalSetDeactivated()
	{
		if (State == CapabilityCommonDefine.ECapabilityState.Active)
		{
			State = CapabilityCommonDefine.ECapabilityState.Deactivated;
		}
	}

	public void InternalAddBlock(ICapabilityBlockEntry entry)
	{
		BlockedBy.Add(entry);
	}

	public void InternalRemoveBlock(int tag, object instigator)
	{
		for (int num = BlockedBy.Count - 1; num >= 0; num--)
		{
			ICapabilityBlockEntry capabilityBlockEntry = BlockedBy[num];
			if (capabilityBlockEntry.Tag == tag && capabilityBlockEntry.Instigator == instigator)
			{
				BlockedBy.RemoveAt(num);
				break;
			}
		}
	}
}
