using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorQuestView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorQuestView springManorQuestView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!SpringManorModel.Instance.HasAnyQuest())
					{
						goto IL_0079;
					}
					UniTask val = springManorQuestView.RefreshQuestScroll();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__15>(ref val2, ref this);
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
				goto IL_0079;
				IL_0079:
				springManorQuestView.RefreshEmpty();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorQuestView springManorQuestView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					springManorQuestView.CaptionItem = new PopupCaptionItem();
					list.Add(springManorQuestView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)springManorQuestView.GetItem(0)).GetOwner()));
					springManorQuestView.WarningTipsItem = new FunctionalPanelConditionLock();
					list.Add(springManorQuestView.WarningTipsItem.CreateByActorAsync(((UActorComponent)springManorQuestView.GetItem(13)).GetOwner()));
					springManorQuestView.ButtonLeft = new ButtonItem();
					springManorQuestView.ButtonLeft.SetFunction(springManorQuestView.OnClickLeft);
					list.Add(springManorQuestView.ButtonLeft.CreateByActorAsync(((UActorComponent)springManorQuestView.GetItem(14)).GetOwner()));
					springManorQuestView.ButtonRight = new ButtonItem();
					springManorQuestView.ButtonRight.SetFunction(springManorQuestView.OnClickRight);
					list.Add(springManorQuestView.ButtonRight.CreateByActorAsync(((UActorComponent)springManorQuestView.GetItem(15)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshQuestScroll_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorQuestView _003C_003E4__this;

		public bool playScrollAnim;

		private List<int> _003CmainQuestIdList_003E5__2;

		private List<int> _003CsubQuestIdList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorQuestView springManorQuestView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					SpringManorModel instance = SpringManorModel.Instance;
					_003CmainQuestIdList_003E5__2 = instance.GetMainQuestIdList();
					_003CsubQuestIdList_003E5__3 = instance.GetSubQuestList();
					bool uIActive = _003CmainQuestIdList_003E5__2.Count > 0 && _003CsubQuestIdList_003E5__3.Count > 0;
					UUIItem? item = springManorQuestView.GetItem(18);
					if (item != null)
					{
						item.SetUIActive(uIActive);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						springManorQuestView.MainQuestLayout.RefreshByDataAsync(_003CmainQuestIdList_003E5__2, playScrollAnim),
						springManorQuestView.SubQuestLayout.RefreshByDataAsync(_003CsubQuestIdList_003E5__3, playScrollAnim)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshQuestScroll_003Ed__16>(ref val2, ref this);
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
				int num2 = -1;
				int questId = -1;
				GenericLayout<SpringManorQuestItem, int> genericLayout = null;
				if (springManorQuestView.CurrentSelectQuestId != 0)
				{
					int num3 = _003CmainQuestIdList_003E5__2.IndexOf(springManorQuestView.CurrentSelectQuestId);
					if (num3 >= 0)
					{
						num2 = num3;
						questId = springManorQuestView.CurrentSelectQuestId;
						genericLayout = springManorQuestView.MainQuestLayout;
					}
					else
					{
						num3 = _003CsubQuestIdList_003E5__3.IndexOf(springManorQuestView.CurrentSelectQuestId);
						if (num3 >= 0)
						{
							num2 = num3;
							questId = springManorQuestView.CurrentSelectQuestId;
							genericLayout = springManorQuestView.SubQuestLayout;
						}
					}
				}
				if (num2 < 0)
				{
					if (_003CmainQuestIdList_003E5__2.Count > 0)
					{
						num2 = 0;
						questId = _003CmainQuestIdList_003E5__2[num2];
						genericLayout = springManorQuestView.MainQuestLayout;
					}
					else if (_003CsubQuestIdList_003E5__3.Count > 0)
					{
						num2 = 0;
						questId = _003CsubQuestIdList_003E5__3[num2];
						genericLayout = springManorQuestView.SubQuestLayout;
					}
				}
				if (num2 >= 0)
				{
					genericLayout?.SelectGridProxy(num2);
					springManorQuestView.UpdateQuestDetails(questId);
					SpringManorQuestItem? springManorQuestItem = genericLayout?.GetLayoutItemByIndex(num2);
					springManorQuestItem?.SetToggleSelect(select: true, fireEvent: false);
					springManorQuestItem?.RefreshRedDot();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmainQuestIdList_003E5__2 = null;
				_003CsubQuestIdList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmainQuestIdList_003E5__2 = null;
			_003CsubQuestIdList_003E5__3 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateQuestSteps_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorQuestView _003C_003E4__this;

		public int questId;

		private Quest _003Cquest_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorQuestView springManorQuestView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				}
				UUIItem item = springManorQuestView.GetItem(16);
				_003Cquest_003E5__2 = QuestNewModel.Instance.GetQuest(questId);
				UniTask val2;
				if (_003Cquest_003E5__2 != null && _003Cquest_003E5__2.HasBehaviorTree())
				{
					item.SetUIActive(true);
					if (springManorQuestView.QuestStepItem == null)
					{
						springManorQuestView.QuestStepItem = new StepBaseItem(EMissionItemView.FirstRow, -1);
						val2 = springManorQuestView.QuestStepItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner(), EStepReferenceSource.QuestView);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateQuestSteps_003Ed__32>(ref val, ref this);
							return;
						}
						goto IL_00e7;
					}
					goto IL_00ee;
				}
				item.SetUIActive(false);
				goto end_IL_000e;
				IL_00ee:
				BehaviorTreeViewShowData behaviorTreeViewShowData = _003Cquest_003E5__2.Tree?.GetBlackBoard()?.CreateShowData(bTrackText: false);
				if (behaviorTreeViewShowData != null)
				{
					val2 = springManorQuestView.QuestStepItem.Refresh(behaviorTreeViewShowData, behaviorTreeViewShowData.MainStepInfo);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateQuestSteps_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_018b;
				}
				springManorQuestView.QuestStepItem.SetActive(visibility: false);
				goto end_IL_000e;
				IL_018b:
				val.GetResult();
				springManorQuestView.QuestStepItem.SetActive(visibility: true);
				goto end_IL_000e;
				IL_00e7:
				val.GetResult();
				goto IL_00ee;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cquest_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cquest_003E5__2 = null;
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

	private int CurrentSelectQuestId;

	private ESpringManorQuestState CurrentSpringManorQuestState;

	private PopupCaptionItem? CaptionItem;

	private StepBaseItem? QuestStepItem;

	private FunctionalPanelConditionLock? WarningTipsItem;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardPreviewScroll;

	private GenericLayout<SpringManorQuestItem, int>? MainQuestLayout;

	private GenericLayout<SpringManorQuestItem, int>? SubQuestLayout;

	private ButtonItem? ButtonLeft;

	private ButtonItem? ButtonRight;

	private double TickTimer;

	public SpringManorQuestView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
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
		span[num2] = (4, typeof(UUILayoutBase));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUILayoutBase));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitCaption();
		RewardPreviewScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(10), () => new CommonItemSmallItemGrid());
		WarningTipsItem?.SetButtonVisible(bVisible: false);
		MainQuestLayout = new GenericLayout<SpringManorQuestItem, int>(GetLayoutBase(19), CreateMainQuestItem);
		SubQuestLayout = new GenericLayout<SpringManorQuestItem, int>(GetLayoutBase(4), CreateSubQuestItem);
		int? num = OpenParam as int?;
		if (num.HasValue && num.Value != 0)
		{
			CurrentSelectQuestId = num.Value;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__15))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshQuestScroll_003Ed__16))]
	private UniTask RefreshQuestScroll(bool playScrollAnim = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshQuestScroll_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playScrollAnim = playScrollAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshQuestScroll_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		if (TickTimer > 0.0)
		{
			TickTimer -= delta;
			return;
		}
		TickTimer = 1000.0;
		FunctionalPanelConditionLock? warningTipsItem = WarningTipsItem;
		if (warningTipsItem != null && warningTipsItem.IsUiActiveInHierarchy())
		{
			RefreshWarningTipsText();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnLogicTreeTrackUpdate));
		EventSystem.Instance.Add(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnLogicTreeTrackUpdate));
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	private void RefreshView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshQuestScroll(playScrollAnim: false);
	}

	private void InitCaption()
	{
		CaptionItem?.SetCloseCallBack(OnClickClose);
		CaptionItem?.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(515);
		});
	}

	private void RefreshEmpty()
	{
		bool flag = SpringManorModel.Instance.HasAnyQuest();
		GetItem(1).SetUIActive(!flag);
		GetItem(2).SetUIActive(flag);
	}

	private SpringManorQuestItem CreateMainQuestItem()
	{
		return new SpringManorQuestItem
		{
			ToggleClickCallback = OnClickMainQuestToggle
		};
	}

	private SpringManorQuestItem CreateSubQuestItem()
	{
		return new SpringManorQuestItem
		{
			ToggleClickCallback = OnClickSubQuestToggle
		};
	}

	private void OnClickMainQuestToggle(int gridIndex, int questId)
	{
		MainQuestLayout?.SelectGridProxy(gridIndex);
		SubQuestLayout?.DeselectCurrentGridProxy();
		UpdateQuestDetails(questId, playAnim: true);
	}

	private void OnClickSubQuestToggle(int gridIndex, int questId)
	{
		SubQuestLayout?.SelectGridProxy(gridIndex);
		MainQuestLayout?.DeselectCurrentGridProxy();
		UpdateQuestDetails(questId, playAnim: true);
	}

	private void UpdateQuestDetails(int questId, bool playAnim = false)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		CurrentSelectQuestId = questId;
		SpringManorModel.Instance?.ActivityData.ReadSubQuestRedDot(questId);
		if (playAnim)
		{
			UiViewSequence?.PlayOrReplaySequenceByName("Switch");
		}
		QuestNewModel instance = QuestNewModel.Instance;
		if (instance.GetQuest(questId) == null)
		{
			RefreshLockState();
			return;
		}
		GetText(6).SetText(instance.GetQuestName(questId), true);
		GetText(9).SetText(instance.GetQuestDetails(questId), true);
		UpdateQuestSteps(questId);
		RefreshRewardPreview(questId);
		UpdateQuestState(questId);
		RefreshBottomByQuestState();
	}

	private void RefreshLockState()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		IQuest questConfig = QuestNewModel.Instance.GetQuestConfig(CurrentSelectQuestId);
		GetText(6).ShowTextNew(questConfig.TidName);
		GetText(9).ShowTextNew(questConfig.TidDesc);
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(10);
		if (scrollViewWithScrollbar != null)
		{
			((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(questConfig.RewardId.HasValue);
		}
		if (questConfig.RewardId.HasValue)
		{
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(questConfig.RewardId.Value);
			RewardPreviewScroll?.RefreshByData(dropPackagePreviewItemList);
		}
		UUIItem? item2 = GetItem(17);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		WarningTipsItem?.SetUiActive(visibility: true);
		RefreshWarningTipsText();
	}

	private void RefreshWarningTipsText()
	{
		SpringManorModel instance = SpringManorModel.Instance;
		if (instance.IsMainQuest(CurrentSelectQuestId))
		{
			string mainQuestRemainTimeText = instance.GetMainQuestRemainTimeText(CurrentSelectQuestId, "Spring26_Quest_TimeLimit");
			WarningTipsItem?.SetTextByText(mainQuestRemainTimeText);
		}
	}

	private void UpdateQuestState(int questId)
	{
		if (!SpringManorModel.Instance.IsQuestUnlocked(questId))
		{
			CurrentSpringManorQuestState = ESpringManorQuestState.Lock;
		}
		else if (SpringManorModel.Instance.IsCurrentTrackQuest(questId))
		{
			CurrentSpringManorQuestState = ESpringManorQuestState.Track;
		}
		else
		{
			CurrentSpringManorQuestState = ESpringManorQuestState.UnTrack;
		}
	}

	private void RefreshBottomByQuestState()
	{
		ButtonRight?.SetUiActive(visibility: true);
		bool? flag = SpringManorModel.Instance?.IsMainQuest(CurrentSelectQuestId);
		ButtonLeft?.SetUiActive(CurrentSpringManorQuestState == ESpringManorQuestState.Track && flag != true);
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(CurrentSpringManorQuestState != ESpringManorQuestState.Lock);
		}
		WarningTipsItem?.SetUiActive(CurrentSpringManorQuestState == ESpringManorQuestState.Lock);
		if (CurrentSpringManorQuestState == ESpringManorQuestState.UnTrack)
		{
			ButtonRight?.SetLocalTextNew("Spring26_Quest_Track");
		}
		else if (CurrentSpringManorQuestState == ESpringManorQuestState.Track)
		{
			ButtonRight?.SetLocalTextNew("Spring26_Quest_Skip");
			ButtonLeft?.SetLocalTextNew("Spring26_Quest_UnTrack");
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateQuestSteps_003Ed__32))]
	private UniTask UpdateQuestSteps(int questId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateQuestSteps_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.questId = questId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateQuestSteps_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRewardPreview(int questId)
	{
		List<TItem> list = QuestNewModel.Instance.GetDisplayRewardCommonInfo(questId);
		if (list == null)
		{
			IQuest? questConfig = QuestNewModel.Instance.GetQuestConfig(questId);
			int? num = ((questConfig != null) ? questConfig.RewardId : ((int?)null));
			if (!num.HasValue)
			{
				Log.Instance.Error((ELogModule)324, (ELogAuthor)91, $"任务{questId}配置无效", default(ReadOnlySpan<(string, object)>));
				return;
			}
			list = RewardConfig.Instance?.GetDropPackagePreviewItemList(num.Value);
		}
		if (list == null)
		{
			Log.Instance.Warn((ELogModule)324, (ELogAuthor)91, $"任务{questId}没有任何奖励信息", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			RewardPreviewScroll?.RefreshByData(list);
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickLeft(int __)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SpringManorController.Instance.RequestTrackQuest(CurrentSelectQuestId, isTrack: false);
		RefreshQuestScroll(playScrollAnim: false);
	}

	private void OnClickRight(int __)
	{
		if (CurrentSpringManorQuestState == ESpringManorQuestState.UnTrack)
		{
			SpringManorController.Instance.RequestTrackQuest(CurrentSelectQuestId, isTrack: true);
		}
		UiManager.Instance.ResetToBattleView();
	}

	private void OnLogicTreeTrackUpdate(BtType btType, long? treeIncId)
	{
		RefreshView();
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		RefreshView();
	}
}
