using CSharpScript.Game.Capability;

public delegate T TCapabilityDataCtor<T>(ICapabilityGameObject owner) where T : CapabilityData;
