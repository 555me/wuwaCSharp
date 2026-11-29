using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopRootView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponentType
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
		ToggleRoleMark,
		IntroductionBtn,
		ScrollView,
		OverviewPanel,
		ToggleText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaptainItem_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopRootView _003C_003E4__this;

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
			RoleDevelopRootView roleDevelopRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopRootView.CaptainItem = new PopupCaptionItem();
					roleDevelopRootView.CaptainItem.SetCloseCallBack(roleDevelopRootView.OnCloseButtonClick);
					UniTask val = roleDevelopRootView.CaptainItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopRootView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaptainItem_003Ed__34>(ref val2, ref this);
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
				roleDevelopRootView.CaptainItem.SetTitleByTextIdAndArgNew("RoleProject_Name");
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
	private struct _003CInitRoleDevelopTagItem_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopRootView _003C_003E4__this;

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
			RoleDevelopRootView roleDevelopRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopRootView.RoleDevelopTagItem = new RoleDevelopTagItem();
					UniTask val = roleDevelopRootView.RoleDevelopTagItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopRootView.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDevelopTagItem_003Ed__35>(ref val2, ref this);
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
	private struct _003CInitRoleDevelopViewItem_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopRootView _003C_003E4__this;

		private RoleDevelopProjectRolePanel _003CrolePanel_003E5__2;

		private UUIItem _003CroleLayout_003E5__3;

		private UUIItem _003CroleScrollView_003E5__4;

		private RoleDevelopProjectWeaponPanel _003CweaponPanel_003E5__5;

		private UUIItem _003CweaponLayout_003E5__6;

		private UUIItem _003CweaponScrollView_003E5__7;

		private RoleDevelopProjectPhantomPanel _003CphantomPanel_003E5__8;

		private UUIItem _003CphantomLayout_003E5__9;

		private UUIItem _003CphantomScrollView_003E5__10;

		private RoleDevelopProjectSkillPanel _003CskillPanel_003E5__11;

		private UUIItem _003CskillLayout_003E5__12;

		private UUIItem _003CskillScrollView_003E5__13;

		private RoleDevelopProjectOverviewPanel _003CoverviewPanel_003E5__14;

		private UUIItem _003CoverviewLayout_003E5__15;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0383: Unknown result type (might be due to invalid IL or missing references)
			//IL_0388: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopRootView roleDevelopRootView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003CrolePanel_003E5__2 = new RoleDevelopProjectRolePanel();
					_003CroleLayout_003E5__3 = roleDevelopRootView.GetItem(12);
					_003CroleScrollView_003E5__4 = roleDevelopRootView.GetItem(13);
					val2 = _003CrolePanel_003E5__2.CreateThenShowByResourceIdAsync("UiItem_PlanRole", _003CroleLayout_003E5__3);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDevelopViewItem_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0183;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024f;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_031b;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_031b:
					val.GetResult();
					roleDevelopRootView.ProjectPanelMap[ERoleDevelopCategoryType.Skill] = _003CskillPanel_003E5__11;
					roleDevelopRootView.ProjectLayoutMap[ERoleDevelopCategoryType.Skill] = _003CskillLayout_003E5__12;
					roleDevelopRootView.ProjectScrollViewMap[ERoleDevelopCategoryType.Skill] = _003CskillScrollView_003E5__13;
					_003CoverviewPanel_003E5__14 = new RoleDevelopProjectOverviewPanel();
					_003CoverviewLayout_003E5__15 = roleDevelopRootView.GetItem(24);
					val2 = _003CoverviewPanel_003E5__14.CreateThenShowByResourceIdAsync("UiItem_PlanOverview", _003CoverviewLayout_003E5__15);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDevelopViewItem_003Ed__38>(ref val, ref this);
						return;
					}
					break;
					IL_00b7:
					val.GetResult();
					roleDevelopRootView.ProjectPanelMap[ERoleDevelopCategoryType.Role] = _003CrolePanel_003E5__2;
					roleDevelopRootView.ProjectLayoutMap[ERoleDevelopCategoryType.Role] = _003CroleLayout_003E5__3;
					roleDevelopRootView.ProjectScrollViewMap[ERoleDevelopCategoryType.Role] = _003CroleScrollView_003E5__4;
					_003CweaponPanel_003E5__5 = new RoleDevelopProjectWeaponPanel();
					_003CweaponLayout_003E5__6 = roleDevelopRootView.GetItem(16);
					_003CweaponScrollView_003E5__7 = roleDevelopRootView.GetItem(17);
					val2 = _003CweaponPanel_003E5__5.CreateThenShowByResourceIdAsync("UiItem_PlanWeapon", _003CweaponLayout_003E5__6);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDevelopViewItem_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0183;
					IL_024f:
					val.GetResult();
					roleDevelopRootView.ProjectPanelMap[ERoleDevelopCategoryType.Phantom] = _003CphantomPanel_003E5__8;
					roleDevelopRootView.ProjectLayoutMap[ERoleDevelopCategoryType.Phantom] = _003CphantomLayout_003E5__9;
					roleDevelopRootView.ProjectScrollViewMap[ERoleDevelopCategoryType.Phantom] = _003CphantomScrollView_003E5__10;
					_003CskillPanel_003E5__11 = new RoleDevelopProjectSkillPanel();
					_003CskillLayout_003E5__12 = roleDevelopRootView.GetItem(14);
					_003CskillScrollView_003E5__13 = roleDevelopRootView.GetItem(15);
					val2 = _003CskillPanel_003E5__11.CreateThenShowByResourceIdAsync("UiItem_PlanRoleSkill", _003CskillLayout_003E5__12);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDevelopViewItem_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_031b;
					IL_0183:
					val.GetResult();
					roleDevelopRootView.ProjectPanelMap[ERoleDevelopCategoryType.Weapon] = _003CweaponPanel_003E5__5;
					roleDevelopRootView.ProjectLayoutMap[ERoleDevelopCategoryType.Weapon] = _003CweaponLayout_003E5__6;
					roleDevelopRootView.ProjectScrollViewMap[ERoleDevelopCategoryType.Weapon] = _003CweaponScrollView_003E5__7;
					_003CphantomPanel_003E5__8 = new RoleDevelopProjectPhantomPanel();
					_003CphantomLayout_003E5__9 = roleDevelopRootView.GetItem(18);
					_003CphantomScrollView_003E5__10 = roleDevelopRootView.GetItem(19);
					val2 = _003CphantomPanel_003E5__8.CreateThenShowByResourceIdAsync("UiItem_PlanVision", _003CphantomLayout_003E5__9);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDevelopViewItem_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_024f;
				}
				val.GetResult();
				_003CoverviewPanel_003E5__14.SetSwitchCategoryCallback(roleDevelopRootView.SwitchCategory);
				roleDevelopRootView.ProjectPanelMap[ERoleDevelopCategoryType.Overview] = _003CoverviewPanel_003E5__14;
				roleDevelopRootView.ProjectLayoutMap[ERoleDevelopCategoryType.Overview] = _003CoverviewLayout_003E5__15;
				roleDevelopRootView.ProjectScrollViewMap[ERoleDevelopCategoryType.Overview] = _003CoverviewLayout_003E5__15;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrolePanel_003E5__2 = null;
				_003CroleLayout_003E5__3 = null;
				_003CroleScrollView_003E5__4 = null;
				_003CweaponPanel_003E5__5 = null;
				_003CweaponLayout_003E5__6 = null;
				_003CweaponScrollView_003E5__7 = null;
				_003CphantomPanel_003E5__8 = null;
				_003CphantomLayout_003E5__9 = null;
				_003CphantomScrollView_003E5__10 = null;
				_003CskillPanel_003E5__11 = null;
				_003CskillLayout_003E5__12 = null;
				_003CskillScrollView_003E5__13 = null;
				_003CoverviewPanel_003E5__14 = null;
				_003CoverviewLayout_003E5__15 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrolePanel_003E5__2 = null;
			_003CroleLayout_003E5__3 = null;
			_003CroleScrollView_003E5__4 = null;
			_003CweaponPanel_003E5__5 = null;
			_003CweaponLayout_003E5__6 = null;
			_003CweaponScrollView_003E5__7 = null;
			_003CphantomPanel_003E5__8 = null;
			_003CphantomLayout_003E5__9 = null;
			_003CphantomScrollView_003E5__10 = null;
			_003CskillPanel_003E5__11 = null;
			_003CskillLayout_003E5__12 = null;
			_003CskillScrollView_003E5__13 = null;
			_003CoverviewPanel_003E5__14 = null;
			_003CoverviewLayout_003E5__15 = null;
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
	private struct _003CInitRoleElementItem_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopRootView roleDevelopRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleDevelopRootView.ElementItem = new CommonElementItem();
					UniTask val = roleDevelopRootView.ElementItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopRootView.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleElementItem_003Ed__36>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopRootView roleDevelopRootView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					roleDevelopRootView.InitData();
					RoleController.Instance.RequestRoleDevelopVisionRecommendData();
					val2 = RoleController.Instance.RequestRoleDevelopDependentData();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_0093;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014f;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ad;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01ad:
					val.GetResult();
					roleDevelopRootView.InitRoleDevelopCategoryItem();
					val2 = roleDevelopRootView.InitRoleDevelopViewItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					break;
					IL_0093:
					val.GetResult();
					val2 = roleDevelopRootView.InitCaptainItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00f1;
					IL_014f:
					val.GetResult();
					val2 = roleDevelopRootView.InitRoleElementItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_01ad;
					IL_00f1:
					val.GetResult();
					val2 = roleDevelopRootView.InitRoleDevelopTagItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_014f;
				}
				val.GetResult();
				roleDevelopRootView.InitRoleGridLayout();
				roleDevelopRootView.InitSortEntrance();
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

	private PopupCaptionItem CaptainItem;

	private GenericLayout<RoleDevelopHotRoleGridItem, RoleDevelopData> HotRoleLayout;

	private GenericLayout<RoleDevelopGridItem, RoleDevelopData> RoleLayout;

	private RoleDevelopData? CurSelectRoleDevelopData;

	private bool IsSelectedFromHotRole;

	private RoleDevelopTagItem RoleDevelopTagItem;

	private ERoleDevelopCategoryType? CurSelectCategoryType;

	private GenericLayout<RoleDevelopCategoryItem, RoleDevelopCategoryData> CategoryLayout;

	private CommonElementItem ElementItem;

	private FilterSortEntrance<RoleDataBase> FilterSortEntrance;

	private List<RoleDataBase> RoleDataList = new List<RoleDataBase>();

	private List<RoleDevelopData> RoleDevelopDataList = new List<RoleDevelopData>();

	private Dictionary<ERoleDevelopCategoryType, RoleDevelopProjectBasePanel> ProjectPanelMap = new Dictionary<ERoleDevelopCategoryType, RoleDevelopProjectBasePanel>();

	private Dictionary<ERoleDevelopCategoryType, UUIItem> ProjectLayoutMap = new Dictionary<ERoleDevelopCategoryType, UUIItem>();

	private Dictionary<ERoleDevelopCategoryType, UUIItem> ProjectScrollViewMap = new Dictionary<ERoleDevelopCategoryType, UUIItem>();

	private bool RefreshOnShow;

	private bool NeedRebuildDataOnShow;

	private bool? LastOverviewAvailable;

	private bool IsFirstRoleSelect = true;

	private (int RoleId, ERoleDevelopCategoryType CategoryType)? LastLogPage;

	private RoleViewViewModel? ViewModel;

	protected override void OnRegisterComponent()
	{
		int num = 26;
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
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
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
		span[num2] = (21, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (21, new Action<EToggleState>(OnClickToggleRoleMark));
		num++;
		span2[num] = (22, new Action(OnIntroductionBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(22)).RootUIComp.Get().SetUIActive(true);
		RefreshRoleGridLayout();
		RefreshHotRoleGridLayout();
		RefreshRoleDevelopCategoryLayout();
		EventSystem.Instance.Add(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Add<int>(EEventName.ActiveRole, OnActiveRole);
	}

	protected override void OnHandleLoadScene()
	{
		if (!UiSceneManager.Instance.HasRoleSystemRoleActor())
		{
			int value = RoleModel.Instance.GetCurSelectMainRoleId().Value;
			ViewModel = new RoleViewViewModel(value, isNeedLoadRole: true);
			ViewModel.HandleLoadScene(null);
		}
	}

	protected override void OnHandleReleaseScene()
	{
		TryReleaseScene();
	}

	private void TryReleaseScene()
	{
		if (ViewModel != null)
		{
			ViewModel.HandleReleaseScene();
		}
		ViewModel = null;
	}

	protected override void OnBeforeDestroy()
	{
		TryReleaseScene();
		TryShowUiRoleModel();
		EventSystem.Instance.Remove(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Remove<int>(EEventName.ActiveRole, OnActiveRole);
	}

	protected override void OnBeforeShow()
	{
		TryHideUiRoleModel();
		if (NeedRebuildDataOnShow)
		{
			RoleDevelopDataList = RoleDevelopModel.Instance.GetNormalRoleDevelopData();
			RoleDataList = new List<RoleDataBase>();
			RefreshRoleGridLayout();
			RefreshHotRoleGridLayout();
		}
		NeedRebuildDataOnShow = false;
		if (RefreshOnShow)
		{
			TryRefreshCategoryLayoutByOverviewState();
			RefreshTitleView();
			RefreshProjectView();
			RefreshCategoryHint();
			RoleLayout.RefreshWithoutDataSync();
			HotRoleLayout.RefreshWithoutDataSync();
		}
		RefreshOnShow = false;
	}

	protected override void OnBeforeHide()
	{
		RefreshOnShow = true;
	}

	private void InitData()
	{
		RoleDevelopDataList = RoleDevelopModel.Instance.GetNormalRoleDevelopData();
		List<RoleDevelopData> allHotRoleDevelopData = RoleDevelopModel.Instance.GetAllHotRoleDevelopData();
		int? roleId = (OpenParam as RoleDevelopRootViewData)?.RoleId;
		if (roleId.HasValue && roleId.GetValueOrDefault() != 0)
		{
			CurSelectRoleDevelopData = RoleDevelopDataList.Find((RoleDevelopData data) => data.GetId() == roleId.Value) ?? allHotRoleDevelopData.Find((RoleDevelopData data) => data.GetId() == roleId.Value);
		}
	}

	private void InitSortEntrance()
	{
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(GetItem(4), OnUpdateSortList);
	}

	[AsyncStateMachine(typeof(_003CInitCaptainItem_003Ed__34))]
	private UniTask InitCaptainItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaptainItem_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaptainItem_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleDevelopTagItem_003Ed__35))]
	private UniTask InitRoleDevelopTagItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleDevelopTagItem_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleDevelopTagItem_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleElementItem_003Ed__36))]
	private UniTask InitRoleElementItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleElementItem_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleElementItem_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitRoleDevelopCategoryItem()
	{
		CategoryLayout = new GenericLayout<RoleDevelopCategoryItem, RoleDevelopCategoryData>((UUILayoutBase)(object)GetHorizontalLayout(10), CreateRoleDevelopCategoryItem);
	}

	[AsyncStateMachine(typeof(_003CInitRoleDevelopViewItem_003Ed__38))]
	private UniTask InitRoleDevelopViewItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleDevelopViewItem_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleDevelopViewItem_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshCategoryHint()
	{
		List<RoleDevelopCategoryItem> layoutItemList = CategoryLayout.GetLayoutItemList();
		RoleDevelopProjectBaseData projectData = CurSelectRoleDevelopData.GetProjectData();
		foreach (RoleDevelopCategoryItem item in layoutItemList)
		{
			item.RefreshHint(RoleDevelopUtil.GetCategoryHintType(projectData, item.CategoryType));
		}
	}

	private void InitRoleGridLayout()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		HotRoleLayout = new GenericLayout<RoleDevelopHotRoleGridItem, RoleDevelopData>((UUILayoutBase)(object)GetGridLayout(1), CreateHotRoleGridItem, (AUIBaseActor)owner);
		RoleLayout = new GenericLayout<RoleDevelopGridItem, RoleDevelopData>((UUILayoutBase)(object)GetGridLayout(2), CreateRoleGridItem, (AUIBaseActor)owner);
	}

	private void TryShowUiRoleModel()
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor != null)
		{
			UiModelBase model = roleSystemRoleActor.Model;
			UiModelUtil.Instance.StopFade(model);
			UiModelUtil.Instance.SetDitherEffect(model, 1f);
			UiModelUtil.Instance.SetVisible(model, visible: true);
		}
	}

	private void TryHideUiRoleModel()
	{
		TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
		if (roleSystemRoleActor != null)
		{
			UiModelBase model = roleSystemRoleActor.Model;
			UiModelUtil.Instance.StopFade(model);
			UiModelUtil.Instance.SetDitherEffect(model, 0f);
			UiModelUtil.Instance.SetVisible(model, visible: false);
		}
	}

	private void RefreshRoleGridLayout()
	{
		List<RoleDevelopData> roleDevelopDataList = RoleDevelopDataList;
		if (RoleDataList.Count <= 0)
		{
			foreach (RoleDevelopData item in roleDevelopDataList)
			{
				int id = item.GetId();
				RoleInstance roleInstance = RoleModel.Instance.GetRoleInstanceById(id);
				if (roleInstance == null)
				{
					roleInstance = new RoleInstance(id);
				}
				RoleDataList.Add(roleInstance);
			}
			FilterSortEntrance.UpdateData(EFilterSortGroupId.RoleDev, RoleDataList);
		}
		else
		{
			RoleLayout.RefreshByData(RoleDevelopDataList, OnRoleGridLayoutRefresh, playGridAnim: true);
		}
	}

	private void RefreshHotRoleGridLayout()
	{
		List<RoleDevelopData> allHotRoleDevelopData = RoleDevelopModel.Instance.GetAllHotRoleDevelopData(sort: true);
		if (allHotRoleDevelopData.Count <= 0)
		{
			HotRoleLayout.SetActive(bActive: false);
			return;
		}
		HotRoleLayout.SetActive(bActive: true);
		HotRoleLayout.RefreshByData(allHotRoleDevelopData, OnHotRoleGridLayoutRefresh, playGridAnim: true);
	}

	private void RefreshRoleDevelopCategoryLayout()
	{
		bool flag = IsOverviewAvailable();
		List<RoleDevelopCategoryData> list = new List<RoleDevelopCategoryData>();
		foreach (RoleDevelopCategoryData item in RoleDevelopDefine.roleDevelopCategoryConfig)
		{
			if (item.CategoryType != ERoleDevelopCategoryType.Overview || flag)
			{
				list.Add(item);
			}
		}
		RoleDevelopRootViewData roleDevelopRootViewData = OpenParam as RoleDevelopRootViewData;
		if (!CurSelectCategoryType.HasValue)
		{
			CurSelectCategoryType = roleDevelopRootViewData?.CategoryType ?? GetDefaultCategoryType(flag);
		}
		if (CurSelectRoleDevelopData != null && CurSelectCategoryType == ERoleDevelopCategoryType.Overview && !flag)
		{
			CurSelectCategoryType = ERoleDevelopCategoryType.Role;
		}
		LastOverviewAvailable = flag;
		CategoryLayout.RefreshByData(list, () =>
		{
			CategoryLayout.SelectGridProxyByKey(CurSelectCategoryType.Value, fireEvent: true);
			if (CurSelectRoleDevelopData != null)
			{
				RefreshCategoryHint();
			}
		});
	}

	private bool IsOverviewAvailable()
	{
		if (CurSelectRoleDevelopData == null)
		{
			return false;
		}
		return RoleModel.Instance.IsRoleOwned(CurSelectRoleDevelopData.GetId());
	}

	private ERoleDevelopCategoryType GetDefaultCategoryType(bool isOverviewAvailable)
	{
		if (!isOverviewAvailable)
		{
			return ERoleDevelopCategoryType.Role;
		}
		return ERoleDevelopCategoryType.Overview;
	}

	private void ResetCategoryToDefaultOnRoleChange()
	{
		if (IsFirstRoleSelect)
		{
			IsFirstRoleSelect = false;
			RoleDevelopRootViewData obj = OpenParam as RoleDevelopRootViewData;
			if (obj != null && obj.CategoryType.HasValue)
			{
				TryRefreshCategoryLayoutByOverviewState();
				return;
			}
		}
		bool flag = IsOverviewAvailable();
		ERoleDevelopCategoryType defaultCategoryType = GetDefaultCategoryType(flag);
		if (LastOverviewAvailable != flag)
		{
			CurSelectCategoryType = defaultCategoryType;
			RefreshRoleDevelopCategoryLayout();
		}
		else if (CurSelectCategoryType != defaultCategoryType)
		{
			CurSelectCategoryType = defaultCategoryType;
			CategoryLayout.DeselectCurrentGridProxy();
			CategoryLayout.SelectGridProxyByKey(defaultCategoryType);
		}
	}

	private void TryRefreshCategoryLayoutByOverviewState()
	{
		if (LastOverviewAvailable != IsOverviewAvailable())
		{
			RefreshRoleDevelopCategoryLayout();
		}
	}

	private void RefreshTitleView()
	{
		if (CurSelectRoleDevelopData != null)
		{
			RoleDevelopRoleBaseData developRoleData = CurSelectRoleDevelopData.GetDevelopRoleData();
			GetText(6).SetText(developRoleData.GetName(), true);
			SetTextureByPath(developRoleData.GetRoleSmallIconPath(), GetTexture(5));
			ElementItem.Refresh(developRoleData.GetElementId(), isSelected: false, 0);
			RoleDevelopTagItem.RefreshByData(CurSelectRoleDevelopData.GetHotRoleTag());
			RefreshRoleMarkToggle();
		}
	}

	private void RefreshProjectView(bool forceRefresh = false)
	{
		if (CurSelectRoleDevelopData == null || !CurSelectCategoryType.HasValue)
		{
			return;
		}
		ERoleDevelopCategoryType key;
		UUIItem value;
		foreach (KeyValuePair<ERoleDevelopCategoryType, UUIItem> item in ProjectLayoutMap)
		{
			item.Deconstruct(out key, out value);
			ERoleDevelopCategoryType eRoleDevelopCategoryType = key;
			value.SetUIActive(eRoleDevelopCategoryType == CurSelectCategoryType.Value);
		}
		foreach (KeyValuePair<ERoleDevelopCategoryType, UUIItem> item2 in ProjectScrollViewMap)
		{
			item2.Deconstruct(out key, out value);
			ERoleDevelopCategoryType eRoleDevelopCategoryType2 = key;
			value.SetUIActive(eRoleDevelopCategoryType2 == CurSelectCategoryType.Value);
		}
		foreach (KeyValuePair<ERoleDevelopCategoryType, RoleDevelopProjectBasePanel> item3 in ProjectPanelMap)
		{
			item3.Deconstruct(out key, out var value2);
			ERoleDevelopCategoryType eRoleDevelopCategoryType3 = key;
			value2.RefreshView(CurSelectRoleDevelopData, forceRefresh, eRoleDevelopCategoryType3 == CurSelectCategoryType.Value);
		}
		bool uIActive = CurSelectCategoryType.Value == ERoleDevelopCategoryType.Phantom && RoleDevelopUtil.IsAnyProspectRole(CurSelectRoleDevelopData.GetId());
		GetItem(20).SetUIActive(uIActive);
	}

	private void RefreshRoleMarkToggle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int id = CurSelectRoleDevelopData.GetId();
		UUIExtendToggle? extendToggle = GetExtendToggle(21);
		((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		bool flag = RoleDevelopModel.Instance.DevTargetRoleId == id;
		EToggleState val = (EToggleState)(flag ? 1 : 0);
		extendToggle.SetToggleStateForce(val, false, false, false);
		LguiUtil.Instance.SetLocalTextNew(GetText(25), flag ? "RoleProject_CancelDevelopTarget" : "RoleProject_SetDevelopTarget");
	}

	private void OnHotRoleGridItemSelected(RoleDevelopData data)
	{
		RoleLayout.DeselectCurrentGridProxy();
		HotRoleLayout.DeselectCurrentGridProxy();
		HotRoleLayout.SelectGridProxyByKey(data.GetId());
		CurSelectRoleDevelopData = data;
		IsSelectedFromHotRole = true;
		ResetCategoryToDefaultOnRoleChange();
		RefreshTitleView();
		RefreshProjectView(forceRefresh: true);
		RefreshCategoryHint();
		UiViewSequence.PlayOrReplaySequenceByName("Switch");
		PlayCurSelectPanelStartSequence();
		TryLogSwitchPage();
	}

	private void OnRoleGridItemSelected(RoleDevelopData data)
	{
		RoleLayout.DeselectCurrentGridProxy();
		HotRoleLayout.DeselectCurrentGridProxy();
		RoleLayout.SelectGridProxyByKey(data.GetId());
		CurSelectRoleDevelopData = data;
		IsSelectedFromHotRole = false;
		ResetCategoryToDefaultOnRoleChange();
		RefreshTitleView();
		RefreshProjectView(forceRefresh: true);
		RefreshCategoryHint();
		UiViewSequence.PlayOrReplaySequenceByName("Switch");
		PlayCurSelectPanelStartSequence();
		TryLogSwitchPage();
	}

	private void OnCloseButtonClick()
	{
		CloseMe();
	}

	private RoleDevelopHotRoleGridItem CreateHotRoleGridItem()
	{
		RoleDevelopHotRoleGridItem roleDevelopHotRoleGridItem = new RoleDevelopHotRoleGridItem();
		roleDevelopHotRoleGridItem.BindOnExtendToggleStateChanged(OnHotRoleGridItemToggleChanged);
		roleDevelopHotRoleGridItem.BindOnCanExecuteChange(OnHotRoleGridItemCanExecuteChange);
		return roleDevelopHotRoleGridItem;
	}

	private RoleDevelopGridItem CreateRoleGridItem()
	{
		RoleDevelopGridItem roleDevelopGridItem = new RoleDevelopGridItem();
		roleDevelopGridItem.BindOnExtendToggleStateChanged(OnRoleGridItemToggleChanged);
		roleDevelopGridItem.BindOnCanExecuteChange(OnRoleGridItemCanExecuteChange);
		return roleDevelopGridItem;
	}

	private void OnRoleGridItemToggleChanged(MediumItemGridExtendCallback callbackParameter)
	{
		OnRoleGridItemSelected((RoleDevelopData)callbackParameter.Data);
	}

	private bool OnRoleGridItemCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		if (IsSelectedFromHotRole)
		{
			return true;
		}
		return ((RoleDevelopData)data).GetId() != CurSelectRoleDevelopData?.GetId();
	}

	private void OnHotRoleGridItemToggleChanged(MediumItemGridExtendCallback callbackParameter)
	{
		OnHotRoleGridItemSelected((RoleDevelopData)callbackParameter.Data);
	}

	private bool OnHotRoleGridItemCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		if (!IsSelectedFromHotRole)
		{
			return true;
		}
		return ((RoleDevelopData)data).GetId() != CurSelectRoleDevelopData?.GetId();
	}

	private RoleDevelopCategoryItem CreateRoleDevelopCategoryItem()
	{
		RoleDevelopCategoryItem roleDevelopCategoryItem = new RoleDevelopCategoryItem();
		roleDevelopCategoryItem.SetToggleCallback(OnRoleDevelopCategoryItemToggle);
		roleDevelopCategoryItem.SetCanExecuteCallback(OnRoleDevelopCategoryItemCanExecute);
		return roleDevelopCategoryItem;
	}

	private void OnRoleDevelopCategoryItemToggle(RoleDevelopCategoryData data)
	{
		SwitchToCategory(data.CategoryType, needLog: true);
	}

	private void SwitchToCategory(ERoleDevelopCategoryType categoryType, bool needLog)
	{
		CategoryLayout.DeselectCurrentGridProxy();
		CategoryLayout.SelectGridProxyByKey(categoryType);
		CurSelectCategoryType = categoryType;
		RefreshProjectView();
		PlayCurSelectPanelStartSequence();
		TryLogSwitchPage(needLog);
	}

	private void TryLogSwitchPage(bool needLog = true)
	{
		if (CurSelectRoleDevelopData == null || !CurSelectCategoryType.HasValue)
		{
			return;
		}
		(int, ERoleDevelopCategoryType) tuple = (CurSelectRoleDevelopData.GetId(), CurSelectCategoryType.Value);
		(int, ERoleDevelopCategoryType)? lastLogPage = LastLogPage;
		(int, ERoleDevelopCategoryType) tuple2 = tuple;
		bool hasValue = lastLogPage.HasValue;
		if (hasValue)
		{
			if (!hasValue)
			{
				return;
			}
			(int, ERoleDevelopCategoryType) valueOrDefault = lastLogPage.GetValueOrDefault();
			if (valueOrDefault.Item1 == tuple2.Item1 && valueOrDefault.Item2 == tuple2.Item2)
			{
				return;
			}
		}
		LastLogPage = tuple;
		if (needLog)
		{
			RoleController.Instance.LogRoleDevelopSwitchPage(tuple.Item1, tuple.Item2);
		}
	}

	private void PlayCurSelectPanelStartSequence()
	{
		if (CurSelectCategoryType.HasValue && ProjectPanelMap.TryGetValue(CurSelectCategoryType.Value, out RoleDevelopProjectBasePanel value))
		{
			value.PlaySequenceByName("Start");
		}
	}

	public void SwitchCategory(ERoleDevelopCategoryType categoryType)
	{
		if (CurSelectCategoryType == categoryType)
		{
			return;
		}
		foreach (RoleDevelopCategoryData item in RoleDevelopDefine.roleDevelopCategoryConfig)
		{
			if (item.CategoryType == categoryType)
			{
				SwitchToCategory(item.CategoryType, needLog: false);
				break;
			}
		}
	}

	private bool OnRoleDevelopCategoryItemCanExecute(RoleDevelopCategoryData data)
	{
		return CurSelectCategoryType != data.CategoryType;
	}

	private void OnClickToggleRoleMark(EToggleState state)
	{
		int id = CurSelectRoleDevelopData.GetId();
		int roleId = ((RoleDevelopModel.Instance.DevTargetRoleId != id) ? id : 0);
		RoleDevelopProjectPhantomPanel roleDevelopProjectPhantomPanel = (RoleDevelopProjectPhantomPanel)ProjectPanelMap[ERoleDevelopCategoryType.Phantom];
		RoleController.Instance.RequestUpdateDevelopTarget(roleId, ERoleDevelopUpdateTargetSource.RoleDevelop, roleDevelopProjectPhantomPanel.SelectPlanId, roleDevelopProjectPhantomPanel.SelectFirstVisionMonsterId);
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		if (CurSelectCategoryType.HasValue)
		{
			ProjectPanelMap[CurSelectCategoryType.Value].OnCommonItemCountAnyChange(configId);
			RefreshCategoryHint();
		}
	}

	private void OnRoleDevTargetRoleIdChange()
	{
		RefreshRoleMarkToggle();
		RoleLayout.RefreshWithoutDataSync();
		HotRoleLayout.RefreshWithoutDataSync();
	}

	private void OnActiveRole(int roleId)
	{
		NeedRebuildDataOnShow = true;
	}

	private void OnUpdateSortList(List<RoleDataBase> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		RoleDataList = dataList;
		Dictionary<int, int> orderMap = new Dictionary<int, int>();
		for (int i = 0; i < dataList.Count; i++)
		{
			orderMap[dataList[i].GetRoleId()] = i;
		}
		int targetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		RoleDevelopDataList.Sort((RoleDevelopData a, RoleDevelopData b) =>
		{
			int id = a.GetId();
			int id2 = b.GetId();
			if (targetRoleId > 0)
			{
				if (id == targetRoleId)
				{
					return -1;
				}
				if (id2 == targetRoleId)
				{
					return 1;
				}
			}
			int num = (orderMap.ContainsKey(id) ? orderMap[id] : int.MaxValue);
			int num2 = (orderMap.ContainsKey(id2) ? orderMap[id2] : int.MaxValue);
			return num - num2;
		});
		RoleLayout.RefreshByData(RoleDevelopDataList, OnRoleGridLayoutRefresh, playGridAnim: true);
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(23)).SetScrollProgress(0f);
	}

	private bool IsNormalRole(int roleId)
	{
		return !RoleDevelopUtil.IsAnyProspectRole(roleId);
	}

	private void OnRoleGridLayoutRefresh()
	{
		if (CurSelectRoleDevelopData == null)
		{
			CurSelectRoleDevelopData = RoleDevelopDataList[0];
		}
		int id = CurSelectRoleDevelopData.GetId();
		if (IsNormalRole(id))
		{
			RoleLayout.SelectGridProxyByKey(id);
			OnRoleGridItemSelected(CurSelectRoleDevelopData);
		}
	}

	private void OnHotRoleGridLayoutRefresh()
	{
		int id = CurSelectRoleDevelopData.GetId();
		if (!IsNormalRole(id))
		{
			HotRoleLayout.SelectGridProxyByKey(id, fireEvent: true);
			OnHotRoleGridItemSelected(CurSelectRoleDevelopData);
		}
	}

	private void OnIntroductionBtnClick()
	{
		int id = CurSelectRoleDevelopData.GetId();
		if (RoleDevelopUtil.IsAnyProspectRole(id))
		{
			ChannelController.Instance.OpenGameIntroduction();
		}
		else
		{
			ChannelController.Instance.OpenGameIntroductionByRoleId(id);
		}
	}
}
