using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster;

public class ActivityRedNameMonsterSubView : ActivitySubViewBase
{
	private enum EComponents
	{
		ItemComActivtyInfo,
		PnlProgress,
		TxtNumA1,
		TxtNumA2,
		TxtNumB1,
		TxtNumB2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRedNameMonsterSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRedNameMonsterSubView activityRedNameMonsterSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[1] { activityRedNameMonsterSubView.CreateGeneralActivityInfo() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private ActivitySubViewGeneralInfo? GeneralActivityInfo;

	private new ActivityRedNameMonsterData? ActivityBaseData => base.ActivityBaseData as ActivityRedNameMonsterData;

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
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		ActivityBaseData?.SetActivityUnlockSeen();
		GeneralActivityInfo?.SetBtnText("HMMonster_Activity_Start");
	}

	protected override void OnRefreshView()
	{
		RefreshEnterButtonRedDot();
		RefreshProgress();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnLevelPlayFirstNotify, OnLevelPlayFirstPass);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnLevelPlayFirstNotify, OnLevelPlayFirstPass);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRedDotRefresh);
	}

	private void RefreshEnterButtonRedDot()
	{
		GeneralActivityInfo?.SetFunctionRedDotVisible(ActivityBaseData?.HasAnyNewBossUnlockedRedDot() ?? false);
	}

	private UniTask CreateGeneralActivityInfo()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		GeneralActivityInfo = new ActivitySubViewGeneralInfo();
		GeneralActivityInfo.SetData(ActivityBaseData);
		GeneralActivityInfo.SetClickFunc(OnClickJump);
		return GeneralActivityInfo.CreateThenShowByActorAsync(((UActorComponent)GetItem(0)).GetOwner());
	}

	private void RefreshProgress()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		RedNameMonsterConfig instance = RedNameMonsterConfig.Instance;
		IReadOnlyList<RedNameMonster> allMonsterConfig = instance.GetAllMonsterConfig();
		int num = 0;
		foreach (RedNameMonster item2 in allMonsterConfig)
		{
			RedNameMonster current = item2;
			if (RedNameMonsterUtil.RedNameMonsterState(current.PlayId) == ERedNameMonsterState.Checked)
			{
				num++;
			}
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText("/" + allMonsterConfig.Count, true);
		}
		IReadOnlyList<RedNameBoss> allBossConfig = instance.GetAllBossConfig();
		int num2 = 0;
		foreach (RedNameBoss item3 in allBossConfig)
		{
			RedNameBoss current2 = item3;
			if (RedNameMonsterUtil.RedNameMonsterState(current2.PlayId) == ERedNameMonsterState.Checked)
			{
				num2++;
			}
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			text3.SetText(num2.ToString(), true);
		}
		UUIText? text4 = GetText(5);
		if (text4 != null)
		{
			text4.SetText("/" + allBossConfig.Count, true);
		}
		bool uIActive = ActivityBaseData?.IsUnLock() ?? false;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnLevelPlayFirstPass(int levelPlayId)
	{
		OnRefreshView();
	}

	private void OnRedDotRefresh(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			RefreshEnterButtonRedDot();
		}
	}

	private void OnClickJump(ActivityBaseData? _)
	{
		Action onClicked = () =>
		{
			RedNameMonsterUtil.ReportBtnClick(ERedNameMonsterBtnType.Go);
			RedNameMonsterUtil.OpenActivityWorldMap(RedNameMonsterUtil.GetInitialMapMarkId());
		};
		ActivityController.Instance.JumpAndLog(base.ActivityBaseData, onClicked);
	}
}
