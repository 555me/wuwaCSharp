public interface IActiveBuff
{
	long? InstigatorId { get; }

	BuffDefinition Config { get; }

	float Duration { get; }

	int StackCount { get; }

	long Id { get; }

	int Handle { get; }

	int ServerId { get; }

	int Level { get; }

	long? MessageId { get; }

	long? PreMessageId { get; }

	float CreateTimestamp { get; }

	Entity? GetInstigator();

	CharacterBuffComponent? GetInstigatorBuffComponent();

	CharacterActorComponent? GetInstigatorActorComponent();

	Entity? GetOwner();

	IBuffComponent? GetOwnerBuffComponent();

	string GetOwnerDebugName();

	bool IsActive();

	float GetRemainDuration();

	bool IsValid();

	bool IsInstantBuff();

	void SetBuffTimeScale(int buffHandle, float timeScale);

	void RemoveBuffTimeScale(int buffHandle);
}
