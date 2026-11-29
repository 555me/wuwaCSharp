using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestReviewMainView : UiViewBase
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int LayoutQuestTree = 1;

		public const int ItemQuestLine = 2;

		public const int LayoutTab = 3;

		public const int ItemTab = 4;

		public const int SpineBookA = 5;

		public const int SpineBookB = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestReviewMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestReviewMainView CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals7.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals7.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals7.CloseMe();
					});
					UniTask val = CS_0024_003C_003E8__locals7.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals7.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals7.Caption.SetHelpBtnActive(state: false);
				CS_0024_003C_003E8__locals7.Caption.SetTitleByTextIdAndArgNew("StoryReview_TabName");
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
	private struct _003CWaitFusionFinish_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<object> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006c;
				}
				CustomPromise<object> fusionFinishPromise = QuestReviewController.Instance.FusionFinishPromise;
				if (fusionFinishPromise != null)
				{
					val = fusionFinishPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CWaitFusionFinish_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_006c;
				}
				goto end_IL_0007;
				IL_006c:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CWaitTabUnlock_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<object> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006c;
				}
				CustomPromise<object> newTabUnlockPromise = QuestReviewController.Instance.NewTabUnlockPromise;
				if (newTabUnlockPromise != null)
				{
					val = newTabUnlockPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CWaitTabUnlock_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_006c;
				}
				goto end_IL_0007;
				IL_006c:
				val.GetResult();
				end_IL_0007:;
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

	private GenericLayout<QuestReviewLineItem, QuestReviewLineData> LayoutQuestTree;

	private GenericLayout<QuestReviewTabItem, QuestReviewTabData> LayoutTabs;

	private PopupCaptionItem Caption;

	private QuestReviewEntryData Data;

	private bool UseLoopMusic;

	private QuestReviewTabData CurrentTabData;

	public QuestReviewMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (6, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		WaitFusionFinish();
		WaitTabUnlock();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (OpenParam is object[] array && array.Length >= 2)
		{
			Data = array[0] as QuestReviewEntryData;
			UseLoopMusic = array[1] as bool? == true;
		}
		LayoutQuestTree = new GenericLayout<QuestReviewLineItem, QuestReviewLineData>((UUILayoutBase)(object)GetVerticalLayout(1), CreateQuestLineItem);
		LayoutTabs = new GenericLayout<QuestReviewTabItem, QuestReviewTabData>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateTabItem);
		QuestReviewLineData questReviewLineDataById = QuestReviewModel.Instance.GetQuestReviewLineDataById(3100);
		int num = ((questReviewLineDataById.IsDestroy && questReviewLineDataById.IsFirstTimeDestroy) ? 3 : Data.TargetTab);
		CurrentTabData = QuestReviewModel.Instance.GetQuestReviewTabDataById(num);
		RefreshDelegate(num);
		QuestReviewController.Instance.AddViewRefreshDelegate(RefreshDelegate);
		if (Data.IsFirstEntry)
		{
			UiViewSequence.StartSequenceName = "FirstStart";
			UiViewSequence.AddSequenceFinishEvent("FirstStart", OnFirstStartSeqEnd);
		}
		else
		{
			UiViewSequence.StartSequenceName = "Start";
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.OnQuestReviewMainViewBeforeHide);
	}

	protected override void OnBeforeDestroy()
	{
		QuestReviewController.Instance.RemoveViewRefreshDelegate(RefreshDelegate);
		UiViewSequence.RemoveSequenceFinishEvent("FirstStart", OnFirstStartSeqEnd);
		QuestReviewTabData currentTabData = CurrentTabData;
		if (currentTabData != null && currentTabData.Id == 3)
		{
			if (!QuestReviewModel.Instance.HasQuestLineFused())
			{
				QuestReviewController.Instance.SetBurnFinish();
				QuestReviewController.Instance.SetFusionFinish();
				QuestReviewController.Instance.SetNewTabUnlockFinish();
				QuestReviewModel.Instance.SetQuestLineFused();
				QuestReviewLineData? questReviewLineDataById = QuestReviewModel.Instance.GetQuestReviewLineDataById(3200);
				questReviewLineDataById.HasFused = true;
				questReviewLineDataById.IsFirstTimeShow = false;
			}
			CurrentTabData.IsFirstTimeShow = false;
		}
	}

	public override bool GetBgmSwitch()
	{
		return UseLoopMusic;
	}

	private void RefreshView()
	{
		RefreshTabs(Data);
		QuestReviewTreeData questReviewTreeDataById = QuestReviewModel.Instance.GetQuestReviewTreeDataById(CurrentTabData.QuestTree);
		RefreshQuestTree(questReviewTreeDataById);
	}

	private void RefreshQuestTree(QuestReviewTreeData treeData)
	{
		List<QuestReviewLineData> list = new List<QuestReviewLineData>();
		foreach (int questLine in treeData.QuestLines)
		{
			QuestReviewLineData questReviewLineDataById = QuestReviewModel.Instance.GetQuestReviewLineDataById(questLine);
			if ((questReviewLineDataById == null || !questReviewLineDataById.IsFusionLine || !QuestReviewModel.Instance.HasQuestLineFused()) && questReviewLineDataById != null && questReviewLineDataById.IsShow)
			{
				list.Add(questReviewLineDataById);
			}
		}
		list.Sort((QuestReviewLineData a, QuestReviewLineData b) => a.DisplayOrder.CompareTo(b.DisplayOrder));
		LayoutQuestTree.RefreshByData(list);
	}

	private void RefreshAfterBurn()
	{
		QuestReviewLineData questReviewLineDataById = QuestReviewModel.Instance.GetQuestReviewLineDataById(3100);
		questReviewLineDataById.IsFirstTimeDestroy = false;
		questReviewLineDataById.SkipAnim = true;
		QuestReviewLineData tempLineData = QuestReviewModel.Instance.GetTempLineData();
		QuestReviewLineData questReviewLineDataById2 = QuestReviewModel.Instance.GetQuestReviewLineDataById(3200);
		questReviewLineDataById2.IsFirstTimeShow = true;
		questReviewLineDataById2.HasFused = true;
		QuestReviewLineData tempLineData2 = QuestReviewModel.Instance.GetTempLineData();
		List<QuestReviewLineData> data = new List<QuestReviewLineData> { questReviewLineDataById, tempLineData, questReviewLineDataById2, tempLineData2 };
		LayoutQuestTree.RefreshByData(data);
		QuestReviewModel.Instance.SetQuestLineFused();
	}

	private void RefreshTabs(QuestReviewEntryData entryData)
	{
		List<QuestReviewTabData> list = new List<QuestReviewTabData>();
		foreach (int tab in entryData.Tabs)
		{
			QuestReviewTabData questReviewTabDataById = QuestReviewModel.Instance.GetQuestReviewTabDataById(tab);
			if (questReviewTabDataById != null && questReviewTabDataById.IsUnlocked)
			{
				questReviewTabDataById.IsSelected = tab == CurrentTabData.Id;
				list.Add(questReviewTabDataById);
			}
		}
		LayoutTabs.GetRootUiItem().SetUIActive(list.Count > 1);
		if (list.Count <= 2)
		{
			foreach (QuestReviewTabData item in list)
			{
				item.IsFirstTimeShow = false;
			}
		}
		LayoutTabs.RefreshByData(list);
	}

	[AsyncStateMachine(typeof(_003CWaitFusionFinish_003Ed__19))]
	private UniTask WaitFusionFinish()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFusionFinish_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFusionFinish_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitTabUnlock_003Ed__20))]
	private UniTask WaitTabUnlock()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitTabUnlock_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitTabUnlock_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDelegate(int? tabId = 0)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (tabId > 0)
		{
			CurrentTabData = QuestReviewModel.Instance.GetQuestReviewTabDataById(tabId.Value);
		}
		if (tabId == -1)
		{
			RefreshAfterBurn();
		}
		else if (tabId == 3 && !QuestReviewModel.Instance.HasQuestLineFused())
		{
			((ULGUIBehaviour)GetHorizontalLayout(3)).RootUIComp.Get().SetUIActive(false);
			QuestReviewTreeData questReviewTreeDataById = QuestReviewModel.Instance.GetQuestReviewTreeDataById(CurrentTabData.QuestTree);
			RefreshQuestTree(questReviewTreeDataById);
		}
		else if (tabId == -2)
		{
			foreach (int item in Data?.Tabs ?? Array.Empty<int>())
			{
				QuestReviewTabData questReviewTabDataById = QuestReviewModel.Instance.GetQuestReviewTabDataById(item);
				if (questReviewTabDataById != null)
				{
					questReviewTabDataById.IsFirstTimeShow = false;
				}
			}
			CurrentTabData = QuestReviewModel.Instance.GetQuestReviewTabDataById(3);
			CurrentTabData.IsFirstTimeShow = true;
			((ULGUIBehaviour)GetHorizontalLayout(3)).RootUIComp.Get().SetUIActive(true);
			RefreshTabs(Data);
		}
		else
		{
			RefreshView();
		}
	}

	private QuestReviewLineItem CreateQuestLineItem()
	{
		return new QuestReviewLineItem();
	}

	private QuestReviewTabItem CreateTabItem()
	{
		return new QuestReviewTabItem();
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Start")
		{
			GetSpine(5).SetAnimation(0, param, false);
		}
		else if (param == "Open")
		{
			GetSpine(6).SetAnimation(0, param, false);
		}
	}

	private void OnFirstStartSeqEnd(string _)
	{
		QuestReviewEntryData data = Data;
		if (data != null && data.IsFirstEntry)
		{
			Data.IsFirstEntry = false;
		}
	}
}
