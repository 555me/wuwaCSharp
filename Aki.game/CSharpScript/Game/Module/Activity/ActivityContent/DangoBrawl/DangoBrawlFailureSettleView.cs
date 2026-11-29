using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlFailureSettleView : UiViewBase
{
	private enum EComponent
	{
		TxtNum,
		PnlHeartLayout,
		SprHeart,
		SvInfo,
		TxtWinConditionDesc,
		BtnBack,
		BtnNext,
		TogDetail,
		TogTabG,
		UIView_BrawlSettlementFailure,
		TxtTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlFailureSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlFailureSettleView dangoBrawlFailureSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlFailureSettleView.HeartLayout = new GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>((UUILayoutBase)(object)dangoBrawlFailureSettleView.GetHorizontalLayout(1), dangoBrawlFailureSettleView.CreateRetryCountItem);
					dangoBrawlFailureSettleView.BackBtn = new DangoBrawlFinalSettleButton();
					dangoBrawlFailureSettleView.RetryBtn = new DangoBrawlFinalSettleButton();
					dangoBrawlFailureSettleView.BackBtn.OnClickCallBack = dangoBrawlFailureSettleView.OnClickBack;
					dangoBrawlFailureSettleView.RetryBtn.OnClickCallBack = dangoBrawlFailureSettleView.OnClickRetry;
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dangoBrawlFailureSettleView.BackBtn.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlFailureSettleView.GetItem(5)).GetOwner()),
						dangoBrawlFailureSettleView.RetryBtn.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlFailureSettleView.GetItem(6)).GetOwner())
					});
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

	private GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>? HeartLayout;

	private DangoBrawlFinalSettleButton? BackBtn;

	private DangoBrawlFinalSettleButton? RetryBtn;

	private int CurrentLevelId;

	private int CurrentRoleId;

	private bool IsNormalMode;

	private bool IsAdjustRoleEnabled;

	public DangoBrawlFailureSettleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action<EToggleState>(OnClickBackpackDetail));
		num++;
		span2[num] = (8, new Action<EToggleState>(OnClickAdjustRole));
		BtnBindInfo = list2;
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
		InitLevelInfo();
		RefreshInfo();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		PostDefeatedAudio();
	}

	private void PostDefeatedAudio()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int id = DangoBrawlModel.Instance.GetBattleManager(needCheck: false)?.GetDangoId(isSelf: true) ?? 0;
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(id);
		object obj;
		if (!roleConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			DangoBrawlRole valueOrDefault = roleConfigById.GetValueOrDefault();
			obj = valueOrDefault.AudioSettleDefeated;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			AudioSystem.Instance.PostEvent(text);
		}
	}

	protected override void OnBeforeDestroy()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlBattleManager? battleManager = DangoBrawlModel.Instance.GetBattleManager(needCheck: false);
		if (battleManager != null)
		{
			DangoBrawlFsm? battleFsm = battleManager.GetBattleFsm();
			if (battleFsm != null)
			{
				UniTaskExtensions.Forget(battleFsm.ChangeState(EDangoBrawlFsmState.GameExit));
			}
		}
		base.OnBeforeDestroy();
	}

	private DangoBrawlRetryCountItem CreateRetryCountItem()
	{
		return new DangoBrawlRetryCountItem();
	}

	private void InitLevelInfo()
	{
		DangoBrawlInstBaseNotify val = ActivityDangoBrawlController.Instance.MyActivityData?.InstBase;
		CurrentLevelId = ((val != null) ? val.ChallengeId : 0);
		CurrentRoleId = ((val != null) ? val.RoleId : 0);
		IsNormalMode = ((ActivityDangoBrawlController.Instance.MyActivityData?.GetOutGameData())?.GetLevelData(CurrentLevelId))?.IsNormalMode ?? true;
	}

	private void RefreshInfo()
	{
		DangoBrawlInstBaseNotify val = ActivityDangoBrawlController.Instance.MyActivityData?.InstBase;
		int levelId = ((val != null) ? val.ChallengeId : 0);
		DangoBrawlOutGameData? dangoBrawlOutGameData = ActivityDangoBrawlController.Instance.MyActivityData?.GetOutGameData();
		DangoBrawlLevelData? dangoBrawlLevelData = dangoBrawlOutGameData?.GetLevelData(levelId);
		int value = ((val != null) ? val.WinCount : 0);
		int usedCount = ((val != null) ? val.LoseCount : 0);
		int maxHp = dangoBrawlLevelData?.MaxRetryCount ?? 0;
		int value2 = dangoBrawlLevelData?.WinCount ?? 0;
		string textStringId = dangoBrawlLevelData?.PassConditionDesc ?? "";
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"{value}/{value2}", true);
		}
		var (text2, num) = dangoBrawlOutGameData?.GetLevelModeInfo(levelId) ?? ("", 0);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "DangoBrawlBattleUIText_042", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { text2, num }));
		HeartLayout?.RefreshByData(DangoBrawlUtil.BuildRetryHeartList(maxHp, usedCount));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
	}

	private void OnClickBack()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		AfterLeaveInstanceDungeonOpenViewParam afterLeaveInstanceDungeonOpenViewParam = new AfterLeaveInstanceDungeonOpenViewParam();
		afterLeaveInstanceDungeonOpenViewParam.OpenViewName = EDangoBrawlViewName.MainView;
		AfterLeaveInstanceDungeonOpenViewParam openParam = afterLeaveInstanceDungeonOpenViewParam;
		UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestLeaveInstanceDungeon(openParam));
	}

	private void OnClickRetry()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivityDangoBrawlController.Instance.TryLeaveIfActivityClosed())
		{
			if (IsAdjustRoleEnabled)
			{
				AfterLeaveInstanceDungeonOpenViewParam afterLeaveInstanceDungeonOpenViewParam = new AfterLeaveInstanceDungeonOpenViewParam();
				afterLeaveInstanceDungeonOpenViewParam.OpenViewName = EDangoBrawlViewName.RoleSelectView;
				afterLeaveInstanceDungeonOpenViewParam.LevelId = CurrentLevelId;
				AfterLeaveInstanceDungeonOpenViewParam openParam = afterLeaveInstanceDungeonOpenViewParam;
				UniTaskExtensions.Forget<bool>(ActivityDangoBrawlController.Instance.RequestLeaveInstanceDungeon(openParam));
			}
			else
			{
				UniTaskExtensions.Forget(ActivityDangoBrawlController.Instance.RestartInstanceDungeon());
			}
		}
	}

	private void OnClickAdjustRole(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		IsAdjustRoleEnabled = (int)state == 1;
	}

	private void OnClickBackpackDetail(EToggleState state)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlSettleRoleBagDetailView);
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}
}
