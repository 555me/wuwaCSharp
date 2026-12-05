using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class OnlineHallItem : GridProxyAbstract<OnlineHallData>
{
	private enum EOnlineHallItem
	{
		PlayerName,
		TipText,
		Level,
		RoleHead,
		ApplyEnterBtn,
		PlayerCount2,
		PlayerCount3,
		Sign,
		ApplyEnterBtnInteraction,
		ApplyEnterBtnText,
		ApplyCountDown,
		ApplyCountDownText,
		TeamCount,
		TeamItem,
		OperationBtn,
		ExitBtn,
		KickOutBtn,
		PlayerSprite,
		HallItem,
		NetStateSprite,
		SignTeamItem,
		PlayerTextureBg,
		BtnPlayerHead,
		ThirdPartyTexture,
		ThirdPartyText,
		PcItem,
		PlayerTitleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnlineHallItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OnlineHallItem onlineHallItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					onlineHallItem.TitleItem = new PlayerTitleItem();
					UniTask val = onlineHallItem.TitleItem.CreateThenShowByActorAsync(((UActorComponent)onlineHallItem.GetItem(26)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private const int TICK_INTERVAL_TIME = 100;

	private OnlineHallData? OnlineHallData;

	private EUiViewName? BelongView;

	private UUIText? CountDown;

	private TimerHandle? CountDownTimer;

	private PlayerTitleItem? TitleItem;

	public OnlineHallItem(EUiViewName belongView)
	{
		BelongView = belongView;
	}

	protected override void OnRegisterComponent()
	{
		int num = 26;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIInteractionGroup));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUISprite));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUITexture));
		num2++;
		span[num2] = (24, typeof(UUIText));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickApplyEnterBtn));
		num++;
		span2[num] = (22, new Action(OnClickItemBtn));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(1)).SetUIActive(false);
		((UUIItem)GetSprite(19)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(false);
		GetItem(18).SetUIActive(true);
		CountDown = GetText(11);
	}

	protected override void OnBeforeDestroy()
	{
		OnlineHallData = null;
		BelongView = null;
		if (CountDownTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CountDownTimer);
		}
		CountDownTimer = null;
		TitleItem?.Destroy();
	}

	private void UpdateCountDown(float _)
	{
		if (OnlineHallData == null)
		{
			if (CountDownTimer != null)
			{
				TimerSystem.GameplayTimeInstance.Remove(CountDownTimer);
			}
			CountDownTimer = null;
			return;
		}
		if (OnlineHallData.ApplyTimeLeftTime > 0.0)
		{
			CountDown.SetText(TimeUtil.Instance.GetCoolDown(OnlineHallData.ApplyTimeLeftTime), true);
			return;
		}
		ShowApplyBtn(show: true);
		if (CountDownTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CountDownTimer);
		}
		CountDownTimer = null;
	}

	public override void Refresh(OnlineHallData data, bool isSelected, int gridIndex)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		OnlineHallData = data;
		if (OnlineHallData.ApplyTimeLeftTime > 0.0)
		{
			ShowApplyBtn(show: false);
			CountDownTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)UpdateCountDown, 100f, 1f, (Stat)null, (string)null, true);
		}
		else
		{
			ShowApplyBtn(show: true);
		}
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(data.HeadId, needLog: false);
		if (playerHeadData != null)
		{
			SetTextureByPath(playerHeadData.GetRoleHeadIconCircle(), GetTexture(3));
		}
		bool flag = FriendModel.Instance.IsMyFriend(data.PlayerId);
		UUIText text = GetText(0);
		if (flag)
		{
			string text2 = FriendModel.Instance.GetFriendById(data.PlayerId)?.FriendRemark;
			if (text2 != null && text2 != "")
			{
				LguiUtil.Instance.SetLocalText(text, "NameMark", new _003C_003Ez__ReadOnlySingleElementList<object>(text2));
			}
			else
			{
				text.SetText(data.Name, true);
			}
		}
		else
		{
			text.SetText(data.Name, true);
		}
		TitleItem?.Refresh(data.PlayerTitleId, data.PlayerTitleStarLevel, data.Sex);
		GetText(2).SetText($"Lv.{data.Level}", true);
		UUIText text3 = GetText(7);
		if (data.Signature == null || data.Signature == "")
		{
			GetItem(20).SetUIActive(false);
		}
		else
		{
			text3.SetText(data.Signature, true);
			GetItem(20).SetUIActive(true);
		}
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(6);
		switch ((EPlayerCount)data.PlayerCount)
		{
		case EPlayerCount.TwoPlayer:
			item.SetUIActive(true);
			item2.SetUIActive(false);
			break;
		case EPlayerCount.ThreePlayer:
			item.SetUIActive(true);
			item2.SetUIActive(true);
			break;
		default:
			item.SetUIActive(false);
			item2.SetUIActive(false);
			break;
		}
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		int enterDiff = OnlineModel.Instance.EnterDiff;
		UUIInteractionGroup interactionGroup = GetInteractionGroup(8);
		UUIText text4 = GetText(9);
		if (data.WorldLevel > originWorldLevel + enterDiff)
		{
			interactionGroup.SetInteractable(false);
			int num = data.WorldLevel - enterDiff;
			LguiUtil.Instance.SetLocalText(text4, "ApplyBtnDisable", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		}
		else
		{
			LguiUtil.Instance.SetLocalText(text4, "ApplyBtnEnable");
			interactionGroup.SetInteractable(true);
		}
		int playerCard = data.PlayerCard;
		if (playerCard > 0)
		{
			Nullable config = ConfigBackgroundCardById.GetConfig(playerCard, true);
			BackgroundCard value = config.Value;
			SetTextureByPath(value.LongCardPath, GetTexture(21));
		}
		RefreshThirdPartyItem(data);
		RefreshPcItem(data);
	}

	private void ShowApplyBtn(bool show)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(show);
		GetItem(12).SetUIActive(show);
		GetItem(10).SetUIActive(!show);
	}

	private void OnClickApplyEnterBtn()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		if (BelongView == EUiViewName.OnlineWorldHallView)
		{
			OnlineController.Instance.ApplyJoinWorldRequest(OnlineHallData.PlayerId, (WorldEnterWay)((OnlineModel.Instance.ShowFriend || OnlineModel.Instance.HallViewIsShowSearching) ? 1 : 0));
		}
		else
		{
			OnlineController.Instance.ApplyJoinWorldRequest(OnlineHallData.PlayerId, (WorldEnterWay)1);
		}
		OnlineHallData.SetApplyTime(TimeUtil.Instance.GetServerTime() + (double)OnlineModel.Instance.ApplyCd);
		ShowApplyBtn(show: false);
		CountDown.SetText(TimeUtil.Instance.GetCoolDown(OnlineHallData.ApplyTimeLeftTime), true);
		CountDownTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)UpdateCountDown, 100f, 1f, (Stat)null, (string)null, true);
	}

	private void OnClickItemBtn()
	{
		OnlineModel.Instance.CachePlayerData = OnlineHallData;
		int playerId = OnlineHallData.PlayerId;
		FriendController.Instance.RequestPlayerCurrentDeactivationState(playerId, (bool deactivation) =>
		{
			if (deactivation)
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("PlayerDeleteSelf", (string)null);
				GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new _003C_003Ez__ReadOnlySingleElementList<object>(localTextNew));
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.OnlineProcessView);
			}
		});
	}

	private void RefreshThirdPartyItem(OnlineHallData data)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance?.NeedShowThirdPartyId() == true)
		{
			bool flag = (Info.Instance.IsPs5Platform() ? data.PlayerDetails.PsnUserId : data.PlayerDetails.XboxUserId) != "";
			UUITexture? texture = GetTexture(23);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag);
			}
			UUIText? text = GetText(24);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(flag);
			}
			if (flag)
			{
				string text2 = (Info.Instance.IsPs5Platform() ? data.PlayerDetails.PsnOnlineId : data.PlayerDetails.XboxOnlineId);
				UUIText? text3 = GetText(24);
				if (text3 != null)
				{
					text3.SetText(text2 ?? "", true);
				}
			}
			string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Medium);
			SetTextureByPath(thirdPartyLogoTexturePath, GetTexture(23));
			string thirdPartyTextColor = UiResourceConfig.Instance.GetThirdPartyTextColor(EConsoleColorSet.Set1);
			UUIText? text4 = GetText(24);
			if (text4 != null)
			{
				((UUIItem)text4).SetColor(FColor.FromHex(thirdPartyTextColor));
			}
		}
		else
		{
			UUITexture? texture2 = GetTexture(23);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUIText? text5 = GetText(24);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(false);
			}
		}
	}

	private void RefreshPcItem(OnlineHallData data)
	{
		if (KuroSdkController.Instance?.NeedShowThirdPartyId() == true)
		{
			if ((Info.Instance.IsPs5Platform() ? data.PlayerDetails.PsnUserId : data.PlayerDetails.XboxUserId) != "")
			{
				UUIItem? item = GetItem(25);
				if (item != null)
				{
					item.SetUIActive(false);
				}
			}
			else
			{
				UUIItem? item2 = GetItem(25);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
			}
		}
		else
		{
			UUIItem? item3 = GetItem(25);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}
}
