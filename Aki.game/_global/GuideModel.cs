using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Guide.GroupInfo;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[Model(0)]
public class GuideModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowTutorialViewUponMultipleQueued_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuideModel _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuideModel guideModel = _003C_003E4__this;
			try
			{
				Awaiter<int?> val;
				if (num != 0)
				{
					val = UiManager.Instance.OpenViewAsync(EUiViewName.TutorialView).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CShowTutorialViewUponMultipleQueued_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool hasValue = val.GetResult().HasValue;
				guideModel.GuideTutorialViewOpenFailed = !hasValue && !UiManager.Instance.IsViewOpen(EUiViewName.TutorialView);
				if (hasValue)
				{
					guideModel.TutorialList.Clear();
					guideModel.CurrentShowTutorial = null;
					guideModel.TryPauseTimer();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public bool IsLock;

	public bool IsGmLock;

	public bool IsGmInvoke;

	public bool ShouldBlockGuideBecauseUiNotRender;

	private HashSet<int>? DungeonResetIdList;

	private HashSet<int>? FinishedGroupIdSet;

	public Dictionary<int, GuideGroupInfo>? CurrentGroupMap;

	private readonly List<GuideGroupInfo> StandaloneGroupList = new List<GuideGroupInfo>();

	private int NextStandaloneGroupId = -1;

	public Dictionary<EUiViewName, List<GuideGroupInfo>> FocusGroupMapByView;

	private List<TutorialListInfo>? TutorialList;

	private TimerHandle? TimeHandler;

	private TutorialListInfo? CurrentShowTutorial;

	private bool GuideTutorialViewOpenFailed;

	private Dictionary<EGuideViewType, GuideStepInfo?>? TypeViewSingletonMap;

	private int LockingInputGuideStepCount;

	private static GuideModel? _Instance;

	public bool IsGuideLockingInput => LockingInputGuideStepCount > 0;

	public static GuideModel Instance => _Instance;

	public void AddGuideLockInput()
	{
		LockingInputGuideStepCount++;
		if (LockingInputGuideStepCount == 1)
		{
			RefreshLockInput();
		}
	}

	public void RemoveGuideLockInput()
	{
		LockingInputGuideStepCount--;
		if (LockingInputGuideStepCount == 0)
		{
			RefreshLockInput();
		}
	}

	private void RefreshLockInput()
	{
		UiLayer.Instance.SetShowNormalMaskLayer(IsGuideLockingInput, "Guide");
		InputDistributeModel.Instance?.RefreshInputDistributeTag();
	}

	protected override bool OnInit()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		FinishedGroupIdSet = new HashSet<int>();
		DungeonResetIdList = new HashSet<int>();
		foreach (GuideGroup item in GuideConfig.Instance.GetAllGroup())
		{
			GuideGroup current = item;
			if (current.ResetInDungeon)
			{
				DungeonResetIdList.Add(current.Id);
			}
		}
		CurrentGroupMap = new Dictionary<int, GuideGroupInfo>();
		StandaloneGroupList.Clear();
		NextStandaloneGroupId = -1;
		TypeViewSingletonMap = new Dictionary<EGuideViewType, GuideStepInfo>
		{
			{
				EGuideViewType.GuideFocus,
				null
			},
			{
				EGuideViewType.GuideTips,
				null
			}
		};
		FocusGroupMapByView = new Dictionary<EUiViewName, List<GuideGroupInfo>>();
		LockingInputGuideStepCount = 0;
		IsGmInvoke = false;
		return true;
	}

	public bool CheckGuideInfoExist(int guideId)
	{
		return CurrentGroupMap.ContainsKey(guideId);
	}

	public bool IsLocked()
	{
		if (!IsGmLock)
		{
			return IsLock;
		}
		return true;
	}

	public void SetLock(bool value)
	{
		if (value != IsLock)
		{
			if (value)
			{
				ClearAllGroup();
			}
			IsLock = value;
		}
	}

	public void SetGmLock(bool value)
	{
		if (value != IsGmLock)
		{
			if (value)
			{
				ClearAllGroup();
			}
			IsGmLock = value;
		}
	}

	public void AddTutorialInfo(TutorialListInfo tutorialInfo)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		if (TutorialList == null)
		{
			TutorialList = new List<TutorialListInfo>();
		}
		TutorialList.Add(tutorialInfo);
		if (TimeHandler == null)
		{
			TimeHandler = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)TutorialListCheckFunc, 20f, 1f, (Stat)null, (string)null, true);
		}
		TryShowTutorial();
	}

	public void TryShowTutorial()
	{
		if (TutorialList.Count <= 0)
		{
			return;
		}
		TutorialListInfo tutorialListInfo = TutorialList[TutorialList.Count - 1];
		if (CurrentShowTutorial != null)
		{
			if (CurrentShowTutorial.TipState != ETutorialListType.Pop && (!tutorialListInfo.TutorialTip || CurrentShowTutorial.TipState == ETutorialListType.Timing))
			{
				DoShowTutorial(tutorialListInfo);
			}
		}
		else
		{
			DoShowTutorial(tutorialListInfo);
		}
	}

	private void DoShowTutorial(TutorialListInfo tutorialListInfo)
	{
		CurrentShowTutorial = tutorialListInfo;
		if (UiManager.Instance.IsViewOpen(EUiViewName.GuideTutorialTipsView))
		{
			UiManager.Instance.CloseView(EUiViewName.GuideTutorialTipsView);
		}
		if (CurrentShowTutorial.TutorialTip)
		{
			TryResumeTimer();
			UiManager.Instance.OpenView(EUiViewName.GuideTutorialTipsView, CurrentShowTutorial);
		}
		else
		{
			TryPauseTimer();
			TryShowGuideTutorialView();
		}
	}

	[AsyncStateMachine(typeof(_003CShowTutorialViewUponMultipleQueued_003Ed__29))]
	private UniTask ShowTutorialViewUponMultipleQueued()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowTutorialViewUponMultipleQueued_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowTutorialViewUponMultipleQueued_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryShowGuideTutorialView(bool isFromTips = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (isFromTips && AreMultipleTutorialsQueued())
		{
			UniTaskExtensions.Forget(ShowTutorialViewUponMultipleQueued());
			return;
		}
		TutorialListInfo? currentShowTutorial = CurrentShowTutorial;
		if (currentShowTutorial != null && currentShowTutorial.IsOverrideGuideTutorialView)
		{
			TutorialViewParam param = new TutorialViewParam
			{
				TutorialId = CurrentShowTutorial.GuideId
			};
			UiManager.Instance.OpenView(EUiViewName.TutorialView, param, (bool success, int _) =>
			{
				GuideTutorialViewOpenFailed = !success && !UiManager.Instance.IsViewOpen(EUiViewName.TutorialView);
				UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.TutorialView);
				if (viewByName != null)
				{
					((TutorialView)viewByName).IsOpenedByGuide = true;
				}
			});
			return;
		}
		Nullable guideTutorial = GuideConfig.Instance.GetGuideTutorial(CurrentShowTutorial?.GuideId ?? 0);
		EUiViewName eUiViewName;
		if (guideTutorial.HasValue)
		{
			GuideTutorial valueOrDefault = guideTutorial.GetValueOrDefault();
			if (valueOrDefault.ShowLayer != 0)
			{
				eUiViewName = EUiViewName.GuideTutorialPopView;
				goto IL_00b8;
			}
		}
		eUiViewName = EUiViewName.GuideTutorialView;
		goto IL_00b8;
		IL_00b8:
		EUiViewName viewName = eUiViewName;
		UiManager.Instance.OpenView(viewName, CurrentShowTutorial, (bool success, int _) =>
		{
			GuideTutorialViewOpenFailed = !success && !UiManager.Instance.IsViewOpen(viewName);
		});
	}

	public void ShowFailedOpenTutorialView()
	{
		if (GuideTutorialViewOpenFailed)
		{
			TryShowGuideTutorialView();
		}
	}

	public void ClipTipState()
	{
		foreach (TutorialListInfo tutorial in TutorialList)
		{
			if (tutorial.TipState == ETutorialListType.Tip)
			{
				tutorial.TipState = ETutorialListType.Timing;
			}
		}
	}

	public void RemoveCurrentTutorialInfo()
	{
		int num = TutorialList.IndexOf(CurrentShowTutorial);
		CurrentShowTutorial = null;
		if (num >= 0)
		{
			TutorialList[num].StopGuide();
			TutorialList.RemoveAt(num);
			TryPauseTimer();
		}
	}

	public bool HaveCurrentTutorial()
	{
		return CurrentShowTutorial != null;
	}

	public bool AreMultipleTutorialsQueued()
	{
		return (TutorialList?.Count ?? 0) > 1;
	}

	public void TryPauseTimer()
	{
		if (TimeHandler != null && !TimeHandler.IsPause() && (TutorialList.Count == 0 || (CurrentShowTutorial != null && CurrentShowTutorial.TipState == ETutorialListType.Pop)))
		{
			TimerSystem.GameplayTimeInstance.Pause(TimeHandler, (string)null);
		}
	}

	private void TryResumeTimer()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		if (TimeHandler != null && TimeHandler.IsPause() && TutorialList.Count > 0 && (CurrentShowTutorial == null || CurrentShowTutorial.TipState != ETutorialListType.Pop))
		{
			if (TimerSystem.GameplayTimeInstance.Has(TimeHandler))
			{
				TimerSystem.GameplayTimeInstance.Resume(TimeHandler);
			}
			else
			{
				TimeHandler = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)TutorialListCheckFunc, 20f, 1f, (Stat)null, (string)null, true);
			}
		}
	}

	private void TutorialListCheckFunc(float delta)
	{
		for (int i = 0; i < TutorialList.Count; i++)
		{
			if (TutorialList[i].Tick(20f))
			{
				TutorialList.RemoveAt(i);
				TryPauseTimer();
				i--;
			}
		}
	}

	public void BreakTypeViewStep(EGuideViewType type)
	{
		if (TypeViewSingletonMap.TryGetValue(type, out GuideStepInfo value))
		{
			value?.SwitchState(EGuideStepState.Break);
		}
		TypeViewSingletonMap[type] = null;
	}

	public void OpenGuideView(GuideStepInfo stepInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = stepInfo.Config;
		int contentType = config.ContentType;
		TypeViewSingletonMap[(EGuideViewType)contentType] = stepInfo;
		if (contentType == 4)
		{
			UiManager.Instance.OpenView(EUiViewName.GuideFocusView, stepInfo);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.GuideTipsView, stepInfo);
		}
	}

	public void RemoveStepViewSingletonMap(GuideStepInfo stepInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = stepInfo.Config;
		int contentType = config.ContentType;
		if (TypeViewSingletonMap.TryGetValue((EGuideViewType)contentType, out GuideStepInfo value) && value == stepInfo)
		{
			TypeViewSingletonMap[(EGuideViewType)contentType] = null;
		}
	}

	public void EnsureCurrentDungeonId()
	{
		int instanceId = CreatureModel.Instance.GetInstanceId();
		foreach (KeyValuePair<int, GuideGroupInfo> item in CurrentGroupMap)
		{
			int key = item.Key;
			GuideGroupInfo value = item.Value;
			if (!CheckDungeonAvailable(key, instanceId))
			{
				value.Reset();
				CurrentGroupMap.Remove(key);
			}
		}
		foreach (int dungeonResetId in DungeonResetIdList)
		{
			if (CheckDungeonAvailable(dungeonResetId, instanceId))
			{
				GuideController.Instance.ResetFinishedGuide(dungeonResetId);
			}
		}
	}

	public void GmResetAllGuideGroup()
	{
		FinishedGroupIdSet.Clear();
		ClearAllGroup();
	}

	public void ClearAllGroup()
	{
		foreach (GuideGroupInfo value in CurrentGroupMap.Values)
		{
			value.Reset();
		}
		CurrentGroupMap.Clear();
		ClearStandaloneGroups();
	}

	internal GuideGroupInfo? CreateStandaloneStepGroup(int stepId, Action<bool>? onCompleted)
	{
		if (IsLocked())
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "引导当前处于屏蔽状态, 无法创建临时步骤引导", new ReadOnlySpan<(string, object)>(("stepId", (object)stepId)));
			return null;
		}
		if (!GuideConfig.Instance.TryGetStep(stepId).HasValue)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "临时步骤引导配置不存在", new ReadOnlySpan<(string, object)>(("stepId", (object)stepId)));
			return null;
		}
		int groupId = NextStandaloneGroupId--;
		GuideGroupInfo group = null;
		group = new GuideGroupInfo(groupId, new int[1] { stepId }, (bool finished) =>
		{
			if (group != null)
			{
				StandaloneGroupList.Remove(group);
			}
			onCompleted?.Invoke(finished);
		});
		group.IsFake = true;
		StandaloneGroupList.Add(group);
		return group;
	}

	internal void CancelStandaloneGroupById(int standaloneGroupId)
	{
		for (int i = 0; i < StandaloneGroupList.Count; i++)
		{
			if (StandaloneGroupList[i].Id == standaloneGroupId)
			{
				CancelStandaloneGroup(StandaloneGroupList[i]);
				break;
			}
		}
	}

	internal void CancelStandaloneGroup(GuideGroupInfo group)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (group == null)
		{
			return;
		}
		StandaloneGroupList.Remove(group);
		GuideStepInfo currentGuideStep = group.CurrentGuideStep;
		if (currentGuideStep != null)
		{
			GuideStep config = currentGuideStep.Config;
			if (config.ContentType == 3)
			{
				RemoveTutorialInfoForStep(currentGuideStep);
			}
		}
		group.Reset();
	}

	private void RemoveTutorialInfoForStep(GuideStepInfo step)
	{
		if (TutorialList == null)
		{
			return;
		}
		if (CurrentShowTutorial?.OwnerStep == step)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.GuideTutorialPopView))
			{
				UiManager.Instance.CloseView(EUiViewName.GuideTutorialPopView);
			}
			if (UiManager.Instance.IsViewOpen(EUiViewName.GuideTutorialView))
			{
				UiManager.Instance.CloseView(EUiViewName.GuideTutorialView);
			}
			if (UiManager.Instance.IsViewOpen(EUiViewName.GuideTutorialTipsView))
			{
				UiManager.Instance.CloseView(EUiViewName.GuideTutorialTipsView);
			}
		}
		for (int num = TutorialList.Count - 1; num >= 0; num--)
		{
			if (TutorialList[num].OwnerStep == step)
			{
				if (TutorialList[num] == CurrentShowTutorial)
				{
					CurrentShowTutorial = null;
				}
				TutorialList[num].OwnerStep = null;
				TutorialList.RemoveAt(num);
			}
		}
		TryPauseTimer();
	}

	private void ClearStandaloneGroups()
	{
		if (StandaloneGroupList.Count != 0)
		{
			List<GuideGroupInfo> list = new List<GuideGroupInfo>(StandaloneGroupList);
			StandaloneGroupList.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				CancelStandaloneGroup(list[i]);
			}
		}
	}

	public void FinishGroup(int groupId)
	{
		if (CurrentGroupMap.TryGetValue(groupId, out GuideGroupInfo value))
		{
			value.Reset();
			CurrentGroupMap.Remove(groupId);
		}
		FinishedGroupIdSet.Add(groupId);
	}

	public void ResetFinishedGuide(int groupId)
	{
		FinishedGroupIdSet.Remove(groupId);
	}

	public bool? IsGroupFinished(int groupId)
	{
		return FinishedGroupIdSet?.Contains(groupId);
	}

	public bool CanGroupInvoke(int groupId)
	{
		if (IsGroupFinished(groupId) != true)
		{
			return true;
		}
		return IsGroupCanRepeat(groupId);
	}

	public bool IsGroupCanRepeat(int groupId)
	{
		HashSet<int> limitRepeatStepSetOfGroup = GuideConfig.Instance.GetLimitRepeatStepSetOfGroup(groupId);
		if (limitRepeatStepSetOfGroup.Count == 0)
		{
			return true;
		}
		if (limitRepeatStepSetOfGroup.Contains(-1))
		{
			return false;
		}
		if (CheckGuideInfoExist(groupId))
		{
			return !CurrentGroupMap[groupId].HasAnyFinishedStep(limitRepeatStepSetOfGroup);
		}
		return true;
	}

	public GuideGroupInfo? TryGetGuideGroup(int groupId)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		if (CheckGuideInfoExist(groupId))
		{
			return CurrentGroupMap[groupId];
		}
		if (IsLocked())
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "引导当前处于屏蔽状态, 无法创建", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Nullable val = GuideConfig.Instance.GetGroup(groupId);
		if (!val.HasValue)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "引导组的客户端配置不存在, 无法创建", new ReadOnlySpan<(string, object)>(("组Id", (object)groupId)));
			return null;
		}
		if (!CanGroupInvoke(groupId))
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "引导组服务端已记录完成且未配置为可重复完成, 不能重复执行", new ReadOnlySpan<(string, object)>(("组Id", (object)groupId)));
			return null;
		}
		List<int> list = new List<int>();
		GuideGroup value2;
		foreach (KeyValuePair<int, GuideGroupInfo> item in CurrentGroupMap)
		{
			int key = item.Key;
			GuideGroupInfo value = item.Value;
			Nullable val2 = GuideConfig.Instance.GetGroup(key);
			if (!val2.HasValue)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)65, "当前引导组缓存不存在客户端配置", new ReadOnlySpan<(string, object)>(("组Id", (object)key)));
				return null;
			}
			value2 = val2.Value;
			int priority = value2.Priority;
			value2 = val.Value;
			if (priority > value2.Priority)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("当前组Id", groupId);
				buffer[1] = ("高优先级组Id", key);
				instance.Warn((ELogModule)52, (ELogAuthor)16, "引导组当前缓存中存在更高优先级的引导, 不能触发新引导", (ReadOnlySpan<(string, object)>)buffer);
				return null;
			}
			int num = value.CurrentGuideStep?.Id ?? 0;
			if (num == 0)
			{
				num = ((value.StepInfoList.Count > 0) ? value.StepInfoList[0].Id : 0);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("当前组Id", key);
				buffer2[1] = ("第一个步骤Id", num);
				instance2.Info((ELogModule)52, (ELogAuthor)96, "[TryGetGuideGroup.优先级校验] 当前引导步骤为0，使用第一个步骤Id", (ReadOnlySpan<(string, object)>)buffer2);
			}
			HashSet<int>? breakExcludeStepIdSet = value.BreakExcludeStepIdSet;
			if (breakExcludeStepIdSet != null && breakExcludeStepIdSet.Contains(num))
			{
				list.Add(key);
			}
		}
		value2 = val.Value;
		EGuideOnlineMode onlineMode = (EGuideOnlineMode)value2.OnlineMode;
		if (!GuideController.Instance.CheckAvailableWhenOnline(onlineMode))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("组Id", groupId);
			buffer3[1] = ("OnlineMode", onlineMode);
			buffer3[2] = ("是否处于联机", GameModeModel.Instance.IsMulti);
			instance3.Warn((ELogModule)52, (ELogAuthor)65, "引导组用于是否联机的情况不匹配", (ReadOnlySpan<(string, object)>)buffer3);
			return null;
		}
		value2 = val.Value;
		int openLimitCondition = value2.OpenLimitCondition;
		if (openLimitCondition != 0 && !IsGmInvoke && !LevelGeneralController.Instance.CheckCondition(openLimitCondition.ToString(), null, true))
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("组Id", groupId);
			buffer4[1] = ("conditionGroupId", openLimitCondition);
			instance4.Warn((ELogModule)52, (ELogAuthor)16, "引导组的入队条件组不通过", (ReadOnlySpan<(string, object)>)buffer4);
			return null;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (!CheckDungeonAvailable(groupId, instanceId))
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
			buffer5[0] = ("组Id", groupId);
			buffer5[1] = ("当前所在副本Id", instanceId);
			instance5.Warn((ELogModule)52, (ELogAuthor)16, "引导组的副本Id与当前所在副本不匹配", (ReadOnlySpan<(string, object)>)buffer5);
			return null;
		}
		if (list.Count > 0)
		{
			foreach (int item2 in list)
			{
				CurrentGroupMap[item2].Reset();
				CurrentGroupMap.Remove(item2);
				Log instance6 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
				buffer6[0] = ("当前组Id", item2);
				buffer6[1] = ("新组Id", groupId);
				instance6.Info((ELogModule)52, (ELogAuthor)96, "当前引导组优先级低于新引导组，且配置了BreakExcludeStepId，当前引导组被重置", (ReadOnlySpan<(string, object)>)buffer6);
			}
		}
		GuideGroupInfo guideGroupInfo = new GuideGroupInfo(groupId);
		CurrentGroupMap.Add(guideGroupInfo.Id, guideGroupInfo);
		return guideGroupInfo;
	}

	public void SwitchGroupState(int groupId, EGuideGroupState groupState)
	{
		if (!CurrentGroupMap.TryGetValue(groupId, out GuideGroupInfo value))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "引导组数据未创建", new ReadOnlySpan<(string, object)>(("组Id", (object)groupId)));
		}
		else
		{
			value.SwitchState(groupState);
		}
	}

	public bool CheckGroupStatus(int groupId, EGuideGroupState targetState, string operatorStr)
	{
		if (FinishedGroupIdSet == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("groupId", groupId);
			buffer[1] = ("status", targetState);
			buffer[2] = ("operator", operatorStr);
			instance.Error((ELogModule)52, (ELogAuthor)16, "无法判定引导组状态, 引导数据尚未初始化", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!GuideConfig.Instance.GetGroup(groupId).HasValue)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "不存在ID的引导组数据, 请策划检查配置是否有误！", new ReadOnlySpan<(string, object)>(("组Id", (object)groupId)));
			return false;
		}
		EGuideGroupState left = EGuideGroupState.Init;
		GuideGroupInfo value;
		if (FinishedGroupIdSet.Contains(groupId))
		{
			left = EGuideGroupState.Finishing;
		}
		else if (CurrentGroupMap.TryGetValue(groupId, out value))
		{
			left = value.StateMachine.CurrentState.Value;
		}
		return CheckOperator((int)left, (int)targetState, operatorStr);
	}

	private static bool CheckOperator(int left, int right, string operatorStr)
	{
		return operatorStr switch
		{
			"" => left == right, 
			"!=" => left != right, 
			">" => left > right, 
			">=" => left >= right, 
			"<" => left < right, 
			"<=" => left <= right, 
			_ => false, 
		};
	}

	protected override bool OnClear()
	{
		FinishedGroupIdSet.Clear();
		CurrentGroupMap.Clear();
		ClearStandaloneGroups();
		DungeonResetIdList.Clear();
		FocusGroupMapByView.Clear();
		if (TutorialList != null)
		{
			TutorialList.Clear();
		}
		if (TimeHandler != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimeHandler);
		}
		FinishedGroupIdSet = null;
		CurrentGroupMap = null;
		DungeonResetIdList = null;
		TutorialList = null;
		CurrentShowTutorial = null;
		TimeHandler = null;
		GuideTutorialViewOpenFailed = false;
		return true;
	}

	public int[] GetRunningGroupIdList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, GuideGroupInfo> item in CurrentGroupMap)
		{
			int key = item.Key;
			if (item.Value.CheckIsGuideRunning())
			{
				list.Add(key);
			}
		}
		return list.ToArray();
	}

	public int[] GetRunningWithoutPendingGroupIdList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, GuideGroupInfo> item in CurrentGroupMap)
		{
			int key = item.Key;
			if (item.Value.CheckIsGuideRunningWithoutPending())
			{
				list.Add(key);
			}
		}
		return list.ToArray();
	}

	public void AddFocusGuideGroupToView(GuideGroupInfo group)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (group?.CurrentGuideStep == null)
		{
			return;
		}
		GuideStep config = group.CurrentGuideStep.Config;
		if (config.ContentType != 4)
		{
			return;
		}
		Nullable guideFocus = GuideConfig.Instance.GetGuideFocus(group.CurrentGuideStep.Id);
		if (!guideFocus.HasValue)
		{
			return;
		}
		GuideFocusNew value = guideFocus.Value;
		string guideFocusTargetViewName = GuideTestUtil.GetGuideFocusTargetViewName(value.ViewName, group.CurrentGuideStep.Id);
		if (FocusGroupMapByView.ContainsKey((EUiViewName)guideFocusTargetViewName))
		{
			List<GuideGroupInfo> list = FocusGroupMapByView[(EUiViewName)guideFocusTargetViewName];
			if (list.Exists((GuideGroupInfo g) => g.Id == group.Id))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("组Id", group.Id);
				buffer[1] = ("View", guideFocusTargetViewName);
				instance.Warn((ELogModule)52, (ELogAuthor)75, "尝试添加已存在的引导组到View", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				list.Add(group);
			}
		}
		else
		{
			FocusGroupMapByView.Add((EUiViewName)guideFocusTargetViewName, new List<GuideGroupInfo> { group });
		}
	}

	public void RemoveFocusGuideGroupFromView(GuideGroupInfo group)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (group?.CurrentGuideStep == null)
		{
			return;
		}
		GuideStep config = group.CurrentGuideStep.Config;
		if (config.ContentType != 4)
		{
			return;
		}
		Nullable guideFocus = GuideConfig.Instance.GetGuideFocus(group.CurrentGuideStep.Id);
		if (!guideFocus.HasValue)
		{
			return;
		}
		GuideFocusNew value = guideFocus.Value;
		string guideFocusTargetViewName = GuideTestUtil.GetGuideFocusTargetViewName(value.ViewName, group.CurrentGuideStep.Id);
		if (FocusGroupMapByView.ContainsKey((EUiViewName)guideFocusTargetViewName))
		{
			List<GuideGroupInfo> list = FocusGroupMapByView[(EUiViewName)guideFocusTargetViewName];
			int num = list.FindIndex((GuideGroupInfo g) => g.Id == group.Id);
			if (num >= 0)
			{
				list.RemoveAt(num);
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("组Id", group.Id);
			buffer[1] = ("View", guideFocusTargetViewName);
			instance.Warn((ELogModule)52, (ELogAuthor)75, "尝试从View中移除不存在的引导组", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("组Id", group.Id);
			buffer2[1] = ("View", guideFocusTargetViewName);
			instance2.Warn((ELogModule)52, (ELogAuthor)75, "尝试从不存在的View中移除引导组", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void FinishFocusGuideGroupOnView(EUiViewName viewName)
	{
		if (!FocusGroupMapByView.TryGetValue(viewName, out List<GuideGroupInfo> value) || value.Count == 0)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)75, "尝试结束不存在的引导组", new ReadOnlySpan<(string, object)>(("View", (object)viewName)));
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			GuideGroupInfo guideGroupInfo = value[i];
			FinishGroup(guideGroupInfo.Id);
		}
		FocusGroupMapByView.Remove(viewName);
	}

	public bool HasFocusGuideGroupOnView(EUiViewName viewName)
	{
		if (FocusGroupMapByView.TryGetValue(viewName, out List<GuideGroupInfo> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	private int[] GetAvailableDungeonIdList(int groupId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = GuideConfig.Instance.GetGroup(groupId);
		if (!val.HasValue)
		{
			return Array.Empty<int>();
		}
		GuideGroup value = val.Value;
		if (value.DungeonSets() != null)
		{
			value = val.Value;
			if (value.DungeonSets().Length != 0)
			{
				HashSet<int> hashSet = new HashSet<int>();
				value = val.Value;
				string[] array = value.DungeonSets();
				foreach (string setId in array)
				{
					Nullable guideDungeonSet = GuideConfig.Instance.GetGuideDungeonSet(setId);
					if (guideDungeonSet.HasValue)
					{
						GuideDungeonSetDefine value2 = guideDungeonSet.Value;
						int[] array2 = value2.DungeonIdList();
						foreach (int item in array2)
						{
							hashSet.Add(item);
						}
					}
				}
				int[] array3 = new int[hashSet.Count];
				hashSet.CopyTo(array3);
				return array3;
			}
		}
		value = val.Value;
		return value.GetDungeonIdArray();
	}

	public bool CheckDungeonAvailable(int groupId, int dungeonId, bool log = false)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (GuideTestUtil.CheckIsTestGroup(groupId))
		{
			return true;
		}
		Nullable val = GuideConfig.Instance.GetGroup(groupId);
		if (!val.HasValue)
		{
			return false;
		}
		GuideGroup value = val.Value;
		if (value.DungeonSets() != null)
		{
			value = val.Value;
			if (value.DungeonSets().Length != 0)
			{
				value = val.Value;
				string[] array = value.DungeonSets();
				foreach (string setId in array)
				{
					Nullable guideDungeonSet = GuideConfig.Instance.GetGuideDungeonSet(setId);
					if (guideDungeonSet.HasValue && CheckDungeonAvailableBySet(guideDungeonSet.Value, dungeonId, log))
					{
						return true;
					}
				}
				return false;
			}
		}
		value = val.Value;
		return Array.IndexOf(value.DungeonId(), dungeonId) >= 0;
	}

	public bool CheckDungeonAvailableForSetDefine(string setDefineId, int dungeonId, bool log = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable guideDungeonSet = GuideConfig.Instance.GetGuideDungeonSet(setDefineId);
		if (!guideDungeonSet.HasValue)
		{
			return false;
		}
		if (CheckDungeonAvailableBySet(guideDungeonSet.Value, dungeonId, log))
		{
			return true;
		}
		return false;
	}

	private static bool CheckDungeonAvailableBySet(GuideDungeonSetDefine setConfig, int dungeonId, bool log = false)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < setConfig.ExcludeIdListLength; i++)
		{
			if (setConfig.ExcludeIdList(i) == dungeonId)
			{
				return false;
			}
		}
		for (int j = 0; j < setConfig.DungeonIdListLength; j++)
		{
			if (setConfig.DungeonIdList(j) == dungeonId)
			{
				return true;
			}
		}
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(dungeonId);
		if (!val.HasValue)
		{
			return false;
		}
		for (int k = 0; k < setConfig.DungeonTypeSetListLength; k++)
		{
			Nullable config = ConfigGuideDungeonTypeSetById.GetConfig(setConfig.DungeonTypeSetList(k), true);
			if (!config.HasValue)
			{
				continue;
			}
			GuideDungeonTypeSet value = config.Value;
			int instType = value.InstType;
			InstanceDungeon value2 = val.Value;
			if (instType == value2.InstType)
			{
				value = config.Value;
				int instSubType = value.InstSubType;
				value2 = val.Value;
				if (instSubType == value2.InstSubType)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static GuideModel GetOrCreateInstance()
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
		_Instance = new GuideModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GuideModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
