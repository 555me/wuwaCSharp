namespace CSharpScript.Game.Ui;

public abstract class UiSwitcherBase(string name)
{
	private UiPanelBase? Owner;

	public readonly string Name = name;

	public bool IsApplied => Owner != null;

	internal bool Apply(UiPanelBase owner)
	{
		if (Owner != null)
		{
			return false;
		}
		Owner = owner;
		ApplyInternal();
		return true;
	}

	internal bool Restore(UiPanelBase owner)
	{
		if (Owner != owner)
		{
			return false;
		}
		RestoreInternal();
		Owner = null;
		return true;
	}

	protected abstract void ApplyInternal();

	protected abstract void RestoreInternal();
}
