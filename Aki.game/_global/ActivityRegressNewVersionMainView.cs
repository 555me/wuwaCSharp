using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressNewVersionMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int CaptionNameList = 0;

		public const int Bg = 1;

		public const int SubViewRoot = 2;

		public const int Bg2 = 3;

		public const int TitleItem = 4;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public ActivityRegressNewVersionMainView _003C_003E4__this;

		public EActivityNewVersionSubViewType viewType;

		internal void _003COpenSubUi_003Eb__0(UiPanelBase view)
		{
			if (view != null)
			{
				_003C_003E4__this.SubViewMap[viewType] = view;
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeSubUi_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressNewVersionMainView _003C_003E4__this;

		public EActivityNewVersionSubViewType subViewType;

		public int subTabIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionMainView activityRegressNewVersionMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0120;
				}
				UniTask val2;
				if (activityRegressNewVersionMainView.CurrentSubViewType != subViewType)
				{
					if (activityRegressNewVersionMainView.CurrentSubViewType.HasValue)
					{
						val2 = activityRegressNewVersionMainView.HideSubUi(activityRegressNewVersionMainView.CurrentSubViewType.Value);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeSubUi_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00b5;
					}
					goto IL_00bc;
				}
				goto end_IL_000e;
				IL_00bc:
				val2 = activityRegressNewVersionMainView.OpenSubUi(subViewType, subTabIndex);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeSubUi_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_0120;
				IL_0120:
				val.GetResult();
				activityRegressNewVersionMainView.CurrentSubViewType = subViewType;
				activityRegressNewVersionMainView.UpdateTitle();
				goto end_IL_000e;
				IL_00b5:
				val.GetResult();
				goto IL_00bc;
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
	private struct _003CCreateSubUi_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UiPanelBase> _003C_003Et__builder;

		public ActivityRegressNewVersionMainView _003C_003E4__this;

		public EActivityNewVersionSubViewType viewType;

		private UiPanelBase _003CsubUi_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionMainView activityRegressNewVersionMainView = _003C_003E4__this;
			UiPanelBase result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (num != 1)
					{
						_003CsubUi_003E5__2 = null;
						UUIItem item = activityRegressNewVersionMainView.GetItem(2);
						EActivityNewVersionSubViewType eActivityNewVersionSubViewType = viewType;
						UniTask val;
						if (eActivityNewVersionSubViewType == EActivityNewVersionSubViewType.RoleGachaPool)
						{
							_003CsubUi_003E5__2 = new ActivityRegressNewVersionRoleView();
							val = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync("UiItem_InvocationGuide", item);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__18>(ref val2, ref this);
								return;
							}
							goto IL_00b5;
						}
						if (eActivityNewVersionSubViewType != EActivityNewVersionSubViewType.MainLine)
						{
							goto IL_0134;
						}
						_003CsubUi_003E5__2 = new ActivityRegressNewVersionMainQuestView();
						val = _003CsubUi_003E5__2.CreateThenShowByResourceIdAsync("UiItem_MissionGuide", item);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSubUi_003Ed__18>(ref val2, ref this);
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
					goto IL_0134;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00b5;
				IL_00b5:
				val2.GetResult();
				goto IL_0134;
				IL_0134:
				result = _003CsubUi_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsubUi_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsubUi_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CCreateTabs_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressNewVersionMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionMainView activityRegressNewVersionMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012b;
					}
					CommonTabComponentData<ActivityRegressTabItemPanel> data = new CommonTabComponentData<ActivityRegressTabItemPanel>(activityRegressNewVersionMainView.ProxyCreateTabItem, activityRegressNewVersionMainView.OnTabSelected, activityRegressNewVersionMainView.GetCommonData);
					activityRegressNewVersionMainView.CaptionTabComponent = new ActivityRegressMainCaptionListPanel();
					AActor owner = ((UActorComponent)activityRegressNewVersionMainView.GetItem(0)).GetOwner();
					activityRegressNewVersionMainView.CaptionTabComponent.Init(data);
					val2 = activityRegressNewVersionMainView.CaptionTabComponent.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTabs_003Ed__11>(ref val, ref this);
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
				val2 = activityRegressNewVersionMainView.RefreshTabs();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateTabs_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_012b;
				IL_012b:
				val.GetResult();
				activityRegressNewVersionMainView.CaptionTabComponent.BindTabTitleCallBack(() =>
				{
					UiManager.Instance.CloseView(EUiViewName.ActivityRegressNewVersionMainView);
				});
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
	private struct _003CHideSubUi_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressNewVersionMainView _003C_003E4__this;

		public EActivityNewVersionSubViewType viewType;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionMainView activityRegressNewVersionMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				}
				if (activityRegressNewVersionMainView.SubViewMap.TryGetValue(viewType, out UiPanelBase value))
				{
					val = value.HideAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CHideSubUi_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_007b;
				}
				goto end_IL_000e;
				IL_007b:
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressNewVersionMainView _003C_003E4__this;

		private EActivityNewVersionSubViewType _003CopenSubViewType_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionMainView activityRegressNewVersionMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CopenSubViewType_003E5__2 = ((!(activityRegressNewVersionMainView.OpenParam is EActivityNewVersionSubViewType eActivityNewVersionSubViewType)) ? EActivityNewVersionSubViewType.MainLine : eActivityNewVersionSubViewType);
					UniTask val = activityRegressNewVersionMainView.CreateTabs();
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
				activityRegressNewVersionMainView.CaptionTabComponent.SelectToggleByIndex((int)_003CopenSubViewType_003E5__2, bIgnored: true);
				activityRegressNewVersionMainView.CaptionTabComponent.SetPnlListUiActive(bActive: true);
				activityRegressNewVersionMainView.CaptionTabComponent.BindCanExecuteChange(activityRegressNewVersionMainView.CanToggleChange);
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
	private struct _003COpenSubUi_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressNewVersionMainView _003C_003E4__this;

		public EActivityNewVersionSubViewType viewType;

		private _003C_003Ec__DisplayClass17_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionMainView activityRegressNewVersionMainView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_014c;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass17_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.viewType = viewType;
					if (activityRegressNewVersionMainView.SubViewMap.ContainsKey(_003C_003E8__1.viewType))
					{
						goto IL_00df;
					}
					UniTask val2 = UniTaskExtensions.ContinueWith<UiPanelBase>(activityRegressNewVersionMainView.CreateSubUi(_003C_003E8__1.viewType), (Action<UiPanelBase>)((UiPanelBase view) =>
					{
						if (view != null)
						{
							_003C_003E8__1._003C_003E4__this.SubViewMap[_003C_003E8__1.viewType] = view;
						}
					}));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenSubUi_003Ed__17>(ref val3, ref this);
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
				goto IL_00df;
				IL_014c:
				val.GetResult();
				goto end_IL_000e;
				IL_00df:
				val = activityRegressNewVersionMainView.SubViewMap[_003C_003E8__1.viewType].ShowAsync().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenSubUi_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_014c;
				end_IL_000e:;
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
	private struct _003CRefreshTabs_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressNewVersionMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressNewVersionMainView activityRegressNewVersionMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<ProtoGachaPoolInfo> gachaPoolUpPool = ActivityRegressModel.Instance.GetGachaPoolUpPool();
					if (gachaPoolUpPool != null && gachaPoolUpPool.Count > 0)
					{
						activityRegressNewVersionMainView.TabTypeList.Add(EActivityNewVersionSubViewType.RoleGachaPool);
					}
					activityRegressNewVersionMainView.TabTypeList.Add(EActivityNewVersionSubViewType.MainLine);
					List<CommonTabItemData> list = new List<CommonTabItemData>();
					for (int i = 0; i < activityRegressNewVersionMainView.TabTypeList.Count; i++)
					{
						CommonTabItemData item = new CommonTabItemData
						{
							Index = i,
							Data = activityRegressNewVersionMainView.CaptionTabComponent.GetTabComponentData(i)
						};
						list.Add(item);
					}
					UniTask val = activityRegressNewVersionMainView.CaptionTabComponent.RefreshTabItemByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabs_003Ed__12>(ref val2, ref this);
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

	private const int TAB_CD = 600;

	private readonly Dictionary<EActivityNewVersionSubViewType, UiPanelBase> SubViewMap = new Dictionary<EActivityNewVersionSubViewType, UiPanelBase>();

	private EActivityNewVersionSubViewType? CurrentSubViewType;

	private readonly List<EActivityNewVersionSubViewType> TabTypeList = new List<EActivityNewVersionSubViewType>();

	private ActivityRegressMainCaptionListPanel? CaptionTabComponent;

	private double LastClickTime;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem))
		};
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

	protected override void OnStart()
	{
		GetItem(4).SetUIActive(false);
	}

	[AsyncStateMachine(typeof(_003CCreateTabs_003Ed__11))]
	private UniTask CreateTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateTabs_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateTabs_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshTabs_003Ed__12))]
	private UniTask RefreshTabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabs_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabs_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ActivityRegressTabItemPanel ProxyCreateTabItem(UUIItem? uiItem, int? index)
	{
		return new ActivityRegressTabItemPanel();
	}

	private void OnTabSelected(int index)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		ChangeSubUi(TabTypeList[index]);
	}

	[AsyncStateMachine(typeof(_003CChangeSubUi_003Ed__15))]
	private UniTask ChangeSubUi(EActivityNewVersionSubViewType subViewType, int subTabIndex = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeSubUi_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.subViewType = subViewType;
		obj.subTabIndex = subTabIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeSubUi_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateTitle()
	{
		if (CurrentSubViewType.HasValue)
		{
			string textId = GetTypeTitle(CurrentSubViewType.Value) ?? "";
			string text = GetTypeTitleIconPath(CurrentSubViewType.Value) ?? "";
			string iconPath = ((text != null && text != "") ? UiResourceConfig.Instance.GetResourcePath(text) : "");
			CaptionTabComponent.UpdateTitle(iconPath, new CommonTabTitleData(textId));
		}
	}

	[AsyncStateMachine(typeof(_003COpenSubUi_003Ed__17))]
	private UniTask OpenSubUi(EActivityNewVersionSubViewType viewType, int subTabIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSubUi_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSubUi_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateSubUi_003Ed__18))]
	private UniTask<UiPanelBase> CreateSubUi(EActivityNewVersionSubViewType viewType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSubUi_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UiPanelBase>.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSubUi_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHideSubUi_003Ed__19))]
	private UniTask HideSubUi(EActivityNewVersionSubViewType viewType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHideSubUi_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewType = viewType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHideSubUi_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonTabData GetCommonData(int index)
	{
		EActivityNewVersionSubViewType type = TabTypeList[index];
		string textId = GetTypeTitle(type) ?? "";
		string typeTitleIconPath = GetTypeTitleIconPath(type);
		return new CommonTabData((typeTitleIconPath != null && typeTitleIconPath != "") ? UiResourceConfig.Instance.GetResourcePath(typeTitleIconPath) : "", new CommonTabTitleData(textId));
	}

	private string? GetTypeTitle(EActivityNewVersionSubViewType type)
	{
		return type switch
		{
			EActivityNewVersionSubViewType.RoleGachaPool => "Regress_NewVersion_Role_Title", 
			EActivityNewVersionSubViewType.MainLine => "Regress_NewVersion_MainLine_Title", 
			_ => null, 
		};
	}

	private string? GetTypeTitleIconPath(EActivityNewVersionSubViewType type)
	{
		return type switch
		{
			EActivityNewVersionSubViewType.RoleGachaPool => "SP_IconComDrawcard", 
			EActivityNewVersionSubViewType.MainLine => "SP_FuncIconRenwu", 
			_ => null, 
		};
	}

	protected bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int num = 600;
		if (LastClickTime == 0.0 || Time.Instance.Now - LastClickTime >= (double)num)
		{
			return true;
		}
		return false;
	}
}
