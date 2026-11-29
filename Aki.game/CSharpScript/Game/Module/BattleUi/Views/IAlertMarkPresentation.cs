namespace CSharpScript.Game.Module.BattleUi.Views;

public interface IAlertMarkPresentation
{
	EAlertnessType AlertnessType { get; }

	bool IsScreenSpace { get; }

	void Initialize()
	{
	}

	EAlertMarkApplyResult Apply(int entityId);

	void Remove(int entityId);

	void Tick();

	void SetHudVisible(bool visible)
	{
	}

	bool HasMarks()
	{
		return false;
	}

	void Reset();
}
