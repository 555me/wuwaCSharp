using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkillButtonUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FormationPanel : BattleChildViewPanel
{
	private enum EChildType
	{
		FormationChildItem1,
		FormationChildItem2,
		FormationChildItem3,
		FormationChildItem4,
		Layout
	}

	private enum EPadType
	{
		Layout = 3
	}

	private enum EPosition
	{
		OnePlayer,
		TwoPlayer,
		ThreePlayer,
		FourPlayer
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CActivateAllFormationItems_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			FormationPanel formationPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0080;
				}
				if (!formationPanel.IsUpdatingFormationItem)
				{
					formationPanel.IsUpdatingFormationItem = true;
					UniTask val2 = formationPanel.ResetFormationItemAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CActivateAllFormationItems_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0080;
				}
				goto end_IL_000e;
				IL_0080:
				val.GetResult();
				if (SceneTeamModel.Instance.CurrentGroupType == ETeamGroupType.Plot)
				{
					formationPanel.IsUpdatingFormationItem = false;
				}
				else
				{
					formationPanel.CurEntityId = SceneTeamModel.Instance.GetCurrentEntity?.Id;
					bool flag = (int)formationPanel.GetOperationType() == 2;
					bool isOpen = FunctionModel.Instance.IsOpen(10036);
					int num2 = 0;
					EntityHandle? entityById = CreatureModel.Instance.GetEntityById(formationPanel.CurEntityId.GetValueOrDefault());
					bool? flag2;
					if (entityById == null)
					{
						flag2 = null;
					}
					else
					{
						WorldEntity? entity = entityById.Entity;
						flag2 = ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha());
					}
					bool? flag3 = flag2;
					bool valueOrDefault = flag3 == true;
					long? num3;
					if (entityById == null)
					{
						num3 = null;
					}
					else
					{
						WorldEntity? entity2 = entityById.Entity;
						num3 = ((entity2 == null) ? ((long?)null) : ((Entity)entity2).GetComponent<MechaPerformComponent>()?.GetDriver());
					}
					long? num4 = num3;
					long valueOrDefault2 = num4.GetValueOrDefault();
					for (int i = 1; i <= 4; i++)
					{
						FormationItem formationItem = ((num2 < formationPanel.FormationItemList.Count) ? formationPanel.FormationItemList[num2] : null);
						if (formationItem == null)
						{
							continue;
						}
						num2++;
						formationItem.RefreshConcertoResponseModule(isOpen);
						FormationItemData formationItemData = BattleUiModel.Instance.FormationPanelData?.GetItemData(i);
						if (formationItemData == null)
						{
							formationItem.ResetItem();
							continue;
						}
						int roleId = formationItemData.RoleId;
						int playerId = formationItemData.PlayerId;
						int roleSkinId = formationItemData.RoleSkinId;
						EntityHandle entity3 = CreatureModel.Instance.GetEntity(formationItemData.CreatureDataId);
						if (entity3 == null || !entity3.IsInit)
						{
							formationItem.Refresh(playerId, roleId, roleSkinId, null);
							continue;
						}
						BattleUiRoleData roleData = BattleUiModel.Instance.GetRoleData(entity3.Id);
						if (flag)
						{
							formationItem.Refresh(playerId, roleId, roleSkinId, roleData);
							formationPanel.FormationHeadIconEnergyBar.InitData(i, formationItemData, roleData, num2 - 1);
							formationItem.RefreshSelectedRole();
						}
						else if (formationPanel.CurEntityId == entity3.Id || (valueOrDefault && valueOrDefault2 == entity3.CreatureDataId))
						{
							num2--;
							formationPanel.FormationHeadIconEnergyBar.InitData(i, formationItemData, roleData, 0);
						}
						else
						{
							formationItem.Refresh(playerId, roleId, roleSkinId, roleData);
							formationPanel.FormationHeadIconEnergyBar.InitData(i, formationItemData, roleData, num2 - 1);
						}
					}
					formationPanel.IsUpdatingFormationItem = false;
				}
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
	private struct _003CInitializeAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationPanel formationPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = formationPanel.ActivateAllFormationItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__15>(ref val2, ref this);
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
				formationPanel.SetVisible(EBattleUiVisibleReason.Gamepad, Info.Instance.IsInGamepad() == formationPanel.IsGamepad);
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
	private struct _003CNewFormationItemAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationPanel _003C_003E4__this;

		public AActor rootActor;

		public EPosition position;

		private Awaiter<FormationItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationPanel formationPanel = _003C_003E4__this;
			try
			{
				Awaiter<FormationItem> val;
				if (num != 0)
				{
					val = formationPanel.NewStaticChildViewAsync<FormationItem>(rootActor, position).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FormationItem>, _003CNewFormationItemAsync_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				FormationItem result = val.GetResult();
				result.SetActive(visibility: false);
				formationPanel.FormationItemList.Add(result);
				formationPanel.FormationHeadIconEnergyBar.InitParentItem((int)position, result.GetExtraContainer());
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
	private struct _003CRemoveGuest_003Ed__65 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Invalid comparison between Unknown and I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationPanel formationPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e3;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0144;
				}
				if (formationPanel.GuestId != 0)
				{
					formationPanel.GuestId = 0;
					if ((int)formationPanel.GetOperationType() == 1)
					{
						((ULGUIBehaviour)formationPanel.GetVerticalLayout(3)).GetRootComponent().SetPivot(new FVector2D(0.5f, 0.5f));
					}
					else if (formationPanel.IsGamepad)
					{
						((ULGUIBehaviour)formationPanel.GetVerticalLayout(4)).GetRootComponent().SetUIItemScale(new FVector(1f, 1f, 1f));
					}
					val = formationPanel.Guest.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRemoveGuest_003Ed__65>(ref val, ref this);
						return;
					}
					goto IL_00e3;
				}
				goto end_IL_000e;
				IL_0144:
				val.GetResult();
				formationPanel.Guest = null;
				goto end_IL_000e;
				IL_00e3:
				val.GetResult();
				val = formationPanel.Guest.DestroyAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRemoveGuest_003Ed__65>(ref val, ref this);
					return;
				}
				goto IL_0144;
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
	private struct _003CResetFormationItemAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Invalid comparison between Unknown and I4
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationPanel formationPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d9;
				}
				if (formationPanel.FormationItemList.Count == 0)
				{
					EOperationType operationType = formationPanel.GetOperationType();
					UniTask val2;
					if ((int)operationType == 1)
					{
						AActor owner = ((UActorComponent)formationPanel.GetItem(0)).GetOwner();
						AActor owner2 = ((UActorComponent)formationPanel.GetItem(1)).GetOwner();
						AActor owner3 = ((UActorComponent)formationPanel.GetItem(2)).GetOwner();
						val2 = UniTask.WhenAll(new UniTask[3]
						{
							formationPanel.NewFormationItemAsync(owner, EPosition.OnePlayer),
							formationPanel.NewFormationItemAsync(owner2, EPosition.TwoPlayer),
							formationPanel.NewFormationItemAsync(owner3, EPosition.ThreePlayer)
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetFormationItemAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_01d9;
					}
					if ((int)operationType == 2)
					{
						AActor owner4 = ((UActorComponent)formationPanel.GetItem(0)).GetOwner();
						AActor owner5 = ((UActorComponent)formationPanel.GetItem(1)).GetOwner();
						AActor owner6 = ((UActorComponent)formationPanel.GetItem(2)).GetOwner();
						AActor owner7 = ((UActorComponent)formationPanel.GetItem(3)).GetOwner();
						val2 = UniTask.WhenAll(new UniTask[4]
						{
							formationPanel.NewFormationItemAsync(owner4, EPosition.OnePlayer),
							formationPanel.NewFormationItemAsync(owner5, EPosition.TwoPlayer),
							formationPanel.NewFormationItemAsync(owner6, EPosition.ThreePlayer),
							formationPanel.NewFormationItemAsync(owner7, EPosition.FourPlayer)
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResetFormationItemAsync_003Ed__24>(ref val, ref this);
							return;
						}
						goto IL_0116;
					}
				}
				goto end_IL_000e;
				IL_01d9:
				val.GetResult();
				goto end_IL_000e;
				IL_0116:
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
	private struct _003CSetGuest_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationPanel _003C_003E4__this;

		public int id;

		private Awaiter _003C_003Eu__1;

		private Awaiter<GuestItem> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationPanel formationPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0135;
				}
				Awaiter<GuestItem> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a8;
				}
				formationPanel.GuestId = id;
				UUIItem val3;
				if ((int)formationPanel.GetOperationType() == 1)
				{
					val3 = ((ULGUIBehaviour)formationPanel.GetVerticalLayout(3)).GetRootComponent();
					val3.SetPivot(new FVector2D(0.5f, 1f));
				}
				else if (formationPanel.IsGamepad)
				{
					val3 = ((ULGUIBehaviour)formationPanel.GetVerticalLayout(4)).GetRootComponent();
					val3.SetUIItemScale((BattleUiModel.Instance.FormationPanelData.PositionItemMap.Count > 3) ? new FVector(0.8f, 0.8f, 1f) : new FVector(1f, 1f, 1f));
				}
				else
				{
					val3 = formationPanel.GetRootItem();
				}
				if (formationPanel.Guest == null)
				{
					val2 = formationPanel.NewDynamicChildViewByResourceId<GuestItem>(val3, "FightRoleHeadGuest", bFromPool: false, id).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<GuestItem>, _003CSetGuest_003Ed__64>(ref val2, ref this);
						return;
					}
					goto IL_01a8;
				}
				if (formationPanel.GuestId != id)
				{
					UniTask val4 = formationPanel.Guest.SetGuest(id);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetGuest_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_0135;
				}
				goto end_IL_000e;
				IL_0135:
				val.GetResult();
				goto end_IL_000e;
				IL_01a8:
				GuestItem result = val2.GetResult();
				formationPanel.Guest = result;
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

	[StaticVariableRuleIgnore]
	private static readonly Stat BattleViewTickStatsObject = Stat.Create("[BattleView]FormationPanelTick", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat ChangeRoleStat = Stat.Create("[ChangeRole]FormationPanel", "", "");

	private const string GUEST_RESOURCE_ID = "FightRoleHeadGuest";

	private TimerHandle? NextTickTimerId;

	private readonly List<FormationItem> FormationItemList = new List<FormationItem>();

	private bool IsUpdatingFormationItem;

	private bool IsGamepad;

	private int? CurEntityId = 0;

	private readonly List<(int newEntityId, int oldEntityId)> ChangeList = new List<(int, int)>();

	private readonly List<(long mechaId, long? newEntityId, long? oldEntityId)> MechaDriverChangeList = new List<(long, long?, long?)>();

	private readonly FormationHeadIconEnergyBar FormationHeadIconEnergyBar = new FormationHeadIconEnergyBar();

	private GuestItem? Guest;

	private int GuestId;

	private bool NeedFresh;

	private bool IsOperating;

	protected override void OnStart()
	{
		UseRenderableOnStart();
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__15))]
	public override UniTask InitializeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetIsGamepad()
	{
		IsGamepad = true;
		SetVisible(EBattleUiVisibleReason.Gamepad, Info.Instance.IsInGamepad() == IsGamepad);
	}

	public UUIItem? GetFormationItemContainer()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (IsGamepad && (int)GetOperationType() == 2)
		{
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(4);
			UUIItem val = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).GetRootComponent() : null);
			if (val != null)
			{
				return val;
			}
		}
		return GetRootItem();
	}

	public override void Reset()
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.ResetItem();
		}
		FormationItemList.Clear();
		Guest?.Destroy();
		Guest = null;
		FormationHeadIconEnergyBar.Destroy();
		MechaDriverChangeList.Clear();
		ClearNextTick();
		base.Reset();
	}

	protected override void OnRegisterComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		EOperationType operationType = GetOperationType();
		if ((int)operationType == 2)
		{
			int num = 4;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIItem));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			ComponentRegisterInfos = list;
			if (Info.Instance.IsInGamepad())
			{
				ComponentRegisterInfos.Add((4, typeof(UUIVerticalLayout)));
			}
		}
		else if ((int)operationType == 1)
		{
			int num2 = 4;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			num++;
			span[num] = (3, typeof(UUIVerticalLayout));
			ComponentRegisterInfos = list2;
		}
	}

	public override void OnTickBattleChildViewPanel(float delta)
	{
		if (!Visible)
		{
			return;
		}
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.OnTick(delta);
		}
		FormationHeadIconEnergyBar.Tick(delta);
	}

	protected override void OnShowBattleChildViewPanel(bool isFirst)
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshCoolDownOnShow();
		}
		RefreshKeyHints();
		OnRefreshGuest();
	}

	[AsyncStateMachine(typeof(_003CNewFormationItemAsync_003Ed__22))]
	private UniTask NewFormationItemAsync(AActor rootActor, EPosition position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewFormationItemAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewFormationItemAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CActivateAllFormationItems_003Ed__23))]
	private UniTask ActivateAllFormationItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CActivateAllFormationItems_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CActivateAllFormationItems_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResetFormationItemAsync_003Ed__24))]
	private UniTask ResetFormationItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CResetFormationItemAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetFormationItemAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FormationItem? GetFormationItemByConfigId(int configId)
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			if (formationItem.RoleConfigId == configId)
			{
				return formationItem;
			}
		}
		return null;
	}

	private FormationItem? GetFormationItemByEntityId(int entityId)
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			if (formationItem.EntityId == entityId)
			{
				return formationItem;
			}
		}
		return null;
	}

	private int GetFormationItemIndexByEntityId(int entityId)
	{
		int num = 0;
		foreach (FormationItem formationItem in FormationItemList)
		{
			if (formationItem.EntityId == entityId)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public List<FormationItem> GetFormationItemList()
	{
		return FormationItemList;
	}

	protected override void AddEvents()
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Invalid comparison between Unknown and I4
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChanged, OnChangedRoleCompleted);
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangedRoleNextTick);
		EventSystem.Instance.Add(EEventName.BattleUiAllRoleDataChanged, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Add<int, int, int>(EEventName.CharExecuteMultiQte, OnExecuteMultiQte);
		EventSystem.Instance.Add(EEventName.FormationPanelUIShowRoleHeal, (Delegate)new Action<Entity>(OnRoleCure));
		EventSystem.Instance.Add(EEventName.CharOnRoleDead, (Delegate)new Action<int>(OnRoleDead));
		EventSystem.Instance.Add(EEventName.OnFormationPlayLevelUp, (Delegate)new Action<int, int, int>(OnRoleLevelUp));
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add(EEventName.RoleRefreshName, (Action)OnRoleRefreshName);
		EventSystem.Instance.Add(EEventName.OnRefreshRoleHp, (Action)UpdateRoleHp);
		EventSystem.Instance.Add(EEventName.OnConcertoResponseOpen, (Delegate)new Action<bool>(OnConcertoResponseOpen));
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnTextLanguageChange);
		EventSystem.Instance.Add(EEventName.OnRefreshPlayerPing, (Delegate)new Action<int, ENetPingState>(OnRefreshPlayerPing));
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnOtherChangeRole, OnOtherChangeRole);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add(EEventName.RefreshGuest, (Action)OnRefreshGuest);
		EventSystem.Instance.Add(EEventName.OnMechaChangeDriver, (Delegate)new Action<long, long?, long?>(OnMechaChangeDriver));
		if ((int)GetOperationType() == 2)
		{
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressMotorcycleCombineButtonChanged, OnPressMotorcycleCombineButtonChanged);
			EventSystem.Instance.Add<bool>(EEventName.BattleUiPressCombineButtonChanged, OnPressCombineButtonChanged);
		}
	}

	protected override void RemoveEvents()
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Invalid comparison between Unknown and I4
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChanged, (Delegate)new Action<int, int>(OnChangedRoleCompleted));
		EventSystem.Instance.Remove(EEventName.BattleUiCurRoleDataChangedNextTick, (Delegate)new Action<int, int>(OnChangedRoleNextTick));
		EventSystem.Instance.Remove(EEventName.BattleUiAllRoleDataChanged, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Remove(EEventName.CharExecuteMultiQte, (Delegate)new Action<int, int, int>(OnExecuteMultiQte));
		EventSystem.Instance.Remove(EEventName.FormationPanelUIShowRoleHeal, (Delegate)new Action<Entity>(OnRoleCure));
		EventSystem.Instance.Remove(EEventName.CharOnRoleDead, (Delegate)new Action<int>(OnRoleDead));
		EventSystem.Instance.Remove(EEventName.OnFormationPlayLevelUp, (Delegate)new Action<int, int, int>(OnRoleLevelUp));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.RoleRefreshName, (Action)OnRoleRefreshName);
		EventSystem.Instance.Remove(EEventName.OnRefreshRoleHp, (Action)UpdateRoleHp);
		EventSystem.Instance.Remove(EEventName.OnConcertoResponseOpen, (Delegate)new Action<bool>(OnConcertoResponseOpen));
		EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnTextLanguageChange));
		EventSystem.Instance.Remove(EEventName.OnRefreshPlayerPing, (Delegate)new Action<int, ENetPingState>(OnRefreshPlayerPing));
		EventSystem.Instance.Remove(EEventName.OnOtherChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnOtherChangeRole));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		EventSystem.Instance.Remove(EEventName.RefreshGuest, (Action)OnRefreshGuest);
		EventSystem.Instance.Remove(EEventName.OnMechaChangeDriver, (Delegate)new Action<long, long?, long?>(OnMechaChangeDriver));
		if ((int)GetOperationType() == 2)
		{
			EventSystem.Instance.Remove(EEventName.BattleUiPressMotorcycleCombineButtonChanged, (Delegate)new Action<bool>(OnPressMotorcycleCombineButtonChanged));
			EventSystem.Instance.Remove(EEventName.BattleUiPressCombineButtonChanged, (Delegate)new Action<bool>(OnPressCombineButtonChanged));
		}
	}

	private void RefreshItemWithEntity(int itemIndex, EntityHandle? entityHandle)
	{
		FormationItem valueOrDefault = ListExtensions.GetValueOrDefault<FormationItem>((IReadOnlyList<FormationItem>)FormationItemList, itemIndex);
		if (valueOrDefault == null)
		{
			return;
		}
		if (entityHandle == null || !entityHandle.Valid)
		{
			valueOrDefault.ResetItem();
			return;
		}
		CreatureDataComponent component = ((Entity)entityHandle.Entity).GetComponent<CreatureDataComponent>();
		if (valueOrDefault.EntityId.HasValue)
		{
			FormationHeadIconEnergyBar.RefreshVisible(valueOrDefault.EntityId.Value, isCurEntity: false, valueOrDefault.PrefabIndex);
		}
		valueOrDefault.Refresh(component.GetPlayerId(), component.GetRoleId(), component.GetSkinId(), BattleUiModel.Instance.GetRoleData(entityHandle.Id));
		FormationItemData formationItemData = BattleUiModel.Instance.FormationPanelData?.GetItemData(component.GetPlayerId(), component.GetRoleId());
		BattleUiRoleData roleData = BattleUiModel.Instance.GetRoleData(entityHandle.Id);
		FormationHeadIconEnergyBar.InitData(itemIndex, formationItemData, roleData, itemIndex);
		FormationHeadIconEnergyBar.RefreshVisible(entityHandle.Id, isCurEntity: true, valueOrDefault.PrefabIndex);
	}

	private void OnMechaChangeDriver(long mechaId, long? newDriver, long? oldDriver)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		EntityHandle? entity = CreatureModel.Instance.GetEntity(mechaId);
		int playerId = CreatureModel.Instance.GetPlayerId();
		int playerId2 = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>().GetPlayerId();
		bool flag = (int)GetOperationType() == 2;
		if (!((playerId != playerId2) | flag))
		{
			MechaDriverChangeList.Add((mechaId, newDriver, oldDriver));
			if (NextTickTimerId == null)
			{
				NextTickTimerId = TimerSystem.Instance.Next((TTimerAction)NextTick, (Stat)null, "OnMechaChangeDriver delay Refresh formation item");
			}
		}
	}

	private void OnMechaChangeDriverImpl(long mechaId, long? newDriver, long? oldDriver)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		EntityHandle entity = CreatureModel.Instance.GetEntity(newDriver.GetValueOrDefault());
		EntityHandle entity2 = CreatureModel.Instance.GetEntity(oldDriver.GetValueOrDefault());
		int formationItemIndexByEntityId = GetFormationItemIndexByEntityId(entity?.Id ?? 0);
		if ((int)GetOperationType() == 1 && entity2 != null && entity2.Valid)
		{
			RefreshItemWithEntity(formationItemIndexByEntityId, entity2);
			FormationHeadIconEnergyBar.RefreshVisible(entity2.Id, isCurEntity: true, formationItemIndexByEntityId);
		}
	}

	private void ClearNextTick()
	{
		if (NextTickTimerId != null)
		{
			if (TimerSystem.Instance.Has(NextTickTimerId))
			{
				TimerSystem.Instance.Remove(NextTickTimerId);
			}
			NextTickTimerId = null;
		}
	}

	private void NextTick(float delta)
	{
		NextTickTimerId = null;
		if (MechaDriverChangeList.Count <= 0)
		{
			return;
		}
		foreach (var mechaDriverChange in MechaDriverChangeList)
		{
			OnMechaChangeDriverImpl(mechaDriverChange.mechaId, mechaDriverChange.newEntityId, mechaDriverChange.oldEntityId);
		}
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshQteActive();
		}
		MechaDriverChangeList.Clear();
	}

	private void OnChangedRoleCompleted(int newEntityId, int oldEntityId)
	{
		ChangeList.Add((newEntityId, oldEntityId));
	}

	private void OnChangedRoleNextTick(int i, int i1)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		if (ChangeList.Count <= 0)
		{
			return;
		}
		EOperationType operationType = GetOperationType();
		foreach (var change in ChangeList)
		{
			if ((int)operationType == 2)
			{
				OnDesktopChangedRoleCompleted(change.newEntityId, change.oldEntityId);
			}
			else if ((int)operationType == 1)
			{
				OnPadChangedRoleCompleted(change.newEntityId, change.oldEntityId);
			}
		}
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshQteActive();
		}
		ChangeList.Clear();
	}

	private void OnDesktopChangedRoleCompleted(int newEntityId, int oldEntityId)
	{
		BattleUiRoleData roleData = BattleUiModel.Instance.GetRoleData(newEntityId);
		FormationItem formationItemByEntityId = GetFormationItemByEntityId(CurEntityId.Value);
		FormationHeadIconEnergyBar.RefreshVisible(CurEntityId.Value, isCurEntity: false, formationItemByEntityId?.PrefabIndex ?? (-1));
		CurEntityId = newEntityId;
		FormationItem formationItemByEntityId2 = GetFormationItemByEntityId(CurEntityId.Value);
		formationItemByEntityId?.RefreshSelectedRole();
		if (formationItemByEntityId2 != null)
		{
			formationItemByEntityId2.RefreshSelectedRole();
			FormationHeadIconEnergyBar.RefreshVisible(CurEntityId.Value, isCurEntity: true);
			BattleUiRoleData roleData2 = BattleUiModel.Instance.GetRoleData(oldEntityId);
			if (roleData2 != null && roleData != null && roleData.GameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.CD"]))
			{
				formationItemByEntityId2.ActivateConcertoChangeEffect((int)roleData.ElementType.Value, (int)roleData2.ElementType.Value);
			}
		}
	}

	private void OnPadChangedRoleCompleted(int newEntityId, int oldEntityId)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		BattleUiRoleData roleData = BattleUiModel.Instance.GetRoleData(oldEntityId);
		BattleUiRoleData battleUiRoleData = roleData;
		if (battleUiRoleData != null && battleUiRoleData.IsMecha)
		{
			long? num;
			if (battleUiRoleData == null)
			{
				num = null;
			}
			else
			{
				EntityHandle? entityHandle = battleUiRoleData.EntityHandle;
				if (entityHandle == null)
				{
					num = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					num = ((entity == null) ? ((long?)null) : ((Entity)entity).GetComponent<MechaPerformComponent>()?.GetLastDriver());
				}
			}
			long? num2 = num;
			if (num2.HasValue)
			{
				EntityHandle entity2 = CreatureModel.Instance.GetEntity(num2.Value);
				battleUiRoleData = BattleUiModel.Instance.GetRoleData(entity2?.Id ?? 0) ?? battleUiRoleData;
			}
		}
		if (battleUiRoleData != null && battleUiRoleData.IsMecha)
		{
			UniTaskExtensions.Forget(ActivateAllFormationItems());
			return;
		}
		BattleUiRoleData roleData2 = BattleUiModel.Instance.GetRoleData(newEntityId);
		CurEntityId = newEntityId;
		if (!CurEntityId.HasValue)
		{
			return;
		}
		FormationItem formationItemByEntityId = GetFormationItemByEntityId(CurEntityId.Value);
		if (formationItemByEntityId == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)17, "角色上场时找不到之前的头像", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (battleUiRoleData != null)
		{
			int valueOrDefault = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
			formationItemByEntityId.Refresh(valueOrDefault, battleUiRoleData.CreatureRoleId, battleUiRoleData.CreatureSkinId.GetValueOrDefault(), battleUiRoleData);
			FormationHeadIconEnergyBar.RefreshVisible(oldEntityId, isCurEntity: false, formationItemByEntityId.PrefabIndex);
			FormationHeadIconEnergyBar.RefreshVisible(newEntityId, isCurEntity: true, formationItemByEntityId.PrefabIndex);
		}
		else
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)49, "角色上场时找不到下场角色数据", default(ReadOnlySpan<(string, object)>));
			formationItemByEntityId.ResetItem();
		}
		if (roleData != null && roleData2 != null && battleUiRoleData == roleData && roleData2.GameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.CD"]))
		{
			formationItemByEntityId.ActivateConcertoChangeEffect((int)roleData2.ElementType.Value, (int)roleData.ElementType.Value);
		}
	}

	private void OnFormationLoadCompleted()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!SceneTeamModel.Instance.IsSeamlessUpdateTeam)
		{
			UniTaskExtensions.Forget(ActivateAllFormationItems());
			OnRefreshGuest();
			ChangeList.Clear();
			MechaDriverChangeList.Clear();
		}
	}

	private void OnExecuteMultiQte(int entityId, int goDownEntityId, int roleQteType)
	{
		GetFormationItemByEntityId(goDownEntityId)?.ActivateConcertoChangeEffect(0, 0);
	}

	private void OnRoleCure(Entity target)
	{
		GetFormationItemByEntityId(((ObjectBase)target).Id)?.CureRole();
	}

	private void OnRoleDead(int entityId)
	{
		GetFormationItemByEntityId(entityId)?.RefreshRoleHealthPercent();
	}

	private void OnRoleLevelUp(int configId, int exp, int level)
	{
		GetFormationItemByConfigId(configId)?.LevelUp(level);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		int formationItemIndexByEntityId = GetFormationItemIndexByEntityId(handle.Id);
		if (formationItemIndexByEntityId >= 0)
		{
			FormationItem formationItem = FormationItemList[formationItemIndexByEntityId];
			formationItem?.ClearData();
			FormationHeadIconEnergyBar.RemoveEntity(handle.Id);
			if (((Entity)handle.Entity).GetComponent<CreatureDataComponent>().IsMecha())
			{
				ProcessMechaRemove(formationItem, handle, formationItemIndexByEntityId);
			}
		}
	}

	private void ProcessMechaRemove(FormationItem? item, EntityHandle handle, int index)
	{
		if (item == null)
		{
			return;
		}
		long? driver = ((Entity)handle.Entity).GetComponent<MechaPerformComponent>().GetDriver();
		if (driver.HasValue)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(driver.Value);
			if (entity != null)
			{
				CreatureDataComponent component = ((Entity)entity.Entity).GetComponent<CreatureDataComponent>();
				item.Refresh(component.GetPlayerId(), component.GetRoleId(), component.GetSkinId(), BattleUiModel.Instance.GetRoleData(entity.Id));
				FormationItemData formationItemData = BattleUiModel.Instance.FormationPanelData?.GetItemData(component.GetPlayerId(), component.GetRoleId());
				BattleUiRoleData roleData = BattleUiModel.Instance.GetRoleData(entity.Id);
				FormationHeadIconEnergyBar.InitData(index, formationItemData, roleData, index);
			}
		}
	}

	private void OnRoleRefreshName()
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshRoleName();
		}
	}

	private void UpdateRoleHp()
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshRoleHealthPercent();
		}
	}

	private void OnConcertoResponseOpen(bool isOpen)
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshConcertoResponseModule(isOpen);
		}
	}

	private void OnTextLanguageChange(string s, string s1)
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshRoleName();
		}
	}

	private void OnRefreshPlayerPing(int playerId, ENetPingState ping)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (FormationItem formationItem in FormationItemList)
		{
			if (formationItem.PlayerId == playerId)
			{
				formationItem.RefreshPlayerPingState(ping);
			}
		}
	}

	private void OnOtherChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			if (!formationItem.IsMyRole)
			{
				formationItem.RefreshOnlineItem();
			}
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		SetVisible(EBattleUiVisibleReason.Gamepad, Info.Instance.IsInGamepad() == IsGamepad);
	}

	public void RefreshOnDelayShow()
	{
	}

	public void RefreshKeyHints()
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshKeyItem();
		}
	}

	public void RefreshFormationCooldownExternal(int playerId, int roleId, float? remainCd, float? totalCd)
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			if (playerId == formationItem.PlayerId && (roleId == formationItem.RoleConfigId || roleId == 0))
			{
				formationItem.RefreshCoolDownExternal(remainCd, totalCd);
			}
		}
	}

	public void ResetFormationCooldownExternal()
	{
		foreach (FormationItem formationItem in FormationItemList)
		{
			formationItem.RefreshCoolDownExternal(0f, 0f);
		}
	}

	private void OnRefreshGuest()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (IsOperating)
		{
			NeedFresh = true;
			return;
		}
		int guestId = BattleUiModel.Instance.GuestId;
		IsOperating = true;
		if (guestId != 0)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SetGuest(guestId), (Action)OnAfterRefresh));
		}
		else
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(RemoveGuest(), (Action)OnAfterRefresh));
		}
	}

	private void OnAfterRefresh()
	{
		IsOperating = false;
		if (NeedFresh)
		{
			NeedFresh = false;
			OnRefreshGuest();
		}
	}

	[AsyncStateMachine(typeof(_003CSetGuest_003Ed__64))]
	private UniTask SetGuest(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetGuest_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetGuest_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRemoveGuest_003Ed__65))]
	private UniTask RemoveGuest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveGuest_003Ed__65 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveGuest_003Ed__65>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPressMotorcycleCombineButtonChanged(bool b)
	{
		RefreshKeyItemEnableInMotorcycle();
	}

	private void OnPressCombineButtonChanged(bool b)
	{
		RefreshKeyItemEnable();
	}

	public void RefreshKeyItemEnable()
	{
		if (!Info.Instance.IsInGamepad())
		{
			foreach (FormationItem formationItem in FormationItemList)
			{
				formationItem.SetInvisibleByKeyList(null);
				formationItem.SetIsCombineKeyPress(isPress: false);
			}
			return;
		}
		BattleUiRoleData? curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData == null || !curRoleData.IsMecha)
		{
			foreach (FormationItem formationItem2 in FormationItemList)
			{
				formationItem2.SetInvisibleByKeyList(null);
				formationItem2.SetIsCombineKeyPress(isPress: false);
			}
			return;
		}
		if (SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Normal) is SkillButtonUiGamepadData skillButtonUiGamepadData && skillButtonUiGamepadData.GetIsPressCombineButton())
		{
			foreach (FormationItem formationItem3 in FormationItemList)
			{
				formationItem3.SetInvisibleByKeyList(skillButtonUiGamepadData.MusicSubKeyList);
				formationItem3.SetIsCombineKeyPress(isPress: true);
			}
			return;
		}
		foreach (FormationItem formationItem4 in FormationItemList)
		{
			formationItem4.SetInvisibleByKeyList(null);
			formationItem4.SetIsCombineKeyPress(isPress: false);
		}
	}

	public void RefreshKeyItemEnableInMotorcycle()
	{
		if (!Info.Instance.IsInGamepad())
		{
			foreach (FormationItem formationItem in FormationItemList)
			{
				formationItem.SetInvisibleByKeyList(null);
				formationItem.SetIsCombineKeyPress(isPress: false);
			}
			return;
		}
		BattleUiMotorcycleData? motorcycleData = BattleUiModel.Instance.MotorcycleData;
		if (motorcycleData == null || !motorcycleData.IsDriving)
		{
			foreach (FormationItem formationItem2 in FormationItemList)
			{
				formationItem2.SetInvisibleByKeyList(null);
				formationItem2.SetIsCombineKeyPress(isPress: false);
			}
			return;
		}
		if (SkillButtonUiModel.Instance.GetGamepadDataByType(ESkillButtonGamepadDataType.Motorcycle) is SkillButtonUiMotorcycleGamepadData skillButtonUiMotorcycleGamepadData && skillButtonUiMotorcycleGamepadData.GetIsPressCombineButton())
		{
			foreach (FormationItem formationItem3 in FormationItemList)
			{
				formationItem3.SetInvisibleByKeyList(skillButtonUiMotorcycleGamepadData.MusicSubKeyList);
				formationItem3.SetIsCombineKeyPress(isPress: true);
			}
			return;
		}
		foreach (FormationItem formationItem4 in FormationItemList)
		{
			formationItem4.SetInvisibleByKeyList(null);
			formationItem4.SetIsCombineKeyPress(isPress: false);
		}
	}

	public void AddChildToRoleHeadPanel(UUIItem child)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		EOperationType operationType = GetOperationType();
		if ((int)operationType == 2)
		{
			if (Info.Instance.IsInGamepad())
			{
				UUIVerticalLayout verticalLayout = GetVerticalLayout(4);
				child.SetUIParent(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)verticalLayout).RootUIComp), false);
				child.SetAsLastHierarchy();
			}
			else
			{
				UUIItem rootItem = GetRootItem();
				child.SetUIParent(rootItem, false);
				child.SetAsLastHierarchy();
			}
		}
		else if ((int)operationType == 1)
		{
			UUIVerticalLayout verticalLayout2 = GetVerticalLayout(3);
			child.SetUIParent(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)verticalLayout2).RootUIComp), false);
			child.SetAsLastHierarchy();
		}
	}
}
