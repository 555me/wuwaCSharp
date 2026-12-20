using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleDevRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		Caption,
		GridNewRole,
		GridOwnRole,
		RoleItem,
		FilterSortItem,
		TextureRole,
		TxtRoleName,
		Tag,
		DevelopTag,
		TxtProperty,
		ElementIcon,
		ToggleLayout,
		DevelopToggle,
		SubRoleViewLayout,
		SubRoleViewScrollView,
		SubSkillViewLayout,
		SubSkillViewScrollView,
		SubWeaponViewLayout,
		SubWeaponViewScrollView,
		SubPhantomViewLayout,
		SubPhantomViewScrollView,
		EmptyPanel,
		ToggleRoleMark
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTabListAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevRootView roleDevRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevRootView.TabDataList = new List<IRoleDevRootTabData>
					{
						new RoleDevRootTabData
						{
							TabIndex = ERoleDevTabType.Role,
							TabName = "RoleProject_Role",
							TabIsUpgrade = false,
							TabIsFinish = false
						},
						new RoleDevRootTabData
						{
							TabIndex = ERoleDevTabType.Weapon,
							TabName = "RoleProject_Weapon",
							TabIsUpgrade = false,
							TabIsFinish = false
						},
						new RoleDevRootTabData
						{
							TabIndex = ERoleDevTabType.Phantom,
							TabName = "RoleProject_Phantom",
							TabIsUpgrade = false,
							TabIsFinish = false
						},
						new RoleDevRootTabData
						{
							TabIndex = ERoleDevTabType.Skill,
							TabName = "RoleProject_Skill",
							TabIsUpgrade = false,
							TabIsFinish = false
						}
					};
					UniTask val = roleDevRootView.TabItemLayout.RefreshByDataAsync(roleDevRootView.TabDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabListAsync_003Ed__40>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeCaption_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevRootView roleDevRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevRootView.ItemCaption = new PopupCaptionItem();
					roleDevRootView.ItemCaption.SetCloseCallBack(roleDevRootView.OnBackButtonClick);
					UniTask val = roleDevRootView.ItemCaption.CreateThenShowByActorAsync(((UActorComponent)roleDevRootView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeCaption_003Ed__36>(ref val2, ref this);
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
				roleDevRootView.ItemCaption.SetTitleByTextIdAndArgNew("RoleProject_Name");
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
	private struct _003CInitializeDevelopTagItem_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevRootView roleDevRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				UUIItem item = roleDevRootView.GetItem(8);
				if (item != null && roleDevRootView.DevelopTagItem == null)
				{
					roleDevRootView.DevelopTagItem = new RoleDevTagItem();
					UniTask val2 = roleDevRootView.DevelopTagItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeDevelopTagItem_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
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
	private struct _003CInitializeElementSuitItem_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRootView _003C_003E4__this;

		private UUIItem _003CelementIconItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevRootView roleDevRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				_003CelementIconItem_003E5__2 = roleDevRootView.GetItem(10);
				if (_003CelementIconItem_003E5__2 != null)
				{
					roleDevRootView.ElementSuitItem = new CommonElementItem();
					UniTask val2 = roleDevRootView.ElementSuitItem.CreateByActorAsync(((UActorComponent)_003CelementIconItem_003E5__2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeElementSuitItem_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_009b;
				}
				goto end_IL_000e;
				IL_009b:
				val.GetResult();
				_003CelementIconItem_003E5__2.SetUIActive(true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CelementIconItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CelementIconItem_003E5__2 = null;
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
	private struct _003CInitializeLayouts_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevRootView roleDevRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevRootView.RoleViewItem = new RoleDevRoleViewItem();
					roleDevRootView.WeaponViewItem = new RoleDevWeaponViewItem();
					roleDevRootView.PhantomViewItem = new RoleDevPhantomViewItem();
					roleDevRootView.SkillViewItem = new RoleDevSkillViewItem();
					roleDevRootView.SkillViewItem.OnPlanChangeCallback = roleDevRootView.OnPlanChangeCallback;
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						roleDevRootView.RoleViewItem.CreateByResourceIdAsync(EResourceId.PlanRole, roleDevRootView.GetItem(13)),
						roleDevRootView.WeaponViewItem.CreateByResourceIdAsync(EResourceId.PlanWeapon, roleDevRootView.GetItem(17)),
						roleDevRootView.PhantomViewItem.CreateByResourceIdAsync(EResourceId.PlanVision, roleDevRootView.GetItem(19)),
						roleDevRootView.SkillViewItem.CreateByResourceIdAsync(EResourceId.PlanSkill, roleDevRootView.GetItem(15))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeLayouts_003Ed__38>(ref val2, ref this);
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
				roleDevRootView.PhantomViewItem.OnChangeFetterGroupSuccessCallBack = roleDevRootView.OnChangeFetterGroupSuccessCallBack;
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
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevRootView roleDevRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int curSelectRoleId = (int)(roleDevRootView.OpenParam ?? ((object)0));
					roleDevRootView.RoleDevViewModelInstance.InitHotRoleDataList();
					List<RoleDataBase> allConfigRoleDataList = RoleModel.Instance.GetAllConfigRoleDataList();
					roleDevRootView.SetTempRoleMarkRoleId(RoleDevModel.Instance.DevTargetRoleId);
					if (roleDevRootView.IsFirstEnter)
					{
						roleDevRootView.SetIsFirstEnter(value: false);
						roleDevRootView.SetCurSelectRoleId(curSelectRoleId);
						ERoleDevTabType targetTabType = roleDevRootView.GetTargetTabType();
						roleDevRootView.SetCurSelectTab((int)targetTabType);
					}
					if (allConfigRoleDataList.Count > 0)
					{
						roleDevRootView.RoleDevViewModelInstance.InitAllDevItemDataByRoleId(roleDevRootView.CurSelectRoleId);
					}
					roleDevRootView.FilterSortEntranceRefreshLock = true;
					roleDevRootView.FilterSortEntranceInstance.UpdateData(EFilterSortGroupId.RoleDev, allConfigRoleDataList);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						roleDevRootView.NewRoleLayout.RefreshByDataAsync(roleDevRootView.RoleDevViewModelInstance.HotRoleDataList),
						roleDevRootView.ConfigRoleLayout.RefreshByDataAsync(roleDevRootView.RoleDevViewModelInstance.RoleDataList)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__27>(ref val2, ref this);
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
				roleDevRootView.FilterSortEntranceRefreshLock = false;
				((ULGUIBehaviour)roleDevRootView.GetGridLayout(1)).RootUIComp.Get().SetUIActive(roleDevRootView.RoleDevViewModelInstance.HotRoleDataList.Count > 0);
				roleDevRootView.SelectRoleInLayout(roleDevRootView.CurSelectRoleId, roleDevRootView.CurSelectRoleListType);
				roleDevRootView.PlayTabItemAnimation(roleDevRootView.CurSelectTab);
				EventSystem.Instance.Emit(EEventName.OnRoleDevViewOpen);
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
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevRootView roleDevRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevRootView.TabItemLayout = new GenericLayout<RoleDevRootTabItem, IRoleDevRootTabData>((UUILayoutBase)(object)roleDevRootView.GetHorizontalLayout(11), roleDevRootView.InitTabItem);
					AActor owner = ((UActorComponent)roleDevRootView.GetItem(3)).GetOwner();
					roleDevRootView.NewRoleLayout = new GenericLayout<RoleDevSelectionMediumItemGrid, RoleDisplayModelBase>((UUILayoutBase)(object)roleDevRootView.GetGridLayout(1), roleDevRootView.InitNewRoleItem, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					roleDevRootView.ConfigRoleLayout = new GenericLayout<RoleDevMediumItemGrid, RoleDataBase>((UUILayoutBase)(object)roleDevRootView.GetGridLayout(2), roleDevRootView.OnGridProxyCreate, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					roleDevRootView.FilterSortEntranceInstance = new FilterSortEntrance<RoleDataBase>(roleDevRootView.GetItem(4), roleDevRootView.UpdateList);
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						roleDevRootView.InitializeLayouts(),
						roleDevRootView.InitializeCaption(),
						roleDevRootView.InitializeDevelopTagItem(),
						roleDevRootView.InitializeElementSuitItem(),
						roleDevRootView.InitTabListAsync(),
						HandBookController.Instance.SendIllustratedInfoRequestAsync(new List<EHandBookTabType> { EHandBookTabType.Phantom })
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val2, ref this);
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

	private GenericLayout<RoleDevMediumItemGrid, RoleDataBase>? ConfigRoleLayout;

	private GenericLayout<RoleDevSelectionMediumItemGrid, RoleDisplayModelBase>? NewRoleLayout;

	private GenericLayout<RoleDevRootTabItem, IRoleDevRootTabData>? TabItemLayout;

	private RoleDevRoleViewItem? RoleViewItem;

	private RoleDevWeaponViewItem? WeaponViewItem;

	private RoleDevPhantomViewItem? PhantomViewItem;

	private RoleDevSkillViewItem? SkillViewItem;

	private PopupCaptionItem? ItemCaption;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntranceInstance;

	private List<IRoleDevRootTabData>? TabDataList;

	private readonly List<RoleDevRootTabItem> TabItems = new List<RoleDevRootTabItem>();

	private readonly RoleDevViewModel RoleDevViewModelInstance = new RoleDevViewModel();

	private RoleDevTagItem? DevelopTagItem;

	private CommonElementItem? ElementSuitItem;

	private int CurSelectRoleIdInternal;

	private ERoleDevTabType? CurSelectTabInternal;

	private ERoleListType CurSelectRoleListTypeInternal;

	private bool IsFirstEnterInternal = true;

	private int TempRoleMarkRoleIdInternal;

	private bool FilterSortEntranceRefreshLock;

	public ERoleDevTabType CurSelectTab => CurSelectTabInternal.Value;

	public int CurSelectRoleId => CurSelectRoleIdInternal;

	public ERoleListType CurSelectRoleListType => CurSelectRoleListTypeInternal;

	public bool IsFirstEnter => IsFirstEnterInternal;

	public int TempRoleMarkRoleId => TempRoleMarkRoleIdInternal;

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIGridLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (22, new Action<EToggleState>(OnClickToggleRoleMark));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnRoleSelect);
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleSystemChangeRole, (Delegate)new Action<int>(OnRoleSelect));
		EventSystem.Instance.Remove(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
		EventSystem.Instance.Remove(EEventName.OnAddCommonItemList, (Delegate)new Action<IReadOnlyList<IProto_NormalItem>>(OnAddCommonItemList));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		HideRoleUiModel();
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__27))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowRoleUiModel()
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor != null)
		{
			UiModelUtil.Instance.SetVisible(roleSystemRoleActor.Model, visible: true);
			UiModelUtil.Instance.ModelFadeOut(roleSystemRoleActor.Model, ERoleFadeCurveDefine.TerminalSkinRoleFadeOutCurve);
		}
	}

	private void HideRoleUiModel()
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor != null)
		{
			UiModelUtil.Instance.SetDitherEffect(roleSystemRoleActor.Model, 0f);
			UiModelUtil.Instance.SetVisible(roleSystemRoleActor.Model, visible: false);
		}
	}

	[AsyncStateMachine(typeof(_003CInitializeDevelopTagItem_003Ed__30))]
	private UniTask InitializeDevelopTagItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeDevelopTagItem_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeDevelopTagItem_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitializeElementSuitItem_003Ed__31))]
	private UniTask InitializeElementSuitItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeElementSuitItem_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeElementSuitItem_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRoleDevTargetRoleIdChange()
	{
		int devTargetRoleId = RoleDevModel.Instance.DevTargetRoleId;
		int tempRoleMarkRoleId = TempRoleMarkRoleId;
		if (devTargetRoleId != 0 && tempRoleMarkRoleId != devTargetRoleId)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleProject_Tips11");
		}
		else if (devTargetRoleId == 0 && tempRoleMarkRoleId != 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RoleProject_Tips13");
		}
		SetTempRoleMarkRoleId(devTargetRoleId);
		RefreshRoleMarkToggle(CurSelectRoleId);
		ConfigRoleLayout.RefreshWithoutDataSync();
	}

	protected void OnRoleSelect(int i)
	{
		RefreshCurrentTabView();
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> _)
	{
		UpdateTabList();
		RefreshCurrentTabView();
	}

	private RoleDevMediumItemGrid OnGridProxyCreate()
	{
		RoleDevMediumItemGrid roleDevMediumItemGrid = new RoleDevMediumItemGrid();
		roleDevMediumItemGrid.BindOnExtendToggleStateChanged((MediumItemGridExtendCallback callbackParameter) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			EToggleState state = callbackParameter.State;
			RoleDataBase data = callbackParameter.Data as RoleDataBase;
			OnRoleItemToggleChanged(state, data);
		});
		roleDevMediumItemGrid.BindOnCanExecuteChange(CanExecuteChangeFunctionForOwn);
		return roleDevMediumItemGrid;
	}

	[AsyncStateMachine(typeof(_003CInitializeCaption_003Ed__36))]
	private UniTask InitializeCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeCaption_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeCaption_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CInitializeLayouts_003Ed__38))]
	private UniTask InitializeLayouts()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeLayouts_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeLayouts_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnChangeFetterGroupSuccessCallBack(int roleId, int fetterGroupId)
	{
		RoleDevViewModelInstance.RoleDevPhantomViewItemData?.RefreshSuitDataList();
		RefreshCurrentTabView();
	}

	[AsyncStateMachine(typeof(_003CInitTabListAsync_003Ed__40))]
	private UniTask InitTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabListAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabListAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateTabList()
	{
		RoleDevRoleViewItemDataBase roleDevRoleViewItemData = RoleDevViewModelInstance.RoleDevRoleViewItemData;
		RoleDevWeaponViewItemDataBase roleDevWeaponViewItemData = RoleDevViewModelInstance.RoleDevWeaponViewItemData;
		RoleDevSkillViewItemDataBase roleDevSkillViewItemData = RoleDevViewModelInstance.RoleDevSkillViewItemData;
		bool flag = RoleDevUtils.GetRoleTypeTagByRoleId(CurSelectRoleId) == ERoleTypeTag.Forecast;
		bool flag2 = RoleModel.Instance.IsRoleOwned(CurSelectRoleId);
		bool flag3 = flag || !flag2;
		foreach (IRoleDevRootTabData tabData in TabDataList)
		{
			switch (tabData.TabIndex)
			{
			case ERoleDevTabType.Role:
				tabData.TabIsUpgrade = !flag3 && roleDevRoleViewItemData.IsAllMaterialEnough;
				tabData.TabIsFinish = !flag3 && roleDevRoleViewItemData.IsFinish;
				break;
			case ERoleDevTabType.Weapon:
				tabData.TabIsUpgrade = !flag3 && roleDevWeaponViewItemData.DevItemData.IsAllMaterialEnough && roleDevWeaponViewItemData.IsWeaponHighQuality;
				tabData.TabIsFinish = !flag3 && roleDevWeaponViewItemData.DevItemData.IsFinish;
				break;
			case ERoleDevTabType.Phantom:
				tabData.TabIsUpgrade = false;
				tabData.TabIsFinish = false;
				break;
			case ERoleDevTabType.Skill:
				tabData.TabIsUpgrade = !flag3 && roleDevSkillViewItemData.IsCurrentPlanAllMaterialEnough;
				tabData.TabIsFinish = !flag3 && roleDevSkillViewItemData.IsPerfectPlanFinished;
				break;
			}
		}
		TabItemLayout.RefreshWithoutDataSync();
	}

	private RoleDevSelectionMediumItemGrid InitNewRoleItem()
	{
		RoleDevSelectionMediumItemGrid roleDevSelectionMediumItemGrid = new RoleDevSelectionMediumItemGrid();
		roleDevSelectionMediumItemGrid.BindOnExtendToggleStateChanged((MediumItemGridExtendCallback callbackParameter) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			EToggleState state = callbackParameter.State;
			RoleDisplayModelBase data = callbackParameter.Data as RoleDisplayModelBase;
			OnNewRoleItemToggleChanged(state, data);
		});
		roleDevSelectionMediumItemGrid.BindOnCanExecuteChange(CanExecuteChangeFunctionForNew);
		return roleDevSelectionMediumItemGrid;
	}

	private void OnPlanChangeCallback(RoleDevSkillViewItemDataBase data)
	{
		UpdateTabList();
	}

	private void UpdateList(List<RoleDataBase> list, bool isOutSideChange, EFilterSortType operationType)
	{
		List<RoleDataBase> list2 = SortPinnedRolesToFront(list);
		RoleDevViewModelInstance.SetRoleDataList(list2);
		RestoreOwnListSelection(list2, isOutSideChange, operationType);
	}

	private List<RoleDataBase> SortPinnedRolesToFront(List<RoleDataBase> roleList)
	{
		int devTargetRoleId = RoleDevModel.Instance.DevTargetRoleId;
		if (devTargetRoleId == 0)
		{
			return roleList;
		}
		List<RoleDataBase> list = new List<RoleDataBase>();
		List<RoleDataBase> list2 = new List<RoleDataBase>();
		foreach (RoleDataBase role in roleList)
		{
			if (role.GetRoleId() == devTargetRoleId)
			{
				list.Add(role);
			}
			else
			{
				list2.Add(role);
			}
		}
		List<RoleDataBase> list3 = new List<RoleDataBase>();
		list3.AddRange(list);
		list3.AddRange(list2);
		return list3;
	}

	private void RestoreOwnListSelection(List<RoleDataBase> roleList, bool isOutSideChange, EFilterSortType operationType)
	{
		if (FilterSortEntranceRefreshLock)
		{
			return;
		}
		ConfigRoleLayout.RefreshByData(roleList, () =>
		{
			if (CurSelectRoleListType == ERoleListType.OwnList)
			{
				ConfigRoleLayout.SelectGridProxyByKey(CurSelectRoleId);
			}
		}, playGridAnim: true);
	}

	private ERoleDevTabType GetTargetTabType()
	{
		if (!RoleModel.Instance.IsRoleOwned(CurSelectRoleId))
		{
			return ERoleDevTabType.Role;
		}
		if (RoleDevViewModelInstance.RoleDevRoleViewItemData == null || !RoleDevViewModelInstance.RoleDevRoleViewItemData.RoleLevelIsMax)
		{
			return ERoleDevTabType.Role;
		}
		if (RoleDevViewModelInstance.RoleDevWeaponViewItemData == null || !RoleDevViewModelInstance.RoleDevWeaponViewItemData.DevItemData.WeaponIsMaxLevel)
		{
			return ERoleDevTabType.Weapon;
		}
		return ERoleDevTabType.Phantom;
	}

	private void UpdatePropertyText(int roleId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(9);
		if (RoleDevUtils.GetRoleTypeTagByRoleId(roleId) == ERoleTypeTag.Forecast)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId);
		if (roleDevProjectConfig.HasValue)
		{
			RoleDevProject value = roleDevProjectConfig.Value;
			if (value.KeyProperty != 0)
			{
				RoleDevConfig instance = RoleDevConfig.Instance;
				value = roleDevProjectConfig.Value;
				Nullable propertyIndexConfigByIndex = instance.GetPropertyIndexConfigByIndex(value.KeyProperty);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(true);
				}
				value = roleDevProjectConfig.Value;
				string text2;
				if (value.PropertyValue(0) != 1)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					value = roleDevProjectConfig.Value;
					defaultInterpolatedStringHandler.AppendFormatted((double)value.PropertyValue(1) / 100.0, "F1");
					defaultInterpolatedStringHandler.AppendLiteral("%");
					text2 = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					value = roleDevProjectConfig.Value;
					text2 = value.PropertyValue(1).ToString();
				}
				string text3 = text2;
				PropertyIndex value2 = propertyIndexConfigByIndex.Value;
				string text4 = ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null) + " " + text3;
				string text5 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RoleProject_TargetProperty", (string)null), new string[1] { text4 });
				if (text != null)
				{
					text.SetText(text5, true);
				}
				return;
			}
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void SelectRoleByRoleDataBase(RoleDataBase roleData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = roleData.GetRoleConfig();
		SelectRole(roleConfig.Id, ERoleListType.OwnList);
	}

	private void SelectRoleByDisplayModelData(RoleDisplayModelBase roleData)
	{
		SelectRole(roleData.Id, ERoleListType.NewList);
	}

	private void SelectRole(int roleId, ERoleListType listType)
	{
		if (listType == ERoleListType.OwnList)
		{
			ConfigRoleLayout.SelectGridProxyByKey(roleId);
		}
		else if (RoleDevViewModelInstance.HotRoleDataList.FindIndex((RoleDisplayModelBase data) => data.Id == roleId) != -1)
		{
			NewRoleLayout.SelectGridProxyByKey(roleId);
		}
		UpdateRoleViewAfterSelect(roleId, listType);
		UpdateTabList();
		UpdateTabStates(CurSelectTab);
		SelectTabByTabType(CurSelectTab);
	}

	private void SetDevelopTag(int roleId, ERoleListType listType)
	{
		if (DevelopTagItem != null)
		{
			ERoleTypeTag eRoleTypeTag = ERoleTypeTag.None;
			eRoleTypeTag = ((listType != ERoleListType.OwnList) ? (RoleDevViewModelInstance.HotRoleDataList.Find((RoleDisplayModelBase model) => model.Id == roleId)?.TypeTag ?? ERoleTypeTag.None) : RoleDevUtils.GetRoleTypeTagByRoleId(roleId));
			DevelopTagItem.SetData(eRoleTypeTag);
		}
	}

	private void UpdateRoleViewAfterSelect(int roleId, ERoleListType listType)
	{
		SetRoleData(roleId, listType);
		RefreshRoleName(roleId);
		RefreshRoleTexture(roleId);
		RefreshElementIcon(roleId);
		SetDevelopTag(roleId, listType);
		UpdatePropertyText(roleId);
		RefreshRoleMarkToggle(roleId);
		RefreshCurrentTabView();
	}

	private void RefreshRoleMarkToggle(int roleId)
	{
		RefreshRoleMarkToggleActive(roleId);
		RefreshRoleMarkToggleByTempData();
	}

	private void RefreshCurrentTabView()
	{
		switch (CurSelectTab)
		{
		case ERoleDevTabType.Role:
		{
			RoleDevRoleViewItemDataBase roleDevRoleViewItemData = RoleDevViewModelInstance.RoleDevRoleViewItemData;
			if (roleDevRoleViewItemData != null)
			{
				RoleViewItem?.Refresh(roleDevRoleViewItemData);
			}
			break;
		}
		case ERoleDevTabType.Weapon:
		{
			RoleDevWeaponViewItemDataBase roleDevWeaponViewItemData = RoleDevViewModelInstance.RoleDevWeaponViewItemData;
			if (roleDevWeaponViewItemData != null)
			{
				WeaponViewItem?.RefreshByData(roleDevWeaponViewItemData);
			}
			break;
		}
		case ERoleDevTabType.Phantom:
		{
			RoleDevPhantomViewItemDataBase roleDevPhantomViewItemData = RoleDevViewModelInstance.RoleDevPhantomViewItemData;
			if (roleDevPhantomViewItemData != null)
			{
				PhantomViewItem?.Refresh(roleDevPhantomViewItemData);
			}
			break;
		}
		case ERoleDevTabType.Skill:
		{
			RoleDevSkillViewItemDataBase roleDevSkillViewItemData = RoleDevViewModelInstance.RoleDevSkillViewItemData;
			if (roleDevSkillViewItemData != null)
			{
				SkillViewItem?.Refresh(roleDevSkillViewItemData);
			}
			break;
		}
		}
	}

	private void SetRoleData(int roleId, ERoleListType type)
	{
		SetCurSelectRoleId(roleId);
		RoleDevViewModelInstance.InitAllDevItemDataByRoleId(roleId);
	}

	private void OnRoleItemToggleChanged(EToggleState state, RoleDataBase data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			RoleInfo roleConfig = data.GetRoleConfig();
			int id = roleConfig.Id;
			NewRoleLayout?.DeselectCurrentGridProxy();
			ConfigRoleLayout?.DeselectCurrentGridProxy();
			SelectRoleInLayout(id, ERoleListType.OwnList);
			PlayTabItemAnimation(CurSelectTab);
			UiViewSequence.PlayOrReplaySequenceByName("Switch");
		}
	}

	private void OnNewRoleItemToggleChanged(EToggleState state, RoleDisplayModelBase data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			int id = data.Id;
			NewRoleLayout?.DeselectCurrentGridProxy();
			ConfigRoleLayout?.DeselectCurrentGridProxy();
			SelectRoleInLayout(id, ERoleListType.NewList);
			PlayTabItemAnimation(CurSelectTab);
			UiViewSequence.PlayOrReplaySequenceByName("Switch");
		}
	}

	private void SelectRoleInLayout(int roleId, ERoleListType fromListType)
	{
		SetCurSelectRoleId(roleId);
		SetCurSelectRoleListType(fromListType);
		if (fromListType == ERoleListType.OwnList)
		{
			RoleDataBase roleDataBase = RoleDevViewModelInstance.RoleDataList.Find((RoleDataBase data) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				RoleInfo roleConfig = data.GetRoleConfig();
				return roleConfig.Id == roleId;
			});
			if (roleDataBase != null)
			{
				SelectRoleByRoleDataBase(roleDataBase);
			}
		}
		else
		{
			RoleDisplayModelBase roleDisplayModelBase = RoleDevViewModelInstance.HotRoleDataList.Find((RoleDisplayModelBase model) => model.Id == roleId);
			if (roleDisplayModelBase != null)
			{
				SelectRoleByDisplayModelData(roleDisplayModelBase);
			}
		}
	}

	private bool CanExecuteChangeFunctionForOwn(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		RoleInfo roleConfig = (data as RoleDataBase).GetRoleConfig();
		int id = roleConfig.Id;
		if ((int)state == 1 && CurSelectRoleListType == ERoleListType.OwnList)
		{
			return CurSelectRoleId != id;
		}
		return true;
	}

	private bool CanExecuteChangeFunctionForNew(object data, bool isForceSelected, EToggleState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		int id = (data as RoleDisplayModelBase).Id;
		if ((int)state == 1 && CurSelectRoleListType == ERoleListType.NewList)
		{
			return CurSelectRoleId != id;
		}
		return true;
	}

	private RoleDevRootTabItem InitTabItem()
	{
		RoleDevRootTabItem roleDevRootTabItem = new RoleDevRootTabItem();
		roleDevRootTabItem.OnClickToggleCallBack = OnClickTabItem;
		roleDevRootTabItem.CanClickCallBack = CanClickTabItem;
		TabItems.Add(roleDevRootTabItem);
		return roleDevRootTabItem;
	}

	private void OnClickTabItem(int tabType)
	{
		SelectTabByTabType((ERoleDevTabType)tabType);
		PlayTabItemAnimation((ERoleDevTabType)tabType);
	}

	private bool CanClickTabItem(int tabType, EToggleState toggleState)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (!CurSelectTabInternal.HasValue)
		{
			return true;
		}
		if (tabType == (int)CurSelectTabInternal.Value && (int)toggleState == 1)
		{
			return false;
		}
		return true;
	}

	private void SelectTabByTabType(ERoleDevTabType tabType)
	{
		SetCurSelectTab((int)tabType);
		RefreshTabPanel(tabType);
		ERoleDevMainPage mainPage = RoleDevDefine.tabTypeToMainPageMap[(CSharpScript.Game.Module.RoleDev.ERoleDevTabType)tabType];
		RoleDevController.Instance.LogRoleDevPageClick(CurSelectRoleId, mainPage);
	}

	private void PlayTabItemAnimation(ERoleDevTabType tabType)
	{
		switch (tabType)
		{
		case ERoleDevTabType.Role:
			PlayRoleViewAnimation();
			break;
		case ERoleDevTabType.Weapon:
			PlayWeaponViewAnimation();
			break;
		case ERoleDevTabType.Phantom:
			PlayPhantomViewAnimation();
			break;
		case ERoleDevTabType.Skill:
			PlaySkillViewAnimation();
			break;
		}
	}

	private void PlayRoleViewAnimation()
	{
		RoleViewItem?.UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	private void PlayWeaponViewAnimation()
	{
		WeaponViewItem?.UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	private void PlayPhantomViewAnimation()
	{
		PhantomViewItem?.UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	private void PlaySkillViewAnimation()
	{
		SkillViewItem?.UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	private void RefreshTabPanel(ERoleDevTabType index)
	{
		UpdateTabStates(index);
		RefreshContentByTab();
	}

	private void UpdateTabStates(ERoleDevTabType activeIndex)
	{
		TabItemLayout?.SelectGridProxy((int)activeIndex);
	}

	private void RefreshContentByTab()
	{
		bool flag = RoleDevUtils.GetRoleTypeTagByRoleId(CurSelectRoleId) == ERoleTypeTag.Forecast;
		GetItem(21).SetUIActive(!flag);
		ERoleDevTabType curSelectTab = CurSelectTab;
		bool flag2 = curSelectTab == ERoleDevTabType.Role;
		GetItem(13).SetUIActive(flag2);
		GetItem(14).SetUIActive(flag2);
		RoleViewItem?.SetUiActive(flag2);
		bool flag3 = curSelectTab == ERoleDevTabType.Weapon;
		GetItem(17).SetUIActive(flag3);
		GetItem(18).SetUIActive(flag3);
		WeaponViewItem?.SetUiActive(flag3);
		bool flag4 = curSelectTab == ERoleDevTabType.Phantom;
		if (flag & flag4)
		{
			GetItem(19).SetUIActive(false);
			GetItem(20).SetUIActive(false);
			PhantomViewItem?.SetUiActive(visibility: false);
			GetItem(21).SetUIActive(true);
		}
		else
		{
			GetItem(19).SetUIActive(flag4);
			GetItem(20).SetUIActive(flag4);
			PhantomViewItem?.SetUiActive(flag4);
			GetItem(21).SetUIActive(false);
		}
		bool flag5 = curSelectTab == ERoleDevTabType.Skill;
		GetItem(15).SetUIActive(flag5);
		GetItem(16).SetUIActive(flag5);
		SkillViewItem?.SetUiActive(flag5);
		RefreshCurrentTabView();
	}

	private void RefreshRoleName(int roleId)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevUtils.GetRoleTypeTagByRoleId(roleId) == ERoleTypeTag.Forecast)
		{
			IRoleDevProsProjectConfig roleDevProsProjectConfig = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId);
			GetText(6).SetText(roleDevProsProjectConfig.RoleName, true);
		}
		else
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
			LguiUtil.Instance.SetLocalTextNew(GetText(6), value.Name);
		}
	}

	private void RefreshRoleTexture(int roleId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(5);
		if (RoleDevUtils.GetRoleTypeTagByRoleId(roleId) == ERoleTypeTag.Forecast)
		{
			string roleHeadIconSmall = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId).RoleHeadIconSmall;
			SetTextureByPath(roleHeadIconSmall, texture);
		}
		else
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
			int value2 = RoleModel.Instance.GetRoleInstanceById(roleId)?.GetRoleSkinId() ?? 0;
			SetRoleIconByRoleIdOrSkinId(value.RoleHeadIcon, texture, roleId, value2);
		}
	}

	private void RefreshRoleMarkToggleActive(int roleId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = RoleModel.Instance.IsRoleOwned(roleId);
		((ULGUIBehaviour)GetExtendToggle(22)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void OnClickToggleRoleMark(EToggleState toggleState)
	{
		int curSelectRoleId = CurSelectRoleId;
		if (RoleModel.Instance.IsRoleOwned(curSelectRoleId))
		{
			int tempRoleMarkRoleId = TempRoleMarkRoleId;
			int num = 0;
			num = ((tempRoleMarkRoleId != curSelectRoleId) ? curSelectRoleId : 0);
			RoleDevController.Instance.RequestRecordRoleMarkOperation(num);
			RefreshRoleMarkToggleByTempData(num);
		}
	}

	private void SetTempRoleMarkRoleId(int roleId)
	{
		TempRoleMarkRoleIdInternal = roleId;
	}

	private void RefreshRoleMarkToggleByTempData(int? expectedMarkRoleId = null)
	{
		int curSelectRoleId = CurSelectRoleId;
		bool flag = (expectedMarkRoleId ?? TempRoleMarkRoleId) == curSelectRoleId;
		SetRoleMarkToggleState((EToggleState)(flag ? 1 : 0));
	}

	private void SetRoleMarkToggleState(EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(22);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(state, false, false, false);
		}
	}

	private void RefreshElementIcon(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevUtils.GetRoleTypeTagByRoleId(roleId) != ERoleTypeTag.Forecast)
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
			int elementId = value.ElementId;
			ElementSuitItem?.Refresh(elementId, isSelected: false, 0);
		}
		else
		{
			int elementId2 = RoleDevConfig.Instance.GetRoleDevProsProjectConfig(roleId).ElementId;
			ElementSuitItem?.Refresh(elementId2, isSelected: false, 0);
		}
	}

	public void SetCurSelectRoleId(int roleId)
	{
		CurSelectRoleIdInternal = roleId;
	}

	public void SetCurSelectTab(int value)
	{
		CurSelectTabInternal = (ERoleDevTabType)value;
	}

	public void SetCurSelectRoleListType(ERoleListType value)
	{
		CurSelectRoleListTypeInternal = value;
	}

	public void SetIsFirstEnter(bool value)
	{
		IsFirstEnterInternal = value;
	}

	public void ClearCache()
	{
		CurSelectRoleIdInternal = 0;
		CurSelectTabInternal = null;
		TempRoleMarkRoleIdInternal = 0;
	}

	protected override void OnBeforeDestroy()
	{
		ShowRoleUiModel();
		ClearCache();
	}
}
