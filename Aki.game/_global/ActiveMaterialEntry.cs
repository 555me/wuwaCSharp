using UnrealEngine;

public class ActiveMaterialEntry : IActiveMaterialEntry
{
	public UObject Data { get; set; }

	public bool IsGroup { get; set; }

	public bool WithAnimObject { get; set; }
}
