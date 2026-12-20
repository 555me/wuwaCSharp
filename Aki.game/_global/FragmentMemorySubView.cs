using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FragmentMemorySubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int TitleItem = 0;

		public const int DescItem = 1;

		public const int RewardItem = 2;

		public const int FunctionalAreaItem = 3;

		public const int CollectMemoryButton = 4;

		public const int FragmentMemoryButton = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FragmentMemorySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FragmentMemorySubView fragmentMemorySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = fragmentMemorySubView.GetItem(0);
					fragmentMemorySubView.TitleComponent = new ActivityTitleTypeA();
					UUIItem item2 = fragmentMemorySubView.GetItem(1);
					fragmentMemorySubView.DescriptionComponent = new ActivityDescriptionTypeA();
					UUIItem item3 = fragmentMemorySubView.GetItem(2);
					fragmentMemorySubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UUIItem item4 = fragmentMemorySubView.GetItem(3);
					fragmentMemorySubView.FunctionalComponent = new ActivityFunctionalTypeA(fragmentMemorySubView.ActivityBaseData);
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						fragmentMemorySubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()),
						fragmentMemorySubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()),
						fragmentMemorySubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()),
						fragmentMemorySubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				fragmentMemorySubView.RewardListComponent.InitGridLayout(fragmentMemorySubView.RewardListComponent.InitCommonGridItem);
				fragmentMemorySubView.GetItem(4).SetUIActive(false);
				fragmentMemorySubView.FragmentMemoryButtonItem = new ButtonItem(fragmentMemorySubView.GetItem(5));
				fragmentMemorySubView.FragmentMemoryButtonItem.SetFunction(fragmentMemorySubView.OnCollectMemoryButtonClick);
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

	private const int HIDEVIEW01DELAY = 600;

	private const int HIDEVIEWDELAY = 600;

	private const string FRAGMENTMEMORYMASK = "FragmentMemoryMask";

	private const string START01 = "Start01";

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private ButtonItem? FragmentMemoryButtonItem;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnSequenceClose(string sequenceName)
	{
	}

	private void OnFragmentMemoryButtonClick(int value)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Expected Obj, but got Unknown
			EventSystem.Instance.Emit(EEventName.ChangeActivityViewNeedBlurState, p1: false);
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				Nullable data = FragmentMemoryConfig.Instance.GetPhotoMemoryActivityById(ActivityBaseData.Id);
				FragmentMemoryModel instance = FragmentMemoryModel.Instance;
				PhotoMemoryActivity value2 = data.Value;
				FragmentMemoryTopicData topicData = instance.GetTopicDataById(value2.TopicId);
				if (topicData == null)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("message", "topicData is null");
					ref(string, object) reference = ref buffer[1];
					value2 = data.Value;
					reference = ("topicId", value2.TopicId);
					instance2.Info((ELogModule)232, (ELogAuthor)28, "FragmentMemorySubView.OnFragmentMemoryButtonClick", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					LevelSequencePlayer?.PlaySequencePurely("HideView01");
					UiLayer.Instance.SetShowMaskLayer("FragmentMemoryMask", show: true);
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0010: Unknown result type (might be due to invalid IL or missing references)
						FragmentMemoryModel instance3 = FragmentMemoryModel.Instance;
						PhotoMemoryActivity value3 = data.Value;
						instance3.SaveTopicOpened(value3.TopicId);
						FragmentMemoryModel.Instance.MemoryFragmentMainViewTryPlayAnimation = "Start02";
						FragmentMemoryMainViewOpenData param = new FragmentMemoryMainViewOpenData
						{
							FragmentMemoryTopicData = topicData
						};
						UiManager.Instance.OpenView(EUiViewName.MemoryFragmentMainView, param);
						UiLayer.Instance.SetShowMaskLayer("FragmentMemoryMask", show: false);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
					}), 600f, (Stat)null, (string)null, true, 1f);
				}
			}
		});
	}

	private void OnCollectMemoryButtonClick(int value)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected Obj, but got Unknown
			Nullable data = FragmentMemoryConfig.Instance.GetPhotoMemoryActivityById(ActivityBaseData.Id);
			LevelSequencePlayer?.PlaySequencePurely("HideView02");
			UiLayer.Instance.SetShowMaskLayer("FragmentMemoryMask", show: true);
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				UiManager instance = UiManager.Instance;
				EUiViewName memoryDetailView = EUiViewName.MemoryDetailView;
				ref Nullable reference = ref data;
				int? num;
				if (!reference.HasValue)
				{
					num = null;
				}
				else
				{
					PhotoMemoryActivity valueOrDefault = reference.GetValueOrDefault();
					num = valueOrDefault.TopicId;
				}
				instance.OpenView(memoryDetailView, num);
				UiLayer.Instance.SetShowMaskLayer("FragmentMemoryMask", show: false);
			}), 600f, (Stat)null, (string)null, true, 1f);
		});
	}

	protected override void OnStart()
	{
	}

	protected override void OnBeforeShow()
	{
		TryPlayAnimation();
	}

	protected override void OnBeforeHide()
	{
		FragmentMemoryModel.Instance.ActivitySubViewTryPlayAnimation = "";
		RemoveRedDot();
	}

	protected override void OnRefreshView()
	{
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			RefreshDesc();
			RefreshTitle();
			RefreshReward();
			RefreshFunctionalComponent();
			RefreshState();
			RefreshButton();
			RefreshCollectButton();
			TryPlayAnimation();
			BindRedDot();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
		}
	}

	private void TryPlayAnimation()
	{
		if (!StringUtils.IsEmpty(FragmentMemoryModel.Instance.ActivitySubViewTryPlayAnimation))
		{
			LevelSequencePlayer?.PlaySequencePurely(FragmentMemoryModel.Instance.ActivitySubViewTryPlayAnimation);
			FragmentMemoryModel.Instance.ActivitySubViewTryPlayAnimation = "";
		}
		else if (LevelSequencePlayer?.GetCurrentSequence() == "Start01")
		{
			LevelSequencePlayer?.StopSequenceByKey("Start01");
			LevelSequencePlayer?.ReplaySequenceByKey("Start01");
		}
		else
		{
			LevelSequencePlayer?.PlaySequencePurely("Start01");
		}
	}

	private void BindRedDot()
	{
		FragmentMemoryButtonItem?.BindRedDot(ERedDotName.FragmentMemoryEntrance);
	}

	private void RemoveRedDot()
	{
		FragmentMemoryButtonItem?.UnBindRedDot();
	}

	private void RefreshState()
	{
		bool flag = ActivityBaseData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
	}

	private void RefreshButton()
	{
		bool active = ActivityBaseData.IsUnLock();
		FragmentMemoryButtonItem.SetActive(active);
	}

	private void RefreshTitle()
	{
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTitle();
	}

	private void RefreshDesc()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		value = localConfig.Value;
		string desc = value.Desc;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		DescriptionComponent.SetContentByTextId(desc);
	}

	private void RefreshReward()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("FragmentMemoryCollectReward");
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void RefreshFunctionalComponent()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("FragmentMemoryEnterText", (string)null);
		FunctionalComponent.FunctionButton.SetText(localTextNew);
	}

	private void RefreshCollectButton()
	{
		bool preGuideQuestFinishState = ActivityBaseData.GetPreGuideQuestFinishState();
		bool flag = ActivityBaseData.IsUnLock();
		FragmentMemoryButtonItem?.SetActive(flag & preGuideQuestFinishState);
	}
}
