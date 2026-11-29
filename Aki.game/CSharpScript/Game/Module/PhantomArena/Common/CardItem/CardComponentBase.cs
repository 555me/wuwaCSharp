using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem;

public abstract class CardComponentBase<TData> : UiPanelBase, ICardComponentBase
{
	public abstract void Refresh(TData data);
}
public abstract class CardComponentBase : CardComponentBase<object>
{
}
