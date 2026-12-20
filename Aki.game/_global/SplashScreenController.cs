using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Ui;

[Controller(0)]
public class SplashScreenController : ControllerBase
{
	protected SplashScreenQueue SplashScreenQueue = new SplashScreenQueue();

	public bool IsForbidAddTask = true;

	private static SplashScreenController? _Instance;

	public static SplashScreenController Instance => _Instance;

	protected override bool OnInit()
	{
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		return true;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.ResetModuleByResetToBattleView, (Action)OnResetModuleByResetToBattleView);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.ResetModuleByResetToBattleView, (Action)OnResetModuleByResetToBattleView);
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
	}

	private void OnWorldDoneAndCloseLoading()
	{
		Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "WorldDoneAndCloseLoading 尝试运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
		TryRunSplashScreenTask();
	}

	private void OnActiveBattleView()
	{
		Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "ActiveBattleView 尝试运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
		TryRunSplashScreenTask();
	}

	private void OnResetModuleByResetToBattleView()
	{
		Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "ResetModuleByResetToBattleView 尝试运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
		TryRunSplashScreenTask();
	}

	private void OnBeforeLoadMap()
	{
		ClearAllTasks();
	}

	public void PushSplashScreenTask(SplashScreenTask splashScreenTask, bool isInstantly = false)
	{
		_ = splashScreenTask.Type;
		SplashScreenQueue.EnQueue(splashScreenTask);
		if (isInstantly)
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "添加开屏动画任务且立即执行", new ReadOnlySpan<(string, object)>(("TaskSourceModule", (object)splashScreenTask.SourceModule)));
			TryRunSplashScreenTask();
		}
	}

	public void FinishCurTask(ESplashScreenSourceModuleType taskSourceModule = ESplashScreenSourceModuleType.None)
	{
		if (SplashScreenQueue.FinishTask(taskSourceModule))
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "FinishCurTask 尝试运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
			TryRunSplashScreenTask();
		}
	}

	public void TryRunSplashScreenTask()
	{
		if (SplashScreenQueue.TaskQueue == null || SplashScreenQueue.TaskQueue.Count == 0)
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "开屏任务队列为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!GameModeModel.Instance.WorldDoneAndLoadingClosed)
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "世界未加载完成，且加载界面未关闭", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "未在战斗主界面，不运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!UiManager.Instance.IsNormalContainerEmpty())
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "待打开界面队列不为空，不运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "当前角色实体不存在，不运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BaseTagComponent component = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) || component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "处于战斗中，不运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (GameModeController.Instance.IsInInstance())
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "处于副本中，不运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (MovieModeController.Instance.IsInMovieMode())
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)88, "处于电影模式中，不运行开屏动画任务", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int[] runningGroupIdList = GuideModel.Instance.GetRunningGroupIdList();
		if (runningGroupIdList.Length != 0)
		{
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "处于引导中，不运行开屏动画任务，引导GroupId: " + string.Join(", ", runningGroupIdList), default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SplashScreenQueue.ProcessQueue();
		}
	}

	public void ClearAllTasks()
	{
		SplashScreenQueue.ClearAllTask();
	}

	public static SplashScreenController GetOrCreateInstance()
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
		_Instance = new SplashScreenController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SplashScreenController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
