using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RogueBattleBuyRoleItem : UiPanelBase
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
				//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_016d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0178: Unknown result type (might be due to invalid IL or missing references)
				//IL_017d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0181: Unknown result type (might be due to invalid IL or missing references)
				//IL_0186: Unknown result type (might be due to invalid IL or missing references)
				//IL_019b: Unknown result type (might be due to invalid IL or missing references)
				//IL_019d: Unknown result type (might be due to invalid IL or missing references)
				//IL_011d: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						List<UniTask> list = new List<UniTask>();
						Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(obj.roleConfig.Id);
						if (rogueResBondRole.HasValue)
						{
							List<RogueBattleRoleBondUpdateInfo> list2 = new List<RogueBattleRoleBondUpdateInfo>();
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
									list2.Add(item);
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator?.Dispose();
								}
							}
							list2.Sort(RogueBattleDefine.SortRogueBattleRoleBondUpdateInfo);
							list.Add(obj._003C_003E4__this.FetterLayout.RefreshByDataAsync(list2));
						}
						List<bool> list3 = new List<bool>();
						for (int i = 0; i < obj.roleMaxStar; i++)
						{
							list3.Add(i < obj.roleCurStar);
						}
						list.Add(obj._003C_003E4__this.StarLayout.RefreshByDataAsync(list3));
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
					obj._003C_003E4__this.SetStarLayoutSelectOn(obj.isSelected);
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

		public RoleInfo roleConfig;

		public int roleUpStar;

		public RogueBattleBuyRoleItem _003C_003E4__this;

		public int roleCurStar;

		public int roleMaxStar;

		public bool isSelected;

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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleBuyRoleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleBuyRoleItem rogueBattleBuyRoleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueBattleBuyRoleItem.ElementItem = new RogueBattleTokenElement();
					UniTask val = rogueBattleBuyRoleItem.ElementItem.CreateThenShowByActorAsync(((UActorComponent)rogueBattleBuyRoleItem.GetItem(14)).GetOwner());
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
				rogueBattleBuyRoleItem.FetterLayout = new GenericLayout<RogueBattleFetterIconItem, RogueBattleRoleBondUpdateInfo>((UUILayoutBase)(object)rogueBattleBuyRoleItem.GetVerticalLayout(3), () => new RogueBattleFetterIconItem());
				rogueBattleBuyRoleItem.StarLayout = new GenericLayout<RogueBattleStarItem, bool>((UUILayoutBase)(object)rogueBattleBuyRoleItem.GetHorizontalLayout(5), () => new RogueBattleStarItem());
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private RogueResGainData? Data;

	private int GridIndex = -1;

	private RogueBattleTokenElement? ElementItem;

	private GenericLayout<RogueBattleFetterIconItem, RogueBattleRoleBondUpdateInfo>? FetterLayout;

	private GenericLayout<RogueBattleStarItem, bool>? StarLayout;

	public Action<int, RogueResGainData>? OnSelectCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggleSelf)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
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

	private bool OnCanExecuteChange()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		EToggleState toggleState = GetExtendToggle(0).GetToggleState();
		RogueResGainData? data = Data;
		if (data != null && data.RogueResRole.IsSell && (int)toggleState == 0)
		{
			return false;
		}
		return true;
	}

	private void OnClickToggleSelf(EToggleState state)
	{
		if (Data != null)
		{
			OnSelectCallback?.Invoke(GridIndex, Data);
		}
	}

	public void Refresh(RogueResGainData? data, bool isSelected, int gridIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.isSelected = isSelected;
		GridIndex = gridIndex;
		Data = data;
		((ULGUIBehaviour)GetExtendToggle(0)).RootUIComp.Get().SetUIActive(data != null);
		GetItem(12).SetUIActive(data == null);
		if (data == null)
		{
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(data.RogueResRole.RoleIdOrTrialRoleId);
		if (roleDataById != null)
		{
			RogueResRole roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(data.RogueResRole.RoleIdOrTrialRoleId);
			CS_0024_003C_003E8__locals11.roleConfig = roleDataById.GetRoleConfig();
			int roleSkinId = roleDataById.GetRoleSkinId();
			Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId);
			bool isSell = data.RogueResRole.IsSell;
			CS_0024_003C_003E8__locals11.roleMaxStar = RogueBattleModel.Instance.MaxRoleStar;
			CS_0024_003C_003E8__locals11.roleCurStar = ((roleInfoById != null) ? roleInfoById.Level : 0);
			CS_0024_003C_003E8__locals11.roleUpStar = ((!isSell) ? data.RogueResRole.Level : 0);
			GetExtendToggle(0).SetToggleState((EToggleState)(CS_0024_003C_003E8__locals11.isSelected ? 1 : 0), false, false, false);
			RoleSkin value = roleSkinConfig.Value;
			SetTextureShowUntilLoaded(value.FormationRoleCard, GetTexture(1));
			ElementItem.Refresh(CS_0024_003C_003E8__locals11.roleConfig.ElementId, isSelected: false, 0);
			GetItem(2).SetUIActive(CS_0024_003C_003E8__locals11.roleCurStar == 0 && !isSell);
			GetItem(13).SetUIActive(CS_0024_003C_003E8__locals11.roleCurStar > 0 && !isSell);
			GetItem(11).SetUIActive(isSell);
			int curPrice = data.RogueResRole.CurPrice;
			int sourcePrice = data.RogueResRole.SourcePrice;
			UUIText text = GetText(9);
			UUIText? text2 = GetText(10);
			int itemId = data.RogueResRole.ItemId;
			text.SetText(curPrice.ToString(), true);
			((UUIItem)text2).SetUIActive(curPrice != sourcePrice);
			text2.SetText(sourcePrice.ToString(), true);
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
			bool flag = itemCountByConfigId < curPrice;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
			GetItem(7).SetUIActive(!isSell);
			SetItemIcon(GetTexture(8), itemId);
			UiAsyncTask task = new UiAsyncTask("RogueBattleBuyRoleItem.Refresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals11;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			});
			RunAsyncTask(task);
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	public void OnSelected()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
			SetFetterSelectOn(bOn: true);
			SetStarLayoutSelectOn(bOn: true);
		}
	}

	public void OnDeselected()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
			SetFetterSelectOn(bOn: false);
			SetStarLayoutSelectOn(bOn: false);
		}
	}

	private void SetFetterSelectOn(bool bOn)
	{
		foreach (RogueBattleFetterIconItem layoutItem in FetterLayout.GetLayoutItemList())
		{
			layoutItem.RefreshSelectState(bOn);
		}
	}

	private void SetStarLayoutSelectOn(bool bOn)
	{
		if (Data != null && !Data.RogueResRole.IsSell)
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

	public override UUIItem? GetOriginalItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FirstRole")
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			UUIItem val = ((extendToggle != null) ? ((ULGUIBehaviour)extendToggle).GetRootComponent() : null);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
