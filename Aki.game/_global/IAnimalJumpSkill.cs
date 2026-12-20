using UnrealEngine;

public interface IAnimalJumpSkill
{
	bool HasJumpTarget { get; }

	Vector JumpTarget { get; }

	Entity GetOwnerEntity();

	void SetJumpTarget(IVector vec);

	float TraceJumpGroundZ(Vector endPos);

	void PrepareJumpMovement();

	void DoJumpLand();
}
