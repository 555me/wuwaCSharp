using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BeginnerCarnivalSubView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BeginnerCarnivalSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BeginnerCarnivalSubView beginnerCarnivalSubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				switch (num)
				{
				default:
				{
					UUIItem item = beginnerCarnivalSubView.GetItem(3);
					beginnerCarnivalSubView.BottomComponent = new ActivityFunctionalTypeA(beginnerCarnivalSubView.BeginnerCarnivalData);
					val2 = beginnerCarnivalSubView.BottomComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_013f:
					val.GetResult();
					item2 = beginnerCarnivalSubView.GetItem(2);
					beginnerCarnivalSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = beginnerCarnivalSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
					IL_00a1:
					val.GetResult();
					beginnerCarnivalSubView.BottomComponent.FunctionButton.SetFunction(beginnerCarnivalSubView.OnClickTaskBtn);
					item3 = beginnerCarnivalSubView.GetItem(0);
					beginnerCarnivalSubView.TitleComponent = new ActivityTitleTypeA();
					val2 = beginnerCarnivalSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_013f;
				}
				val.GetResult();
				beginnerCarnivalSubView.RewardListComponent.InitGridLayout(beginnerCarnivalSubView.RewardListComponent.InitCommonGridItem);
				List<TItem> previewReward = beginnerCarnivalSubView.ActivityBaseData.GetPreviewReward();
				beginnerCarnivalSubView.RewardListComponent.RefreshItemLayout(previewReward);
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

	private const int ROLE_TAB_INDEX = 5;

	private const int CARNIVAL_SHOP_TAB_ID = 5;

	private BeginnerCarnivalData? BeginnerCarnivalData;

	private ActivityFunctionalTypeA? BottomComponent;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(9, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(14, typeof(UUIItem)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickSelectRoleBtn)),
			(12, new Action(OnClickGachaBtn)),
			(10, new Action(OnClickShopBtn))
		};
	}

	protected override void OnSetData()
	{
		BeginnerCarnivalData = ActivityBaseData as BeginnerCarnivalData;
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

	protected override void OnStart()
	{
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		GetItem(15).SetUIActive(playerGender == EPlayerGender.Male);
		GetItem(16).SetUIActive(playerGender == EPlayerGender.Female);
		RefreshDesc();
	}

	private void RefreshDesc()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		value = localConfig.Value;
		string desc = value.Desc;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), desc);
	}

	private void RefreshTitle()
	{
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	protected override void OnRefreshView()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		RefreshTitle();
		BeginnerCarnivalData beginnerCarnivalData = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		ActivityTask taskDataById = beginnerCarnivalData.GetTaskDataById(beginnerCarnivalData.GetRoleTaskId);
		if (taskDataById == null)
		{
			return;
		}
		bool uIActive = (int)taskDataById.Status == 2;
		GetItem(7).SetUIActive(uIActive);
		((UUIItem)GetTexture(6)).SetUIActive(uIActive);
		int choseRoleId = beginnerCarnivalData.ChoseRoleId;
		bool flag = choseRoleId > 0;
		GetItem(8).SetUIActive(!flag);
		((UUIItem)GetTexture(5)).SetUIActive(flag);
		if (flag)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(choseRoleId);
			RoleInfo value = roleConfig.Value;
			SetTextureByPath(value.RoleHeadIcon, GetTexture(5));
			value = roleConfig.Value;
			SetTextureByPath(value.RoleHeadIcon, GetTexture(6));
		}
		Nullable newbieCarnivalParam = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalParam(BeginnerCarnivalController.Instance.ActivityId);
		UUIText? text = GetText(9);
		string text2 = beginnerCarnivalData.GetCurrentItemCount().ToString();
		int? num;
		if (!newbieCarnivalParam.HasValue)
		{
			num = null;
		}
		else
		{
			NewbieCarnivalParam valueOrDefault = newbieCarnivalParam.GetValueOrDefault();
			num = valueOrDefault.AllCount;
		}
		int? num2 = num;
		text.SetText("<color=#f5cf47>" + text2 + "</color>/" + num2, true);
		GetItem(14).SetUIActive(beginnerCarnivalData.GetRoleGetTaskTabRedDotShow(5));
		if (FunctionModel.Instance.IsOpen(10009))
		{
			ProtoGachaInfo gachaInfo = GachaModel.Instance.GetGachaInfo(beginnerCarnivalData.GachaId[0]);
			ProtoGachaInfo gachaInfo2 = GachaModel.Instance.GetGachaInfo(beginnerCarnivalData.GachaId[1]);
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(gachaInfo != null || gachaInfo2 != null);
		}
		else
		{
			((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		}
		bool flag2 = false;
		foreach (PayShopGoods payShopTabDatum in PayShopModel.Instance.GetPayShopTabData(PayShopDefine.EPayShopTabType.GiftBag, 5))
		{
			IRemainingData remainingData = payShopTabDatum.GetRemainingData();
			if (remainingData != null && remainingData.Count > 0)
			{
				flag2 = true;
				break;
			}
		}
		bool flag3 = FunctionModel.Instance.IsOpen(10010);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(flag2 & flag3);
		GetItem(11).SetUIActive(!beginnerCarnivalData.GetHaveShopEnter());
		GetItem(13).SetUIActive(!beginnerCarnivalData.GetHaveGachaEnter());
		BottomComponent?.SetFunctionRedDotVisible(beginnerCarnivalData.GetAnyTaskRedDotShow());
	}

	private void OnClickTaskBtn()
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
				UiManager.Instance.OpenView(EUiViewName.BeginnerCarnivalMainView);
			}
		});
	}

	private void OnClickSelectRoleBtn()
	{
		if (!ActivityBaseData.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.BeginnerCarnivalRoleTaskView);
		}
	}

	private void OnClickShopBtn()
	{
		if (!ActivityBaseData.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
		}
		else
		{
			BeginnerCarnivalData beginnerCarnivalData = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
			PayShopController.Instance.OpenPayShopViewWithTab(PayShopDefine.EPayShopTabType.GiftBag, 5);
			beginnerCarnivalData.SetShopEnter();
		}
	}

	private void OnClickGachaBtn()
	{
		if (!ActivityBaseData.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			return;
		}
		BeginnerCarnivalData beginnerCarnivalData = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		ProtoGachaInfo gachaInfo = GachaModel.Instance.GetGachaInfo(beginnerCarnivalData.GachaId[0]);
		ProtoGachaInfo gachaInfo2 = GachaModel.Instance.GetGachaInfo(beginnerCarnivalData.GachaId[1]);
		if (gachaInfo != null || gachaInfo2 != null)
		{
			GachaController.Instance.OpenGachaView((gachaInfo != null) ? beginnerCarnivalData.GachaId[0] : beginnerCarnivalData.GachaId[1]);
		}
		else
		{
			GachaController.Instance.OpenGachaView();
		}
		beginnerCarnivalData.SetGachaEnter();
	}
}
