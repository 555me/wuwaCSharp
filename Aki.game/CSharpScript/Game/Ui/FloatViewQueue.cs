using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class FloatViewQueue
{
	private class UiViewBaseWrapper : IUiViewBase
	{
		public UiViewBase ViewBase { get; set; }

		public int Priority { get; set; }

		public bool OnlyShowInMain { get; set; }
	}

	private List<IUiViewBase> WaitViewList = new List<IUiViewBase>();

	public int Size => WaitViewList.Count;

	public void Push(UiViewBase view, int priority, bool onlyShowInMain)
	{
		int num = WaitViewList.Count;
		while (num > 0 && WaitViewList[num - 1].Priority < priority)
		{
			num--;
		}
		WaitViewList.Insert(num, new UiViewBaseWrapper
		{
			ViewBase = view,
			Priority = priority,
			OnlyShowInMain = onlyShowInMain
		});
	}

	public IUiViewBase Pop(bool inMainView)
	{
		for (int i = 0; i < WaitViewList.Count; i++)
		{
			IUiViewBase uiViewBase = WaitViewList[i];
			if (!uiViewBase.OnlyShowInMain || inMainView)
			{
				DeleteView(uiViewBase);
				return uiViewBase;
			}
		}
		return null;
	}

	private bool DeleteView(IUiViewBase view)
	{
		int num = WaitViewList.IndexOf(view);
		if (num < 0)
		{
			return false;
		}
		WaitViewList.RemoveAt(num);
		return true;
	}

	public bool Delete(EUiViewName name, int? viewId = null)
	{
		for (int i = 0; i < WaitViewList.Count; i++)
		{
			IUiViewBase uiViewBase = WaitViewList[i];
			if (!(uiViewBase.ViewBase.ViewInfo.Name != name) && (!viewId.HasValue || uiViewBase.ViewBase.GetViewId() == viewId.Value))
			{
				DeleteView(uiViewBase);
				UiManager.Instance.RemoveView(uiViewBase.ViewBase.GetViewId());
				return true;
			}
		}
		return false;
	}

	public bool Has(EUiViewName name)
	{
		for (int i = 0; i < WaitViewList.Count; i++)
		{
			if (WaitViewList[i].ViewBase.ViewInfo.Name == name)
			{
				return true;
			}
		}
		return false;
	}

	public void Clear(List<UiViewBase> droppedViews)
	{
		for (int num = WaitViewList.Count - 1; num >= 0; num--)
		{
			UiViewBase viewBase = WaitViewList[num].ViewBase;
			if (!viewBase.ViewInfo.IsPermanent)
			{
				WaitViewList.RemoveAt(num);
				UiManager.Instance.RemoveView(viewBase.GetViewId());
				droppedViews.Add(viewBase);
			}
		}
	}
}
