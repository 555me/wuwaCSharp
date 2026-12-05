public interface IStackableChessAgent : IChessAgent
{
	Vector? GetStackableLocation();

	Rotator? GetStackableRotator(bool isSameDirection);

	void AttachToTarget(IStackableChessAgent target);

	void DetachFromTarget(IStackableChessAgent target);

	void OnPreviousMoveStateChange(IStackableChessAgent movingAgent, bool IsMoving, bool previousIsForward, bool isSameDirection);

	bool IsPerformRecursion(int type);

	void OnPreviousPerformStateChange(IStackableChessAgent agent, int type, bool isPerforming);
}
