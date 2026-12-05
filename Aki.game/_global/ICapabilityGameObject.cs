using System;
using System.Collections.Generic;
using CSharpScript.Game.Capability;
using UnrealEngine;

public interface ICapabilityGameObject
{
	string GetId();

	AActor? GetBoundActor();

	bool IsValid();

	T AddCapabilityData<T>(Type ctor) where T : CapabilityData;

	T? GetCapabilityData<T>(Type ctor) where T : CapabilityData;

	bool HasCapabilityData<T>(Type ctor) where T : CapabilityData;

	T GetOrAddCapabilityData<T>(Type ctor) where T : CapabilityData;

	T AddCapability<T>(Type ctor) where T : Capability;

	bool RemoveCapability<T>(Type ctor) where T : Capability;

	IReadOnlyDictionary<Type, Capability> GetCapabilities();

	T? GetCapability<T>(Type ctor) where T : Capability;

	void BlockCapabilities(int tag, object instigator);

	void UnblockCapabilities(int tag, object instigator);

	bool IsCapabilityState(Capability cap, CapabilityCommonDefine.ECapabilityState state);
}
