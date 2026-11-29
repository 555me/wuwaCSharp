using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Canvas;

public interface IAreaCanvas
{
	bool CheckCanvasSortOrder(List<EPhantomArenaInteractTag> tagList, ISkillTriggerInfo skillTriggerInfo);

	void HandleSortOrder();

	void CancelSortOrder();

	void ReceiveUiInteract(ISkillInteractMainUiInteract? uiInteract);
}
