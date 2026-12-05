namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CardLockComponent : CardComponentBase<bool>
{
	public override void Refresh(bool isLocked)
	{
		SetActive(isLocked);
	}
}
