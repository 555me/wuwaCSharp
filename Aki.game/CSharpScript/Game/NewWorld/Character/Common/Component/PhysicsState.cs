namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class PhysicsState
{
	public bool Active;

	public bool QuitCache;

	public void InitBaseState(bool active)
	{
		Active = active;
		QuitCache = false;
	}

	public void ClearAnimState()
	{
		QuitCache = false;
	}

	public void SetNewState(bool active)
	{
		if (Active && !active)
		{
			QuitCache = true;
		}
		Active = active;
	}

	public void StateInherit(PhysicsState preState)
	{
		Active = preState.Active;
		QuitCache = preState.QuitCache;
	}
}
