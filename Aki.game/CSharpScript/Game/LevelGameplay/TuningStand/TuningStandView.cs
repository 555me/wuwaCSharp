using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.TuningStand.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TuningStand;

public class TuningStandView : UiViewBase
{
	public class Params
	{
		public required ITuningStand Config;

		public required Action Cb;
	}

	public enum ETuningDefine
	{
		PanelMainUI,
		Caption,
		DigitalMazeLineItem,
		PanelLeftDialogue,
		TexLeftRole,
		HeadTipsLeft,
		TxtLeftDialogue,
		PanelRightDialogue,
		TexRightRole,
		HeadTipsRight,
		TxtRightDialogue,
		PanelLatticeGridList,
		TxtBottomTips,
		BtnReset,
		PanelMaskGuide,
		PanelPlayUI,
		DigitalMazeLineStaffPlayItem,
		PanelMainLine,
		EmptyItem,
		OpMaskItem,
		BtnMaskGuide,
		PanelFlyFxRed,
		PanelFlyFxBlue
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TuningStandView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TuningStandView tuningStandView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_029a;
					}
					Params obj = (tuningStandView.OpenParam as Params) ?? throw new InvalidCastException();
					tuningStandView.Config = obj.Config;
					tuningStandView.FinishCb = obj.Cb;
					TuningStandModel.Instance.LoadData(tuningStandView.Config);
					tuningStandView.GridLayout = new GenericLayout<TuningStandGridItem, TuningGridData>((UUILayoutBase)(object)tuningStandView.GetGridLayout(11), tuningStandView.CreateGrid);
					List<TuningGridData> gridList = TuningStandModel.Instance.GetGridList();
					val2 = tuningStandView.GridLayout.RefreshByDataAsync(gridList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				List<UniTask> list = new List<UniTask>();
				List<TuningStandGridItem>.Enumerator enumerator = tuningStandView.GridLayout.GetLayoutItemList().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						TuningStandGridItem current = enumerator.Current;
						list.Add(current.CreateGrid());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				string guidancePath = tuningStandView.Config.GuidancePath;
				if (guidancePath != null)
				{
					tuningStandView.GuideItem = new UiPanelBase();
					list.Add(tuningStandView.GuideItem.CreateThenShowByResourceIdAsync(guidancePath, tuningStandView.GetItem(14)));
				}
				string musicScorePath = tuningStandView.Config.MusicScorePath;
				if (musicScorePath != null)
				{
					tuningStandView.MusicItem = new TuningStandLineItem(musicScorePath);
					list.Add(tuningStandView.MusicItem.CreateThenShowByActorAsync(((UActorComponent)tuningStandView.GetItem(2)).GetOwner()));
					tuningStandView.MusicItemPlay = new TuningStandLineItem(musicScorePath);
					list.Add(tuningStandView.MusicItemPlay.CreateThenShowByActorAsync(((UActorComponent)tuningStandView.GetItem(16)).GetOwner()));
				}
				tuningStandView.RedTweener = new TuningStandNodeTween(tuningStandView.GetItem(21), "TuningTrail01");
				list.Add(tuningStandView.RedTweener.InitCurveDamage());
				tuningStandView.BlueTweener = new TuningStandNodeTween(tuningStandView.GetItem(22), "TuningTrail02");
				list.Add(tuningStandView.BlueTweener.InitCurveDamage());
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_029a;
				IL_029a:
				val.GetResult();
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
	private struct _003COnClearAnimShowEnd_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TuningStandView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TuningStandView tuningStandView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				UniTask val2;
				if (!tuningStandView.HasTweenerEnd)
				{
					tuningStandView.HasTweenerEnd = true;
					val2 = tuningStandView.MusicItem.OnBeforeLinkComplete();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnClearAnimShowEnd_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0128:
				val.GetResult();
				tuningStandView.OnSuccessEnd();
				goto end_IL_000e;
				IL_0089:
				val.GetResult();
				string completeMusic = tuningStandView.Config.CompleteMusic;
				if (completeMusic != null)
				{
					AudioSystem.Instance.PostEvent(completeMusic);
				}
				tuningStandView.UiViewSequence.PlaySequence("Success");
				if (tuningStandView.MusicItemPlay != null)
				{
					val2 = tuningStandView.MusicItemPlay.OnLinkComplete();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnClearAnimShowEnd_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0128;
				}
				end_IL_000e:;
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

	protected TuningStandLineItem? MusicItem;

	protected TuningStandLineItem? MusicItemPlay;

	protected UiPanelBase? GuideItem;

	protected PopupCaptionItem? CaptionItem;

	protected ITuningStand? Config;

	protected bool IsTuning;

	protected GenericLayout<TuningStandGridItem, TuningGridData>? GridLayout;

	protected Action? FinishCb;

	protected TimerHandle? TooLongHandle;

	protected LevelSequencePlayer? FloroSequencer;

	protected bool IsFloroTalking;

	protected LevelSequencePlayer? MainSequencer;

	protected bool IsMainTalking;

	protected TimerHandle? BubbleTimer;

	private int TooLongDelayCount;

	protected LevelSequencePlayer? LightButtonLeft;

	protected LevelSequencePlayer? LightButtonRight;

	private TuningStandNodeTween? RedTweener;

	private TuningStandNodeTween? BlueTweener;

	private bool HasTweenerEnd;

	private bool IsGameClear;

	public TuningStandView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIText)),
			(11, typeof(UUIGridLayout)),
			(12, typeof(UUIText)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIButtonComponent)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(13, new Action(ResetGrid)),
			(5, new Action(OnClickedTips)),
			(9, new Action(OnClickedTips)),
			(20, new Action(OnCloseGuide))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(1));
		CaptionItem.SetCloseCallBack(OnClickClose);
		CaptionItem.SetHelpCallBack(OnClickHelp);
		IsTuning = (int)Config.VisualType == 0;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(IsTuning);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(IsTuning);
		}
		if (IsTuning)
		{
			string path = UiResourceConfig.Instance.GetResourcePath("IconRoleHeadMemes_FLL") ?? "";
			SetTextureByPath(path, GetTexture(4));
			string resourceId = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "IconRoleHeadMemes_Nv" : "IconRoleHeadMemes_Nan");
			string path2 = UiResourceConfig.Instance.GetResourcePath(resourceId) ?? "";
			SetTextureByPath(path2, GetTexture(8));
		}
		UUIItem? item3 = GetItem(19);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		FloroSequencer = new LevelSequencePlayer(GetItem(3));
		MainSequencer = new LevelSequencePlayer(GetItem(7));
		LightButtonLeft = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(5)).RootUIComp));
		LightButtonRight = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(9)).RootUIComp));
		UiViewSequence.AddSequenceFinishEvent("Start", OnStartEnd);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int?>(EEventName.TuningStandUpdate, OnRefreshGrid);
		EventSystem.Instance.Add(EEventName.TuningStandSuccess, (Action)OnClear);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.TuningStandSuccessShowStart, ClearAnimShowStart);
		EventSystem.Instance.Add(EEventName.TuningStandSuccessShowEnd, (Action)ClearAnimShowEnd);
		EventSystem.Instance.Add<bool>(EEventName.TuningStandTooLongTime, OnTooLong);
		EventSystem.Instance.Add<ITuningStandBubbleData>(EEventName.TuningStandBubbleUpdate, OnBubble);
		EventSystem.Instance.Add<ETuningStandBubbleTriggerType>(EEventName.TuningStandBubbleEnd, OnBubbleEnd);
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnAnimEvent);
		EventSystem.Instance.Add<bool>(EEventName.TuningStandOnLinkMiss, OnLinkMiss);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int?>(EEventName.TuningStandUpdate, OnRefreshGrid);
		EventSystem.Instance.Remove(EEventName.TuningStandSuccess, (Action)OnClear);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.TuningStandSuccessShowStart, ClearAnimShowStart);
		EventSystem.Instance.Remove(EEventName.TuningStandSuccessShowEnd, (Action)ClearAnimShowEnd);
		EventSystem.Instance.Remove<bool>(EEventName.TuningStandTooLongTime, OnTooLong);
		EventSystem.Instance.Remove<ITuningStandBubbleData>(EEventName.TuningStandBubbleUpdate, OnBubble);
		EventSystem.Instance.Remove<ETuningStandBubbleTriggerType>(EEventName.TuningStandBubbleEnd, OnBubbleEnd);
		EventSystem.Instance.Remove<string>(EEventName.OnActivitySequenceEmitEvent, OnAnimEvent);
		EventSystem.Instance.Remove<bool>(EEventName.TuningStandOnLinkMiss, OnLinkMiss);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnBeforeHide()
	{
		if (!LastHide)
		{
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (TooLongHandle != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(TooLongHandle))
			{
				TimerSystem.GameplayTimeInstance.Remove(TooLongHandle);
			}
			TooLongHandle = null;
		}
		MusicItem = null;
		MusicItemPlay = null;
		GuideItem = null;
		TuningStandModel.Instance.UnloadData();
		RedTweener?.Clear();
		RedTweener = null;
		BlueTweener?.Clear();
		BlueTweener = null;
	}

	private void OnClickClose()
	{
		UiViewSequence.CloseSequenceName = "Close";
		if (IsGameClear)
		{
			OnClearClose();
		}
		else
		{
			CloseMe();
		}
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(346);
	}

	private TuningStandGridItem CreateGrid()
	{
		return new TuningStandGridItem();
	}

	private void OnRefreshGrid(int? index = null)
	{
		List<TuningStandGridItem> layoutItemList = GridLayout.GetLayoutItemList();
		if (index.HasValue)
		{
			layoutItemList[index.Value].RefreshGrid();
			return;
		}
		foreach (TuningStandGridItem item in layoutItemList)
		{
			item.RefreshGrid();
		}
	}

	private void OnClear()
	{
		if (TooLongHandle != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(TooLongHandle))
			{
				TimerSystem.GameplayTimeInstance.Remove(TooLongHandle);
			}
			TooLongHandle = null;
		}
		UiNavigationNewController.Instance.ResetNavigationFocusForViewWithDirtyCheck();
		IsGameClear = true;
		GetItem(19).SetUIActive(true);
		if (IsTuning)
		{
			TuningStandModel.Instance.TryStartBubbleFlow((ETuningStandBubbleTriggerType)5);
		}
	}

	private void ClearAnimShowStart(IReadOnlyList<int> startIndex)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		List<TuningStandGridItem> layoutItemList = GridLayout.GetLayoutItemList();
		List<TuningGridData> gridList = TuningStandModel.Instance.GetGridList();
		bool flag = false;
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			bool flag2 = false;
			for (int j = 0; j < startIndex.Count; j++)
			{
				if (startIndex[j] == i)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				layoutItemList[i].StartRevolving();
			}
		}
		foreach (int item2 in startIndex)
		{
			TuningStandGridItem item = layoutItemList[item2];
			ETuningStandGridType gridType = gridList[item2].GridType;
			UUIItem activeNode = MusicItem.GetActiveNode(gridType);
			FVectorDouble start = ((USceneComponent)item.GetRootItem()).D_K2_GetComponentLocation();
			FVectorDouble end = ((USceneComponent)activeNode).D_K2_GetComponentLocation();
			if ((int)gridType == 1)
			{
				TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					RedTweener?.PlayTween(start, end);
					item.StartRevolving();
				}), 250f, (Stat)null, (string)null, true, 1f);
			}
			if ((int)gridType == 3)
			{
				flag = true;
				item.StartRevolving();
				BlueTweener?.PlayTween(start, end);
			}
		}
		if (!flag)
		{
			FVectorDouble val = ((USceneComponent)GetItem(0)).D_K2_GetComponentLocation();
			BlueTweener?.PlayTween(val, val, needVisible: false);
		}
	}

	private void ClearAnimShowEnd()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnClearAnimShowEnd();
	}

	[AsyncStateMachine(typeof(_003COnClearAnimShowEnd_003Ed__38))]
	private UniTask OnClearAnimShowEnd()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnClearAnimShowEnd_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClearAnimShowEnd_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetGrid()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (!IsGameClear)
		{
			TuningStandModel.Instance.ResetGrid();
			List<TuningGridData> gridList = TuningStandModel.Instance.GetGridList();
			GridLayout.RefreshByData(gridList);
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				SetFocusOnStart();
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnBubbleEnd(ETuningStandBubbleTriggerType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 0)
		{
			OnEnterBubbleEnd();
		}
	}

	private void OnTooLong(bool isMain)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (IsTuning)
		{
			UUIButtonComponent? button = GetButton(5);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isMain);
			}
			UUIButtonComponent? button2 = GetButton(9);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(isMain);
			}
			if (isMain)
			{
				LightButtonRight.PlayLevelSequenceByName("Start");
			}
			else
			{
				LightButtonLeft.PlayLevelSequenceByName("Start");
			}
		}
	}

	private void OnBubble(ITuningStandBubbleData data)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		if (BubbleTimer != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(BubbleTimer))
			{
				TimerSystem.GameplayTimeInstance.Remove(BubbleTimer);
			}
			BubbleTimer = null;
		}
		if (data.MainRoleTex != null)
		{
			SetTextureByPath(data.MainRoleTex, GetTexture(8));
		}
		if (data.FloroTex != null)
		{
			SetTextureByPath(data.FloroTex, GetTexture(4));
		}
		if (data.MainRoleTalk != null)
		{
			UUIText? text = GetText(10);
			if (text == null || !((UUIItem)text).IsUIActiveSelf())
			{
				UUIText? text2 = GetText(10);
				if (text2 != null)
				{
					((UUIItem)text2).SetUIActive(true);
				}
			}
			IsMainTalking = true;
			LguiUtil.Instance.SetLocalTextNew(GetText(10), data.MainRoleTalk);
			PlayBubbleFadeIn(MainSequencer);
		}
		else if (IsMainTalking)
		{
			IsMainTalking = false;
			PlayBubbleFadeOut(MainSequencer);
		}
		if (data.FloroTalk != null)
		{
			UUIText? text3 = GetText(6);
			if (text3 == null || !((UUIItem)text3).IsUIActiveSelf())
			{
				UUIText? text4 = GetText(6);
				if (text4 != null)
				{
					((UUIItem)text4).SetUIActive(true);
				}
			}
			IsFloroTalking = true;
			LguiUtil.Instance.SetLocalTextNew(GetText(6), data.FloroTalk);
			PlayBubbleFadeIn(FloroSequencer);
		}
		else if (IsFloroTalking)
		{
			IsFloroTalking = false;
			PlayBubbleFadeOut(FloroSequencer);
		}
		double num = (((double)data.WaitTime > 1.5) ? ((double)data.WaitTime - 0.5) : ((double)data.WaitTime)) * 1000.0;
		BubbleTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			OnBubbleDelayEnd();
		}), (float)(long)num, (Stat)null, (string)null, true, 1f);
	}

	private void OnClickedTips()
	{
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private void OnCloseGuide()
	{
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnStartEnd(string _)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (IsTuning && !TuningStandModel.Instance.TryStartBubbleFlow((ETuningStandBubbleTriggerType)0))
		{
			OnEnterBubbleEnd();
		}
		TimerSystem.Instance.Next((TTimerAction)((float __) =>
		{
			SetFocusOnStart();
		}), (Stat)null, (string)null);
	}

	private void OnSuccessEnd()
	{
		UiViewSequence.CloseSequenceName = "Close2";
		OnClearClose();
	}

	private void OnAnimEvent(string param)
	{
		if (!(param == "In"))
		{
			return;
		}
		MusicItem?.OnStartAnim();
		foreach (TuningStandGridItem layoutItem in GridLayout.GetLayoutItemList())
		{
			layoutItem.PlayShowAnim();
		}
	}

	private void OnLinkMiss(bool isEnd)
	{
		foreach (TuningStandGridItem layoutItem in GridLayout.GetLayoutItemList())
		{
			layoutItem.OnLinkMiss(isEnd);
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (Info.Instance.IsInGamepad() && !IsGameClear)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				SetFocusOnStart();
			}), (Stat)null, (string)null);
		}
	}

	private void OnEnterBubbleEnd()
	{
		DoTooLongDelay();
	}

	private void DoTooLongDelay()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		TooLongDelayCount++;
		if (TooLongDelayCount > 3)
		{
			TuningStandModel.Instance.ProcessTooLong();
			return;
		}
		TooLongHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			DoTooLongDelay();
		}), 60000f, (Stat)null, (string)null, true, 1f);
	}

	private void PlayBubbleFadeIn(LevelSequencePlayer? player)
	{
		if (player != null)
		{
			if (player.IsPlayingSequence("Off"))
			{
				player.StopSequenceByKey("Off");
			}
			if (player.IsPlayingSequence("On"))
			{
				player.ReplaySequenceByKey("On");
			}
			else
			{
				player.PlayLevelSequenceByName("On");
			}
		}
	}

	private void PlayBubbleFadeOut(LevelSequencePlayer? player)
	{
		if (player != null)
		{
			if (player.IsPlayingSequence("On"))
			{
				player.StopSequenceByKey("On");
			}
			if (player.IsPlayingSequence("Off"))
			{
				player.ReplaySequenceByKey("Off");
			}
			else
			{
				player.PlayLevelSequenceByName("Off");
			}
		}
	}

	private void OnBubbleDelayEnd()
	{
		if (BubbleTimer != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(BubbleTimer))
			{
				TimerSystem.GameplayTimeInstance.Remove(BubbleTimer);
			}
			BubbleTimer = null;
		}
		if (IsMainTalking)
		{
			IsMainTalking = false;
			PlayBubbleFadeOut(MainSequencer);
		}
		if (IsFloroTalking)
		{
			IsFloroTalking = false;
			PlayBubbleFadeOut(FloroSequencer);
		}
	}

	protected TuningStandGridBase GetFirstStartItem()
	{
		List<TuningStandGridItem> layoutItemList = GridLayout.GetLayoutItemList();
		List<TuningGridData> gridList = TuningStandModel.Instance.GetGridList();
		int index = 0;
		foreach (TuningGridData item in gridList)
		{
			if (item.GridMainType == EGridMainType.Start)
			{
				index = item.Index;
				break;
			}
		}
		return layoutItemList[index].GetGrid();
	}

	protected void SetFocusOnStart()
	{
		TuningStandGridBase firstStartItem = GetFirstStartItem();
		UiNavigationNewController.Instance.SetNavigationFocusForView(firstStartItem.GetRootItem(), checkDirty: true);
	}

	protected void OnClearClose()
	{
		if (FinishCb != null)
		{
			FinishCb();
			FinishCb = null;
		}
		CloseMe();
	}
}
