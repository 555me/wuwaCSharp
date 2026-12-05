using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

[Controller(0)]
public class PanoramicUiDeferController : ControllerBase
{
	private readonly HashSet<EUiViewName> WhiteList = new HashSet<EUiViewName> { EUiViewName.PlotViewHUD };

	private readonly List<(EUiViewName Name, object? Param)> DeferredQueue = new List<(EUiViewName, object)>();

	private readonly HashSet<EUiViewName> DeferredNameSet = new HashSet<EUiViewName>();

	private readonly HashSet<EUiViewName> ReplayWhiteSet = new HashSet<EUiViewName>();

	private bool Registered;

	private static PanoramicUiDeferController? _Instance;

	public static PanoramicUiDeferController Instance => _Instance;

	public void StartDefer()
	{
		if (Registered)
		{
			return;
		}
		Registered = true;
		ReplayWhiteSet.Clear();
		foreach (string panoramicUiDeferWhite in CommonConfig.Instance.GetPanoramicUiDeferWhiteList())
		{
			EUiViewName eUiViewName = (EUiViewName)panoramicUiDeferWhite;
			if (UiConfig.Instance.TryGetViewInfo(eUiViewName) == null)
			{
				Log.Instance.Warn((ELogModule)307, (ELogAuthor)75, "[环视] 重放白名单配置了无效界面名", new ReadOnlySpan<(string, object)>(("name", (object)panoramicUiDeferWhite)));
			}
			else
			{
				ReplayWhiteSet.Add(eUiViewName);
			}
		}
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.All, CheckCanOpen, "环视期间延迟打开界面");
		Log.Instance.Info((ELogModule)307, (ELogAuthor)75, "[环视] 开始拦截并延迟其他UI的打开", default(ReadOnlySpan<(string, object)>));
	}

	public void StopDeferAndReplay()
	{
		if (Registered)
		{
			Registered = false;
			UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.All, CheckCanOpen);
			(EUiViewName Name, object? Param)[] array = DeferredQueue.ToArray();
			DeferredQueue.Clear();
			DeferredNameSet.Clear();
			(EUiViewName, object)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(EUiViewName, object) tuple = array2[i];
				Log.Instance.Info((ELogModule)307, (ELogAuthor)75, "[环视] 重放延迟打开的UI", new ReadOnlySpan<(string, object)>(("name", (object)tuple.Item1)));
				UiManager.Instance.OpenView(tuple.Item1, tuple.Item2);
			}
		}
	}

	public void ClearWithoutReplay()
	{
		if (Registered)
		{
			Registered = false;
			UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.All, CheckCanOpen);
			Log.Instance.Info((ELogModule)307, (ELogAuthor)75, "[环视] 清理延迟队列(不重放)", default(ReadOnlySpan<(string, object)>));
		}
		DeferredQueue.Clear();
		DeferredNameSet.Clear();
	}

	protected override bool OnClear()
	{
		ClearWithoutReplay();
		return ((ControllerBase)this).OnClear();
	}

	protected override bool OnLeaveLevel()
	{
		ClearWithoutReplay();
		return ((ControllerBase)this).OnLeaveLevel();
	}

	private bool CheckCanOpen(EUiViewName viewName, object? param)
	{
		if (WhiteList.Contains(viewName))
		{
			return true;
		}
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo == null)
		{
			return true;
		}
		if (uiViewInfo.Type != ELayerType.Normal && uiViewInfo.TimeDilation == 1f)
		{
			return true;
		}
		if (!ReplayWhiteSet.Contains(viewName))
		{
			Log.Instance.Info((ELogModule)307, (ELogAuthor)75, "[环视] 拦截UI(不在重放白名单, 不重放)", new ReadOnlySpan<(string, object)>(("name", (object)viewName)));
			return false;
		}
		if (!DeferredNameSet.Contains(viewName))
		{
			DeferredNameSet.Add(viewName);
			DeferredQueue.Add((viewName, param));
		}
		Log.Instance.Info((ELogModule)307, (ELogAuthor)75, "[环视] 拦截UI并加入延迟队列", new ReadOnlySpan<(string, object)>(("name", (object)viewName)));
		return false;
	}

	public static PanoramicUiDeferController GetOrCreateInstance()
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
		_Instance = new PanoramicUiDeferController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PanoramicUiDeferController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
