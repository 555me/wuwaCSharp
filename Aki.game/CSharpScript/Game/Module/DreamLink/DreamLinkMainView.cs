using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkMainView : UiViewBase
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int ButtonProgress1 = 1;

		public const int ButtonProgress2 = 2;

		public const int ButtonProgress3 = 3;

		public const int PermanentReward = 4;

		public const int LimitTimeReward = 5;

		public const int PanelStage1 = 6;

		public const int PanelStage2 = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkMainView CS_0024_003C_003E8__locals32 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fa;
				}
				CS_0024_003C_003E8__locals32.Data = DreamLinkController.Instance.GetCurrentActivityData();
				if (CS_0024_003C_003E8__locals32.Data != null)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals32.RewardItem = new DreamLinkScoreRewardItem(CS_0024_003C_003E8__locals32.Data);
					list.Add(CS_0024_003C_003E8__locals32.RewardItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals32.GetItem(4)).GetOwner()));
					CS_0024_003C_003E8__locals32.AddChild(CS_0024_003C_003E8__locals32.RewardItem);
					CS_0024_003C_003E8__locals32.LimitTimeRewardItem = new DreamLinkLimitTimeRewardItem(CS_0024_003C_003E8__locals32.Data);
					list.Add(CS_0024_003C_003E8__locals32.LimitTimeRewardItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals32.GetItem(5)).GetOwner()));
					CS_0024_003C_003E8__locals32.CaptionComponent = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals32.CaptionComponent.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals32.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals32.CaptionComponent.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals32.CloseMe();
					});
					CS_0024_003C_003E8__locals32.MainButton1 = new DreamLinkButton();
					list.Add(CS_0024_003C_003E8__locals32.MainButton1.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals32.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals32.MainButton1.BindButtonFunction(CS_0024_003C_003E8__locals32.OnClickProgress1);
					CS_0024_003C_003E8__locals32.MainButton2 = new DreamLinkButton();
					list.Add(CS_0024_003C_003E8__locals32.MainButton2.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals32.GetItem(2)).GetOwner()));
					CS_0024_003C_003E8__locals32.MainButton2.BindButtonFunction(CS_0024_003C_003E8__locals32.OnClickProgress2);
					CS_0024_003C_003E8__locals32.MainButton3 = new DreamLinkButton();
					list.Add(CS_0024_003C_003E8__locals32.MainButton3.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals32.GetItem(3)).GetOwner()));
					CS_0024_003C_003E8__locals32.MainButton3.BindButtonFunction(CS_0024_003C_003E8__locals32.OnClickProgress3);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_01fa;
				}
				goto end_IL_000e;
				IL_01fa:
				val.GetResult();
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

	public PopupCaptionItem CaptionComponent;

	private DreamLinkScoreRewardItem RewardItem;

	private DreamLinkLimitTimeRewardItem LimitTimeRewardItem;

	private DreamLinkButton MainButton1;

	private DreamLinkButton MainButton2;

	private DreamLinkButton MainButton3;

	private DreamLinkData Data;

	private TimerHandle DelayOpenHandle;

	public DreamLinkMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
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

	protected override void OnStart()
	{
		int? num = OpenParam as int?;
		if (num.HasValue && num.Value == 1)
		{
			UiViewSequence.StartSequenceName = "Start01";
			UiViewSequence.CloseSequenceName = "Close01";
		}
		else
		{
			UiViewSequence.StartSequenceName = "Start02";
			UiViewSequence.CloseSequenceName = "Close02";
		}
	}

	protected override void OnBeforeShow()
	{
		LimitTimeRewardItem.RefreshActive();
		RefreshButtonState();
		RefreshStage();
	}

	protected override void OnBeforeHide()
	{
		LimitTimeRewardItem.SetActive(visibility: false);
		ClearDelayHandle();
	}

	private void OnClickProgress1()
	{
		OpenFunctionView(1, EUiViewName.DreamLinkWorldRunView);
	}

	private void OnClickProgress2()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsById("MowingTowerMultiTips");
		}
		else
		{
			OpenFunctionView(2, EUiViewName.DreamLinkDungeonView);
		}
	}

	private void OnClickProgress3()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsById("MowingTowerMultiTips");
		}
		else
		{
			OpenFunctionView(3, EUiViewName.DreamLinkWhiteCatView);
		}
	}

	private void OpenFunctionView(int id, EUiViewName viewName)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		RogueWhiteCat activityConfig = Data.GetActivityConfig();
		bool flag = Data.IsDreamLinkFunctionUnlock(id);
		int inConditionGroupId = (activityConfig.OpenCondition().TryGetValue(id, out var value) ? value : 0);
		if (!flag)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(LevelGeneralCommons.GetConditionGroupHintText(inConditionGroupId));
			return;
		}
		PlaySequence("SwitchView", null, blockClick: true);
		ClearDelayHandle();
		DelayOpenHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UiManager.Instance.OpenView(viewName);
			DelayOpenHandle = null;
		}), 320f, (Stat)null, (string)null, true, 1f);
	}

	private void ClearDelayHandle()
	{
		if (DelayOpenHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayOpenHandle);
			DelayOpenHandle = null;
		}
	}

	private void RefreshButtonState()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Data.GetActivityConfig();
		foreach (var item5 in new List<(int, DreamLinkButton, Func<bool>, Func<bool>)>
		{
			(1, MainButton1, () => Data.CheckHasRunRedDot(), () => Data.CheckHasRunFinished()),
			(2, MainButton2, () => Data.CheckDungeonRedDotState(), () => Data.IsAllInstFinished()),
			(3, MainButton3, () => Data.CheckHasBossReward() || Data.CheckAllBossInstRedDotState(), () => false)
		})
		{
			int item = item5.Item1;
			DreamLinkButton item2 = item5.Item2;
			Func<bool> item3 = item5.Item3;
			Func<bool> item4 = item5.Item4;
			bool flag = Data.IsDreamLinkFunctionUnlock(item);
			item2.SetToggleEnable(flag);
			bool redDotState = false;
			if (flag)
			{
				redDotState = item3();
			}
			item2.SetRedDotState(redDotState);
			item2.SetFinishedState(item4());
		}
	}

	private void RefreshStage()
	{
		bool flag = Data.GetInstStage() == EDreamLinkStage.First;
		GetItem(6).SetUIActive(flag);
		GetItem(7).SetUIActive(!flag);
	}
}
