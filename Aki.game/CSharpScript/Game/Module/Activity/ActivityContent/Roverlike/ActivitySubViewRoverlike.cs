using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class ActivitySubViewRoverlike : ActivitySubViewBase
{
	private class EComponents
	{
		public const int CommonActionInfo = 0;

		public const int NormalRewardBtn = 1;

		public const int LimitedTimeRewardBtn = 2;

		public const int SpineMale = 3;

		public const int SpineFemale = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewRoverlike _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewRoverlike activitySubViewRoverlike = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewRoverlike.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activitySubViewRoverlike.CommonInfoPanel.SetData(activitySubViewRoverlike.ActivityBaseData);
					activitySubViewRoverlike.CommonInfoPanel.SetClickFunc(activitySubViewRoverlike.OnEnterBtnClick);
					activitySubViewRoverlike.ShopRewardBtn = new RoverlikeShopRewardButton();
					activitySubViewRoverlike.QuestRewardBtn = new RoverlikeQuestRewardButton();
					RoverlikeActivityData? activityBaseData = activitySubViewRoverlike.ActivityBaseData;
					int? num2;
					if (activityBaseData == null)
					{
						num2 = null;
					}
					else
					{
						Nullable paramConfig = activityBaseData.GetParamConfig();
						if (!paramConfig.HasValue)
						{
							num2 = null;
						}
						else
						{
							RoverRogueActivity valueOrDefault = paramConfig.GetValueOrDefault();
							num2 = valueOrDefault.ShopId;
						}
					}
					int? num3 = num2;
					int valueOrDefault2 = num3.GetValueOrDefault();
					List<UniTask> list = new List<UniTask>
					{
						activitySubViewRoverlike.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activitySubViewRoverlike.GetItem(0)).GetOwner()),
						activitySubViewRoverlike.ShopRewardBtn.CreateThenShowByActorAsync(((UActorComponent)activitySubViewRoverlike.GetItem(2)).GetOwner()),
						activitySubViewRoverlike.QuestRewardBtn.CreateThenShowByActorAsync(((UActorComponent)activitySubViewRoverlike.GetItem(1)).GetOwner())
					};
					if (valueOrDefault2 > 0)
					{
						list.Add(UniTask<PayShopUpdateResponse>.op_Implicit(PayShopController.Instance.SendRequestPayShopUpdateAsync((PayShopDefine.EPayShopTabType)valueOrDefault2, isSwitch: false)));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				activitySubViewRoverlike.CommonInfoPanel.SetBtnText("RoverRogue_StartGame");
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	protected RoverlikeShopRewardButton? ShopRewardBtn;

	protected RoverlikeQuestRewardButton? QuestRewardBtn;

	protected new RoverlikeActivityData? ActivityBaseData => base.ActivityBaseData as RoverlikeActivityData;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (4, typeof(USpineSkeletonAnimationComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		OnRefreshView();
		RefreshGenderSpine();
		QuestRewardBtn?.BindRedDot();
		ShopRewardBtn?.BindRedDot();
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnBeforeHide()
	{
		QuestRewardBtn?.UnBindRedDot();
		ShopRewardBtn?.UnBindRedDot();
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	private void OnRefreshCommonActivityRedDot(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			CommonInfoPanel?.SetFunctionRedDotVisible(GetFunctionRedDotState());
		}
	}

	protected void OnTimer(int gap)
	{
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel?.OnRefreshView();
		CommonInfoPanel?.SetFunctionRedDotVisible(GetFunctionRedDotState());
		RefreshRewardProgress();
	}

	private void RefreshGenderSpine()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		SetSpineActiveAndPlay(GetSpine(3), flag);
		SetSpineActiveAndPlay(GetSpine(4), !flag);
	}

	private void SetSpineActiveAndPlay(USpineSkeletonAnimationComponent? spine, bool active)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (spine != null)
		{
			UActorComponent componentByClass = ((UActorComponent)spine).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
			UActorComponent obj = ((componentByClass is UUIItem) ? componentByClass : null);
			if (obj != null)
			{
				((UUIItem)obj).SetUIActive(active);
			}
			if (active)
			{
				spine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
			}
		}
	}

	private void RefreshRewardProgress()
	{
		RoverlikeActivityData activityBaseData = ActivityBaseData;
		if (activityBaseData != null)
		{
			(int, int) questProgress = activityBaseData.GetQuestProgress();
			QuestRewardBtn?.SetProgressNumText(questProgress.Item1, questProgress.Item2);
			(int, int) shopProgress = activityBaseData.GetShopProgress();
			ShopRewardBtn?.SetProgressNumText(shopProgress.Item1, shopProgress.Item2);
		}
	}

	private bool GetFunctionRedDotState()
	{
		return ActivityBaseData?.HasNewLevelUnlockRedDot() ?? false;
	}

	private void OnEnterBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeMainView, ActivityBaseData);
			}
		});
	}
}
