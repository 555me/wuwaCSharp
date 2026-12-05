using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class AbyssDangoRolePanel : SolarSpeedRolePanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDescContent_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AbyssDangoRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AbyssDangoRolePanel abyssDangoRolePanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					abyssDangoRolePanel.DescContent = new AbyssDangoDescContent();
					val2 = abyssDangoRolePanel.DescContent.CreateThenShowByResourceIdAsync("UiItem_RaceResulInfo", abyssDangoRolePanel.GetItem(11));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDescContent_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0095;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0112;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0112:
					val.GetResult();
					abyssDangoRolePanel.LikeItem.GetRootItem().SetHierarchyIndex(0);
					abyssDangoRolePanel.PlayerTitleItem = new PlayerTitleItem();
					val2 = abyssDangoRolePanel.PlayerTitleItem.CreateThenShowByResourceIdAsync("UiItem_TitlesCom", abyssDangoRolePanel.GetItem(16));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDescContent_003Ed__4>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val.GetResult();
					abyssDangoRolePanel.LikeItem = new AbyssDangoLikeItem();
					val2 = abyssDangoRolePanel.LikeItem.CreateByActorAsync(((UActorComponent)abyssDangoRolePanel.GetItem(18)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDescContent_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0112;
				}
				val.GetResult();
				abyssDangoRolePanel.GetItem(16).SetUIActive(true);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AbyssDangoRolePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AbyssDangoRolePanel abyssDangoRolePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						((SolarSpeedRolePanelBase)abyssDangoRolePanel).OnBeforeStartAsync(),
						abyssDangoRolePanel.InitDescContent()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				abyssDangoRolePanel.GetItem(12).SetUIActive(false);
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

	private AbyssDangoDescContent DescContent;

	private AbyssDangoLikeItem LikeItem;

	private int? CurrentPlayerId;

	private PlayerTitleItem? PlayerTitleItem;

	[AsyncStateMachine(typeof(_003CInitDescContent_003Ed__4))]
	private UniTask InitDescContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDescContent_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDescContent_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnAbyssLikeChange, OnAbyssLikeChange);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssLikeChange, (Delegate)new Action<int>(OnAbyssLikeChange));
	}

	private void OnAbyssLikeChange(int playerId)
	{
		if (CurrentPlayerId == playerId)
		{
			int playerLikeCount = DangoAbyssModel.Instance.GetPlayerLikeCount(playerId);
			int? id = PlayerInfoModel.Instance.GetId();
			bool playerIfLikePlayer = DangoAbyssModel.Instance.GetPlayerIfLikePlayer(id.Value, playerId);
			LikeItem.Refresh(playerLikeCount, playerId, playerIfLikePlayer);
		}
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
		AddEventListener();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}

	private void RefreshAvatarTexture(IAbyssRolePanelData data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UiResource value = UiResourceConfig.Instance.GetResourceConfig(data.AvatarTexturePath).Value;
		string path = value.Path;
		SetTextureByPath(path, GetTexture(14));
	}

	private void RefreshLineTexture(IAbyssRolePanelData data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UiResource value = UiResourceConfig.Instance.GetResourceConfig(data.LineTexturePath).Value;
		string path = value.Path;
		SetTextureByPath(path, GetTexture(15));
	}

	private void RefreshPlayerTitle(IAbyssRolePanelData data)
	{
		if (data.PlayerTitle.HasValue && data.PlayerTitle > 0)
		{
			GetItem(16).SetUIActive(true);
		}
		PlayerTitleItem.Refresh(data.PlayerTitle, data.PlayerTitleStarLevel, data.Sex);
	}

	private void RefreshBgTexture(IAbyssRolePanelData data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UiResource value = UiResourceConfig.Instance.GetResourceConfig(data.BgTexturePath).Value;
		string path = value.Path;
		SetTextureByPath(path, GetTexture(1));
	}

	protected override void OnRefresh(ISolarSpeedRolePanelData baseData)
	{
		IAbyssRolePanelData abyssRolePanelData = (IAbyssRolePanelData)baseData;
		CurrentPlayerId = abyssRolePanelData.PlayerId;
		DescContent.Refresh(abyssRolePanelData);
		int? id = PlayerInfoModel.Instance.GetId();
		bool playerIfLikePlayer = DangoAbyssModel.Instance.GetPlayerIfLikePlayer(id.Value, abyssRolePanelData.PlayerId);
		LikeItem.Refresh(abyssRolePanelData.LikeCount, abyssRolePanelData.PlayerId, playerIfLikePlayer);
		LikeItem.RefreshLineState(!abyssRolePanelData.IsSelf);
		LikeItem.SetActive(visibility: true);
		RefreshPlayerTitle(abyssRolePanelData);
		RefreshAvatarTexture(abyssRolePanelData);
		RefreshLineTexture(abyssRolePanelData);
		RefreshBgTexture(abyssRolePanelData);
		SetFriendItemState(!abyssRolePanelData.IsSelf);
	}
}
