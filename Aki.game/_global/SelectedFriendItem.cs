using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SelectedFriendItem : GridProxyAbstract<int>
{
	private class EChildType
	{
		public const int SelectedButton = 0;

		public const int RoleTexture = 1;

		public const int NameText = 2;

		public const int RemarkText = 3;

		public const int OnlineText = 4;

		public const int LevelText = 5;

		public const int ShieldItem = 6;

		public const int PlayerTitleItem = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SelectedFriendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SelectedFriendItem selectedFriendItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					selectedFriendItem.TitleItem = new PlayerTitleItem();
					UniTask val = selectedFriendItem.TitleItem.CreateThenShowByActorAsync(((UActorComponent)selectedFriendItem.GetItem(7)).GetOwner());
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

	private FriendData? FriendData;

	private PlayerTitleItem? TitleItem;

	private Action<int>? OnClickedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickSelectedButton));
		BtnBindInfo = list2;
	}

	public void BindOnClicked(Action<int> onClickedCallback)
	{
		OnClickedCallback = onClickedCallback;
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

	protected override void OnBeforeDestroy()
	{
		OnClickedCallback = null;
		TitleItem?.Destroy();
	}

	public override void Refresh(int playerId, bool isSelected, int gridIndex)
	{
		FriendData = FriendModel.Instance.GetFriendById(playerId);
		if (FriendData != null)
		{
			RefreshRoleTexture();
			RefreshName();
			RefreshLevel();
			RefreshOnlineState();
			RefreshShieldState();
			RefreshPlayerTitle();
		}
	}

	private void RefreshRoleTexture()
	{
		int playerHeadPhoto = FriendData.PlayerHeadPhoto;
		UUITexture texture = GetTexture(1);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(playerHeadPhoto, needLog: false);
		if (playerHeadData != null)
		{
			SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), texture);
		}
	}

	private void RefreshName()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(2);
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		if (!string.IsNullOrEmpty(FriendData.FriendRemark))
		{
			text.SetText(FriendData.FriendRemark, true);
			if (text != null)
			{
				((UUIItem)text).SetColor(ChatDefine.playerMarkNameColor);
			}
		}
		else
		{
			text.SetText(FriendData.PlayerName, true);
			if (text != null)
			{
				((UUIItem)text).SetColor(ChatDefine.playerRealNameColor);
			}
		}
	}

	private void RefreshLevel()
	{
		int playerLevel = FriendData.PlayerLevel;
		UUIText text = GetText(5);
		LguiUtil.Instance.SetLocalText(text, "LevelShow", new _003C_003Ez__ReadOnlySingleElementList<object>(playerLevel));
	}

	private void RefreshOnlineState()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		bool playerIsOnline = FriendData.PlayerIsOnline;
		UUIText text = GetText(4);
		FColor color = FColor.FromHex(playerIsOnline ? "00D67E" : "D64600");
		((UUIItem)text).SetColor(color);
		if (playerIsOnline)
		{
			LguiUtil.Instance.SetLocalText(text, "FriendOnline");
			return;
		}
		if (FriendData.PlayerLastOfflineTime == 0L)
		{
			text.SetText("", true);
			return;
		}
		int offlineDay = FriendData.GetOfflineDay();
		string offlineTimeString = FriendController.Instance.GetOfflineTimeString(offlineDay);
		LguiUtil.Instance.SetLocalText(text, offlineTimeString, new _003C_003Ez__ReadOnlySingleElementList<object>(offlineDay));
	}

	private void RefreshShieldState()
	{
		GetItem(6).SetUIActive(false);
	}

	private void RefreshPlayerTitle()
	{
		TitleItem?.Refresh(FriendData.PlayerTitleId, FriendData.PlayerTitleStarLevel, FriendData.PlayerSex);
	}

	private void OnClickSelectedButton()
	{
		OnClickedCallback?.Invoke(FriendData.PlayerId);
	}
}
