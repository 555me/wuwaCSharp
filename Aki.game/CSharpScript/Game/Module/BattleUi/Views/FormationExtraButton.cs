namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class FormationExtraButton : BattleChildView
{
	protected FormationUnitNodeHandle? Handle;

	public virtual void InitHandle(FormationUnitNodeHandle handle)
	{
		Handle = handle;
	}

	public virtual void SetVisible(bool visibility)
	{
		SetActive(visibility);
		Handle?.SetNodeVisible(visibility);
	}

	public virtual void Tick(float delta)
	{
	}
}
