using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerRankAvatarItem : GridProxyAbstract<RoleTowerRankAvatarData>
{
	private static class EChildType
	{
		public const int TogAvatar = 0;

		public const int TexRole = 1;

		public const int PnlCost = 2;

		public const int TxtNum = 3;

		public const int PnlUpArrow = 4;

		public const int PnlAvatar = 5;

		public const int PnlEmpty = 6;

		public const int PnlWarning = 7;

		public const int PnlEmptyRole = 8;

		public const int SprBuff = 9;

		public const int SprRoleTrial = 10;

		public const int PnlRedDot = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerRankAvatarItem _003C_003E4__this;

		public RoleTowerRankAvatarData data;

		public bool isSelected;

		public int gridIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerRankAvatarItem roleTowerRankAvatarItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					roleTowerRankAvatarItem.Refresh(data, isSelected, gridIndex);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__7>(ref val, ref this);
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

	private RoleTowerRankAvatarData? Data;

	private Action<int>? ClickCallback;

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTog)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(7);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUIItem? item5 = GetItem(8);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(10);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	public override void Refresh(RoleTowerRankAvatarData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		RefreshRoleIcon(data.MainRoleId);
		RefreshSelected(data.IsSelected);
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(ActivityRoleTowerController.Instance.Data?.HasNewRecordRedDot(data.LevelId) ?? false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__7))]
	public override UniTask RefreshAsync(RoleTowerRankAvatarData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.isSelected = isSelected;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshSelected(bool selected)
	{
		if (Data != null)
		{
			Data.IsSelected = selected;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}

	private void RefreshRoleIcon(int roleId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			if (!roleConfig.HasValue)
			{
				((UUIItem)texture).SetUIActive(false);
				Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.RankAvatarItem 角色配置缺失(TODO 校准头像数据源)", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			}
			else
			{
				((UUIItem)texture).SetUIActive(true);
				RoleInfo value = roleConfig.Value;
				SetRoleIcon(value.RoleHeadIconCircle, texture, roleId);
			}
		}
	}

	private void OnClickTog(EToggleState check)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)check == 1 && Data != null)
		{
			ClickCallback?.Invoke(Data.LevelId);
		}
	}
}
