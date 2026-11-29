using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card;

public interface IPhantomCardProxy : IPhantomCardProxyBase
{
	void PointerClickCard(int id, EToggleState state);

	void PointerEnterCard(int id);

	void PointerDownCard(int id, ULGUIPointerEventData eventData);
}
