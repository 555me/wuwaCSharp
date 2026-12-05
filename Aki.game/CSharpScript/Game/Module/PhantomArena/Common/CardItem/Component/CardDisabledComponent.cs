namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CardDisabledComponent : CardComponentBase<ICardDisabledComponentData>
{
	public override void Refresh(ICardDisabledComponentData data)
	{
		SetActive(data.Disabled && data.ShowComponent);
	}
}
