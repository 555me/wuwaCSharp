using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MovieMode;

namespace CSharpScript.Game.Ui.Common.HudOnlyPopup;

[Controller(0)]
public class HudOnlyPopupController : UiControllerBase
{
	private readonly HudOnlyPopupQueue Queue = new HudOnlyPopupQueue();

	private static HudOnlyPopupController? _Instance;

	public static HudOnlyPopupController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnAnyViewClose);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnAnyViewClose);
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		Queue.Clear();
	}

	public void Push(HudOnlyPopupTask task)
	{
		Queue.Push(task);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ViewName", task.ViewName);
		buffer[1] = ("DedupKey", task.DedupKey ?? string.Empty);
		buffer[2] = ("QueueLen", Queue.Length);
		instance.Info((ELogModule)40, (ELogAuthor)108, "[HudOnlyPopup] 任务入队", (ReadOnlySpan<(string, object)>)buffer);
		TryFlush();
	}

	public bool Cancel(string dedupKey)
	{
		return Queue.RemoveByKey(dedupKey);
	}

	public void ClearAll()
	{
		Queue.Clear();
	}

	public bool CanShowNow()
	{
		UiViewBase uiViewBase = UiModel.Instance.NormalStack.Peek();
		if (uiViewBase == null || !uiViewBase.ViewInfo.Name.Equals(UiModel.Instance.MainViewName))
		{
			return false;
		}
		if (UiModel.Instance.PopList.Count > 0)
		{
			return false;
		}
		if (MovieModeController.Instance.IsInMovieMode())
		{
			return false;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.GuideFocusView))
		{
			return false;
		}
		return true;
	}

	private void OnAnyViewClose(EUiViewName viewName, int viewId)
	{
		if (!Queue.IsEmpty)
		{
			TryFlush();
		}
	}

	private void OnActiveBattleView()
	{
		if (!Queue.IsEmpty)
		{
			TryFlush();
		}
	}

	private void TryFlush()
	{
		int length = Queue.Length;
		while (length-- > 0 && !Queue.IsEmpty && CanShowNow())
		{
			HudOnlyPopupTask hudOnlyPopupTask = Queue.Shift();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ViewName", hudOnlyPopupTask.ViewName);
			buffer[1] = ("DedupKey", hudOnlyPopupTask.DedupKey ?? string.Empty);
			instance.Info((ELogModule)40, (ELogAuthor)108, "[HudOnlyPopup] 任务出队播放", (ReadOnlySpan<(string, object)>)buffer);
			UiManager.Instance.OpenView(hudOnlyPopupTask.ViewName, hudOnlyPopupTask.ViewParam);
		}
	}

	public static HudOnlyPopupController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new HudOnlyPopupController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HudOnlyPopupController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
