using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityNewPlayerSupportTrialRoleView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponentType
	{
		public const int TitleItem = 0;

		public const int RoleIconBg = 1;

		public const int RoleIcon = 2;

		public const int RoleSpineItem = 3;

		public const int RoleTrialConfirmBtn = 4;

		public const int RoleFormationBtn = 5;

		public const int LevelTxt = 6;

		public const int RoleLevelTxt = 7;

		public const int HelpBtn = 8;

		public const int TrialingItem = 9;

		public const int LockItem = 10;

		public const int SyncLevelBtn = 11;

		public const int SyncLevelRedDot = 12;

		public const int RoleAttrItem = 13;

		public const int RoleTagItem = 14;

		public const int RoleListItem = 15;

		public const int RolePreviewBtn = 16;

		public const int LockTxt = 17;

		public const int LoadingItem = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleCommonItem_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private NewPlayerSupportRoleCommonItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (activityNewPlayerSupportTrialRoleView.RoleCommonItem != null)
					{
						goto IL_00aa;
					}
					_003Citem_003E5__2 = new NewPlayerSupportRoleCommonItem();
					UUIItem item = activityNewPlayerSupportTrialRoleView.GetItem(3);
					UniTask val = _003Citem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_BaseGachaPool", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleCommonItem_003Ed__43>(ref val2, ref this);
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
				activityNewPlayerSupportTrialRoleView.RoleCommonItem = _003Citem_003E5__2;
				_003Citem_003E5__2 = null;
				goto IL_00aa;
				IL_00aa:
				activityNewPlayerSupportTrialRoleView.CurRoleItem = activityNewPlayerSupportTrialRoleView.RoleCommonItem;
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
	private struct _003CInitRoleSpineItem_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private int _003CgroupId_003E5__2;

		private NewPlayerSupportRoleSpineItem _003CroleSpineItem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					TrialRoleInfo trialRoleConfig = activityNewPlayerSupportTrialRoleView.TrialRoleGroupData.TrialRoleConfig;
					_003CgroupId_003E5__2 = trialRoleConfig.GroupId;
					if (activityNewPlayerSupportTrialRoleView.RoleSpineItemMap.TryGetValue(_003CgroupId_003E5__2, out _003CroleSpineItem_003E5__3))
					{
						goto IL_00e7;
					}
					_003CroleSpineItem_003E5__3 = new NewPlayerSupportRoleSpineItem();
					string spinePrefabResource = trialRoleConfig.SpinePrefabResource;
					UUIItem item = activityNewPlayerSupportTrialRoleView.GetItem(3);
					UniTask val = _003CroleSpineItem_003E5__3.CreateByResourceIdAsync(spinePrefabResource, item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleSpineItem_003Ed__42>(ref val2, ref this);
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
				activityNewPlayerSupportTrialRoleView.RoleSpineItemMap[_003CgroupId_003E5__2] = _003CroleSpineItem_003E5__3;
				goto IL_00e7;
				IL_00e7:
				activityNewPlayerSupportTrialRoleView.CurRoleItem = _003CroleSpineItem_003E5__3;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleSpineItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleSpineItem_003E5__3 = null;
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
	private struct _003CInitTrialRoleListComponent_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityNewPlayerSupportTrialRoleView.TrialRoleListComponent = new NewPlayerSupportTrialRoleListComponent(activityNewPlayerSupportTrialRoleView.ViewModel);
					activityNewPlayerSupportTrialRoleView.TrialRoleListComponent.SetSelectRoleItemCallback(activityNewPlayerSupportTrialRoleView.OnTrialRoleItemSelect);
					activityNewPlayerSupportTrialRoleView.TrialRoleListComponent.SetCanSelectRoleItemCallback(activityNewPlayerSupportTrialRoleView.CanSelectItem);
					UniTask val = activityNewPlayerSupportTrialRoleView.TrialRoleListComponent.CreateThenShowByActorAsync(((UActorComponent)activityNewPlayerSupportTrialRoleView.GetItem(15)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTrialRoleListComponent_003Ed__21>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityNewPlayerSupportTrialRoleView.ViewModel = activityNewPlayerSupportTrialRoleView.OpenParam as NewPlayerSupportTrialRoleViewModel;
					UniTask val = activityNewPlayerSupportTrialRoleView.InitTrialRoleListComponent();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				activityNewPlayerSupportTrialRoleView.InitCommonTabTitle();
				activityNewPlayerSupportTrialRoleView.InitSequence();
				activityNewPlayerSupportTrialRoleView.TrialRoleListComponent.RefreshDefaultSelected(activityNewPlayerSupportTrialRoleView.ViewModel.SelectedGroupId);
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
	private struct _003CRefreshCurTrialRoleGroupAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006f;
				}
				if (!activityNewPlayerSupportTrialRoleView.WaitingLoad)
				{
					UniTask val2 = activityNewPlayerSupportTrialRoleView.WaitEntityLoad();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCurTrialRoleGroupAsync_003Ed__47>(ref val, ref this);
						return;
					}
					goto IL_006f;
				}
				goto end_IL_000e;
				IL_006f:
				val.GetResult();
				activityNewPlayerSupportTrialRoleView.RefreshCurTrialRoleGroup();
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
	private struct _003CRefreshRoleDescAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (activityNewPlayerSupportTrialRoleView.RoleDescComponent != null)
					{
						goto IL_009c;
					}
					activityNewPlayerSupportTrialRoleView.RoleDescComponent = new ActivityRoleDescribeComponent();
					AActor owner = ((UActorComponent)activityNewPlayerSupportTrialRoleView.GetItem(13)).GetOwner();
					UniTask val = activityNewPlayerSupportTrialRoleView.RoleDescComponent.CreateThenShowByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleDescAsync_003Ed__41>(ref val2, ref this);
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
				goto IL_009c;
				IL_009c:
				int roleId = activityNewPlayerSupportTrialRoleView.TrialRoleGroupData?.RealRoleId ?? 0;
				activityNewPlayerSupportTrialRoleView.RoleDescComponent.Update(roleId);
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
	private struct _003CRefreshRoleItemAndViewAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = activityNewPlayerSupportTrialRoleView.RefreshRoleItemAsync(playSwitchAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleItemAndViewAsync_003Ed__26>(ref val2, ref this);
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
				activityNewPlayerSupportTrialRoleView.RefreshRoleView();
				activityNewPlayerSupportTrialRoleView.PlaySwitchAnim();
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
	private struct _003CRefreshRoleItemAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		public bool playSwitchAnim;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						TrialRoleInfo trialRoleConfig = activityNewPlayerSupportTrialRoleView.TrialRoleGroupData.TrialRoleConfig;
						UniTask val;
						if (StringUtils.IsBlank(trialRoleConfig.SpinePrefabResource))
						{
							val = activityNewPlayerSupportTrialRoleView.InitRoleCommonItem();
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleItemAsync_003Ed__37>(ref val2, ref this);
								return;
							}
							goto IL_008a;
						}
						val = activityNewPlayerSupportTrialRoleView.InitRoleSpineItem();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleItemAsync_003Ed__37>(ref val2, ref this);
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
					goto IL_00f2;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_008a;
				IL_008a:
				val2.GetResult();
				goto IL_00f2;
				IL_00f2:
				if (playSwitchAnim)
				{
					activityNewPlayerSupportTrialRoleView.SequencePlayer.StopPlayingSequence();
					activityNewPlayerSupportTrialRoleView.SequencePlayer.PlayLevelSequenceByName("Role_Switch", blockClick: true);
				}
				else
				{
					activityNewPlayerSupportTrialRoleView.RefreshRoleItem();
				}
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
	private struct _003CRefreshRoleTagAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private int[] _003CtagList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0125;
				}
				int? num2 = activityNewPlayerSupportTrialRoleView.TrialRoleGroupData?.TrialRoleId;
				Nullable val2 = TrialRoleConfig.Instance?.GetRoleConfigByTrialRoleId(num2.Value);
				_003CtagList_003E5__2 = RoleModel.Instance.GetRoleTagByRoleInfo(val2.Value);
				bool flag = _003CtagList_003E5__2 != null && _003CtagList_003E5__2.Length != 0;
				UUIItem? item = activityNewPlayerSupportTrialRoleView.GetItem(14);
				if (item != null)
				{
					item.SetUIActive(flag);
				}
				if (flag)
				{
					if (activityNewPlayerSupportTrialRoleView.RoleTagItem == null)
					{
						activityNewPlayerSupportTrialRoleView.RoleTagItem = new RoleTagMediumIconItem();
						AActor owner = ((UActorComponent)activityNewPlayerSupportTrialRoleView.GetItem(14)).GetOwner();
						UniTask val3 = activityNewPlayerSupportTrialRoleView.RoleTagItem.CreateThenShowByActorAsync(owner);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleTagAsync_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_0125;
					}
					goto IL_012c;
				}
				goto end_IL_000e;
				IL_012c:
				activityNewPlayerSupportTrialRoleView.RoleTagItem.Refresh(_003CtagList_003E5__2[0], isSelected: false, 0);
				goto end_IL_000e;
				IL_0125:
				val.GetResult();
				goto IL_012c;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtagList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtagList_003E5__2 = null;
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
	private struct _003CWaitEntityLoad_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportTrialRoleView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportTrialRoleView activityNewPlayerSupportTrialRoleView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					activityNewPlayerSupportTrialRoleView.WaitingLoad = true;
					activityNewPlayerSupportTrialRoleView.ShowLoading();
					GameModePromise loadTeamPromise = SceneTeamModel.Instance.LoadTeamPromise;
					if (loadTeamPromise == null)
					{
						goto IL_0089;
					}
					val = loadTeamPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitEntityLoad_003Ed__49>(ref val, ref this);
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
				goto IL_0089;
				IL_0089:
				activityNewPlayerSupportTrialRoleView.DestroyTimer();
				activityNewPlayerSupportTrialRoleView.GetItem(18).SetUIActive(false);
				UiLayer.Instance.SetShowMaskLayer("TrialRoleViewClosing", show: false);
				activityNewPlayerSupportTrialRoleView.WaitingLoad = false;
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

	private PopupCaptionItem? CaptionItem;

	private NewPlayerSupportTrialRoleListComponent? TrialRoleListComponent;

	private TrialRoleGroupData? TrialRoleGroupData;

	private NewPlayerSupportRoleCommonItem? RoleCommonItem;

	private readonly Dictionary<int, NewPlayerSupportRoleSpineItem> RoleSpineItemMap = new Dictionary<int, NewPlayerSupportRoleSpineItem>();

	private NewPlayerSupportRoleBaseItem? CurRoleItem;

	private RoleTagMediumIconItem? RoleTagItem;

	private ActivityRoleDescribeComponent? RoleDescComponent;

	private NewPlayerSupportTrialRoleViewModel? ViewModel;

	private LevelSequencePlayer? SequencePlayer;

	private bool WaitingLoad;

	private TimerHandle? AutoCloseTimer;

	private readonly int AutoCloseViewTime = 30000;

	protected UiSequencePlayer? LoadingSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIButtonComponent)),
			(17, typeof(UUIText)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(16, new Action(OnRolePreviewBtnClick)),
			(11, new Action(OnSyncLevelBtnClick)),
			(4, new Action(OnRoleTrialConfirmClick)),
			(5, new Action(OnRoleFormationClick)),
			(8, new Action(OnHelpClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer = null;
		LoadingSequencePlayer = null;
		UUIItem? item = GetItem(3);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
		if (obj2 != null)
		{
			((FScriptDelegate)((AUIBaseActor)obj2).OnSequencePlayEvent).Unbind();
		}
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		RoleSpineItemMap.Clear();
		DestroyTimer();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCurTrialRoleGroupChanged, (Delegate)new Action<int?, int>(OnCurTrialRoleGroupChanged));
		EventSystem.Instance.Add(EEventName.OnGroupTrialRoleChanged, (Delegate)new Action<int, int, int>(OnGroupTrialRoleChanged));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCurTrialRoleGroupChanged, (Delegate)new Action<int?, int>(OnCurTrialRoleGroupChanged));
		EventSystem.Instance.Remove(EEventName.OnGroupTrialRoleChanged, (Delegate)new Action<int, int, int>(OnGroupTrialRoleChanged));
	}

	[AsyncStateMachine(typeof(_003CInitTrialRoleListComponent_003Ed__21))]
	private UniTask InitTrialRoleListComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTrialRoleListComponent_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTrialRoleListComponent_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitCommonTabTitle()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickCloseButton);
		CaptionItem.SetTitleLocalText(ViewModel.CaptionText);
		CaptionItem.SetTitleIcon(ViewModel.CaptionIcon);
	}

	private void InitSequence()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnLevelUpSequenceEvent);
		LoadingSequencePlayer = new UiSequencePlayer(GetItem(18));
	}

	private void OnClickCloseButton()
	{
		if (!WaitingLoad)
		{
			CloseMe();
		}
	}

	private void OnTrialRoleItemSelect(int groupId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		TrialRoleGroupData trialRoleByGroupId = ViewModel.GetTrialRoleByGroupId(groupId);
		if (trialRoleByGroupId != null)
		{
			TrialRoleGroupData = trialRoleByGroupId;
			RefreshRoleItemAndViewAsync();
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleItemAndViewAsync_003Ed__26))]
	private UniTask RefreshRoleItemAndViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleItemAndViewAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleItemAndViewAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCurTrialRoleGroupChanged(int? preGroupId, int curGroupId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int trialRoleId = TrialRoleGroupData.TrialRoleId;
		if ((FormationModel.Instance.CurrentFormationData?.RoleIdList).Contains(trialRoleId))
		{
			RefreshCurTrialRoleGroupAsync();
		}
		else
		{
			RefreshCurTrialRoleGroup();
		}
	}

	private void OnGroupTrialRoleChanged(int preRoleId, int curRoleId, int groupId)
	{
		int trialRoleId = TrialRoleGroupData.TrialRoleId;
		bool playLvUpAnim = trialRoleId != preRoleId && trialRoleId == curRoleId;
		RefreshRoleView(playLvUpAnim);
	}

	private void OnRolePreviewBtnClick()
	{
		if (WaitingLoad)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (TrialRoleGroupData trialRole in ViewModel.GetTrialRoleList())
		{
			list.Add(trialRole.GetPreviewTrialRoleId());
		}
		int selectRoleId = TrialRoleGroupData?.GetPreviewTrialRoleId() ?? 0;
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, selectRoleId, list);
	}

	private void OnSyncLevelBtnClick()
	{
		if (WaitingLoad || !TrialRoleModel.Instance.CheckCanOperateTrialRole())
		{
			return;
		}
		TrialRoleGroupData? trialRoleGroupData = TrialRoleGroupData;
		if (trialRoleGroupData != null && trialRoleGroupData.CanUpgrade())
		{
			int? num = TrialRoleGroupData?.TrialRoleId;
			if (num.HasValue)
			{
				ViewModel.GetRequestTrialRoleLvUpFunc()?.Invoke(num.Value);
			}
		}
	}

	private void OnRoleTrialConfirmClick()
	{
		if (!WaitingLoad && TrialRoleModel.Instance.CheckCanOperateTrialRole())
		{
			int? num = TrialRoleGroupData?.TrialRoleId;
			if (num.HasValue)
			{
				ViewModel.GetRequestSetCurUseTrialRoleFunc()?.Invoke(num.Value, OnSetCurUseTrialRoleCallback);
			}
		}
	}

	private void OnSetCurUseTrialRoleCallback(int roleId)
	{
		int trialRoleId = TrialRoleGroupData.TrialRoleId;
		if (!(FormationModel.Instance.CurrentFormationData?.RoleIdList).Contains(trialRoleId) && !ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TrialRoleChooseConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				FormationController.Instance.OpenFormationView();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnRoleFormationClick()
	{
		if (!WaitingLoad)
		{
			FormationController.Instance.OpenFormationView();
		}
	}

	private void OnHelpClick()
	{
		if (!WaitingLoad)
		{
			HelpController.Instance.OpenHelpById(ViewModel.HelpId);
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Role_Switch")
		{
			RefreshRoleItem();
		}
	}

	private void OnLevelUpSequenceEvent(string sequenceName, string eventName)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (eventName == "Sequence_Change_Number")
		{
			TrialRoleInfo trialRoleConfig = TrialRoleGroupData.TrialRoleConfig;
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "Text_PlayerLevelNum_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(trialRoleConfig.Level));
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleItemAsync_003Ed__37))]
	private UniTask RefreshRoleItemAsync(bool playSwitchAnim = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleItemAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playSwitchAnim = playSwitchAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleItemAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRoleItem()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		TrialRoleInfo trialRoleConfig = TrialRoleGroupData.TrialRoleConfig;
		foreach (KeyValuePair<int, NewPlayerSupportRoleSpineItem> item in RoleSpineItemMap)
		{
			int key = item.Key;
			item.Value.SetUiActive(key == trialRoleConfig.GroupId);
		}
		CurRoleItem?.Update(trialRoleConfig);
	}

	private void RefreshRoleView(bool playLvUpAnim = false)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		GetItem(18).SetUIActive(false);
		int trialRoleId = TrialRoleGroupData.TrialRoleId;
		int trialRoleGroupId = TrialRoleGroupData.TrialRoleGroupId;
		int realRoleId = TrialRoleGroupData.RealRoleId;
		RoleTrialRoleConfig value = ActivityRoleTrialConfig.Instance.GetRoleTrialRoleConfigByRoleId(realRoleId).Value;
		string roleStand = value.RoleStand;
		UUITexture roleTex = GetTexture(2);
		SetTextureByPath(roleStand, roleTex, null, (bool _) =>
		{
			((UUITextureBase)roleTex).SetSizeFromTexture();
		});
		string configColorByRealRoleId = GetConfigColorByRealRoleId(realRoleId);
		if (!StringUtils.IsBlank(configColorByRealRoleId))
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetColor(FColor.FromHex(configColorByRealRoleId));
			}
		}
		RefreshRoleTagAsync();
		RefreshRoleDescAsync();
		bool uIActive = TrialRoleGroupData.CanUpgrade();
		bool flag = TrialRoleGroupData.IsUnlocked();
		bool flag2 = ViewModel.GetCurUseTrialRoleId() == trialRoleId;
		GetItem(10).SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(uIActive);
		GetItem(12).SetUIActive(uIActive);
		GetItem(9).SetUIActive(flag & flag2);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(flag & flag2);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(flag && !flag2);
		if (!flag)
		{
			string trialRoleGroupUnlockDesc = ViewModel.GetTrialRoleGroupUnlockDesc(trialRoleGroupId);
			LguiUtil.Instance.SetLocalTextNew(GetText(17), trialRoleGroupUnlockDesc);
		}
		int previewTrialRoleId = TrialRoleGroupData.GetPreviewTrialRoleId();
		Nullable trialRoleConfig = TrialRoleConfig.Instance.GetTrialRoleConfig(previewTrialRoleId);
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "Text_WorldLevelNum_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(originWorldLevel));
		if (playLvUpAnim)
		{
			SequencePlayer.PlayLevelSequenceByName("Saoguang");
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(7);
		TrialRoleInfo value2 = trialRoleConfig.Value;
		instance.SetLocalTextNew(text, "Text_PlayerLevelNum_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(value2.Level));
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleTagAsync_003Ed__40))]
	private UniTask RefreshRoleTagAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleTagAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleTagAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleDescAsync_003Ed__41))]
	private UniTask RefreshRoleDescAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleDescAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleDescAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleSpineItem_003Ed__42))]
	private UniTask InitRoleSpineItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleSpineItem_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleSpineItem_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleCommonItem_003Ed__43))]
	private UniTask InitRoleCommonItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleCommonItem_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleCommonItem_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlaySwitchAnim()
	{
		CurRoleItem?.PlaySwitchSeq();
	}

	private string GetConfigColorByRealRoleId(int realRoleId)
	{
		if (!ActivityNewPlayerSupportDefine.RoleBgColor.TryGetValue(realRoleId, out string value))
		{
			return "";
		}
		return value;
	}

	private void RefreshCurTrialRoleGroup()
	{
		RefreshRoleView();
	}

	[AsyncStateMachine(typeof(_003CRefreshCurTrialRoleGroupAsync_003Ed__47))]
	private UniTask RefreshCurTrialRoleGroupAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCurTrialRoleGroupAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCurTrialRoleGroupAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowLoading()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		if (AutoCloseTimer == null)
		{
			GetItem(18).SetUIActive(true);
			UiLayer.Instance.SetShowMaskLayer("TrialRoleViewClosing", show: true);
			LoadingSequencePlayer.PlaySequence("Progressing");
			AutoCloseTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				GetItem(18).SetUIActive(false);
				UiLayer.Instance.SetShowMaskLayer("TrialRoleViewClosing", show: false);
			}), (float)AutoCloseViewTime, (Stat)null, (string)null, true, 1f);
		}
	}

	[AsyncStateMachine(typeof(_003CWaitEntityLoad_003Ed__49))]
	private UniTask WaitEntityLoad()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitEntityLoad_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitEntityLoad_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyTimer()
	{
		if (AutoCloseTimer != null)
		{
			if (TimerSystem.GameplayTimeInstance.Has(AutoCloseTimer))
			{
				TimerSystem.GameplayTimeInstance.Remove(AutoCloseTimer);
			}
			AutoCloseTimer = null;
		}
	}

	private bool CanSelectItem()
	{
		return !WaitingLoad;
	}
}
