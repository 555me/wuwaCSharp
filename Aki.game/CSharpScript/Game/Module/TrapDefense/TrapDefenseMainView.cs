using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMainView : UiTickViewBase
{
	internal class EChildType
	{
		public const int ItemCaption = 0;

		public const int BtnKeySetting = 1;

		public const int ItemBtnModeLeft = 2;

		public const int ItemBtnModeRight = 3;

		public const int TextTime = 4;

		public const int ItemBtnLimitReward = 5;

		public const int ItemBtnFixedReward = 6;

		public const int ItemBtnTalentTree = 7;

		public const int ItemBtnWorkshop = 8;

		public const int ItemCountDown = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMainView CS_0024_003C_003E8__locals36 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals36.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals36.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals36.CloseMe();
					});
					CS_0024_003C_003E8__locals36.Caption.SetHelpCallBack(() =>
					{
						int helpIdFixedReward = TrapDefenseConfig.Instance.GetHelpIdFixedReward();
						HelpController.Instance.OpenHelpById(helpIdFixedReward);
					});
					CS_0024_003C_003E8__locals36.BtnMainMode = new TrapDefenseEntryBtnItem(ETrapDefenseLevelType.Mainline);
					CS_0024_003C_003E8__locals36.BtnRogueMode = new TrapDefenseEntryBtnItem(ETrapDefenseLevelType.RougeNormal);
					CS_0024_003C_003E8__locals36.BtnLimitReward = new TrapDefenseEntrySideBtnItem();
					CS_0024_003C_003E8__locals36.BtnLimitReward.SetFunction(CS_0024_003C_003E8__locals36.OnLimitRewardClick);
					CS_0024_003C_003E8__locals36.BtnFixedReward = new TrapDefenseEntrySideBtnItem();
					CS_0024_003C_003E8__locals36.BtnFixedReward.SetFunction(CS_0024_003C_003E8__locals36.OnFixedRewardClick);
					CS_0024_003C_003E8__locals36.BtnTalentTree = new TrapDefenseEntrySideBtnItem();
					CS_0024_003C_003E8__locals36.BtnTalentTree.SetFunction(CS_0024_003C_003E8__locals36.OnTalentTreeClick);
					CS_0024_003C_003E8__locals36.BtnWorkshop = new TrapDefenseEntrySideBtnItem();
					CS_0024_003C_003E8__locals36.BtnWorkshop.SetFunction(CS_0024_003C_003E8__locals36.OnWorkshopClick);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						CS_0024_003C_003E8__locals36.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals36.BtnMainMode.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals36.BtnRogueMode.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals36.BtnLimitReward.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(5)).GetOwner()),
						CS_0024_003C_003E8__locals36.BtnFixedReward.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(6)).GetOwner()),
						CS_0024_003C_003E8__locals36.BtnTalentTree.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(7)).GetOwner()),
						CS_0024_003C_003E8__locals36.BtnWorkshop.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals36.GetItem(8)).GetOwner())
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
				CS_0024_003C_003E8__locals36.BtnLimitReward.BindRedDot(ERedDotName.TrapDefenseLimitReward);
				CS_0024_003C_003E8__locals36.BtnFixedReward.BindRedDot(ERedDotName.TrapDefenseFixedReward);
				CS_0024_003C_003E8__locals36.BtnTalentTree.BindRedDot(ERedDotName.TrapDefenseTalentTree);
				CS_0024_003C_003E8__locals36.BtnWorkshop.BindRedDot(ERedDotName.TrapDefenseDevelopBranchAll);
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

	private PopupCaptionItem Caption;

	private TrapDefenseEntryBtnItem BtnMainMode;

	private TrapDefenseEntryBtnItem BtnRogueMode;

	private TrapDefenseEntrySideBtnItem BtnLimitReward;

	private TrapDefenseEntrySideBtnItem BtnFixedReward;

	private TrapDefenseEntrySideBtnItem BtnTalentTree;

	private TrapDefenseEntrySideBtnItem BtnWorkshop;

	public TrapDefenseMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnKeySettingClick));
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

	protected override void OnBeforeShow()
	{
		SplashScreenController.Instance.FinishCurTask();
		RefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TrapDefenseLevelDataListUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Add(EEventName.TrapDefenseActivityDataUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Add(EEventName.TrapDefenseRewardUpdate, (Action)OnDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TrapDefenseLevelDataListUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Remove(EEventName.TrapDefenseActivityDataUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Remove(EEventName.TrapDefenseRewardUpdate, (Action)OnDataUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		BtnFixedReward?.UnBindRedDot();
		BtnLimitReward?.UnBindRedDot();
		BtnTalentTree?.UnBindRedDot();
		BtnWorkshop?.UnBindRedDot();
	}

	protected override void OnTick(float deltaTime)
	{
		BtnRogueMode?.RefreshUnlockTimer();
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(TrapDefenseModel.Instance.RewardData.GetLimitRewardRemainTimeStr(), true);
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(TrapDefenseModel.Instance.RewardData.IsOpenLimitReward());
		}
	}

	private void RefreshView()
	{
		var (value, value2) = TrapDefenseModel.Instance.RewardData.GetLimitRewardTotalProgress();
		BtnLimitReward.SetProgressText($"{value}/{value2}");
		BtnLimitReward.SetUiActive(TrapDefenseModel.Instance.RewardData.IsOpenLimitReward());
		var (value3, value4) = TrapDefenseModel.Instance.RewardData.GetFixedRewardTotalProgress();
		BtnFixedReward.SetProgressText($"{value3}/{value4}");
		BtnMainMode.RefreshByMode();
		BtnRogueMode.RefreshByMode();
	}

	private void OnKeySettingClick()
	{
		TrapDefenseModel.Instance.OpenViewKeySetting();
	}

	private void OnLimitRewardClick()
	{
		TrapDefenseModel.Instance.OpenViewLimitReward();
	}

	private void OnFixedRewardClick()
	{
		TrapDefenseModel.Instance.OpenViewFixedReward();
	}

	private void OnTalentTreeClick()
	{
		TrapDefenseModel.Instance.OpenViewTalentTree();
	}

	private void OnWorkshopClick()
	{
		TrapDefenseController.Instance.OpenOrganDevelop(isInDungeon: false, this);
	}

	private void OnDataUpdate()
	{
		RefreshView();
	}
}
