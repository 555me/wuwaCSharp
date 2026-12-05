using CSharpScript.Game.Capability;

public delegate T TCapabilityCtor<T>(ICapabilityGameObject owner) where T : Capability;
