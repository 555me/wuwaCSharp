using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.SkillInteract;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Canvas;

public class PhantomArenaCanvasManager
{
	protected List<IAreaCanvas> AreaCanvasList = new List<IAreaCanvas>();

	public void AddAreaCanvas(IAreaCanvas areaCanvas)
	{
		AreaCanvasList.Add(areaCanvas);
	}

	public void ClearAreaCanvas()
	{
		AreaCanvasList = new List<IAreaCanvas>();
	}

	public void SortOrderAreaCanvas(List<EPhantomArenaInteractTag> tagList, ISkillTriggerInfo skillTriggerInfo, ISkillInteractMainUiInteract uiInteract)
	{
		foreach (IAreaCanvas areaCanvas in AreaCanvasList)
		{
			if (areaCanvas.CheckCanvasSortOrder(tagList, skillTriggerInfo))
			{
				areaCanvas.HandleSortOrder();
				areaCanvas.ReceiveUiInteract(uiInteract);
			}
		}
	}

	public void ResetAreaCanvas()
	{
		foreach (IAreaCanvas areaCanvas in AreaCanvasList)
		{
			areaCanvas.CancelSortOrder();
			areaCanvas.ReceiveUiInteract(null);
		}
	}
}
