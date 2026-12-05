public interface IGameCapability
{
	bool ShouldActivate();

	void Activate();

	void OnActivated();

	bool ShouldDeactivate();

	void Deactivate();

	bool? ShouldTickActive()
	{
		return false;
	}

	void OnDeactivated();

	void TickActive(float deltaTime);
}
