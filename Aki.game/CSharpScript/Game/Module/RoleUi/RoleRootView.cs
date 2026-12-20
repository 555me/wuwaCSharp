using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using AkiClient.Game.Aki.Data.UiRoleCamera.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.RoleUi.Component;
using CSharpScript.Game.Module.RoleUi.TabView;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi;

public class RoleRootView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass52_0
	{
		public IReadOnlyList<int> roleIdList;

		public int targetRoleId;

		public RoleRootView _003C_003E4__this;

		internal void _003CUpdateRoleListAndScrollAsync_003Eb__0()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected Obj, but got Unknown
			UiLayer.Instance.SetShowMaskLayer("RefreshRoleListAsync", show: false);
			int index = Array.IndexOf(NoLinq.ToArray<int>((IEnumerable<int>)roleIdList), targetRoleId);
			RoleListItem targetItem = _003C_003E4__this.RoleListComponent?.GetSelfScrollView()?.GetScrollItemByIndex(index);
			if (targetItem != null)
			{
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					_003C_003E4__this.RoleListComponent.GetSelfScrollView().ScrollTo(targetItem.GetRootItem());
				}), (Stat)null, (string)null);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass59_0
	{
		public EUiTabViewName tabViewName;

		internal bool _003CSelectRoleTabOutSide_003Eb__0(UiDynamicTab tabData)
		{
			return tabData.ChildViewName == tabViewName;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRoleDevelopEntranceItem_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleRootView.RoleDevelopEntranceItem = new RoleDevelopEntranceItem(roleRootView.RoleViewAgent);
					UniTask val = roleRootView.RoleDevelopEntranceItem.CreateByActorAsync(((UActorComponent)roleRootView.GetItem(10)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRoleDevelopEntranceItem_003Ed__36>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019e;
				}
				roleRootView.RoleViewAgent = roleRootView.OpenParam as RoleViewAgent;
				UniTask val2;
				if (roleRootView.RoleViewAgent != null)
				{
					MainRoleModel.Instance.ResetElementChangeState();
					roleRootView.RoleBackgroundMusicSwitchItem = new RoleBackgroundMusicSwitchItem();
					roleRootView.RoleListComponent = new RoleListComponent();
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						roleRootView.RoleListComponent.CreateThenShowByActorAsync(((UActorComponent)roleRootView.GetItem(3)).GetOwner(), roleRootView.RoleViewAgent),
						roleRootView.RoleBackgroundMusicSwitchItem.CreateByActorAsync(((UActorComponent)roleRootView.GetItem(9)).GetOwner()),
						roleRootView.TryRequestTrialRoleInfo()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0133;
				}
				Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RoleRootView")));
				goto end_IL_000e;
				IL_019e:
				val.GetResult();
				roleRootView.RoleViewAgent.RoleViewState = ERoleViewState.External;
				roleRootView.TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
				roleRootView.SetOrnamentFollowRoleVisibility();
				roleRootView.ConfigureRoleViewMipStrategy();
				AudioController.Instance.SetSwitch("actor_ui_switch", "sys_ui", (AActor)(object)roleRootView.TsUiSceneRoleActor);
				roleRootView.CurSelectTabView = roleRootView.RoleViewAgent.GetCurSelectTabName();
				roleRootView.RefreshRoleSystemModeUiParam();
				goto end_IL_000e;
				IL_0133:
				val.GetResult();
				roleRootView.InitTabComponent();
				roleRootView.UpdateHomeBtnState();
				val2 = roleRootView.InitRoleDevelopEntranceItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
					return;
				}
				goto IL_019e;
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
	private struct _003COnRoleSelectAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("SelectRoleByDataIdAsync", show: true);
					if (roleRootView.GetCurrentTabCanNotShowByRoleType(roleRootView.CurSelectTabIndex))
					{
						int index = -1;
						for (int i = 0; i < roleRootView.TabDataList.Count; i++)
						{
							if (!roleRootView.GetCurrentTabCanNotShowByRoleType(i))
							{
								index = i;
								break;
							}
						}
						roleRootView.TabComponent.SelectToggleByIndex(index);
					}
					roleRootView.RefreshUiMode();
					UniTask val = UniTaskExtensions.ContinueWith(roleRootView.RefreshTabListAsync(), (Action)(() =>
					{
						UiLayer.Instance.SetShowMaskLayer("SelectRoleByDataIdAsync", show: false);
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRoleSelectAsync_003Ed__57>(ref val2, ref this);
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
				roleRootView.RefreshRoleCameraConfig();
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
	private struct _003CRefreshRoleListAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleRootView.UpdateRoleListAndScrollAsync(roleRootView.RoleViewAgent.GetCurSelectRoleId());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleListAsync_003Ed__51>(ref val2, ref this);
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
	private struct _003CRefreshTabListAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleRootView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				UiDynamicTab val;
				Awaiter val3;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("RefreshTabListAsync", show: true);
					List<UiDynamicTab> roleTabDataList = roleRootView.RoleViewAgent.GetRoleTabDataList();
					_003CisTabChanged_003E5__2 = roleRootView.TabDataList.Count != roleTabDataList.Count || HasTabIdChanged(roleRootView.TabDataList, roleTabDataList);
					roleRootView.TabDataList = roleTabDataList;
					int count = roleRootView.TabDataList.Count;
					List<CommonTabItemData> list = roleRootView.TabComponent.CreateTabItemDataByLength(count);
					if (roleRootView.RoleViewAgent.GetRoleSystemUiParams().TabRedDot)
					{
						RoleDataBase roleDataBase = roleRootView.RoleViewAgent?.GetCurSelectRoleData();
						for (int i = 0; i < count; i++)
						{
							val = roleRootView.TabDataList[i];
							EUiTabViewName tabViewName = (EUiTabViewName)val.ChildViewName;
							ERedDotName? redDotName = roleRootView.GetRedDotName(tabViewName);
							if (redDotName.HasValue)
							{
								list[i].RedDotName = redDotName;
								list[i].RedDotUid = roleDataBase.GetDataId();
							}
						}
					}
					UniTask val2 = UniTaskExtensions.ContinueWith(roleRootView.TabComponent.RefreshTabItemAsync(list, _003CisTabChanged_003E5__2), (Action)(() =>
					{
						UiLayer.Instance.SetShowMaskLayer("RefreshTabListAsync", show: false);
					}));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__54>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				if (_003CisTabChanged_003E5__2)
				{
					int index = 0;
					for (int num2 = 0; num2 < roleRootView.TabDataList.Count; num2++)
					{
						val = roleRootView.TabDataList[num2];
						string childViewName = val.ChildViewName;
						EUiTabViewName? curSelectTabView = roleRootView.CurSelectTabView;
						if (childViewName == (curSelectTabView.HasValue ? ((string)curSelectTabView.GetValueOrDefault()) : null))
						{
							index = num2;
							break;
						}
					}
					roleRootView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
				}
				else
				{
					roleRootView.TabViewComponent?.SetCurrentTabViewState(bShow: true);
					EventSystem.Instance.Emit(EEventName.ResetRoleFlag);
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
	private struct _003CSelectRoleOutside_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int roleId;

		public RoleRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (roleId != 0 && roleId != roleRootView.RoleViewAgent.GetCurSelectRoleId())
				{
					UniTask val2 = roleRootView.UpdateRoleListAndScrollAsync(roleId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectRoleOutside_003Ed__60>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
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
	private struct _003CSelectRoleTabOutSide_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EUiTabViewName tabViewName;

		public RoleRootView _003C_003E4__this;

		public int roleId;

		private _003C_003Ec__DisplayClass59_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass59_0();
					_003C_003E8__1.tabViewName = tabViewName;
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						roleRootView.UiViewSequence.PlaySequenceAsync("RoleListStart", stopPromise),
						roleRootView.SelectRoleOutside(roleId),
						roleRootView.TabComponent.ShowItemAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectRoleTabOutSide_003Ed__59>(ref val2, ref this);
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
				roleRootView.RoleViewAgent.RoleViewState = ERoleViewState.External;
				int index = roleRootView.TabDataList.FindIndex((UiDynamicTab tabData) => tabData.ChildViewName == _003C_003E8__1.tabViewName);
				roleRootView.TabComponent.SelectToggleByIndex(index);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CShowShowTagTips_003Ed__127 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleRootView.GetItem(15).SetUIActive(true);
					if (roleRootView.ShowTagTipsMaskButton != null)
					{
						goto IL_00ad;
					}
					roleRootView.ShowTagTipsMaskButton = new DynamicMaskButton();
					roleRootView.ShowTagTipsMaskButton.SetButtonFunction(roleRootView.HideShowTagTips);
					UniTask val = roleRootView.ShowTagTipsMaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowShowTagTips_003Ed__127>(ref val2, ref this);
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
				goto IL_00ad;
				IL_00ad:
				roleRootView.ShowTagTipsMaskButton.SetAttachChildItem(((ULGUIBehaviour)roleRootView.GetButton(14)).RootUIComp.Get());
				roleRootView.ShowTagTipsMaskButton.SetActive(visibility: true);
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
	private struct _003CTryRequestTrialRoleInfo_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleRootView _003C_003E4__this;

		private List<int> _003CtrialRoleIdList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CtrialRoleIdList_003E5__2 = new List<int>();
					IEnumerator<int> enumerator = roleRootView.RoleViewAgent.GetRoleIdList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (RoleUtils.IsTrialRole(current))
							{
								_003CtrialRoleIdList_003E5__2.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (_003CtrialRoleIdList_003E5__2.Count <= 0)
					{
						goto IL_00e2;
					}
					UniTask val = RoleController.Instance.RobotRolePropRequest(_003CtrialRoleIdList_003E5__2.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryRequestTrialRoleInfo_003Ed__37>(ref val2, ref this);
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
				goto IL_00e2;
				IL_00e2:
				if (roleRootView.RoleViewAgent.Source == ERoleViewSource.WheelTower)
				{
					roleRootView.UpdateTrialRoleResonanceData(_003CtrialRoleIdList_003E5__2);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtrialRoleIdList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtrialRoleIdList_003E5__2 = null;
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
	private struct _003CUpdateRoleListAndScrollAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int targetRoleId;

		public RoleRootView _003C_003E4__this;

		private _003C_003Ec__DisplayClass52_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleRootView roleRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass52_0();
					_003C_003E8__1.targetRoleId = targetRoleId;
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					UiLayer.Instance.SetShowMaskLayer("RefreshRoleListAsync", show: true);
					_003C_003E8__1.roleIdList = roleRootView.RoleViewAgent.GetRoleIdList(roleRootView.RoleViewAgent.UseMainViewSort ? new Comparison<int>(RoleModel.Instance.CompareForMainView) : null);
					UniTask val = UniTaskExtensions.ContinueWith(roleRootView.RoleListComponent.UpdateComponent(_003C_003E8__1.roleIdList), (Action)(() =>
					{
						//IL_0072: Unknown result type (might be due to invalid IL or missing references)
						//IL_007e: Expected Obj, but got Unknown
						_003C_003Ec__DisplayClass52_0 obj = _003C_003E8__1;
						UiLayer.Instance.SetShowMaskLayer("RefreshRoleListAsync", show: false);
						int index = Array.IndexOf(NoLinq.ToArray<int>((IEnumerable<int>)_003C_003E8__1.roleIdList), _003C_003E8__1.targetRoleId);
						RoleListItem targetItem = _003C_003E8__1._003C_003E4__this.RoleListComponent?.GetSelfScrollView()?.GetScrollItemByIndex(index);
						if (targetItem != null)
						{
							TimerSystem.Instance.Next((TTimerAction)((float _) =>
							{
								obj._003C_003E4__this.RoleListComponent.GetSelfScrollView().ScrollTo(targetItem.GetRootItem());
							}), (Stat)null, (string)null);
						}
					}));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateRoleListAndScrollAsync_003Ed__52>(ref val2, ref this);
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
				roleRootView.RoleListComponent?.SetCurSelection(_003C_003E8__1.targetRoleId);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	protected RoleBackgroundMusicSwitchItem? RoleBackgroundMusicSwitchItem;

	protected RoleListComponent? RoleListComponent;

	protected TabViewComponent<UiDynamicTab>? TabViewComponent;

	protected TabComponentWithCaptionItem<RoleTabItem>? TabComponent;

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	protected List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private int FloorEffect;

	protected UiCameraHandleData? RoleRootUiCameraHandleData;

	private int CurSelectTabIndex;

	private EUiTabViewName? CurSelectTabView;

	private ULevelSequencePlayer? ShowSequencePlayer;

	private int ClickTimes;

	private double? LastClickTime;

	private bool IsLightSequenceLoop = true;

	private readonly Dictionary<int, ALevelSequenceActor> LevelSequenceActorCache = new Dictionary<int, ALevelSequenceActor>();

	private readonly Dictionary<int, int> LevelSequenceActorLoadStatus = new Dictionary<int, int>();

	private bool CanCameraInput;

	private UiCameraInputComponent? UiCameraInputComponent;

	private UiCameraLogicComponent? UiCameraLogicComponent;

	private const int ReflectionRefreshFrameCount = 2;

	private UiModelBase? RoleReflectionModel;

	private bool RoleReflectionRefreshPending;

	private int RoleReflectionReadyFrame = -1;

	private RoleViewAgent? RoleViewAgent;

	private readonly Queue<OperationParam> ViewOperationQueue = new Queue<OperationParam>(4);

	private bool Operating;

	private bool CanHandleLoadScene = true;

	private RoleDevelopEntranceItem RoleDevelopEntranceItem;

	private DynamicMaskButton? ShowTagTipsMaskButton;

	private Nullable CurrentDragPosition;

	private RoleViewMipPreload? RoleMipPreload;

	private TimerHandle? RoleMipPreloadTimer;

	private UiModelBase? RoleMipPreloadModel;

	private USkeletalMeshComponent? RoleMipPreloadMesh;

	private readonly List<string> RoleMipPreloadTabs = new List<string>();

	private string? RoleMipPreloadCurrentTab;

	private int RoleMipPreloadCameraVersion = -1;

	private UiRoleLoadComponent? RoleViewMipLoadComponent;

	private bool IsLock => Operating;

	private void Lock()
	{
		Operating = true;
	}

	private void Unlock()
	{
		Operating = false;
		if (ViewOperationQueue.Size == 0)
		{
			return;
		}
		OperationParam operationParam = ViewOperationQueue.Pop();
		if (operationParam != null)
		{
			switch (operationParam.OperationType)
			{
			case EOperationType.RefreshRoleList:
				RefreshRoleList();
				break;
			case EOperationType.RefreshTabList:
				RefreshTabList();
				break;
			case EOperationType.OnRoleSelect:
				OnRoleSelect();
				break;
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(6, typeof(UUIDraggableComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIExtendToggle)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(RoleListClick)),
			(13, new Action<EToggleState>(OnSkillShowTagToggleClick)),
			(14, new Action(OnSkillShowTagHelpButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__35))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRoleDevelopEntranceItem_003Ed__36))]
	private UniTask InitRoleDevelopEntranceItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRoleDevelopEntranceItem_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRoleDevelopEntranceItem_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryRequestTrialRoleInfo_003Ed__37))]
	private UniTask TryRequestTrialRoleInfo()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryRequestTrialRoleInfo_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryRequestTrialRoleInfo_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateTrialRoleResonanceData(List<int> trialRoleIdList)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		foreach (int trialRoleId in trialRoleIdList)
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(trialRoleId);
			if (roleDataById == null)
			{
				Log.Instance.Error((ELogModule)65, (ELogAuthor)72, "角色数据不存在", new ReadOnlySpan<(string, object)>(("角色Id", (object)trialRoleId)));
				continue;
			}
			TrialRoleInfo value = RoleConfig.Instance.GetTrialRoleConfig(trialRoleId).Value;
			int parentId = value.ParentId;
			RoleDataBase roleDataById2 = RoleModel.Instance.GetRoleDataById(parentId);
			roleDataById.GetResonanceData().CopyFrom(roleDataById2.GetResonanceData());
		}
	}

	private void ClearTrialRoleResonanceData()
	{
		List<int> list = new List<int>();
		foreach (int roleId in RoleViewAgent.GetRoleIdList())
		{
			if (RoleUtils.IsTrialRole(roleId))
			{
				list.Add(roleId);
			}
		}
		foreach (int item in list)
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(item);
			if (roleDataById == null)
			{
				Log.Instance.Error((ELogModule)65, (ELogAuthor)72, "角色数据不存在", new ReadOnlySpan<(string, object)>(("角色Id", (object)item)));
			}
			else
			{
				roleDataById.GetResonanceData().Clear();
			}
		}
	}

	private void HandleLoadScene()
	{
		if (!CanHandleLoadScene)
		{
			TsUiSceneRoleActor roleSystemRoleActor = UiSceneManager.Instance.GetRoleSystemRoleActor();
			if (roleSystemRoleActor != null)
			{
				TsUiSceneRoleActor = roleSystemRoleActor;
			}
			ConfigureRoleViewMipStrategy();
			return;
		}
		CanHandleLoadScene = false;
		if (TsUiSceneRoleActor == null)
		{
			TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
			SetOrnamentFollowRoleVisibility();
		}
		ConfigureRoleViewMipStrategy();
		LoadFloorEffect();
		(TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
	}

	private void SetOrnamentFollowRoleVisibility()
	{
		UiRoleOrnamentComponent uiRoleOrnamentComponent = TsUiSceneRoleActor?.Model?.CheckGetComponent<UiRoleOrnamentComponent>();
		if (uiRoleOrnamentComponent != null)
		{
			uiRoleOrnamentComponent.FollowRoleVisibility = true;
		}
	}

	protected override void OnHandleLoadScene()
	{
		HandleLoadScene();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<EUiTabViewName, int>(EEventName.SelectRoleTabOutside, OnSelectRoleTabOutside);
		EventSystem.Instance.Add(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
		RefreshRoleDevButtonVisibility();
		RefreshSkillShowTagRoot();
	}

	protected override void OnBeforeShow()
	{
		HandleLoadScene();
		UiCameraLogicComponent = UiCameraModel.Instance.GetOrCreateCamera().GetUiCameraComponent<UiCameraLogicComponent>();
		SetRoleReflectionModel(TsUiSceneRoleActor?.Model);
		RequestRoleReflectionRefresh();
		RefreshRoleList();
		TabViewComponent?.SetCurrentTabViewState(bShow: true);
	}

	protected override void OnAfterShow()
	{
		TryShowNoPhantomEquippedConfirm();
	}

	private void TryShowNoPhantomEquippedConfirm()
	{
		if (MainRoleModel.Instance.IsElementChanged())
		{
			int valueOrDefault = RoleModel.Instance.GetCurSelectMainRoleId().GetValueOrDefault();
			if (valueOrDefault != 0 && !HasAnyPhantomEquipped(valueOrDefault))
			{
				ShowNoPhantomEquippedConfirm();
			}
			MainRoleModel.Instance.ResetElementChangeState();
		}
	}

	private bool HasAnyPhantomEquipped(int roleId)
	{
		if (roleId == 0)
		{
			return true;
		}
		return PhantomBattleModel.Instance.GetBattleDataById(roleId).GetEquippedNum() > 0;
	}

	private void ShowNoPhantomEquippedConfirm()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)591);
		confirmBoxDataNew.FunctionMap[2] = GoEquipPhantom;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void GoEquipPhantom()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		int index = 0;
		for (int i = 0; i < TabDataList.Count; i++)
		{
			UiDynamicTab val = TabDataList[i];
			if (val.ChildViewName == EUiTabViewName.RolePhantomTabView)
			{
				index = i;
				break;
			}
		}
		TabComponent.SelectToggleByIndex(index);
	}

	protected void RefreshRoleList()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam operationParam = new OperationParam(EOperationType.RefreshRoleList);
			ViewOperationQueue.Push(operationParam);
		}
		else
		{
			Lock();
			UniTaskExtensions.ContinueWith(RefreshRoleListAsync(), (Action)Unlock);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleListAsync_003Ed__51))]
	protected UniTask RefreshRoleListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleListAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleListAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateRoleListAndScrollAsync_003Ed__52))]
	private UniTask UpdateRoleListAndScrollAsync(int targetRoleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateRoleListAndScrollAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetRoleId = targetRoleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateRoleListAndScrollAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void RefreshTabList()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam operationParam = new OperationParam(EOperationType.RefreshTabList);
			ViewOperationQueue.Push(operationParam);
		}
		else
		{
			Lock();
			UniTaskExtensions.ContinueWith(RefreshTabListAsync(), (Action)Unlock);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__54))]
	protected UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool HasTabIdChanged(IReadOnlyList<UiDynamicTab> oldTabDataList, IReadOnlyList<UiDynamicTab> newTabDataList)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		int num = Math.Min(oldTabDataList.Count, newTabDataList.Count);
		for (int i = 0; i < num; i++)
		{
			UiDynamicTab val = oldTabDataList[i];
			int id = val.Id;
			val = newTabDataList[i];
			if (id != val.Id)
			{
				return true;
			}
		}
		return oldTabDataList.Count != newTabDataList.Count;
	}

	protected void OnRoleSelect(int i = 0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationParam operationParam = new OperationParam(EOperationType.OnRoleSelect);
			ViewOperationQueue.Push(operationParam);
		}
		else
		{
			Lock();
			UniTaskExtensions.ContinueWith(OnRoleSelectAsync(), (Action)Unlock);
		}
	}

	[AsyncStateMachine(typeof(_003COnRoleSelectAsync_003Ed__57))]
	protected UniTask OnRoleSelectAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnRoleSelectAsync_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRoleSelectAsync_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void OnSelectRoleTabOutside(EUiTabViewName tabViewName, int roleId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Lock();
		UniTaskExtensions.ContinueWith(SelectRoleTabOutSide(tabViewName, roleId), (Action)Unlock);
	}

	[AsyncStateMachine(typeof(_003CSelectRoleTabOutSide_003Ed__59))]
	protected UniTask SelectRoleTabOutSide(EUiTabViewName tabViewName, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectRoleTabOutSide_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.tabViewName = tabViewName;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectRoleTabOutSide_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSelectRoleOutside_003Ed__60))]
	protected UniTask SelectRoleOutside(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectRoleOutside_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectRoleOutside_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void InitTabComponent()
	{
		CommonTabComponentData<RoleTabItem> data = new CommonTabComponentData<RoleTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		TabComponent = new TabComponentWithCaptionItem<RoleTabItem>(GetItem(2), data, CloseClick);
		LastClickTime = null;
		TabComponent.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(4));
	}

	protected bool CanToggleChange(int index, bool? forceSwitch = false)
	{
		if (forceSwitch == true)
		{
			return true;
		}
		if (GetCurrentTabCanNotShowByRoleType(index))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_RoleInformalTrialTips_Text");
			return false;
		}
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime >= (double?)intConfig)
		{
			return true;
		}
		return false;
	}

	private bool GetCurrentTabCanNotShowByRoleType(int index)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (TabDataList.Count <= 0)
		{
			return false;
		}
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(curSelectRoleId);
		ERoleSystemMode roleSystemMode = RoleViewAgent.GetRoleSystemMode();
		if (roleSystemMode == ERoleSystemMode.Trial || roleSystemMode == ERoleSystemMode.SpecialTrial)
		{
			RoleInfo value = roleConfig.Value;
			if (value.RoleType == 5)
			{
				UiDynamicTab val = TabDataList[index];
				if (val.ChildViewName != EUiTabViewName.RoleAttributeTabView)
				{
					val = TabDataList[index];
					if (val.ChildViewName != EUiTabViewName.RolePhantomTabView)
					{
						val = TabDataList[index];
						return val.ChildViewName != EUiTabViewName.RolePreviewAttributeTabView;
					}
				}
			}
		}
		return false;
	}

	private bool IsConflict(int index)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (RoleViewAgent.Source == ERoleViewSource.WheelTower)
		{
			int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
			IConflictInfo conflictInfo = WheelTowerModel.Instance.CheckConflict(curSelectRoleId);
			if (conflictInfo == null)
			{
				return false;
			}
			UiDynamicTab val;
			if (conflictInfo.WeaponConflict)
			{
				val = TabDataList[index];
				if (val.Id == 4)
				{
					goto IL_0069;
				}
			}
			if (conflictInfo.PhantomConflict)
			{
				val = TabDataList[index];
				if (val.Id == 5)
				{
					goto IL_0069;
				}
			}
		}
		return false;
		IL_0069:
		return true;
	}

	private RoleTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new RoleTabItem
		{
			IsConflict = IsConflict
		};
	}

	private void ToggleCallBack(int index)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		ClickTimes++;
		LastClickTime = Time.Instance.Now;
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		if (CurSelectTabView != eUiTabViewName)
		{
			StopAttributeNatureAudio("TabChanged");
		}
		RoleTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		if (CurSelectTabView.HasValue)
		{
			RoleViewAgent.SetPreSelectTabName(CurSelectTabView);
		}
		RequestRoleViewMipPreload(eUiTabViewName.ToString());
		TabViewComponent.ToggleCallBack(data, eUiTabViewName, tabItemByIndex, RoleViewAgent);
		RoleViewAgent.SetCurSelectTabName(eUiTabViewName);
		CurSelectTabIndex = index;
		CurSelectTabView = eUiTabViewName;
		PlayLightSequence(index, ClickTimes);
		CanCameraInput = CheckCanCameraInput();
		RefreshTabHelpId(eUiTabViewName);
		RefreshRoleBackgroundMusicSwitchItem();
		RefreshRoleDevButtonVisibility();
		RefreshSkillShowTagRoot();
	}

	private void RefreshRoleDevButtonVisibility()
	{
		RoleDevelopEntranceItem.RefreshView();
	}

	private void RefreshTabHelpId(string currentTabName)
	{
		TabComponent?.SetHelpButtonShowState(state: false);
		if (currentTabName == EUiTabViewName.RolePhantomTabView.ToString())
		{
			TabComponent?.SetHelpButtonCallBack(() =>
			{
				HelpController.Instance.OpenHelpById(PhantomBattleConfig.Instance.GetPhantomEquipHelpGroupId());
			});
			TabComponent?.SetHelpButtonShowState(state: true);
		}
	}

	private void UpdateHomeBtnState()
	{
		if (TabComponent != null)
		{
			bool flag = RoleDefine.RoleViewSourceHideHomeInInstance[RoleViewAgent.Source];
			TabComponent.SetHomeBtnShowState(!flag || !GameModeController.Instance.IsInInstance());
		}
	}

	private void PlayLightSequence(int tabIndex, int clickTimes)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[tabIndex];
		string sequencePath = val.LightSequence;
		if (LevelSequenceActorCache.TryGetValue(tabIndex, out ALevelSequenceActor value))
		{
			if (ShowSequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)ShowSequencePlayer).Stop();
				IsLightSequenceLoop = false;
				ShowSequencePlayer = null;
			}
			ULevelSequencePlayer sequencePlayer = value.SequencePlayer;
			((UMovieSceneSequencePlayer)sequencePlayer).Play();
			IsLightSequenceLoop = true;
			ShowSequencePlayer = sequencePlayer;
		}
		else
		{
			if (LevelSequenceActorLoadStatus.TryGetValue(tabIndex, out var value2) && value2 == 1)
			{
				return;
			}
			LevelSequenceActorLoadStatus[tabIndex] = 1;
			ResourceSystem.Instance.LoadAsync<ULevelSequence>(sequencePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string _) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0013: Expected Obj, but got Unknown
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Expected Obj, but got Unknown
				//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00da: Unknown result type (might be due to invalid IL or missing references)
				//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
				if (ObjectUtils.IsValid((UObject)(object)levelSequenceObject))
				{
					FMovieSceneSequencePlaybackSettings val2 = new FMovieSceneSequencePlaybackSettings();
					val2.bRestoreState = true;
					ALevelSequenceActor val3 = null;
					ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, levelSequenceObject, new FMovieSceneSequencePlaybackSettings(), ref val3);
					val3.PlaybackSettings = val2;
					val3.SetSequence(levelSequenceObject);
					LevelSequenceActorCache[tabIndex] = val3;
					if (ShowSequencePlayer != null)
					{
						((UMovieSceneSequencePlayer)ShowSequencePlayer).Stop();
						IsLightSequenceLoop = false;
						ShowSequencePlayer = null;
					}
					if (CurSelectTabIndex == tabIndex)
					{
						ShowSequencePlayer = val3.SequencePlayer;
						val3.bOverrideInstanceData = true;
						UObject defaultInstanceData = val3.DefaultInstanceData;
						UObject obj = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
						FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(RenderModuleController.Instance.GetKuroCurrentUiSceneTransform().Value);
						((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = transformOrigin;
						((UMovieSceneSequencePlayer)ShowSequencePlayer).Play();
						IsLightSequenceLoop = true;
					}
				}
				else
				{
					Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "加载level sequence失败:", new ReadOnlySpan<(string, object)>(("sequencePath", (object)sequencePath)));
				}
				LevelSequenceActorLoadStatus[tabIndex] = 0;
			}), 100, MemoryTag);
		}
	}

	private void OnInputUiLookUp(float value)
	{
		if (value != 0f && CanCameraInput && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddPitchInput(0f - value);
		}
	}

	private void OnInputUiTurn(float value)
	{
		if (value != 0f && CanCameraInput && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddYawInput(value);
		}
	}

	private void OnInputUiZoom(string axisName, float value)
	{
		if (value != 0f && CanCameraInput && Info.Instance.IsInGamepad())
		{
			UiCameraInputComponent.AddZoomInput(value);
		}
	}

	private void OnRightStickPress()
	{
		if (!CanCameraInput)
		{
			return;
		}
		UiCameraModel instance = UiCameraModel.Instance;
		CSharpScript.Game.Module.UiCamera.UiCamera camera = instance.Camera;
		UiCameraHandleData lastHandleData = instance.GetLastHandleData();
		if (camera == null || !camera.IsEntered || camera.CurrentMode != EUiCameraMode.Normal || lastHandleData == null || lastHandleData.ShouldSkipApply())
		{
			return;
		}
		UiCameraNormalMode mode = camera.GetMode<UiCameraNormalMode>();
		if (mode.State == EUiCameraNormalState.Active && !mode.IsInputBlocked && mode.TryGetLastAppliedData() == lastHandleData && camera.RefreshCameraActor())
		{
			UCineCameraComponent? cineCameraComponent = camera.CineCameraComponent;
			if (cineCameraComponent != null && ((UnrealObject)cineCameraComponent).IsValid() && lastHandleData.Refresh(instance) && !((UnrealScriptStructProxy)(object)lastHandleData.GetUiCameraAnimationConfig() == (UnrealScriptStructProxy)null) && !mode.PushCameraHandle(lastHandleData, lastHandleData, blend: true, playSequence: false, "1001"))
			{
				Log.Instance.Warn((ELogModule)69, (ELogAuthor)59, "手柄重置角色Ui镜头失败，当前镜头不可重置", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		if (CanCameraInput && touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			TouchMoved();
		}
	}

	private void TouchMoved()
	{
		if (TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(EFingerIndex.One, EFingerIndex.Two);
			UiCameraInputComponent.AddZoomInput(0f - fingerExpandCloseValue);
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Expected Obj, but got Unknown
		if (IsLock)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)44, "异步操作执行过程中不能触发引导", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (configParams[0] == "Rover")
		{
			int num = RoleListComponent?.FindDisplayIndex(RoleModel.Instance.IsMainRole) ?? (-1);
			if (num < 0)
			{
				return null;
			}
			RoleListItem targetItem = RoleListComponent?.GetSelfScrollView()?.GetScrollItemByIndex(num);
			if (targetItem == null)
			{
				return null;
			}
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				RoleListComponent.GetSelfScrollView().ScrollTo(targetItem.GetRootItem());
			}), (Stat)null, (string)null);
			UUIItem val = targetItem.RoleIconItem?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (configParams.Length == 2 && configParams[0] == GuideConfig.Instance.TabTag)
		{
			if (TabComponent == null)
			{
				CommonTabComponentData<RoleTabItem> data = new CommonTabComponentData<RoleTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
				TabComponent = new TabComponentWithCaptionItem<RoleTabItem>(GetItem(2), data, CloseClick);
				UpdateHomeBtnState();
			}
			GenericLayout<RoleTabItem, CommonTabItemData> layout = TabComponent.GetTabComponent().GetLayout();
			if (layout == null)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "角色界面聚焦引导的额外参数配置有误, 找不到Layout", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
				return null;
			}
			int index = int.Parse(configParams[1]);
			RoleTabItem layoutItemByIndex = layout.GetLayoutItemByIndex(index);
			if (layoutItemByIndex == null)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)44, "Layout加载未完成", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return new UUIItem[2]
			{
				layoutItemByIndex.GetRootItem(),
				(UUIItem)layoutItemByIndex.GetIconSprite()
			};
		}
		if (configParams.Length == 2 && configParams[0] == GuideConfig.Instance.SlotTag)
		{
			int index2 = int.Parse(configParams[1]);
			TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)RoleListComponent.GetSelfScrollView().GetScrollItemByIndex(index2).GetToggleForGuide()).RootUIComp;
			return new UUIItem[2]
			{
				TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp),
				TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp)
			};
		}
		string s = ((configParams.Length != 2) ? configParams[0] : Array.Find(configParams, (string param) => int.Parse(param) == PlayerInfoModel.Instance.GetPlayerRoleId()));
		int roleId = int.Parse(s);
		int num2 = RoleListComponent?.FindDisplayIndex((int id) => id == roleId) ?? (-1);
		if (num2 < 0)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "角色界面聚焦引导的额外参数配置有误, 找不到角色Id", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		RoleListItem targetItem2 = RoleListComponent?.GetSelfScrollView()?.GetScrollItemByIndex(num2);
		if (targetItem2 == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)44, "角色界面聚焦引导的额外参数配置有误, 找不到角色Id", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			RoleListComponent.GetSelfScrollView().ScrollTo(targetItem2.GetRootItem());
		}), (Stat)null, (string)null);
		UUIItem val2 = targetItem2.RoleIconItem?.GetRootItem();
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)44, "角色界面聚焦引导的额外参数配置有误, 找不到角色Id", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return new UUIItem[2] { val2, val2 };
	}

	protected void CloseClick()
	{
		if (RoleViewAgent.Source == ERoleViewSource.WheelTower)
		{
			ClearTrialRoleResonanceData();
		}
		CloseMe();
	}

	protected void OnInternalViewQuit()
	{
		RoleViewAgent.RoleViewState = ERoleViewState.External;
		ShowRoleList();
		TabComponent.ShowItem();
	}

	protected void OnInternalViewEnter()
	{
		RoleViewAgent.RoleViewState = ERoleViewState.Internal;
		HideRoleList();
		TabComponent.HideItem();
	}

	private void ShowRoleList()
	{
		UiViewSequence.PlaySequence("RoleListStart");
	}

	private void HideRoleList()
	{
		UiViewSequence.PlaySequence("RoleListClose");
	}

	protected void RoleListClick()
	{
		StopAttributeNatureAudio("RoleSelectionOpen");
		UiManager.Instance.OpenView(EUiViewName.RoleSelectionView, RoleViewAgent);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.SwitchRootTabState, SwitchPanelTabState);
		EventSystem.Instance.Add<bool>(EEventName.AttributeComponentEvent, PlayRightAnimation);
		EventSystem.Instance.Add(EEventName.UiRoleSequenceEndKeyFrame, (Action)UiRoleSequenceEndKeyFrame);
		EventSystem.Instance.Add<int>(EEventName.SelectRoleTab, ToggleCallBack);
		EventSystem.Instance.Add(EEventName.OnRoleInternalViewEnter, (Action)OnInternalViewEnter);
		EventSystem.Instance.Add(EEventName.OnRoleInternalViewQuit, (Action)OnInternalViewQuit);
		EventSystem.Instance.Add<UiCameraHandleData, UiCameraHandleData, string>(EEventName.OnPlayCameraAnimationStart, OnPlayCameraAnimationStart);
		EventSystem.Instance.Add<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnRoleSelect);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		UUIDraggableComponent? draggable = GetDraggable(6);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
		draggable.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScrollCallBack);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleLookUp, OnInputUiLookUp);
		EventSystem.Instance.Add<float>(EEventName.NavigationTriggerRoleTurn, OnInputUiTurn);
		EventSystem.Instance.Add<string, float>(EEventName.NavigationTriggerRoleZoom, OnInputUiZoom);
		EventSystem.Instance.Add(EEventName.NavigationTriggerRoleReset, (Action)OnRightStickPress);
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<bool>(EEventName.SwitchRootTabState, SwitchPanelTabState);
		EventSystem.Instance.Remove<bool>(EEventName.AttributeComponentEvent, PlayRightAnimation);
		EventSystem.Instance.Remove(EEventName.UiRoleSequenceEndKeyFrame, (Action)UiRoleSequenceEndKeyFrame);
		EventSystem.Instance.Remove<int>(EEventName.SelectRoleTab, ToggleCallBack);
		EventSystem.Instance.Remove(EEventName.OnRoleInternalViewEnter, (Action)OnInternalViewEnter);
		EventSystem.Instance.Remove(EEventName.OnRoleInternalViewQuit, (Action)OnInternalViewQuit);
		EventSystem.Instance.Remove<int>(EEventName.RoleSystemChangeRole, OnRoleSelect);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	private void RemoveCameraEventListener()
	{
		EventSystem.Instance.Remove<UiCameraHandleData, UiCameraHandleData, string>(EEventName.OnPlayCameraAnimationStart, OnPlayCameraAnimationStart);
		EventSystem.Instance.Remove<UiCameraHandleData>(EEventName.OnActivateUiCameraAnimationHandle, OnActivateUiCameraAnimationHandle);
		UUIDraggableComponent? draggable = GetDraggable(6);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerScrollCallBack).Unbind();
		EventSystem.Instance.Remove<float>(EEventName.NavigationTriggerRoleLookUp, OnInputUiLookUp);
		EventSystem.Instance.Remove<float>(EEventName.NavigationTriggerRoleTurn, OnInputUiTurn);
		EventSystem.Instance.Remove<string, float>(EEventName.NavigationTriggerRoleZoom, OnInputUiZoom);
		EventSystem.Instance.Remove(EEventName.NavigationTriggerRoleReset, (Action)OnRightStickPress);
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[2] { 0, 1 }), OnTouch);
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (CanCameraInput)
		{
			CurrentDragPosition = eventData.GetLocalPointInPlane();
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (!CanCameraInput || TouchFingerManager.Instance.GetTouchFingerCount() > 1 || InputSettings.Instance.IsInputKeyDown("RightMouseButton"))
		{
			CurrentDragPosition = null;
			return;
		}
		Nullable currentDragPosition = CurrentDragPosition;
		CurrentDragPosition = eventData.GetLocalPointInPlane();
		if (currentDragPosition.HasValue)
		{
			float num = CurrentDragPosition.Value.X - currentDragPosition.Value.X;
			float num2 = CurrentDragPosition.Value.Y - currentDragPosition.Value.Y;
			if (num != 0f)
			{
				UiCameraInputComponent.AddYawInput(num);
			}
			if (num2 != 0f)
			{
				UiCameraInputComponent.AddPitchInput(num2);
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		if (CanCameraInput)
		{
			CurrentDragPosition = null;
		}
	}

	private void OnPointerScrollCallBack(ULGUIPointerEventData? eventData)
	{
		if (CanCameraInput && eventData.scrollAxisValue != 0f)
		{
			UiCameraInputComponent.AddZoomInput(0f - eventData.scrollAxisValue);
		}
	}

	private void OnPlayCameraAnimationStart(UiCameraHandleData uiCameraHandleData, UiCameraHandleData cameraHandleData, string arg3)
	{
		CanCameraInput = false;
		UiCameraInputComponent?.PauseTick();
	}

	private void OnActivateUiCameraAnimationHandle(UiCameraHandleData handleData)
	{
		if (IsShowOrShowing && !CanHandleLoadScene && CheckCameraViewNameInTabView(handleData.GetViewName()))
		{
			CSharpScript.Game.Module.UiCamera.UiCamera orCreateCamera = UiCameraModel.Instance.GetOrCreateCamera();
			UiCameraInputComponent = orCreateCamera.GetUiCameraComponent<UiCameraInputComponent>();
			UiCameraLogicComponent = orCreateCamera.GetUiCameraComponent<UiCameraLogicComponent>();
			RefreshRoleCameraConfig();
		}
	}

	private void RefreshRoleCameraConfig()
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShowOrShowing || CanHandleLoadScene || UiCameraInputComponent == null || UiCameraLogicComponent == null)
		{
			return;
		}
		TsUiSceneRoleActor tsUiSceneRoleActor = TsUiSceneRoleActor;
		UiRoleDataComponent uiRoleDataComponent = tsUiSceneRoleActor.Model?.CheckGetComponent<UiRoleDataComponent>();
		int skinId = uiRoleDataComponent?.RoleSkinId ?? 0;
		SUiRoleCameraSetting? roleCameraConfigBySkin = UiRoleCameraConfig.Instance.GetRoleCameraConfigBySkin("默认", skinId);
		if (!roleCameraConfigBySkin.HasValue)
		{
			return;
		}
		UiCameraLogicComponent.InitDataByConfig(roleCameraConfigBySkin.Value);
		UiCameraLogicComponent.SetNeedFloorReflection(state: true);
		CanCameraInput = CheckCanCameraInput();
		if (CanCameraInput)
		{
			FVectorDouble sourceLocation = ((AActor)tsUiSceneRoleActor).D_K2_GetActorLocation();
			int roleConfigId = uiRoleDataComponent.RoleConfigId;
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleConfigId).Value;
			string roleBody = value.RoleBody;
			SUiRoleCameraOffsetSetting value2 = UiRoleCameraConfig.Instance.GetRoleCameraOffsetConfig(roleBody).Value;
			UiCameraLogicComponent.UpdateData(sourceLocation, value2.镜头浮动最大高度, value2.镜头浮动最低高度, value2.镜头浮动最长臂长, value2.镜头浮动最短臂长);
			UiCameraInputComponent.Activate();
			UiCameraInputComponent.ResumeTick();
			return;
		}
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (IsShowOrShowing && RoleReflectionModel != null && UiCameraLogicComponent != null && !CanCameraInput)
			{
				UiSceneUtils.SetSceneFloorReflection(ShouldSkipRoleReflectionOff(), isForce: false);
			}
		}), (Stat)null, (string)null);
	}

	private void SetRoleReflectionModel(UiModelBase? model)
	{
		if (RoleReflectionModel != model)
		{
			if (RoleReflectionModel != null)
			{
				EventSystem.Instance.RemoveWithTarget(RoleReflectionModel, EEventName.BeforeUiModelLoadStart, RequestRoleReflectionRefresh);
			}
			RoleReflectionModel = model;
			if (model != null)
			{
				EventSystem.Instance.AddWithTarget(model, EEventName.BeforeUiModelLoadStart, RequestRoleReflectionRefresh);
			}
		}
	}

	private void RequestRoleReflectionRefresh()
	{
		if (IsShowOrShowing && RoleReflectionModel != null)
		{
			RoleReflectionRefreshPending = true;
			RoleReflectionReadyFrame = -1;
			UiCameraLogicComponent?.SetKeepFloorReflection(ShouldSkipRoleReflectionOff());
		}
	}

	private bool ShouldSkipRoleReflectionOff()
	{
		if (!IsShowOrShowing || RoleReflectionModel == null)
		{
			return false;
		}
		if (UiRoleUtils.IsAlwaysEnableReflectionRole(RoleReflectionModel.GetComponent<UiRoleDataComponent>()?.RoleConfigId ?? 0))
		{
			return true;
		}
		UiModelDataComponent component = RoleReflectionModel.GetComponent<UiModelDataComponent>();
		if (!RoleReflectionRefreshPending || component == null)
		{
			return false;
		}
		return component.GetModelLoadState() switch
		{
			EUiModelLoadState.LoadComplete => component.GetVisible(), 
			EUiModelLoadState.IsLoading => component.GetLoadingVisible() != false, 
			_ => false, 
		};
	}

	protected override void OnTick(float delta)
	{
		if (!IsShowOrShowing || RoleReflectionModel == null)
		{
			return;
		}
		CSharpScript.Game.Module.UiCamera.UiCamera? camera = UiCameraModel.Instance.Camera;
		if (camera == null || !camera.IsEntered)
		{
			return;
		}
		UiModelDataComponent component = RoleReflectionModel.GetComponent<UiModelDataComponent>();
		EUiModelLoadState eUiModelLoadState = component?.GetModelLoadState() ?? EUiModelLoadState.None;
		if (eUiModelLoadState != EUiModelLoadState.None)
		{
			if (eUiModelLoadState != EUiModelLoadState.LoadComplete || !component.GetVisible())
			{
				RoleReflectionRefreshPending = true;
				RoleReflectionReadyFrame = -1;
				UiCameraLogicComponent?.SetKeepFloorReflection(ShouldSkipRoleReflectionOff());
				return;
			}
			if (!RoleReflectionRefreshPending)
			{
				return;
			}
			UiCameraLogicComponent?.SetKeepFloorReflection(state: true);
			if (RoleReflectionReadyFrame < 0)
			{
				RoleReflectionReadyFrame = Time.Instance.Frame;
			}
			if (Time.Instance.Frame - RoleReflectionReadyFrame <= 2)
			{
				return;
			}
		}
		RoleReflectionRefreshPending = false;
		RoleReflectionReadyFrame = -1;
		UiCameraLogicComponent?.SetKeepFloorReflection(ShouldSkipRoleReflectionOff());
	}

	private bool CheckCanCameraInput()
	{
		if (UiCameraModel.Instance.IsPlayingAnimation())
		{
			return false;
		}
		EUiTabViewName? currentTabViewName = TabViewComponent.GetCurrentTabViewName();
		bool result = false;
		EUiTabViewName[] uI_ROLE_CAN_ROTATE_TABVIEW = RoleDefine.UI_ROLE_CAN_ROTATE_TABVIEW;
		for (int i = 0; i < uI_ROLE_CAN_ROTATE_TABVIEW.Length; i++)
		{
			if (currentTabViewName == uI_ROLE_CAN_ROTATE_TABVIEW[i])
			{
				result = true;
			}
		}
		return result;
	}

	private bool CheckCameraViewNameInTabView(string viewName)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		foreach (UiDynamicTab tabData in TabDataList)
		{
			UiDynamicTab current = tabData;
			if (current.ChildViewName == viewName)
			{
				return true;
			}
		}
		return false;
	}

	private void SwitchPanelTabState(bool bActive)
	{
		GetItem(2).SetUIActive(bActive);
	}

	private void PlayRightAnimation(bool bOpen)
	{
		UiViewSequence.PlaySequencePurely(bOpen ? "hide" : "show");
	}

	protected void RefreshUiMode()
	{
		RefreshRoleSystemModeUiParam();
	}

	protected void RefreshRoleSystemModeUiParam()
	{
		IRoleSystemUiParams roleSystemUiParams = RoleViewAgent.GetRoleSystemUiParams();
		BindRedDot(roleSystemUiParams.RoleListButtonRedDot);
		SetRoleListButtonVisible(roleSystemUiParams.RoleListButton);
		RoleListComponent.SetRoleSystemUiParams(roleSystemUiParams);
		RefreshRoleBackgroundMusicSwitchItem();
	}

	protected virtual void LoadFloorEffect()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AActor actorByTag = UiSceneManager.Instance.GetActorByTag("RoleFloorCase");
		if (actorByTag != null)
		{
			FloorEffect = EffectUtil.SpawnUiEffect("RoleSystemFloorEffect", "[RoleRootView.LoadFloorEffect]", actorByTag.D_GetTransform(), new EffectContext(null, (UObject?)(object)actorByTag)).Value;
		}
	}

	protected ERedDotName? GetRedDotName(EUiTabViewName tabViewName)
	{
		if (tabViewName == EUiTabViewName.RoleAttributeTabView)
		{
			return ERedDotName.RoleAttributeTab;
		}
		if (tabViewName == EUiTabViewName.RoleResonanceTabNewView)
		{
			return ERedDotName.RoleResonanceTab;
		}
		if (tabViewName == EUiTabViewName.RolePhantomTabView)
		{
			return ERedDotName.VisionTabRedDot;
		}
		if (tabViewName == EUiTabViewName.RoleWeaponTabView)
		{
			return ERedDotName.RoleWeaponTabBreakUp;
		}
		if (tabViewName == EUiTabViewName.RoleFavorTabView)
		{
			return ERedDotName.RoleFavorTab;
		}
		return null;
	}

	protected void BindRedDot(bool roleListButtonRedDot)
	{
		if (roleListButtonRedDot)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.RoleSelectionList, GetItem(8));
			return;
		}
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RoleSelectionList, GetItem(8));
		GetItem(8).SetUIActive(false);
	}

	protected void UnBindRedDot()
	{
		foreach (RoleTabItem value in TabComponent.GetTabItemMap().Values)
		{
			value.UnBindRedDot();
		}
		RedDotController.Instance.UnBindRedDot(ERedDotName.RoleSelectionList);
	}

	public void SetRoleListButtonVisible(bool bVisible)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(bVisible);
	}

	public void SetRoleListVisible(bool bVisible)
	{
		GetItem(3).SetUIActive(bVisible);
	}

	public void RefreshRoleBackgroundMusicSwitchItem()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		IRoleSystemUiParams roleSystemUiParams = RoleViewAgent.GetRoleSystemUiParams();
		RoleDataBase roleDataBase = RoleViewAgent?.GetCurSelectRoleData();
		EUiTabViewName? curSelectTabView = CurSelectTabView;
		EUiTabViewName roleSkillTabView = EUiTabViewName.RoleSkillTabView;
		if (curSelectTabView.HasValue && !(curSelectTabView.GetValueOrDefault() != roleSkillTabView) && roleSystemUiParams.BackgroundMusicSwitch && roleDataBase != null && !roleDataBase.IsTrialRole())
		{
			RoleInfo roleConfig = roleDataBase.GetRoleConfig();
			if (roleConfig.EnableOperateSelfBgm)
			{
				GetItem(9).SetUIActive(true);
				RoleBackgroundMusicSwitchItem?.RefreshByRoleData(roleDataBase);
				return;
			}
		}
		GetItem(9).SetUIActive(false);
	}

	protected override void OnBeforeHide()
	{
		StopAttributeNatureAudio("RoleRootHide");
		ClearRoleReflection();
		ClearRoleViewMipStrategy();
		RemoveCameraEventListener();
		CanCameraInput = false;
		if (ShowSequencePlayer != null)
		{
			IsLightSequenceLoop = false;
			((UMovieSceneSequencePlayer)ShowSequencePlayer).Stop();
			ShowSequencePlayer = null;
		}
		UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraInputComponent?.Deactivate();
		UiCameraInputComponent = null;
		UiCameraLogicComponent = null;
	}

	protected override void OnHandleReleaseScene()
	{
		HandleReleaseScene();
	}

	protected override void OnAfterHide()
	{
		RoleListComponent.UnBindRedDot();
		TabViewComponent.SetCurrentTabViewState(bShow: false);
	}

	protected override void OnBeforeDestroy()
	{
		StopAttributeNatureAudio("RoleRootDestroy");
		ClearRoleReflection();
		ClearRoleViewMipStrategy();
		UnBindRedDot();
		EventSystem.Instance.Remove(EEventName.SelectRoleTabOutside, (Delegate)new Action<EUiTabViewName, int>(OnSelectRoleTabOutside));
		EventSystem.Instance.Remove(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
		ShowTagTipsMaskButton?.Destroy();
	}

	private void StopAttributeNatureAudio(string reason)
	{
		(TabViewComponent?.GetTabViewByTabKey(EUiTabViewName.RoleAttributeTabView) as RoleAttributeTabView)?.StopNatureAudio(reason);
	}

	private void ClearRoleReflection()
	{
		SetRoleReflectionModel(null);
		RoleReflectionRefreshPending = false;
		RoleReflectionReadyFrame = -1;
		UiCameraLogicComponent?.SetKeepFloorReflection(state: false);
	}

	private void HandleReleaseScene()
	{
		ClearRoleReflection();
		if (!CanHandleLoadScene)
		{
			CanHandleLoadScene = true;
			ClearRoleViewMipStrategy();
			if (EffectSystem.Instance.IsValid(FloorEffect))
			{
				EffectSystem.Instance.StopEffectById(FloorEffect, "[RoleRootView.HandleReleaseScene]", immediately: false);
			}
			UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
			TsUiSceneRoleActor = null;
			UiSceneManager.Instance.ClearUiSequenceFrame();
			WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.None);
		}
	}

	protected override void OnBeforeDestroyImplement()
	{
		HandleReleaseScene();
		ClearData();
	}

	protected void ClearData()
	{
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
		if (EffectSystem.Instance.IsValid(FloorEffect))
		{
			EffectSystem.Instance.StopEffectById(FloorEffect, "[RoleRootView.ClearData]", immediately: true);
			FloorEffect = 0;
		}
		foreach (ALevelSequenceActor value in LevelSequenceActorCache.Values)
		{
			value.SetShouldLatentDestroy(true);
		}
		LevelSequenceActorCache.Clear();
		CurSelectTabIndex = 0;
		ClickTimes = 0;
		UiCameraModel.Instance.GetOrCreateCamera();
		UiCameraInputComponent?.Deactivate();
		foreach (int roleId in RoleViewAgent.GetRoleIdList())
		{
			SortModel.Instance.ClearSortConfigData(EFilterSortConfigId.VisionEquipment, 10, roleId.ToString());
			FilterModel.Instance.ClearFilterConfigData(EFilterSortConfigId.VisionEquipment, 10, roleId.ToString());
		}
	}

	private void UiRoleSequenceEndKeyFrame()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		if (IsLightSequenceLoop)
		{
			int uiStartSequenceFrame = UiSceneManager.Instance.GetUiStartSequenceFrame();
			FFrameNumber frameNumber = new FFrameNumber
			{
				Value = uiStartSequenceFrame
			};
			FFrameTime frame = new FFrameTime
			{
				FrameNumber = frameNumber
			};
			FMovieSceneSequencePlaybackParams playbackPosition = new FMovieSceneSequencePlaybackParams
			{
				Frame = frame,
				PositionType = (EMovieScenePositionType)0,
				UpdateMethod = (EUpdatePositionMethod)1
			};
			((UMovieSceneSequencePlayer)ShowSequencePlayer).SetPlaybackPosition(playbackPosition);
		}
	}

	private void OnRoleDevTargetRoleIdChange()
	{
		RefreshRoleDevButtonVisibility();
		RoleListComponent?.RefreshVisibleItems();
	}

	private void RefreshSkillShowTagRoot()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		bool flag = CurSelectTabView == EUiTabViewName.RoleSkillTabView;
		GetItem(12).SetUIActive(flag);
		if (flag)
		{
			EToggleState val = (EToggleState)(RoleModel.Instance.IsShowSkillShowTag ? 1 : 0);
			GetExtendToggle(13).SetToggleState(val, false, false, false);
		}
		GetItem(15).SetUIActive(false);
	}

	private void OnSkillShowTagToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		RoleModel.Instance.IsShowSkillShowTag = flag;
		EventSystem.Instance.Emit(EEventName.OnSkillShowTagToggleChanged, flag);
		RoleController.Instance.LogRoleDevelopSkillRecommendClick(RoleViewAgent.GetCurSelectRoleData().GetDataId(), flag);
	}

	private void OnSkillShowTagHelpButtonClick()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (GetItem(15).bIsUIActive)
		{
			HideShowTagTips();
		}
		else
		{
			ShowShowTagTips();
		}
	}

	[AsyncStateMachine(typeof(_003CShowShowTagTips_003Ed__127))]
	private UniTask ShowShowTagTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowShowTagTips_003Ed__127 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowShowTagTips_003Ed__127>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideShowTagTips()
	{
		GetItem(15).SetUIActive(false);
		if (ShowTagTipsMaskButton != null)
		{
			ShowTagTipsMaskButton.ResetItemParent();
			ShowTagTipsMaskButton.SetActive(visibility: false);
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (Info.Instance.IsInGamepad() && GetItem(15).bIsUIActive)
		{
			HideShowTagTips();
		}
	}

	private void StartRoleViewMipPreload()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		if (RoleViewMipSettings.IsMipRequestEnabled() && RoleMipPreloadTimer == null)
		{
			RoleMipPreloadModel = TsUiSceneRoleActor?.Model;
			if (RoleMipPreloadModel != null)
			{
				RoleMipPreload = new RoleViewMipPreload(CreateRoleViewMipPreloadRequest);
				EventSystem.Instance.AddWithTarget(RoleMipPreloadModel, EEventName.BeforeUiModelLoadStart, ResetRoleViewMipPreload);
				RoleMipPreloadTimer = TimerSystem.RealTimeInstance.Forever((TTimerAction)TickRoleViewMipPreload, 100f, 1f, (Stat)null, "RoleViewMipPreload", true);
			}
		}
	}

	private void RequestRoleViewMipPreload(string tabName)
	{
		RoleMipPreload?.Request(tabName);
	}

	private void ResetRoleViewMipPreload()
	{
		RoleMipPreload?.Clear();
		RoleMipPreloadMesh = null;
		RoleMipPreloadCurrentTab = null;
		RoleMipPreloadCameraVersion = -1;
	}

	private void TickRoleViewMipPreload(float deltaMs)
	{
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		TsUiSceneRoleActor tsUiSceneRoleActor = TsUiSceneRoleActor;
		if (IsDestroyOrDestroying || !RoleViewMipSettings.IsMipRequestEnabled() || tsUiSceneRoleActor == null || !((UnrealObject)tsUiSceneRoleActor).IsValid() || tsUiSceneRoleActor.Model != RoleMipPreloadModel || tsUiSceneRoleActor != UiSceneManager.Instance.GetRoleSystemRoleActor() || UKismetSystemLibrary.GetConsoleVariableIntValue("r.Streaming.KuroMipStreamer") == 0 || UKismetSystemLibrary.GetConsoleVariableIntValue("r.TextureStreaming") == 0)
		{
			StopRoleViewMipPreload();
			return;
		}
		UiModelDataComponent uiModelDataComponent = tsUiSceneRoleActor.Model?.GetComponent<UiModelDataComponent>();
		CSharpScript.Game.Module.UiCamera.UiCamera uiCamera = UiCameraModel.Instance.UiCamera;
		UiCameraNormalMode uiCameraNormalMode = uiCamera?.GetMode<UiCameraNormalMode>();
		if (!IsShowOrShowing || uiModelDataComponent == null || uiModelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete || !uiModelDataComponent.GetVisible() || uiCamera == null || uiCamera.CurrentMode != EUiCameraMode.Normal || uiCameraNormalMode == null || uiCameraNormalMode.IsPlayingSequence || uiCameraNormalMode.IsPlayingBlendInSequence || uiCameraNormalMode.IsCameraOutputTakenOverBySequence())
		{
			ResetRoleViewMipPreload();
			return;
		}
		USkeletalMeshComponent val = tsUiSceneRoleActor.Model?.GetComponent<UiModelActorComponent>()?.MainMeshComponent;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			ResetRoleViewMipPreload();
			return;
		}
		if (val != RoleMipPreloadMesh)
		{
			ResetRoleViewMipPreload();
			RoleMipPreloadMesh = val;
		}
		string text = RoleViewAgent?.GetCurSelectTabName()?.ToString();
		int stateVersion = uiCameraNormalMode.GetComponent<UiCameraLogicComponent>().GetStateVersion();
		if (text != null && RoleMipPreloadCurrentTab != null && (text != RoleMipPreloadCurrentTab || stateVersion != RoleMipPreloadCameraVersion))
		{
			RequestRoleViewMipPreload(text);
		}
		RoleMipPreloadCurrentTab = text;
		RoleMipPreloadCameraVersion = stateVersion;
		RoleMipPreloadTabs.Clear();
		foreach (UiDynamicTab tabData in TabDataList)
		{
			UiDynamicTab current = tabData;
			RoleMipPreloadTabs.Add(((EUiTabViewName)current.ChildViewName).ToString());
		}
		RoleMipPreload?.Tick(deltaMs, RoleMipPreloadTabs);
	}

	private TargetMipRequest? CreateRoleViewMipPreloadRequest(string tabName)
	{
		TargetMipRequestView view = ResolveRoleViewMipPreloadView(tabName);
		if (view == null)
		{
			return null;
		}
		return RoleViewMipLoadComponent?.CreateRoleViewMipPreloadRequest(tabName, () => (RoleViewAgent?.GetCurSelectTabName()?.ToString() == tabName) ? ResolveRoleViewMipPreloadView(tabName) : view);
	}

	private TargetMipRequestView? ResolveRoleViewMipPreloadView(string tabName)
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		UiCameraModel instance = UiCameraModel.Instance;
		UiCameraNormalMode uiCameraNormalMode = instance.UiCamera?.GetMode<UiCameraNormalMode>();
		if (RoleViewAgent?.GetCurSelectTabName()?.ToString() == tabName && instance.CurrentHandle != null && uiCameraNormalMode?.TryGetLastAppliedData() == instance.CurrentHandle)
		{
			TargetMipRequestView targetMipRequestView = ResolveRoleViewMipView();
			if (targetMipRequestView != null && targetMipRequestView.DisplayStateVerified)
			{
				return targetMipRequestView;
			}
		}
		UCineCameraComponent val = instance.UiCamera?.CineCameraComponent;
		string handleNameByView = instance.GetHandleNameByView(tabName);
		if (val == null || !((UnrealObject)val).IsValid() || string.IsNullOrEmpty(handleNameByView))
		{
			return null;
		}
		UiCameraHandleData uiCameraHandleData = UiCameraUtil.CreateHandleData(handleNameByView, tabName);
		if (uiCameraHandleData == null || (uiCameraHandleData.GetType() != typeof(UiCameraConfigHandleData) && uiCameraHandleData.GetType() != typeof(UiCameraActorTagHandleData)) || !uiCameraHandleData.Refresh(instance))
		{
			return null;
		}
		SUiCameraAnimationSettings uiCameraAnimationConfig = uiCameraHandleData.GetUiCameraAnimationConfig();
		if (!((UnrealScriptStructProxy)(object)uiCameraAnimationConfig == (UnrealScriptStructProxy)null) && !uiCameraHandleData.ShouldSkipApply() && !uiCameraHandleData.GetTargetArmCollisionTest() && !uiCameraAnimationConfig.IsTrack && (uiCameraHandleData.GetTargetType() == EUiCameraAnimationTargetType.None || (object)uiCameraHandleData.GetTargetActor() == TsUiSceneRoleActor))
		{
			TSoftObjectPtr<UObject> val2 = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)uiCameraAnimationConfig.BlendInCameraSequence);
			if (!UKismetSystemLibrary.IsValidSoftObjectReference(ref val2))
			{
				if (instance.CurrentHandle == null)
				{
					TSoftObjectPtr<UObject> val3 = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)uiCameraAnimationConfig.BlendInSequence);
					if (UKismetSystemLibrary.IsValidSoftObjectReference(ref val3))
					{
						goto IL_0186;
					}
				}
				return CreateRoleViewMipView((UCameraComponent)(object)val, uiCameraHandleData.GetTargetLocation(), uiCameraHandleData.GetTargetRotation(), uiCameraHandleData.GetTargetArmOffsetLocation(), uiCameraHandleData.GetTargetArmOffsetRotation(), uiCameraHandleData.GetTargetArmLength(), uiCameraHandleData.GetTargetFieldOfView(), verified: true);
			}
		}
		goto IL_0186;
		IL_0186:
		return null;
	}

	private void StopRoleViewMipPreload()
	{
		TimerHandle? roleMipPreloadTimer = RoleMipPreloadTimer;
		if (roleMipPreloadTimer != null)
		{
			roleMipPreloadTimer.Remove();
		}
		RoleMipPreloadTimer = null;
		if (RoleMipPreloadModel != null)
		{
			EventSystem.Instance.RemoveWithTarget(RoleMipPreloadModel, EEventName.BeforeUiModelLoadStart, ResetRoleViewMipPreload);
		}
		ResetRoleViewMipPreload();
		RoleMipPreload = null;
		RoleMipPreloadModel = null;
		RoleMipPreloadTabs.Clear();
	}

	private void ConfigureRoleViewMipStrategy()
	{
		UiRoleLoadComponent uiRoleLoadComponent = TsUiSceneRoleActor?.Model?.GetComponent<UiRoleLoadComponent>();
		if (uiRoleLoadComponent == RoleViewMipLoadComponent)
		{
			StartRoleViewMipPreload();
			return;
		}
		ClearRoleViewMipStrategy();
		RoleViewMipLoadComponent = uiRoleLoadComponent;
		uiRoleLoadComponent?.SetRoleViewMipStrategy(ResolveRoleViewMipView);
		StartRoleViewMipPreload();
	}

	private void ClearRoleViewMipStrategy()
	{
		StopRoleViewMipPreload();
		RoleViewMipLoadComponent?.SetRoleViewMipStrategy(null);
		RoleViewMipLoadComponent = null;
	}

	private TargetMipRequestView? ResolveRoleViewMipView()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		TsUiSceneRoleActor tsUiSceneRoleActor = TsUiSceneRoleActor;
		if (tsUiSceneRoleActor == null || !((UnrealObject)tsUiSceneRoleActor).IsValid() || tsUiSceneRoleActor != UiSceneManager.Instance.GetRoleSystemRoleActor())
		{
			return null;
		}
		EUiTabViewName? eUiTabViewName = RoleViewAgent?.GetCurSelectTabName();
		if (!eUiTabViewName.HasValue)
		{
			return null;
		}
		UiCameraModel instance = UiCameraModel.Instance;
		CSharpScript.Game.Module.UiCamera.UiCamera uiCamera = instance?.UiCamera;
		UCineCameraComponent val = uiCamera?.CineCameraComponent;
		if (val == null || !((UnrealObject)val).IsValid() || uiCamera.CurrentMode != EUiCameraMode.Normal)
		{
			return null;
		}
		string text = eUiTabViewName.Value.ToString();
		string handleNameByView = instance.GetHandleNameByView(text);
		if (string.IsNullOrEmpty(handleNameByView))
		{
			return null;
		}
		UiCameraHandleData currentHandle = instance.CurrentHandle;
		UiCameraNormalMode mode = uiCamera.GetMode<UiCameraNormalMode>();
		UiCameraHandleData uiCameraHandleData = mode.TryGetLastAppliedData();
		bool flag = currentHandle is UiCameraConfigHandleData && !currentHandle.ShouldSkipApply() && currentHandle.GetViewId() == GetViewId() && currentHandle.GetViewName() == text && currentHandle.GetHandleName() == handleNameByView && (currentHandle.GetTargetType() == EUiCameraAnimationTargetType.None || (object)currentHandle.GetTargetActor() == tsUiSceneRoleActor);
		if (flag && uiCameraHandleData == currentHandle)
		{
			UiCameraLogicComponent component = mode.GetComponent<UiCameraLogicComponent>();
			return CreateRoleViewMipView((UCameraComponent)(object)val, component.DesiredLocation, component.DesiredRotation, component.DesiredArmOffsetLocation, component.DesiredArmOffsetRotation, component.DesiredArmLength, component.DesiredFieldOfView, !mode.IsBlending && !mode.IsPlayingSequence && !mode.IsPlayingBlendInSequence && !mode.IsCameraOutputTakenOverBySequence() && !component.DesiredArmCollisionTest);
		}
		UiCameraHandleData uiCameraHandleData2 = UiCameraUtil.CreateHandleData(handleNameByView, text);
		if (!(uiCameraHandleData2 is UiCameraConfigHandleData) || uiCameraHandleData2.ShouldSkipApply() || !uiCameraHandleData2.Refresh(instance))
		{
			return null;
		}
		SUiCameraAnimationSettings uiCameraAnimationConfig = uiCameraHandleData2.GetUiCameraAnimationConfig();
		int num;
		if (uiCameraHandleData == null && ((currentHandle == null) | flag) && (UnrealScriptStructProxy)(object)uiCameraAnimationConfig != (UnrealScriptStructProxy)null && !uiCameraHandleData2.GetTargetArmCollisionTest() && !mode.IsBlending && !mode.IsPlayingSequence && !mode.IsPlayingBlendInSequence && !mode.IsCameraOutputTakenOverBySequence())
		{
			TSoftObjectPtr<UObject> val2 = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)uiCameraAnimationConfig.BlendInCameraSequence);
			if (!UKismetSystemLibrary.IsValidSoftObjectReference(ref val2))
			{
				TSoftObjectPtr<UObject> val3 = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)uiCameraAnimationConfig.BlendInSequence);
				num = ((!UKismetSystemLibrary.IsValidSoftObjectReference(ref val3)) ? 1 : 0);
				goto IL_0264;
			}
		}
		num = 0;
		goto IL_0264;
		IL_0264:
		bool verified = (byte)num != 0;
		return CreateRoleViewMipView((UCameraComponent)(object)val, uiCameraHandleData2.GetTargetLocation(), uiCameraHandleData2.GetTargetRotation(), uiCameraHandleData2.GetTargetArmOffsetLocation(), uiCameraHandleData2.GetTargetArmOffsetRotation(), uiCameraHandleData2.GetTargetArmLength(), uiCameraHandleData2.GetTargetFieldOfView(), verified);
	}

	private static TargetMipRequestView? CreateRoleViewMipView(UCameraComponent camera, FVectorDouble root, FRotator rotation, FVectorDouble armOffset, FRotator armRotation, float armLength, float fieldOfView, bool verified)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (!float.IsFinite(fieldOfView) || fieldOfView <= 1f || fieldOfView >= 179f || !float.IsFinite(armLength) || armLength < 0f)
		{
			return null;
		}
		return new TargetMipRequestView
		{
			Camera = camera,
			Root = new FVector((float)root.X, (float)root.Y, (float)root.Z),
			Rotation = rotation,
			ArmOffset = new FVector((float)armOffset.X, (float)armOffset.Y, (float)armOffset.Z),
			ArmRotation = armRotation,
			ArmLength = armLength,
			FieldOfView = fieldOfView,
			DisplayStateVerified = verified
		};
	}
}
