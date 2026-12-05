using UnrealEngine;

public interface IDiscardPair
{
	UUIItem NotActive { get; set; }

	UUIItem Active { get; set; }
}
