using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward;

public class ActivityRoleSkinRewardSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRoleSkinRewardSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRoleSkinRewardSubView activityRoleSkinRewardSubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				switch (num)
				{
				default:
				{
					UUIItem item = activityRoleSkinRewardSubView.GetItem(15);
					activityRoleSkinRewardSubView.TitleComponent = new ActivityTitleTypeA();
					val2 = activityRoleSkinRewardSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00a0;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a8;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0123:
					val.GetResult();
					item2 = activityRoleSkinRewardSubView.GetItem(17);
					activityRoleSkinRewardSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = activityRoleSkinRewardSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01a8;
					IL_00a0:
					val.GetResult();
					item3 = activityRoleSkinRewardSubView.GetItem(16);
					activityRoleSkinRewardSubView.DescriptionComponent = new ActivityDescriptionTypeB();
					val2 = activityRoleSkinRewardSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0123;
					IL_01a8:
					val.GetResult();
					activityRoleSkinRewardSubView.RewardListComponent.InitGridLayout(activityRoleSkinRewardSubView.InitGridItem);
					item4 = activityRoleSkinRewardSubView.GetItem(18);
					activityRoleSkinRewardSubView.FunctionalComponent = new ActivityFunctionalTypeA(activityRoleSkinRewardSubView.ActivityBaseData);
					val2 = activityRoleSkinRewardSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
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

	private bool IsFemale;

	private bool IsRewarded;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeB? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private LevelSequencePlayer? ViewSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIExtendToggle)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIText)),
			(14, typeof(UUIText)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnSkinDetailButtonClick)),
			(8, new Action(OnGoTaskButtonClick)),
			(9, new Action(OnGetSkinButtonClick)),
			(4, new Action<EToggleState>(OnMaleToggleClick)),
			(5, new Action<EToggleState>(OnFemaleToggleClick))
		};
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

	protected override void OnRefreshView()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SkinRewardActivityReward roleSkinConfig = GetRoleSkinConfig();
		IsRewarded = ActivityRoleSkinRewardController.Instance.GetSkinRewardData().CheckRewarded(roleSkinConfig.Id);
		RefreshReward();
		RefreshSex();
		RefreshDesc();
		RefreshBtn();
		RefreshRedDot();
	}

	protected override void OnStart()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		ActivityTitleTypeA? titleComponent = TitleComponent;
		object obj;
		Activity val;
		if (!localConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj = val.DescTheme;
		}
		titleComponent.SetSubTitleVisible(!StringUtils.IsEmpty((string)obj));
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
		object obj2;
		if (!localConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj2 = val.DescTheme;
		}
		if (!StringUtils.IsEmpty((string)obj2))
		{
			ActivityTitleTypeA? titleComponent2 = TitleComponent;
			val = localConfig.Value;
			titleComponent2.SetSubTitleByTextId(val.DescTheme);
		}
		DescriptionComponent.SetContentByText(ActivityBaseData.GetTitle());
		ActivityDescriptionTypeB? descriptionComponent = DescriptionComponent;
		object obj3;
		if (!localConfig.HasValue)
		{
			obj3 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj3 = val.Desc;
		}
		descriptionComponent.SetContentVisible(!StringUtils.IsEmpty((string)obj3));
		object obj4;
		if (!localConfig.HasValue)
		{
			obj4 = null;
		}
		else
		{
			val = localConfig.GetValueOrDefault();
			obj4 = val.Desc;
		}
		if (!StringUtils.IsEmpty((string)obj4))
		{
			ActivityDescriptionTypeB? descriptionComponent2 = DescriptionComponent;
			val = localConfig.Value;
			descriptionComponent2.SetContentByTextId(val.Desc);
		}
		FunctionalComponent.FunctionButton.SetFunction(OnGetSkinButtonClick);
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		IsFemale = playerGender == EPlayerGender.Female;
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
		OnRefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	private void RefreshReward()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		if (previewReward != null && previewReward.Count > 0)
		{
			RewardListComponent.RefreshItemLayout(previewReward);
		}
	}

	private void RefreshDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SkinRewardActivityReward roleSkinConfig = GetRoleSkinConfig();
		int itemId = (IsFemale ? roleSkinConfig.FemaleSkinId : roleSkinConfig.MaleSkinId);
		RoleSkinData? roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(itemId);
		string titleName = roleSkinData.GetTitleName();
		string subTitle = roleSkinData.GetSubTitle();
		LguiUtil.Instance.SetLocalTextNew(GetText(10), titleName);
		LguiUtil.Instance.SetLocalTextNew(GetText(11), subTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(12), titleName);
	}

	private void RefreshSex()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		GetItem(0).SetUIActive(!IsFemale);
		GetItem(1).SetUIActive(IsFemale);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!IsFemale);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(IsFemale);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(!IsFemale), false, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(5);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState((EToggleState)(IsFemale ? 1 : 0), false, false, false);
		}
	}

	private void RefreshRedDot()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		SkinRewardActivityReward roleSkinConfig = GetRoleSkinConfig();
		bool redDotVisible = (int)ActivityRoleSkinRewardController.Instance.GetSkinRewardData().GetSkinRewardState(roleSkinConfig.Id).GetValueOrDefault() == 1;
		FunctionalComponent.FunctionButton.SetRedDotVisible(redDotVisible);
	}

	private void RefreshBtn()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		SkinRewardActivityReward roleSkinConfig = GetRoleSkinConfig();
		bool flag = ActivityRoleSkinRewardController.Instance.GetSkinRewardData().CheckTransitionCondition(roleSkinConfig.Id);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(!flag);
		((UUISelectableComponent)GetButton(9)).SetSelfInteractive(!IsRewarded);
		string textStringId = (IsRewarded ? "RoverSkinEvent_Received" : "RoverSkinEvent_Receive");
		LguiUtil.Instance.SetLocalTextNew(GetText(13), textStringId);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), "RoverSkinEvent_Go");
	}

	public SkinRewardActivityReward GetRoleSkinConfig()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityRoleSkinRewardController.Instance.ActivityId;
		return ActivityRoleSkinRewardConfig.Instance.GetActivityConfig(activityId).Value;
	}

	public CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsRewarded
		};
	}

	private void OnSkinDetailButtonClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SkinRewardActivityReward roleSkinConfig = GetRoleSkinConfig();
		RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(roleSkinConfig.MaleSkinId);
		if (roleSkinData != null)
		{
			RoleSkinData roleSkinData2 = RoleSkinModel.Instance.GetRoleSkinData(roleSkinConfig.FemaleSkinId);
			if (roleSkinData2 != null)
			{
				SkinController.Instance.OpenBuyRoleSkinPreviewDetailViewByActivityRoleSkinData(new RoleSkinData[2] { roleSkinData, roleSkinData2 }, IsFemale);
			}
		}
	}

	private void OnGoTaskButtonClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Invalid comparison between Unknown and I4
			SkinRewardActivityReward roleSkinConfig = GetRoleSkinConfig();
			if (ActivityRoleSkinRewardController.Instance.GetSkinRewardData().CheckTransitionCondition(roleSkinConfig.Id))
			{
				if ((int)QuestNewModel.Instance.GetQuestState(roleSkinConfig.TargetQuestID) != 0)
				{
					foreach (int item in roleSkinConfig.PathQuestArrayIter())
					{
						if ((int)QuestNewModel.Instance.GetQuestState(item) == 2)
						{
							UiManager.Instance.OpenView(EUiViewName.QuestView, item);
						}
					}
					return;
				}
				ActivityController.Instance.OpenActivityById(roleSkinConfig.DirectTrainActivityId);
			}
		});
	}

	private void OnGetSkinButtonClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			SkinRewardActivityReward roleSkinConfig = GetRoleSkinConfig();
			SkinRewardRequest val = SkinRewardRequest.Create();
			val.RewardId = roleSkinConfig.Id;
			Net.Instance.Call((ERequestMessageId)21395, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				SkinRewardResponse val2 = (SkinRewardResponse)msg;
				if (val2 != null && (int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28305);
				}
			}), 0);
		});
	}

	private void OnMaleToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ViewSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			ViewSequencePlayer.PlayLevelSequenceByName("Switch");
			IsFemale = false;
			OnRefreshView();
		}
	}

	private void OnFemaleToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ViewSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			ViewSequencePlayer.PlayLevelSequenceByName("Switch");
			IsFemale = true;
			OnRefreshView();
		}
	}
}
