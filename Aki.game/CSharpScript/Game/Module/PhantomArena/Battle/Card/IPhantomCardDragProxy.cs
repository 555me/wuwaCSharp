using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Card;

public interface IPhantomCardDragProxy : IPhantomCardProxyBase
{
	void PointerBeginDrag(int id, ULGUIPointerEventData eventData);

	void PointerDragCard(int id, ULGUIPointerEventData eventData);

	void PointerEndDrag(int id, ULGUIPointerEventData eventData);
}
