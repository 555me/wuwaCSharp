using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FormationOnlineItem : UiPanelBase
{
	private enum EFormationOnlineItem
	{
		NetWeakItem,
		PanelDisconnect,
		OnlineNumberTexture,
		NameText,
		ThirdPartyTexture,
		PcItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshThirdPartyItemAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string thirdPartyAccountId;

		public FormationOnlineItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationOnlineItem formationOnlineItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				if (KuroSdkController.Instance.NeedShowThirdPartyId())
				{
					bool uIActive = thirdPartyAccountId != "";
					UUITexture? texture = formationOnlineItem.GetTexture(4);
					if (texture != null)
					{
						((UUIItem)texture).SetUIActive(uIActive);
					}
					string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Small);
					formationOnlineItem.SetTextureByPath(thirdPartyLogoTexturePath, formationOnlineItem.GetTexture(4));
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshThirdPartyItemAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				UUITexture? texture2 = formationOnlineItem.GetTexture(4);
				if (texture2 != null)
				{
					((UUIItem)texture2).SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00bf:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetNameTextAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string name;

		public FormationOnlineItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationOnlineItem formationOnlineItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					string text = name;
					UUIText text2 = formationOnlineItem.GetText(3);
					if (string.IsNullOrEmpty(text))
					{
						((UUIItem)text2).SetUIActive(false);
					}
					else
					{
						((UUIItem)text2).SetUIActive(true);
						text2.SetText(text, true);
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetNameTextAsync_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	private string? NameHandle;

	private int? OnlineNumberHandle;

	private string? CurrentThirdPartyAccountId;

	private bool IsGrayByOtherControl;

	private bool IsWeak;

	private bool IsDisconnect;

	private LevelSequencePlayer? DisconnectSequencePlayer;

	public FormationOnlineItem(UUIItem rootUiItem)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_FigthRoleHeadOnline", rootUiItem));
	}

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
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DisconnectSequencePlayer = new LevelSequencePlayer(GetItem(1));
		ClearAllHandle();
	}

	protected override void OnBeforeDestroy()
	{
		DisconnectSequencePlayer.Clear();
		DisconnectSequencePlayer = null;
	}

	public void SetNameText(string name)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (InAsyncLoading())
		{
			NameHandle = name;
			return;
		}
		NameHandle = name;
		UniTaskExtensions.Forget(SetNameTextAsync(name));
	}

	[AsyncStateMachine(typeof(_003CSetNameTextAsync_003Ed__13))]
	private UniTask SetNameTextAsync(string name)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetNameTextAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.name = name;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetNameTextAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetOnlineNumber(int onlineNumber)
	{
		if (InAsyncLoading())
		{
			OnlineNumberHandle = onlineNumber;
			return;
		}
		UUITexture texture = GetTexture(2);
		if (onlineNumber < 0)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"FormationOnline{onlineNumber}PIcon");
		SetTextureByPath(resourcePath, texture);
	}

	public void SetIsGrayByOtherControl(bool isGray)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (InAsyncLoading())
		{
			IsGrayByOtherControl = isGray;
			return;
		}
		UUITexture texture = GetTexture(2);
		bool flag = isGray;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		UUIText text = GetText(3);
		bool flag2 = isGray;
		val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
	}

	public void SetNetWeak(bool isWeak)
	{
		if (InAsyncLoading())
		{
			IsWeak = isWeak;
		}
		else
		{
			GetItem(0).SetUIActive(isWeak);
		}
	}

	public void RefreshThirdPartyItem(string thirdPartyAccountId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (InAsyncLoading())
		{
			CurrentThirdPartyAccountId = thirdPartyAccountId;
			return;
		}
		CurrentThirdPartyAccountId = thirdPartyAccountId;
		UniTaskExtensions.Forget(RefreshThirdPartyItemAsync(thirdPartyAccountId));
		RefreshPcItem(thirdPartyAccountId);
		if (NameHandle != null)
		{
			UniTaskExtensions.Forget(SetNameTextAsync(NameHandle));
		}
	}

	private void RefreshPcItem(string thirdPartyAccountId)
	{
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = thirdPartyAccountId != string.Empty;
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(!flag);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshThirdPartyItemAsync_003Ed__19))]
	private UniTask RefreshThirdPartyItemAsync(string thirdPartyAccountId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshThirdPartyItemAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.thirdPartyAccountId = thirdPartyAccountId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshThirdPartyItemAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetNetDisconnect(bool isDisconnect)
	{
		if (InAsyncLoading())
		{
			IsDisconnect = isDisconnect;
		}
		else
		{
			SetDisconnectStatus(isDisconnect);
		}
	}

	private void SetDisconnectStatus(bool isDisconnect)
	{
		GetItem(1).SetUIActive(isDisconnect);
		DisconnectSequencePlayer.StopCurrentSequence();
		if (isDisconnect)
		{
			DisconnectSequencePlayer.PlayLevelSequenceByName("AutoLoop");
		}
	}

	private void ClearAllHandle()
	{
		if (NameHandle != null)
		{
			SetNameText(NameHandle);
			NameHandle = null;
		}
		if (OnlineNumberHandle.HasValue)
		{
			SetOnlineNumber(OnlineNumberHandle.Value);
			OnlineNumberHandle = null;
		}
		if (CurrentThirdPartyAccountId != null)
		{
			RefreshThirdPartyItem(CurrentThirdPartyAccountId);
			CurrentThirdPartyAccountId = null;
		}
		GetItem(0).SetUIActive(IsWeak);
		SetDisconnectStatus(IsDisconnect);
		SetIsGrayByOtherControl(IsGrayByOtherControl);
	}
}
