using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleBuyRolePreviewPanel : UiPanelBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_01be: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0176: Unknown result type (might be due to invalid IL or missing references)
				//IL_017b: Unknown result type (might be due to invalid IL or missing references)
				//IL_017f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0184: Unknown result type (might be due to invalid IL or missing references)
				//IL_0093: Unknown result type (might be due to invalid IL or missing references)
				//IL_0098: Unknown result type (might be due to invalid IL or missing references)
				//IL_0199: Unknown result type (might be due to invalid IL or missing references)
				//IL_019b: Unknown result type (might be due to invalid IL or missing references)
				//IL_016b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						List<UniTask> list = new List<UniTask>();
						List<bool> list2 = new List<bool>();
						for (int i = 0; i < obj.roleMaxStar; i++)
						{
							list2.Add(i < obj.roleCurStar);
						}
						list.Add(obj._003C_003E4__this.StarLayout.RefreshByDataAsync(list2));
						Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(obj.roleConfig.Id);
						if (rogueResBondRole.HasValue)
						{
							List<IRogueBattleRoleBondUpdateInfo> list3 = new List<IRogueBattleRoleBondUpdateInfo>();
							RogueResBondRole value = rogueResBondRole.Value;
							IEnumerator<int> enumerator = value.BondIdsIter().GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(current);
									RoleBondInfo roleBondPreviewDataById = RogueBattleModel.Instance.GetRoleBondPreviewDataById(current, obj.roleUpStar);
									RogueBattleRoleBondUpdateInfo item = new RogueBattleRoleBondUpdateInfo
									{
										OldRoleBondInfo = roleBondDataById,
										NewRoleBondInfo = roleBondPreviewDataById,
										AddStar = obj.roleUpStar
									};
									list3.Add(item);
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator?.Dispose();
								}
							}
							list3.Sort(RogueBattleDefine.SortRogueBattleRoleBondUpdateInfo);
							list.Add(obj._003C_003E4__this.FetterLayout.RefreshByDataAsync(list3));
						}
						UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val2, ref this);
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
					obj._003C_003E4__this.SetStarLayoutSelectOn(bOn: true);
					obj._003C_003E4__this.SetActive(visibility: true);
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

		public int roleCurStar;

		public int roleMaxStar;

		public RogueBattleBuyRolePreviewPanel _003C_003E4__this;

		public RoleInfo roleConfig;

		public int roleUpStar;

		[AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__0_003Ed))]
		internal UniTask _003CRefresh_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleBuyRolePreviewPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleBuyRolePreviewPanel rogueBattleBuyRolePreviewPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					rogueBattleBuyRolePreviewPanel.ElementItem = new RogueBattleTokenElement();
					list.Add(rogueBattleBuyRolePreviewPanel.ElementItem.CreateThenShowByActorAsync(((UActorComponent)rogueBattleBuyRolePreviewPanel.GetItem(0)).GetOwner()));
					rogueBattleBuyRolePreviewPanel.ConfirmButton = new RogueBattleShopButton();
					list.Add(rogueBattleBuyRolePreviewPanel.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)rogueBattleBuyRolePreviewPanel.GetItem(6)).GetOwner()));
					rogueBattleBuyRolePreviewPanel.StarLayout = new GenericLayout<RogueBattleBuyRoleStarItem, bool>((UUILayoutBase)(object)rogueBattleBuyRolePreviewPanel.GetHorizontalLayout(2), () => new RogueBattleBuyRoleStarItem());
					rogueBattleBuyRolePreviewPanel.FetterLayout = new GenericLayout<RogueBattleFetterLvUpItem, IRogueBattleRoleBondUpdateInfo>((UUILayoutBase)(object)rogueBattleBuyRolePreviewPanel.GetVerticalLayout(4), () => new RogueBattleFetterLvUpItem());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				rogueBattleBuyRolePreviewPanel.ConfirmButton.SetFunction(rogueBattleBuyRolePreviewPanel.OnBtnConfirm);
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

	public Action? BackBtnFunc;

	private GenericLayout<RogueBattleBuyRoleStarItem, bool>? StarLayout;

	private GenericLayout<RogueBattleFetterLvUpItem, IRogueBattleRoleBondUpdateInfo>? FetterLayout;

	private RogueResGainData? Data;

	private RogueBattleShopButton? ConfirmButton;

	private RogueBattleTokenElement? ElementItem;

	private readonly int IncId;

	public RogueBattleBuyRolePreviewPanel(int incId)
	{
		IncId = incId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnBtnBack)) };
	}

	private void OnBtnConfirm()
	{
		if (MapRogueModel.Instance.GetOpData(IncId) is MapRogueOpSelectView mapRogueOpSelectView)
		{
			RogueResRole rogueResRole = Data.RogueResRole;
			if (rogueResRole.CurPrice > InventoryModel.Instance.GetItemCountByConfigId(rogueResRole.ItemId))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RogueBattle_BuyItemNotEnough");
			}
			else
			{
				mapRogueOpSelectView.Select(rogueResRole.Index);
			}
		}
	}

	private void OnBtnBack()
	{
		BackBtnFunc?.Invoke();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(RogueResGainData data)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		Data = data;
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(data.RogueResRole.RoleIdOrTrialRoleId);
		if (roleDataById != null)
		{
			RogueResRole roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(data.RogueResRole.RoleIdOrTrialRoleId);
			CS_0024_003C_003E8__locals8.roleConfig = roleDataById.GetRoleConfig();
			CS_0024_003C_003E8__locals8.roleMaxStar = RogueBattleModel.Instance.MaxRoleStar;
			CS_0024_003C_003E8__locals8.roleUpStar = data.RogueResRole.Level;
			CS_0024_003C_003E8__locals8.roleCurStar = ((roleInfoById != null) ? roleInfoById.Level : 0) + CS_0024_003C_003E8__locals8.roleUpStar;
			ElementItem.Refresh(CS_0024_003C_003E8__locals8.roleConfig.ElementId, isSelected: false, 0);
			GetText(1).SetText(roleDataById.GetName(), true);
			int curPrice = data.RogueResRole.CurPrice;
			int itemId = data.RogueResRole.ItemId;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(data.RogueResRole.ItemId);
			ConfirmButton.SetCostItem(itemId);
			ConfirmButton.SetCostText(curPrice.ToString(), itemCountByConfigId < curPrice);
			UiAsyncTask task = new UiAsyncTask("RogueBattleBuyRolePreviewPanel.Refresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
		}
	}

	private void SetStarLayoutSelectOn(bool bOn)
	{
		if (Data != null)
		{
			RogueResRole? roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(Data.RogueResRole.RoleIdOrTrialRoleId);
			int maxRoleStar = RogueBattleModel.Instance.MaxRoleStar;
			int level = Data.RogueResRole.Level;
			int num = ((roleInfoById != null) ? roleInfoById.Level : 0);
			int num2 = Math.Min(num + level, maxRoleStar);
			for (int i = num; i < num2; i++)
			{
				StarLayout.GetLayoutItemByIndex(i)?.SetPreviewAnimOn(bOn);
			}
		}
	}
}
