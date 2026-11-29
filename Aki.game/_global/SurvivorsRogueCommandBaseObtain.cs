using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

public class SurvivorsRogueCommandBaseObtain : SurvivorsRogueCommandBase
{
	public List<int> SelectIds = new List<int>();

	protected SurvivorsRogueGeneralObtainView? ObtainViewProxy => ViewProxy as SurvivorsRogueGeneralObtainView;

	public SurvivorsRogueCommandBaseObtain(ESurvivorsRogueCommandType type)
		: base(type)
	{
	}

	protected override void OnStartExecute()
	{
		TryOpenViewOrRefresh();
	}

	protected override void Back2Fore()
	{
		if (ObtainViewProxy == null)
		{
			TryOpenViewOrRefresh();
		}
	}

	private void TryOpenViewOrRefresh()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.SurvivorsRogueGeneralObtainView))
		{
			OpenView(EUiViewName.SurvivorsRogueGeneralObtainView, isMultipleView: false);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.SurvivorsRebindCommandView, IncId);
		}
	}

	protected override void OnFinish()
	{
		RequestCommand(SelectIds.ToArray());
	}

	protected ISurvivorsChooseData GetChooseData(SurvivorsOption info, ESurvivorsObtainMode? forceMode = null)
	{
		return new SurvivorsChooseData((ESurvivorsObtainMode)(((int?)forceMode) ?? ((info.MaxSelectCount >= info.GoodsDetails.Count) ? 1 : 0)));
	}

	public virtual ISurvivorsObtainViewInfo? GetViewInfo()
	{
		return null;
	}
}
