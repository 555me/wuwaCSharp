using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlPauseView : UiViewBase
{
	private enum EComponent
	{
		BtnExit,
		BtnRestart,
		BtnContinue,
		BtnSaveExit,
		NormalLayout,
		NormalItem,
		AddNode,
		AddLayout,
		AddItem,
		NormalLayoutWithAdd,
		NormalItemWithAdd,
		RetryItemLayout,
		RetryItem,
		PanelSelf,
		PnlCaption
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlPauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlPauseView dangoBrawlPauseView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlPauseView.NormalBrawlProgressItemLayout = new GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>((UUILayoutBase)(object)dangoBrawlPauseView.GetHorizontalLayout(4), dangoBrawlPauseView.CreateBrawlProgressItem);
					dangoBrawlPauseView.AddBrawlProgressItemLayout = new GenericLayout<DangoBrawlRoundAddProgressItem, DangoBrawlProgressItemData>((UUILayoutBase)(object)dangoBrawlPauseView.GetHorizontalLayout(7), dangoBrawlPauseView.CreateRoundAddProgressItem);
					dangoBrawlPauseView.NormalBrawlWithAddProgressItemLayout = new GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>((UUILayoutBase)(object)dangoBrawlPauseView.GetHorizontalLayout(9), dangoBrawlPauseView.CreateBrawlProgressItem);
					dangoBrawlPauseView.RetryItemLayout = new GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>((UUILayoutBase)(object)dangoBrawlPauseView.GetHorizontalLayout(11), dangoBrawlPauseView.CreateRetryCountItem);
					dangoBrawlPauseView.CaptionPanel = new DangoBrawlPauseViewCaptionPanel();
					UniTask val = UniTask.WhenAll(new UniTask[1] { dangoBrawlPauseView.CaptionPanel.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlPauseView.GetItem(14)).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>? NormalBrawlProgressItemLayout;

	private GenericLayout<DangoBrawlRoundAddProgressItem, DangoBrawlProgressItemData>? AddBrawlProgressItemLayout;

	private GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>? NormalBrawlWithAddProgressItemLayout;

	private GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>? RetryItemLayout;

	private DangoBrawlPauseViewCaptionPanel? CaptionPanel;

	public DangoBrawlPauseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickContinue));
		num++;
		span2[num] = (1, new Action(OnClickReStart));
		num++;
		span2[num] = (0, new Action(OnClickExit));
		num++;
		span2[num] = (3, new Action(OnClickSaveExit));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DangoBrawlProgressItem CreateBrawlProgressItem()
	{
		return new DangoBrawlProgressItem();
	}

	private DangoBrawlRoundAddProgressItem CreateRoundAddProgressItem()
	{
		return new DangoBrawlRoundAddProgressItem();
	}

	private DangoBrawlRetryCountItem CreateRetryCountItem()
	{
		return new DangoBrawlRetryCountItem();
	}

	protected override void OnStart()
	{
		object openParam = OpenParam;
		if (openParam is EDangoBrawlPauseViewFrom && (EDangoBrawlPauseViewFrom)openParam != EDangoBrawlPauseViewFrom.BattlePanel)
		{
			_ = 1;
		}
		RefreshInfo();
	}

	protected override void OnBeforeShow()
	{
		DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.SetIsPauseByView(needPause: true, "DangoBrawlPauseView");
	}

	protected override void OnBeforeHide()
	{
		DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.SetIsPauseByView(needPause: false, "DangoBrawlPauseView");
	}

	private void RefreshInfo()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlInstBaseNotify? instBase = ActivityDangoBrawlController.Instance.MyActivityData.InstBase;
		int id = ((instBase != null) ? instBase.ChallengeId : 0);
		Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(id);
		int num = ((instBase != null) ? instBase.WinCount : 0);
		int usedCount = ((instBase != null) ? instBase.LoseCount : 0);
		int num2;
		DangoBrawlChallenge valueOrDefault;
		if (!challengeConfigById.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = challengeConfigById.GetValueOrDefault();
			num2 = valueOrDefault.AdditionRound;
		}
		int num3 = num2;
		int num4;
		if (!challengeConfigById.HasValue)
		{
			num4 = 0;
		}
		else
		{
			valueOrDefault = challengeConfigById.GetValueOrDefault();
			num4 = valueOrDefault.HpCount;
		}
		int maxHp = num4;
		int num5;
		if (!challengeConfigById.HasValue)
		{
			num5 = 0;
		}
		else
		{
			valueOrDefault = challengeConfigById.GetValueOrDefault();
			num5 = valueOrDefault.WinCount;
		}
		int num6 = num5;
		RetryItemLayout?.RefreshByData(DangoBrawlUtil.BuildRetryHeartList(maxHp, usedCount));
		bool flag = num3 > 0 && num >= num6;
		((ULGUIBehaviour)GetHorizontalLayout(4)).RootUIComp.Get().SetUIActive(!flag);
		GetItem(6).SetUIActive(flag);
		if (!flag)
		{
			List<DangoBrawlProgressItemData> data = BuildBrawlProgressItemDataList(num6, num);
			NormalBrawlProgressItemLayout?.RefreshByData(data);
			return;
		}
		int currentCount = num - num6;
		List<DangoBrawlProgressItemData> data2 = BuildBrawlProgressItemDataList(num6, num);
		List<DangoBrawlProgressItemData> data3 = BuildBrawlProgressItemDataList(num3, currentCount, isAdd: true);
		NormalBrawlWithAddProgressItemLayout?.RefreshByData(data2);
		AddBrawlProgressItemLayout?.RefreshByData(data3);
	}

	public List<DangoBrawlProgressItemData> BuildBrawlProgressItemDataList(int totalCount, int currentCount, bool isAdd = false)
	{
		List<DangoBrawlProgressItemData> list = new List<DangoBrawlProgressItemData>(totalCount);
		for (int i = 0; i < totalCount; i++)
		{
			DangoBrawlProgressItemData dangoBrawlProgressItemData = new DangoBrawlProgressItemData(i);
			if (i < currentCount)
			{
				dangoBrawlProgressItemData.IsWin = true;
			}
			if (!isAdd && i == totalCount - 1)
			{
				dangoBrawlProgressItemData.IsLast = true;
			}
			list.Add(dangoBrawlProgressItemData);
		}
		return list;
	}

	private void OnClickContinue()
	{
		DangoBrawlModel.Instance.GetBattleManager()?.SetIsLeavingBattle(value: false);
		CloseMe();
	}

	private void OnClickReStart()
	{
		if (!ActivityDangoBrawlController.Instance.TryLeaveIfActivityClosed())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoBrawlReStartConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(ActivityDangoBrawlController.Instance.RestartInstanceDungeon(isInDungeon: true));
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnClickExit()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager();
		battleManager?.SetIsLeavingBattle(value: true);
		if (battleManager != null)
		{
			DangoBrawlFsm? battleFsm = battleManager.GetBattleFsm();
			if (battleFsm != null)
			{
				UniTaskExtensions.Forget(UniTaskExtension.Then(battleFsm.ChangeState(EDangoBrawlFsmState.FinalSettle), (Action)(() =>
				{
				})));
			}
		}
	}

	private void OnClickSaveExit()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		AfterLeaveInstanceDungeonOpenViewParam afterLeaveInstanceDungeonOpenViewParam = new AfterLeaveInstanceDungeonOpenViewParam();
		afterLeaveInstanceDungeonOpenViewParam.OpenViewName = EDangoBrawlViewName.MainView;
		AfterLeaveInstanceDungeonOpenViewParam openParam = afterLeaveInstanceDungeonOpenViewParam;
		UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestLeaveInstanceDungeon(openParam));
	}
}
