namespace CSharpScript.Game.Module.PhantomArena.Battle.Card;

public class PhantomArenaCardComponentLogic
{
	protected PhantomArenaCardShowComponent Component;

	protected bool IsActive;

	public bool IsNeedAutoHide = true;

	public void SetCardShowComponent(PhantomArenaCardShowComponent component)
	{
		Component = component;
		SetActive(IsActive);
	}

	public void SetActive(bool isActive)
	{
		IsActive = isActive;
		if (Component == null)
		{
			return;
		}
		if (isActive)
		{
			if (IsNeedAutoHide)
			{
				Component.PlayStart();
			}
			else
			{
				Component.PlayLoop();
			}
		}
		else
		{
			Component.PlayClose();
		}
	}
}
