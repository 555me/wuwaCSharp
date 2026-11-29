using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Capability;

public class EntityCapabilityHostComponent : EntityComponent, ICapabilityGameObject
{
	private readonly CapabilityHostImpl Host;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public EntityCapabilityHostComponent()
	{
		Host = new CapabilityHostImpl(new CapabilityHostInitParam
		{
			Id = (Func<string>)(() => $"Entity#{((ObjectBase)(((EntityComponent)this).Entity?)).Id}"),
			IsValid = () => ((EntityComponent)this).Active,
			GetBoundActor = () =>
			{
				Entity entity = ((EntityComponent)this).Entity;
				return (entity == null) ? null : entity.GetComponent<BaseActorComponent>()?.Owner;
			}
		});
	}

	protected override bool OnStart()
	{
		Host.Register();
		return true;
	}

	protected override bool OnEnd()
	{
		Host.Unregister();
		return true;
	}

	protected override void OnTick(float deltaMilliseconds)
	{
		Host.TickOutside(deltaMilliseconds);
	}

	public string GetId()
	{
		return Host.GetId();
	}

	public bool IsValid()
	{
		return Host.IsValid();
	}

	public AActor? GetBoundActor()
	{
		return Host.GetBoundActor();
	}

	public T AddCapabilityData<T>(Type ctor) where T : CapabilityData
	{
		return Host.AddCapabilityData<T>(ctor);
	}

	public T? GetCapabilityData<T>(Type ctor) where T : CapabilityData
	{
		return Host.GetCapabilityData<T>(ctor);
	}

	public T GetOrAddCapabilityData<T>(Type ctor) where T : CapabilityData
	{
		return Host.GetOrAddCapabilityData<T>(ctor);
	}

	public bool HasCapabilityData<T>(Type ctor) where T : CapabilityData
	{
		return Host.HasCapabilityData<T>(ctor);
	}

	public T AddCapability<T>(Type ctor) where T : Capability
	{
		return Host.AddCapability<T>(ctor);
	}

	public bool RemoveCapability<T>(Type ctor) where T : Capability
	{
		return Host.RemoveCapability<T>(ctor);
	}

	public IReadOnlyDictionary<Type, Capability> GetCapabilities()
	{
		return Host.GetCapabilities();
	}

	public T? GetCapability<T>(Type ctor) where T : Capability
	{
		return Host.GetCapability<T>(ctor);
	}

	public void BlockCapabilities(int tag, object instigator)
	{
		Host.BlockCapabilities(tag, instigator);
	}

	public void UnblockCapabilities(int tag, object instigator)
	{
		Host.UnblockCapabilities(tag, instigator);
	}

	public bool IsCapabilityState(Capability cap, CapabilityCommonDefine.ECapabilityState state)
	{
		return Host.IsCapabilityState(cap, state);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((EntityCapabilityHostComponent)(object)componentTemplate).Host != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Host), "Host"))
		{
			return false;
		}
		return true;
	}
}
