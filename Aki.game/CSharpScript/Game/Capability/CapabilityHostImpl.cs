using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Capability;

public class CapabilityHostImpl : ICapabilityGameObject, IClear
{
	private readonly Dictionary<Type, CapabilityData> DataComponents = new Dictionary<Type, CapabilityData>();

	private readonly Dictionary<Type, Capability> Capabilities = new Dictionary<Type, Capability>();

	private readonly ICapabilityHostInitParam Init;

	public CapabilityHostImpl(ICapabilityHostInitParam Init)
	{
		this.Init = Init;
	}

	public string GetId()
	{
		if (!(Init.Id is Func<string> func))
		{
			return (string)Init.Id;
		}
		return func();
	}

	public bool IsValid()
	{
		return Init.IsValid?.Invoke() ?? true;
	}

	public AActor? GetBoundActor()
	{
		return Init.GetBoundActor?.Invoke();
	}

	public T AddCapabilityData<T>(Type ctor) where T : CapabilityData
	{
		if (DataComponents.ContainsKey(ctor))
		{
			return DataComponents[ctor] as T;
		}
		T val = (T)Activator.CreateInstance(ctor, this);
		DataComponents[ctor] = val;
		val.OnAdded();
		return val;
	}

	public T? GetCapabilityData<T>(Type ctor) where T : CapabilityData
	{
		CapabilityData valueOrDefault = DataComponents.GetValueOrDefault(ctor);
		if (valueOrDefault != null)
		{
			return valueOrDefault as T;
		}
		return null;
	}

	public T GetOrAddCapabilityData<T>(Type ctor) where T : CapabilityData
	{
		return GetCapabilityData<T>(ctor) ?? AddCapabilityData<T>(ctor);
	}

	public bool HasCapabilityData<T>(Type ctor) where T : CapabilityData
	{
		return DataComponents.ContainsKey(ctor);
	}

	public T AddCapability<T>(Type ctor) where T : Capability
	{
		Capability valueOrDefault = Capabilities.GetValueOrDefault(ctor);
		if (valueOrDefault != null)
		{
			return valueOrDefault as T;
		}
		T val = (T)Activator.CreateInstance(ctor, this);
		Capabilities[ctor] = val;
		val.Setup();
		val.InternalMarkSetupDone();
		CapabilityController.Instance.OnCapabilityAdded(val);
		return val;
	}

	public bool RemoveCapability<T>(Type ctor) where T : Capability
	{
		Capability valueOrDefault = Capabilities.GetValueOrDefault(ctor);
		if (valueOrDefault == null)
		{
			return false;
		}
		Capabilities.Remove(ctor);
		CapabilityController.Instance.OnCapabilityRemoved(valueOrDefault);
		if (valueOrDefault.IsActive())
		{
			valueOrDefault.OnDeactivated();
			valueOrDefault.InternalSetDeactivated();
		}
		return true;
	}

	public IReadOnlyDictionary<Type, Capability> GetCapabilities()
	{
		return Capabilities;
	}

	public T? GetCapability<T>(Type ctor) where T : Capability
	{
		return Capabilities.GetValueOrDefault(ctor) as T;
	}

	public void BlockCapabilities(int tag, object instigator)
	{
		foreach (Capability value in Capabilities.Values)
		{
			if (value.GetConfig().Tags.Contains(tag))
			{
				value.InternalAddBlock(new ICapabilityBlockEntry
				{
					Tag = tag,
					Instigator = instigator
				});
				CapabilityController.Instance.OnCapabilityBlocked(value, tag);
				if (value.IsActive())
				{
					value.OnDeactivated();
					value.InternalSetDeactivated();
				}
			}
		}
	}

	public void UnblockCapabilities(int tag, object instigator)
	{
		foreach (Capability value in Capabilities.Values)
		{
			if (value.GetConfig().Tags.Contains(tag))
			{
				value.InternalRemoveBlock(tag, instigator);
				if (!value.IsBlocked())
				{
					CapabilityController.Instance.OnCapabilityUnblocked(value, tag);
				}
			}
		}
	}

	public bool IsCapabilityState(Capability cap, CapabilityCommonDefine.ECapabilityState state)
	{
		return cap.GetState() == state;
	}

	public void Register()
	{
		CapabilityController.Instance.RegisterGameObject(this);
	}

	public void Unregister()
	{
		foreach (Capability value in Capabilities.Values)
		{
			CapabilityController.Instance.OnCapabilityRemoved(value);
			if (value.IsActive())
			{
				value.OnDeactivated();
				value.InternalSetDeactivated();
			}
		}
		Capabilities.Clear();
		foreach (CapabilityData value2 in DataComponents.Values)
		{
			value2.OnRemoved();
		}
		DataComponents.Clear();
		CapabilityController.Instance.UnregisterGameObject(this);
	}

	public void TickOutside(float deltaMilliseconds)
	{
		CapabilityController.Instance.TickHostDefaultGroup(this, deltaMilliseconds);
	}

	public bool ClearObject()
	{
		Unregister();
		return true;
	}
}
