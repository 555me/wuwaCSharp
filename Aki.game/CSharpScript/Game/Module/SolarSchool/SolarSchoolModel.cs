using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.SolarSchool;

[Model(0)]
public class SolarSchoolModel : ModelBase
{
	private readonly Dictionary<int, SolarSchoolFlowPb> FlowDataMap = new Dictionary<int, SolarSchoolFlowPb>();

	public bool VisualNovelAutoPlayEnabled;

	public float CurrentProgress;

	public ESolarSchoolLoadingPhase CurrentPhase;

	private readonly HashSet<ESolarSchoolLoadingPhase> LoadingPhaseFinishSet = new HashSet<ESolarSchoolLoadingPhase>();

	private UniTaskCompletionSource? LoadingClosedSource;

	private static SolarSchoolModel? _Instance;

	public bool IsFirstScreenReady => LoadingPhaseFinishSet.Contains(ESolarSchoolLoadingPhase.FirstScreenReady);

	public static SolarSchoolModel Instance => _Instance;

	public void SetLoadingPhaseFinish(ESolarSchoolLoadingPhase phase)
	{
		LoadingPhaseFinishSet.Add(phase);
		if (!LoadingPhaseFinishSet.Contains(CurrentPhase))
		{
			return;
		}
		ESolarSchoolLoadingPhase eSolarSchoolLoadingPhase = ESolarSchoolLoadingPhase.Finish;
		ESolarSchoolLoadingPhase[] values = Enum.GetValues<ESolarSchoolLoadingPhase>();
		foreach (ESolarSchoolLoadingPhase eSolarSchoolLoadingPhase2 in values)
		{
			if (CurrentPhase < eSolarSchoolLoadingPhase2 && eSolarSchoolLoadingPhase2 < eSolarSchoolLoadingPhase && !LoadingPhaseFinishSet.Contains(eSolarSchoolLoadingPhase2))
			{
				eSolarSchoolLoadingPhase = eSolarSchoolLoadingPhase2;
			}
		}
		CurrentPhase = eSolarSchoolLoadingPhase;
	}

	public bool OpenLoadingView()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		if (IsLoadingViewOpen())
		{
			return false;
		}
		CurrentProgress = 0f;
		CurrentPhase = ESolarSchoolLoadingPhase.Start;
		LoadingPhaseFinishSet.Clear();
		SetLoadingPhaseFinish(ESolarSchoolLoadingPhase.Start);
		LoadingClosedSource = new UniTaskCompletionSource();
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolLoadingView);
		return true;
	}

	public void OpenExitLoadingView()
	{
		if (OpenLoadingView())
		{
			FinishAllLoadingPhases();
		}
	}

	public void FinishAllLoadingPhases()
	{
		ESolarSchoolLoadingPhase[] values = Enum.GetValues<ESolarSchoolLoadingPhase>();
		foreach (ESolarSchoolLoadingPhase loadingPhaseFinish in values)
		{
			SetLoadingPhaseFinish(loadingPhaseFinish);
		}
	}

	public void CloseLoadingView()
	{
		UiManager.Instance.CloseView(EUiViewName.SolarSchoolLoadingView);
	}

	public bool IsLoadingViewOpen()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.SolarSchoolLoadingView) != null;
	}

	public void OnLoadingViewHidden()
	{
		UniTaskCompletionSource? loadingClosedSource = LoadingClosedSource;
		if (loadingClosedSource != null)
		{
			loadingClosedSource.TrySetResult();
		}
		LoadingClosedSource = null;
	}

	public void BeginDayChangeLoading()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		LoadingPhaseFinishSet.Remove(ESolarSchoolLoadingPhase.FirstScreenReady);
		CurrentPhase = ESolarSchoolLoadingPhase.FirstScreenReady;
		LoadingClosedSource = new UniTaskCompletionSource();
	}

	public void SetFirstScreenReadyIfNoPreparer(IEnumerable<SolarSchoolActionBase> actions)
	{
		foreach (SolarSchoolActionBase action in actions)
		{
			if (action.NeedPrepareFirstScreen)
			{
				return;
			}
		}
		SetLoadingPhaseFinish(ESolarSchoolLoadingPhase.FirstScreenReady);
	}

	public UniTask WaitLoadingClosedAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		UniTaskCompletionSource? loadingClosedSource = LoadingClosedSource;
		if (loadingClosedSource == null)
		{
			return UniTask.CompletedTask;
		}
		return loadingClosedSource.Task;
	}

	public void ShowSettingView()
	{
		UiViewBase uiViewBase = FindSettingView();
		if (uiViewBase == null)
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolSettingView);
		}
		else
		{
			uiViewBase.Show();
		}
	}

	public void CloseSettingView()
	{
		FindSettingView()?.Destroy();
	}

	private UiViewBase? FindSettingView()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.SolarSchoolSettingView);
		if (viewByName == null || viewByName.IsDestroyOrDestroying || viewByName.WaitToDestroy)
		{
			return null;
		}
		return viewByName;
	}

	public SolarSchoolActivityData? GetActivityData(int activityId)
	{
		return ActivityModel.Instance.GetActivityById(activityId) as SolarSchoolActivityData;
	}

	public SolarSchoolActivityData? GetCurrentActivityData()
	{
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(117);
		if (activitiesByType.Count <= 0)
		{
			return null;
		}
		return activitiesByType[0] as SolarSchoolActivityData;
	}

	public void SetFlowData(IEnumerable<SolarSchoolFlowPb> flowData)
	{
		FlowDataMap.Clear();
		int num = 0;
		foreach (SolarSchoolFlowPb flowDatum in flowData)
		{
			FlowDataMap[flowDatum.SolarSchoolFlowId] = flowDatum;
			num++;
		}
	}

	public IReadOnlyList<int> GetReadPlotIds(int flowId)
	{
		if (!FlowDataMap.TryGetValue(flowId, out SolarSchoolFlowPb value))
		{
			return Array.Empty<int>();
		}
		List<int> list = new List<int>();
		for (int i = 1; i < value.ReadPlotFlatBit.Count * 8 * 8; i++)
		{
			if (SolarSchoolUtils.GetSaveBit(value.ReadPlotFlatBit, i))
			{
				list.Add(i);
			}
		}
		return list;
	}

	public void RecordReadPlot(int flowId, int plotId)
	{
		if (!FlowDataMap.TryGetValue(flowId, out SolarSchoolFlowPb value))
		{
			value = SolarSchoolFlowPb.Create();
			value.SolarSchoolFlowId = flowId;
			FlowDataMap[flowId] = value;
		}
		SolarSchoolUtils.SetSaveBit(value.ReadPlotFlatBit, plotId);
	}

	public static SolarSchoolModel GetOrCreateInstance()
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
		_Instance = new SolarSchoolModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SolarSchoolModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
