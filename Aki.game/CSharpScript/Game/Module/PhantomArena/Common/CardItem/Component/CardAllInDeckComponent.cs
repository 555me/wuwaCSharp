namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CardAllInDeckComponent : CardComponentBase<ICardAllInDeckComponentData>
{
	public override void Refresh(ICardAllInDeckComponentData data)
	{
		SetActive(data.IsAllInDeck && data.ShowComponent);
	}
}
