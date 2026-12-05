using UnrealEngine;

public interface ILoadModeHandler
{
	void EnterMode(UObject worldContext);

	void ExitMode(UObject worldContext);
}
