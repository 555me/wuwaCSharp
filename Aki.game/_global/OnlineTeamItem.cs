using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class OnlineTeamItem : GridProxyAbstract<OnlineTeamData>
{
	private enum EOnlineTeamItem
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnlineTeamItem _003C_003E4__this;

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
			OnlineTeamItem onlineTeamItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					onlineTeamItem.TitleItem = new PlayerTitleItem();
					UniTask val = onlineTeamItem.TitleItem.CreateThenShowByActorAsync(((UActorComponent)onlineTeamItem.GetItem(26)).GetOwner());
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

	private OnlineTeamData? OnlineTeamData;

	private bool IsApplyFriend;

	private PlayerTitleItem? TitleItem;

	protected override void OnRegisterComponent()
	{
		int num = 19;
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
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUISprite));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUIItem));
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
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnClickOperationBtn));
		num++;
		span2[num] = (16, new Action(OnClickKickOutBtn));
		num++;
		span2[num] = (22, new Action(OnClickItemBtn));
		num++;
		span2[num] = (15, new Action(OnClickExitBtn));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		GetItem(18).SetUIActive(false);
		GetItem(13).SetUIActive(true);
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<int, ENetPingState>(EEventName.OnRefreshPlayerPing, OnRefreshPlayerPing);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshPlayerPing, (Delegate)new Action<int, ENetPingState>(OnRefreshPlayerPing));
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
		TitleItem?.Destroy();
		TitleItem = null;
	}

	public override void Refresh(OnlineTeamData data, bool isSelected, int gridIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(22)).RootUIComp.Get().SetRaycastTarget(data.PlayerId != FunctionModel.Instance.PlayerId);
		OnlineTeamData = data;
		bool uIActive = false;
		bool uIActive2 = false;
		bool uIActive3 = false;
		bool uIActive4 = false;
		if (data.IsSelf)
		{
			uIActive3 = true;
		}
		else if (!FriendModel.Instance.IsMyFriend(data.PlayerId))
		{
			uIActive = OnlineModel.Instance.GetIsMyTeam();
			uIActive2 = true;
		}
		else if (IsApplyFriend)
		{
			uIActive = OnlineModel.Instance.GetIsMyTeam();
		}
		else
		{
			uIActive = OnlineModel.Instance.GetIsMyTeam();
			uIActive4 = true;
		}
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(14)).RootUIComp.Get().SetUIActive(uIActive2);
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(uIActive3);
		((UUIItem)GetText(1)).SetUIActive(uIActive4);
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
				text.SetText(data.GetRawName(), true);
			}
		}
		else
		{
			text.SetText(data.GetRawName(), true);
		}
		GetText(2).SetText($"Lv.{data.Level}", true);
		UUIText text3 = GetText(7);
		if (data.Signature == null || data.Signature == "")
		{
			LguiUtil.Instance.SetLocalText(text3, "DefaultSign");
			GetItem(20).SetUIActive(true);
		}
		else
		{
			text3.SetText(data.Signature, true);
			GetItem(20).SetUIActive(true);
		}
		string text4 = null;
		text4 = ((data.PlayerId != CreatureModel.Instance.GetPlayerId()) ? "SP_Online{0}PIcon" : "SP_Online{0}PIcon_Self");
		UUISprite sprite = GetSprite(17);
		string resourceId = StringUtils.Format(text4, new string[1] { OnlineTeamData.PlayerNumber.ToString() });
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (string.IsNullOrEmpty(resourcePath))
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
		RefreshPlayerPingItem(data.PingState);
		int curCard = data.PlayerDetails.CurCard;
		if (curCard > 0)
		{
			Nullable config = ConfigBackgroundCardById.GetConfig(curCard, true);
			BackgroundCard value = config.Value;
			SetTextureByPath(value.LongCardPath, GetTexture(21));
		}
		RefreshPlayStationItem(data.GetOnlineName());
		RefreshPcItem(data.GetOnlineName());
		TitleItem?.Refresh(data.PlayerTitleId, data.PlayerTitleStarLevel, data.Sex);
	}

	private void RefreshPcItem(string? onlineName)
	{
		if (KuroSdkController.Instance?.NeedShowThirdPartyId() == true)
		{
			if (onlineName != null && onlineName != "")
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

	private void RefreshPlayStationItem(string? onlineName)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance?.NeedShowThirdPartyId() == true)
		{
			bool flag = onlineName != "" && onlineName != null;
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
				string text2 = onlineName ?? "";
				UUIText? text3 = GetText(24);
				if (text3 != null)
				{
					text3.SetText(text2, true);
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

	private void OnClickOperationBtn()
	{
		FriendController.Instance.RequestFriendApplyAddSend(OnlineTeamData.PlayerId, (FriendApplyWay)1);
		IsApplyFriend = true;
	}

	private void OnClickExitBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = ((!OnlineModel.Instance.GetIsMyTeam()) ? new ConfirmBoxDataNew(EConfirmBoxConfigId.QuitOnlineWorld) : new ConfirmBoxDataNew(EConfirmBoxConfigId.QuitOnlineWorldAndReduceTeam));
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			OnlineController.Instance.LeaveWorldTeamRequest(OnlineTeamData.PlayerId);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickKickOutBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.KnockPlayerOnlineWorld);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			OnlineController.Instance.KickWorldTeamRequest(OnlineTeamData.PlayerId);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickItemBtn()
	{
		OnlineModel.Instance.CachePlayerData = OnlineTeamData;
		UiManager.Instance.OpenView(EUiViewName.OnlineProcessView);
	}

	private void OnRefreshPlayerPing(int playerId, ENetPingState ping)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (OnlineTeamData.PlayerId == playerId)
		{
			RefreshPlayerPingItem(ping);
		}
	}

	private void RefreshPlayerPingItem(ENetPingState ping)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		UUISprite sprite = GetSprite(19);
		((UUIItem)sprite).SetUIActive(true);
		if ((int)ping == 0)
		{
			string path = UiResourceConfig.Instance?.GetResourcePath("SP_SignalUnknown");
			SetSpriteByPath(path, sprite, setSize: false);
		}
		else if ((int)ping == 1)
		{
			string path2 = UiResourceConfig.Instance?.GetResourcePath("SP_SignalGreat");
			SetSpriteByPath(path2, sprite, setSize: false);
		}
		else if ((int)ping == 2)
		{
			string path3 = UiResourceConfig.Instance?.GetResourcePath("SP_SignalGood");
			SetSpriteByPath(path3, sprite, setSize: false);
		}
		else if ((int)ping == 3)
		{
			string path4 = UiResourceConfig.Instance?.GetResourcePath("SP_SignalPoor");
			SetSpriteByPath(path4, sprite, setSize: false);
		}
	}
}
