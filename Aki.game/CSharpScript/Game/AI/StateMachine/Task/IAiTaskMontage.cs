namespace CSharpScript.Game.AI.StateMachine.Task;

public interface IAiTaskMontage
{
	bool Playing { get; set; }

	bool HasResource { get; }

	float RemainedTrigger { get; set; }

	double GetTimeElapsing();

	double GetTimeLength();

	double GetTimeRemaining();
}
