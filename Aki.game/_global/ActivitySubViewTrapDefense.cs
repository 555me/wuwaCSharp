using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewTrapDefense : ActivitySubViewBase
{
	private static class EChildType
	{
		public const int ItemCommonPanel = 0;

		public const int TextDownTime = 1;

		public const int ItemFixedReward = 2;

		public const int ItemLimitReward = 3;

		public const int ItemRougeModeOpenTips = 4;

		public const int SpineMainRole = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewTrapDefense _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_035a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewTrapDefense activitySubViewTrapDefense = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				AActor owner;
				UUIItem item2;
				UUIItem item3;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)activitySubViewTrapDefense).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0087;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ee;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0282;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0306;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01ee:
					val.GetResult();
					item = activitySubViewTrapDefense.GetItem(3);
					activitySubViewTrapDefense.LimitRewardItem = new ActivityTrapDefenseRewardBtn();
					activitySubViewTrapDefense.LimitRewardItem.OnClickBtnCallback = activitySubViewTrapDefense.OnClickBtnLimitReward;
					val2 = activitySubViewTrapDefense.LimitRewardItem.Init(item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0282;
					IL_0087:
					val.GetResult();
					activitySubViewTrapDefense.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activitySubViewTrapDefense.CommonInfoPanel.SetData(activitySubViewTrapDefense.ActivityBaseData);
					owner = ((UActorComponent)activitySubViewTrapDefense.GetItem(0)).GetOwner();
					val2 = activitySubViewTrapDefense.CommonInfoPanel.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_011a;
					IL_0306:
					val.GetResult();
					activitySubViewTrapDefense.PanelRougeModeTips.SetBtnActive(active: false);
					val2 = activitySubViewTrapDefense.UpdateSpine();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_011a:
					val.GetResult();
					activitySubViewTrapDefense.CommonInfoPanel.SetClickFunc(activitySubViewTrapDefense.ClickCommonInfo);
					activitySubViewTrapDefense.CommonInfoPanel.HideRemainTime();
					activitySubViewTrapDefense.CommonInfoPanel.SetBtnText(ETrapDefenseTextKey.GoToMainView.ToString());
					item2 = activitySubViewTrapDefense.GetItem(2);
					activitySubViewTrapDefense.FixedRewardItem = new ActivityTrapDefenseRewardBtn();
					activitySubViewTrapDefense.FixedRewardItem.OnClickBtnCallback = activitySubViewTrapDefense.OnClickBtnFixedReward;
					val2 = activitySubViewTrapDefense.FixedRewardItem.Init(item2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_01ee;
					IL_0282:
					val.GetResult();
					item3 = activitySubViewTrapDefense.GetItem(4);
					activitySubViewTrapDefense.PanelRougeModeTips = new RecommendQuestTipsSubPanel();
					val2 = activitySubViewTrapDefense.PanelRougeModeTips.CreateByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0306;
				}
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
	private struct _003CUpdateSpine_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewTrapDefense _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewTrapDefense activitySubViewTrapDefense = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				USpineSkeletonAnimationComponent spine = activitySubViewTrapDefense.GetSpine(5);
				if (spine != null)
				{
					bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
					string resourceId = (flag ? "TrapDefenseActivitySpineFemaleAtlas" : "TrapDefenseActivitySpineMaleAtlas");
					string resourceId2 = (flag ? "TrapDefenseActivitySpineFemaleData" : "TrapDefenseActivitySpineMaleData");
					string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
					string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(resourceId2);
					UniTask val2 = activitySubViewTrapDefense.SetSpineAssetByPath(resourcePath, resourcePath2, spine);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateSpine_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00c9;
				}
				goto end_IL_000e;
				IL_00c9:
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	public ActivityTrapDefenseRewardBtn FixedRewardItem;

	public ActivityTrapDefenseRewardBtn LimitRewardItem;

	public RecommendQuestTipsSubPanel PanelRougeModeTips;

	protected new ActivityTrapDefenseData ActivityBaseData
	{
		get
		{
			return base.ActivityBaseData as ActivityTrapDefenseData;
		}
		set
		{
			base.ActivityBaseData = value;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(USpineSkeletonAnimationComponent))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		CommonInfoPanel?.GetFunctional()?.FunctionButton?.BindRedDot(ERedDotName.TrapDefense);
		FixedRewardItem.BindRedDot(ERedDotName.TrapDefenseFixedReward);
		LimitRewardItem.BindRedDot(ERedDotName.TrapDefenseLimitReward);
	}

	protected override void OnRemoveEventListener()
	{
		CommonInfoPanel?.GetFunctional()?.FunctionButton?.UnBindGivenUid(0);
		FixedRewardItem.UnBindGivenUid(0);
		LimitRewardItem.UnBindGivenUid(0);
	}

	protected override void OnRefreshView()
	{
		UpdateFixedReward();
		UpdateLimitReward();
		UpdateRougeModeTips();
	}

	private void ClickCommonInfo(ActivityBaseData? _)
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
				TrapDefenseModel.Instance?.OpenMainEntryView();
				TrapDefenseModel instance = TrapDefenseModel.Instance;
				if (instance != null && instance.RougeModeData.CheckModeOpenSubState())
				{
					UpdateRougeModeTips();
				}
			}
		});
	}

	public void OnClickBtnFixedReward()
	{
		TrapDefenseModel.Instance?.OpenViewFixedReward();
	}

	public void OnClickBtnLimitReward()
	{
		TrapDefenseModel.Instance?.OpenViewLimitReward();
	}

	public void UpdateFixedReward()
	{
		var (num, num2) = TrapDefenseModel.Instance.RewardData.GetFixedRewardTotalProgress();
		FixedRewardItem.GetProgressText().SetText(num + "/" + num2, true);
	}

	public void UpdateLimitReward()
	{
		TrapDefenseRewardData rewardData = TrapDefenseModel.Instance.RewardData;
		bool flag = rewardData.IsOpenLimitReward();
		LimitRewardItem.SetActive(flag);
		if (flag)
		{
			var (num, num2) = rewardData.GetLimitRewardTotalProgress();
			LimitRewardItem.GetProgressText().SetText(num + "/" + num2, true);
			UpdateLimitRewardDownTime();
		}
	}

	public void UpdateLimitRewardDownTime()
	{
		UUIText text = GetText(1);
		TrapDefenseRewardData rewardData = TrapDefenseModel.Instance.RewardData;
		bool flag = rewardData.IsOpenLimitReward();
		((UUIItem)text).SetUIActive(flag);
		if (flag)
		{
			string limitRewardRemainTimeStr = rewardData.GetLimitRewardRemainTimeStr();
			text.SetText(limitRewardRemainTimeStr, true);
		}
	}

	protected override void OnTimer(float gap)
	{
		UpdateLimitRewardDownTime();
	}

	[AsyncStateMachine(typeof(_003CUpdateSpine_003Ed__20))]
	public UniTask UpdateSpine()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateSpine_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateSpine_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateRougeModeTips()
	{
		bool active = TrapDefenseModel.Instance.RougeModeData.IsShowRougeModeTipsToActivity();
		PanelRougeModeTips.SetActive(active);
	}
}
