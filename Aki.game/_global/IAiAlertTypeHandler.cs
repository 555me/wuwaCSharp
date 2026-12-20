public interface IAiAlertTypeHandler
{
	void Activate()
	{
	}

	void ProcessAlert();

	void Deactivate();

	void ResetAlertState()
	{
	}

	float GetSquaredAlertDistanceLimitWhenNoDecay()
	{
		return 0f;
	}

	bool ShouldSetMaxAlertOnEnterFight()
	{
		return false;
	}

	bool ShouldSuppressAlertUpdate()
	{
		return false;
	}

	bool ShouldDisableAlert()
	{
		return false;
	}

	void DisableAlert()
	{
	}

	void FightStateChanged(bool inFight, bool enteredFightBeforeMaxAlert)
	{
	}
}
