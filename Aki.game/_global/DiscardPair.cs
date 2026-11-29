using UnrealEngine;

public class DiscardPair : IDiscardPair
{
	public UUIItem NotActive { get; set; }

	public UUIItem Active { get; set; }
}
