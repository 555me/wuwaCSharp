using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Controller(0)]
public class MarqueeController : UiControllerBase
{
	private const int INTERVAL_OFFSET = 5;

	private static MarqueeController? _Instance;

	public static MarqueeController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LocalStorageInitPlayerId, (Action)InitScrollingTimeMap);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)LaunchMarquee);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)CancelCurrentTimer);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LocalStorageInitPlayerId, (Action)InitScrollingTimeMap);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)LaunchMarquee);
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)CancelCurrentTimer);
	}

	private void InitScrollingTimeMap()
	{
		MarqueeModel.Instance.InitMarqueeStorageDataMap();
	}

	private void CancelCurrentTimer()
	{
		if (MarqueeModel.Instance.TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(MarqueeModel.Instance.TimerId);
			MarqueeModel.Instance.TimerId = null;
		}
	}

	private void LaunchMarquee()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		if (LoginModel.Instance.IsLoginStatus(LoginDefine.ELoginStatus.EnterGameRet) && MarqueeModel.Instance.TimerId == null)
		{
			MarqueeModel.Instance.TimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)GetMarqueeFromUrl, (float)(int)(TimeUtil.Instance.Minute * (double)TimeUtil.Instance.InverseMillisecond - new Random().NextDouble() * 5.0 * (double)TimeUtil.Instance.InverseMillisecond), 1f, (Stat)null, (string)null, true);
		}
	}

	private void GetMarqueeFromUrl(float delta)
	{
		string currentLoginServerId = LoginServerModel.Instance.GetCurrentLoginServerId();
		if (StringUtils.IsEmpty(currentLoginServerId))
		{
			return;
		}
		string marqueeUrl = PublicUtil.Instance.GetMarqueeUrl2(PublicUtil.Instance.GetGameId(), currentLoginServerId);
		marqueeUrl = CdnServerDebugConfig.Instance.TryGetMarqueeDebugUrl(marqueeUrl);
		if (!string.IsNullOrEmpty(marqueeUrl))
		{
			Http.Get(marqueeUrl, (Dictionary<string, string>)null, (Action<bool, int, string>)((bool success, int code, string data) =>
			{
				HandleHttpData(code, data);
				CheckMarquee();
			}), (float?)null);
		}
	}

	public void TestMarquee(string id)
	{
		string text = "[{\"contents\":[{\"language\":\"zh-Hans\",\"content\":\"10047跑马灯已上架\"},{\"language\":\"en\",\"content\":\"10047跑马灯已上架\"},{\"language\":\"ja\",\"content\":\"\"},{\"language\":\"ko\",\"content\":\"\"},{\"language\":\"ru\",\"content\":\"\"},{\"language\":\"zh-Hant\",\"content\":\"\"},{\"language\":\"de\",\"content\":\"\"},{\"language\":\"es\",\"content\":\"\"},{\"language\":\"pt\",\"content\":\"\"},{\"language\":\"id\",\"content\":\"\"},{\"language\":\"fr\",\"content\":\"\"},{\"language\":\"vi\",\"content\":\"\"},{\"language\":\"th\",\"content\":\"\"}],\"id\":10048,\"startTimeMs\":1698313421000,\"endTimeMs\":1703148916000,\"timeInterval\":0,\"times\":999,\"platform\":[1,2,3],\"channel\":[\"0\",\"18\"]},{\"contents\":[{\"language\":\"zh-Hans\",\"content\":\"第二条跑马灯5444545454545445454545454\"},{\"language\":\"en\",\"content\":\"en 第二条跑马灯\"},{\"language\":\"ja\",\"content\":\"\"},{\"language\":\"ko\",\"content\":\"\"},{\"language\":\"ru\",\"content\":\"\"},{\"language\":\"zh-Hant\",\"content\":\"\"},{\"language\":\"de\",\"content\":\"\"},{\"language\":\"es\",\"content\":\"\"},{\"language\":\"pt\",\"content\":\"\"},{\"language\":\"id\",\"content\":\"\"},{\"language\":\"fr\",\"content\":\"\"},{\"language\":\"vi\",\"content\":\"\"},{\"language\":\"th\",\"content\":\"\"}],\"id\":{0},\"startTimeMs\":1701846026000,\"endTimeMs\":1708142026000,\"timeInterval\":10,\"times\":2,\"platform\":[1,3],\"channel\":[]}]";
		text = text.Replace("{0}", id);
		HandleHttpData(200, text);
		CloseMarqueeView();
	}

	private void HandleHttpData(int code, string data)
	{
		MarqueeModel instance = MarqueeModel.Instance;
		if (code != 200 && code == 404)
		{
			RemoveServerMarqueeData();
		}
		else
		{
			if (string.IsNullOrEmpty(data) || !data.Contains("contents"))
			{
				return;
			}
			MarqueeDataEx[] array = Json.Parse<MarqueeDataEx[]>(data, (JsonSerializerOptions)null);
			if (array == null)
			{
				RemoveServerMarqueeData();
				return;
			}
			MarqueeDataEx[] array2 = array;
			foreach (MarqueeDataEx data2 in array2)
			{
				MarqueeData marqueeData = new MarqueeData();
				marqueeData.Phrase(data2);
				instance.AddOrUpdateMarqueeDate(marqueeData);
			}
			if (instance.CurMarquee != null && !PublicUtil.Instance.IsInIpWhiteList(instance.CurMarquee.WhiteLists))
			{
				CloseMarqueeView(checkMarquee: false);
			}
		}
	}

	public void AddClientMarqueeData(MarqueeData data)
	{
		if (data.IsClientMarquee)
		{
			MarqueeModel.Instance.AddOrUpdateMarqueeDate(data);
			CheckMarquee();
		}
	}

	private void RemoveServerMarqueeData()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.MarqueeView))
		{
			UiManager.Instance.CloseView(EUiViewName.MarqueeView);
		}
		MarqueeModel.Instance.RemoveServerMarqueeData();
	}

	public void CloseMarqueeView(bool checkMarquee = true)
	{
		MarqueeData curMarquee = MarqueeModel.Instance.CurMarquee;
		if (MarqueeModel.Instance.RemoveMarqueeData(curMarquee?.Id) == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("incId", curMarquee?.Id);
			instance.Warn((ELogModule)111, (ELogAuthor)28, "跑马灯数据异常, 数据重复删除", new ReadOnlySpan<(string, object)>(in reference));
		}
		MarqueeModel.Instance.CurMarquee = null;
		if (UiManager.Instance.IsViewShow(EUiViewName.MarqueeView))
		{
			UiManager.Instance.CloseView(EUiViewName.MarqueeView, (bool _) =>
			{
				if (checkMarquee)
				{
					Log.Instance.Info((ELogModule)111, (ELogAuthor)28, "关闭跑马灯检查下一个跑马灯", default(ReadOnlySpan<(string, object)>));
					CheckMarquee();
				}
			});
		}
		else if (checkMarquee)
		{
			Log.Instance.Info((ELogModule)111, (ELogAuthor)28, "检查下一个跑马灯", default(ReadOnlySpan<(string, object)>));
			CheckMarquee();
		}
	}

	private void CheckMarquee()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.MarqueeView) || UiManager.Instance.IsViewOpen(EUiViewName.MarqueeView))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("IsViewShow", UiManager.Instance.IsViewShow(EUiViewName.MarqueeView));
			buffer[1] = ("IsViewOpen", UiManager.Instance.IsViewOpen(EUiViewName.MarqueeView));
			instance.Info((ELogModule)111, (ELogAuthor)28, "CheckMarquee", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		MarqueeModel.Instance.SortMarqueeQueue();
		MarqueeData marqueeData = MarqueeModel.Instance.PeekMarqueeData();
		if (marqueeData != null)
		{
			if (!CheckCurMarqueeValid(marqueeData) || !PublicUtil.Instance.IsInIpWhiteList(marqueeData.WhiteLists))
			{
				MarqueeModel.Instance.RemoveMarqueeData(marqueeData.Id);
				CheckMarquee();
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.MarqueeView);
			}
		}
	}

	public bool CheckCurMarqueeValid(MarqueeData? marqueeData)
	{
		if (marqueeData == null)
		{
			return false;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		int scrollingTime = MarqueeModel.Instance.GetScrollingTime(marqueeData);
		if (serverTime > marqueeData.EndTime || serverTime < marqueeData.BeginTime || scrollingTime >= marqueeData.ScrollTimes)
		{
			return false;
		}
		return true;
	}

	public static MarqueeController GetOrCreateInstance()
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
		_Instance = new MarqueeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MarqueeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
