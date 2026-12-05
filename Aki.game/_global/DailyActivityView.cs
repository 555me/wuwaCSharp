using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DailyActivityView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CDailyTaskReward_003Eb__37_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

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
			DailyActivityView dailyActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dailyActivityView.DailyTaskRewardImplAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CDailyTaskReward_003Eb__37_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CRefreshDailyTaskView_003Eb__35_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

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
			DailyActivityView dailyActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dailyActivityView.RefreshDailyTaskViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshDailyTaskView_003Eb__35_0_003Ed>(ref val2, ref this);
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
	private struct _003C_003CRefreshWeeklyLoopView_003Eb__51_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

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
			DailyActivityView dailyActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dailyActivityView.RefreshWeeklyLoopViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshWeeklyLoopView_003Eb__51_0_003Ed>(ref val2, ref this);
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
	private struct _003CDailyTaskRewardImplAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

		private List<int> _003CtaskIndexList_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyActivityView dailyActivityView = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_008d;
				}
				_003CtaskIndexList_003E5__2 = new List<int>();
				List<int> list = new List<int>();
				for (int i = 0; i < dailyActivityView.TaskDataList.Count; i++)
				{
					DailyActiveTaskData dailyActiveTaskData = dailyActivityView.TaskDataList[i];
					if (dailyActiveTaskData.TaskState == EDailyActiveState.FinishedAndNotTaken)
					{
						_003CtaskIndexList_003E5__2.Add(i);
						list.Add(dailyActiveTaskData.TaskId.GetValueOrDefault());
					}
				}
				if (list.Count != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("DailyActivityView.TaskReward", show: true);
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				try
				{
					Awaiter<bool> val2;
					Awaiter val;
					UniTask val3;
					switch (num)
					{
					default:
						val2 = DailyActivityController.Instance.RequestDailyActivityTaskRewardAsync(list).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDailyTaskRewardImplAsync_003Ed__38>(ref val2, ref this);
							return;
						}
						goto IL_00ff;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ff;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c7;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_01c7:
						val.GetResult();
						val3 = dailyActivityView.RefreshDailyTaskViewAsync();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDailyTaskRewardImplAsync_003Ed__38>(ref val, ref this);
							return;
						}
						break;
						IL_00ff:
						if (val2.GetResult())
						{
							List<UniTask> list2 = new List<UniTask>();
							List<int>.Enumerator enumerator = _003CtaskIndexList_003E5__2.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									DailyActivityTaskItem dailyActivityTaskItem = dailyActivityView.TaskLoopView.UnsafeGetGridProxy(current);
									if (dailyActivityTaskItem != null)
									{
										list2.Add(dailyActivityTaskItem.PlayRewardAnimAsync());
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								}
							}
							val3 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDailyTaskRewardImplAsync_003Ed__38>(ref val, ref this);
								return;
							}
							goto IL_01c7;
						}
						goto end_IL_008d;
					}
					val.GetResult();
					end_IL_008d:;
				}
				finally
				{
					if (num < 0)
					{
						UiLayer.Instance.SetShowMaskLayer("DailyActivityView.TaskReward", show: false);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtaskIndexList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtaskIndexList_003E5__2 = null;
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
	private struct _003CInitTabViewAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

		private List<DailyActivityDefine.IDailyActivityMainTabData> _003CtabDataList_003E5__2;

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
			DailyActivityView dailyActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CtabDataList_003E5__2 = dailyActivityView.BuildTabDataList();
					UniTask val = dailyActivityView.MainTabLayout.RefreshByDataAsync(_003CtabDataList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTabViewAsync_003Ed__29>(ref val2, ref this);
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
				if (dailyActivityView.ExtraParams is AdventureGuideViewOpenData adventureGuideViewOpenData && adventureGuideViewOpenData.OpenParam.HasValue)
				{
					dailyActivityView.CurrentMainTab = (DailyActivityDefine.EDailyActivityMainTab)adventureGuideViewOpenData.OpenParam.Value;
					adventureGuideViewOpenData.OpenParam = null;
				}
				List<DailyActivityDefine.EDailyActivityMainTab> list = new List<DailyActivityDefine.EDailyActivityMainTab>();
				List<DailyActivityDefine.IDailyActivityMainTabData>.Enumerator enumerator = _003CtabDataList_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DailyActivityDefine.IDailyActivityMainTabData current = enumerator.Current;
						list.Add(current.TabType);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				DailyActivityDefine.EDailyActivityMainTab eDailyActivityMainTab = (list.Contains(dailyActivityView.CurrentMainTab) ? dailyActivityView.CurrentMainTab : (ListExtensions.GetValueOrNull<DailyActivityDefine.EDailyActivityMainTab>((IReadOnlyList<DailyActivityDefine.EDailyActivityMainTab>)list, 0) ?? DailyActivityDefine.EDailyActivityMainTab.Daily));
				if (eDailyActivityMainTab == 0)
				{
					eDailyActivityMainTab = DailyActivityDefine.EDailyActivityMainTab.Daily;
				}
				dailyActivityView.MainTabLayout.SelectGridProxyByKey(eDailyActivityMainTab);
				dailyActivityView.ApplyMainTabPanels(eDailyActivityMainTab);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabDataList_003E5__2 = null;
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
	private struct _003COnBeforeShowAsyncImplement_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyActivityView dailyActivityView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					val2 = DailyActivityController.Instance.RequestDailyActivityData().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowAsyncImplement_003Ed__21>(ref val2, ref this);
						return;
					}
					goto IL_0083;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e6;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0149;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ab;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01ab:
					val.GetResult();
					val3 = dailyActivityView.RefreshWeeklyLoopViewAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__21>(ref val, ref this);
						return;
					}
					break;
					IL_0083:
					val2.GetResult();
					val2 = WeeklyChallengeController.Instance.RequestWeeklyFrameworkInfo().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowAsyncImplement_003Ed__21>(ref val2, ref this);
						return;
					}
					goto IL_00e6;
					IL_0149:
					val.GetResult();
					val3 = dailyActivityView.RefreshDailyTaskViewAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_01ab;
					IL_00e6:
					val2.GetResult();
					val3 = dailyActivityView.InitTabViewAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0149;
				}
				val.GetResult();
				dailyActivityView.PlayTaskLoopAnim();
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyActivityView dailyActivityView = _003C_003E4__this;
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
						goto IL_0129;
					}
					dailyActivityView.DailyPanelProgress = new DailyActivityRewardPanel();
					dailyActivityView.DailyPanelProgress.DataAdapter = dailyActivityView.DailyRewardAdapter;
					val2 = dailyActivityView.DailyPanelProgress.CreateThenShowByActorAsync(((UActorComponent)dailyActivityView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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
				dailyActivityView.WeeklyPanelProgress = new DailyActivityRewardPanel();
				dailyActivityView.WeeklyPanelProgress.DataAdapter = dailyActivityView.WeeklyRewardAdapter;
				val2 = dailyActivityView.WeeklyPanelProgress.CreateThenShowByActorAsync(((UActorComponent)dailyActivityView.GetItem(11)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_0129;
				IL_0129:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDailyTaskViewAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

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
			DailyActivityView dailyActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dailyActivityView.TaskDataList = DailyActivityModel.Instance.DailyActivityTaskList;
					UniTask val = dailyActivityView.TaskLoopView.RefreshByDataAsync(dailyActivityView.TaskDataList, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDailyTaskViewAsync_003Ed__36>(ref val2, ref this);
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
	private struct _003CRefreshWeeklyLoopViewAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyActivityView dailyActivityView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				}
				if (dailyActivityView.WeeklyChallengeLoopView != null)
				{
					dailyActivityView.WeeklyTaskDataList = dailyActivityView.BuildWeeklyChallengeTaskDataList();
					UniTask val2 = dailyActivityView.WeeklyChallengeLoopView.RefreshByDataAsync(dailyActivityView.WeeklyTaskDataList, keepContentPosition: false, playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshWeeklyLoopViewAsync_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_008b;
				}
				goto end_IL_000e;
				IL_008b:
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

	private LoopScrollView<DailyActivityTaskItem, DailyActiveTaskData>? TaskLoopView;

	private List<DailyActiveTaskData>? TaskDataList;

	private DailyActivityRewardPanel? DailyPanelProgress;

	private DailyActivityRewardPanel? WeeklyPanelProgress;

	private CommonRewardPopup? RewardPopup;

	private string? CountDownString;

	private LevelSequencePlayer? StartLevelSequencePlayer;

	private float CurrentActivityValue;

	private GenericLayout<DailyActivityMainTabItem, DailyActivityDefine.IDailyActivityMainTabData>? MainTabLayout;

	private LoopScrollView<WeeklyChallengeItem, WeeklyChallengeTaskData>? WeeklyChallengeLoopView;

	private List<WeeklyChallengeTaskData>? WeeklyTaskDataList;

	private DailyActivityDefine.EDailyActivityMainTab CurrentMainTab = DailyActivityDefine.EDailyActivityMainTab.Daily;

	private readonly DailyActivityRewardAdapter DailyRewardAdapter = new DailyActivityRewardAdapter();

	private readonly WeeklyActivityRewardAdapter WeeklyRewardAdapter = new WeeklyActivityRewardAdapter();

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		TaskLoopView = new LoopScrollView<DailyActivityTaskItem, DailyActiveTaskData>(GetLoopScrollViewComponent(0), (AUIBaseActor)((UActorComponent)GetItem(1)).GetOwner(), CreateDailyTaskItem);
		MainTabLayout = new GenericLayout<DailyActivityMainTabItem, DailyActivityDefine.IDailyActivityMainTabData>((UUILayoutBase)(object)GetHorizontalLayout(5), CreateMainTabItem, (AUIBaseActor)((UActorComponent)GetItem(6)).GetOwner());
		WeeklyChallengeLoopView = new LoopScrollView<WeeklyChallengeItem, WeeklyChallengeTaskData>(GetLoopScrollViewComponent(7), (AUIBaseActor)((UActorComponent)GetItem(8)).GetOwner(), CreateWeeklyChallengeItem, isAsync: true);
		StartLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		RewardPopup = new CommonRewardPopup(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		DailyPanelProgress?.Destroy();
		DailyPanelProgress = null;
		WeeklyPanelProgress?.Destroy();
		WeeklyPanelProgress = null;
		StartLevelSequencePlayer?.Clear();
		StartLevelSequencePlayer = null;
		RewardPopup = null;
		TaskDataList = new List<DailyActiveTaskData>();
		WeeklyTaskDataList = new List<WeeklyChallengeTaskData>();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DailyActivityRefresh, (Action)OnDailyActivityRefresh);
		EventSystem.Instance.Add(EEventName.DailyActivityTaskUpdate, (Action)OnDailyTaskChangeRefresh);
		EventSystem.Instance.Add<int>(EEventName.DailyActivityValueChange, OnDailyValueChange);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.DailyActivityRewardTake, OnDailyRewardTake);
		EventSystem.Instance.Add(EEventName.DailyUpdateNotify, (Action)OnDailyUpdate);
		EventSystem.Instance.Add(EEventName.WeeklyChallengeRefresh, (Action)OnWeeklyChallengeRefresh);
		EventSystem.Instance.Add(EEventName.WeeklyChallengeScoreChanged, (Action)OnWeeklyScoreChanged);
		EventSystem.Instance.Add(EEventName.WeeklyChallengeRewardStateChanged, (Action)OnWeeklyRewardStateChanged);
		EventSystem.Instance.Add(EEventName.RefreshActivityRewardPopUp, (Action)OnRewardPopUpChange);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DailyActivityRefresh, (Action)OnDailyActivityRefresh);
		EventSystem.Instance.Remove(EEventName.DailyActivityTaskUpdate, (Action)OnDailyTaskChangeRefresh);
		EventSystem.Instance.Remove<int>(EEventName.DailyActivityValueChange, OnDailyValueChange);
		EventSystem.Instance.Remove<IReadOnlyList<int>>(EEventName.DailyActivityRewardTake, OnDailyRewardTake);
		EventSystem.Instance.Remove(EEventName.DailyUpdateNotify, (Action)OnDailyUpdate);
		EventSystem.Instance.Remove(EEventName.WeeklyChallengeRefresh, (Action)OnWeeklyChallengeRefresh);
		EventSystem.Instance.Remove(EEventName.WeeklyChallengeScoreChanged, (Action)OnWeeklyScoreChanged);
		EventSystem.Instance.Remove(EEventName.WeeklyChallengeRewardStateChanged, (Action)OnWeeklyRewardStateChanged);
		EventSystem.Instance.Remove(EEventName.RefreshActivityRewardPopUp, (Action)OnRewardPopUpChange);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Emit(EEventName.AdventureHelpBtn, 27);
		InitDailyActivityPanel();
		RefreshDoubleExpPanel();
		RefreshDailyCountDown(forceRefresh: true);
		StartLevelSequencePlayer?.PlayLevelSequenceByName("Start");
		HotKeyComponentUtil.SetupComponents(RootItem, EHotKeyCacheKey.RewardTakeDataCallback, (RewardTakeComponent component) =>
		{
			component.SetDataCallback(() => (CurrentMainTab == DailyActivityDefine.EDailyActivityMainTab.Weekly) ? ((object)WeeklyChallengeModel.Instance.GetLastNotTaken()) : ((object)DailyActivityModel.Instance.GetLastNotTaken()));
		});
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__21))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		RewardPopup.SetActive(visibility: false);
	}

	protected override void OnTickUiTabViewBase(float deltaTime)
	{
		DailyPanelProgress.OnTickRefresh(deltaTime);
		WeeklyPanelProgress.OnTickRefresh(deltaTime);
		RefreshDailyCountDown();
		RefreshDoubleExpPanel();
	}

	private void RefreshDoubleExpPanel()
	{
		UUIItem? item = GetItem(16);
		if (item != null)
		{
			item.SetUIActive(CurrentMainTab == DailyActivityDefine.EDailyActivityMainTab.Daily && DailyActivityModel.Instance.IsUnionExpDoubleBonusActive());
		}
	}

	private void RefreshDailyCountDown(bool forceRefresh = false)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		long num = ((CurrentMainTab == DailyActivityDefine.EDailyActivityMainTab.Weekly) ? WeeklyChallengeModel.Instance.WeeklyEndTime : DailyActivityModel.Instance.DayEndTime);
		if (num == 0L && CountDownString != "")
		{
			CountDownString = "";
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num2 = Math.Max((double)num - serverTime, 0.0);
		string text = "";
		string text2 = "";
		if (num2 <= TimeUtil.Instance.Minute)
		{
			text2 = "Text_RefreshText_Text01";
		}
		else
		{
			ETimeType value = (ETimeType)((num2 >= 86400.0) ? 3 : ((!(num2 >= 3600.0)) ? 1 : 2));
			ETimeType value2 = (ETimeType)((num2 >= 86400.0) ? 2 : ((num2 >= 3600.0) ? 1 : 0));
			text = TimeUtil.Instance.GetCountDownDataFormat2(num2, value, value2).CountDownText ?? "";
			text2 = "Text_RefreshText_Text";
		}
		string text3 = text2 + "_" + text;
		if ((CountDownString != text3) | forceRefresh)
		{
			CountDownString = text3;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(15), text2, new _003C_003Ez__ReadOnlySingleElementList<object>(text));
	}

	private void OnDailyUpdate()
	{
		if (!(UiModel.Instance.GetTopView(ELayerType.Normal)?.ViewInfo?.Name != EUiViewName.AdventureGuideView))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DailyActivityRefresh);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private List<DailyActivityDefine.IDailyActivityMainTabData> BuildTabDataList()
	{
		List<DailyActivityDefine.IDailyActivityMainTabData> list = new List<DailyActivityDefine.IDailyActivityMainTabData>();
		if (FunctionModel.Instance.IsOpen(EFunctionType.DailyActivity))
		{
			Dictionary<int, DailyActivityDefine.IActivityGoalData> dailyActivityGoalMap = DailyActivityModel.Instance.DailyActivityGoalMap;
			bool flag = dailyActivityGoalMap.Count > 0;
			if (flag)
			{
				foreach (DailyActivityDefine.IActivityGoalData value in dailyActivityGoalMap.Values)
				{
					if (value.State != EDailyActiveState.FinishedAndTaken)
					{
						flag = false;
						break;
					}
				}
			}
			list.Add(new DailyActivityDefine.DailyActivityMainTabData
			{
				TabType = DailyActivityDefine.EDailyActivityMainTab.Daily,
				IsFinished = flag
			});
		}
		if (FunctionModel.Instance.IsOpen(EFunctionType.WeeklyChallenge) && WeeklyChallengeModel.Instance.WeeklyConfigId != 0)
		{
			IReadOnlyDictionary<int, DailyActivityDefine.IActivityGoalData> weeklyGoalMap = WeeklyChallengeModel.Instance.WeeklyGoalMap;
			bool flag2 = weeklyGoalMap.Count > 0;
			if (flag2)
			{
				foreach (DailyActivityDefine.IActivityGoalData value2 in weeklyGoalMap.Values)
				{
					if (value2.State != EDailyActiveState.FinishedAndTaken)
					{
						flag2 = false;
						break;
					}
				}
			}
			list.Add(new DailyActivityDefine.DailyActivityMainTabData
			{
				TabType = DailyActivityDefine.EDailyActivityMainTab.Weekly,
				IsFinished = flag2
			});
		}
		return list;
	}

	private void RefreshMainTabData()
	{
		MainTabLayout.RefreshByDataDirectlySync(BuildTabDataList());
	}

	[AsyncStateMachine(typeof(_003CInitTabViewAsync_003Ed__29))]
	private UniTask InitTabViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTabViewAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTabViewAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyMainTabPanels(DailyActivityDefine.EDailyActivityMainTab tab)
	{
		CurrentMainTab = tab;
		if (tab == DailyActivityDefine.EDailyActivityMainTab.Daily)
		{
			MarkTabOpened(tab);
		}
		bool flag = tab == DailyActivityDefine.EDailyActivityMainTab.Daily;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (!flag)
		{
			InitWeeklyActivityPanel();
			RefreshWeeklyLoopView();
		}
		else if (TaskDataList != null)
		{
			PlayTaskLoopAnim();
		}
		RefreshDailyCountDown(forceRefresh: true);
		RefreshDoubleExpPanel();
	}

	private void MarkTabOpened(DailyActivityDefine.EDailyActivityMainTab tab)
	{
		long num = ((tab == DailyActivityDefine.EDailyActivityMainTab.Daily) ? DailyActivityModel.Instance.DayEndTime : WeeklyChallengeModel.Instance.WeeklyEndTime);
		if (num > 0 && DailyActivityModel.Instance.GetFirstOpenTabTime(tab).GetValueOrDefault() != num)
		{
			DailyActivityModel.Instance.SetFirstOpenTabTime(tab, (int)num);
			EventSystem.Instance.Emit(EEventName.DailyActivityMainTabOpened, (int)tab);
		}
	}

	private void OnMainTabClick(DailyActivityDefine.EDailyActivityMainTab tab)
	{
		if (tab != CurrentMainTab)
		{
			MainTabLayout?.SelectGridProxyByKey(tab);
			ApplyMainTabPanels(tab);
		}
	}

	private DailyActivityMainTabItem CreateMainTabItem()
	{
		return new DailyActivityMainTabItem
		{
			OnToggleCallBack = OnMainTabClick
		};
	}

	private void PlayTaskLoopAnim()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetLoopScrollViewComponent(0)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
	}

	private void RefreshDailyTaskView()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("Refresh", [AsyncStateMachine(typeof(_003C_003CRefreshDailyTaskView_003Eb__35_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshDailyTaskView_003Eb__35_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshDailyTaskView_003Eb__35_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshDailyTaskViewAsync_003Ed__36))]
	private UniTask RefreshDailyTaskViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDailyTaskViewAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDailyTaskViewAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DailyTaskReward()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("Refresh", [AsyncStateMachine(typeof(_003C_003CDailyTaskReward_003Eb__37_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDailyTaskReward_003Eb__37_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDailyTaskReward_003Eb__37_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CDailyTaskRewardImplAsync_003Ed__38))]
	private UniTask DailyTaskRewardImplAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDailyTaskRewardImplAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDailyTaskRewardImplAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDailyActivityPanel()
	{
		GetText(3).SetText("0", true);
		CurrentActivityValue = DailyActivityModel.Instance.ActivityValue;
		GetText(2).SetText(CurrentActivityValue.ToString(), true);
		DailyPanelProgress.Init();
	}

	private float SetDailyActivityValue()
	{
		int activityValue = DailyActivityModel.Instance.ActivityValue;
		GetText(2).SetText(activityValue.ToString(), true);
		if ((float)activityValue > CurrentActivityValue)
		{
			if (UiViewSequence.HasSequenceNameInPlaying("Refresh"))
			{
				UiViewSequence.ReplaySequence("Refresh");
			}
			else
			{
				UiViewSequence.PlaySequence("Refresh");
			}
		}
		CurrentActivityValue = activityValue;
		return activityValue;
	}

	private void RefreshDailyActivityPanel()
	{
		float value = SetDailyActivityValue();
		DailyPanelProgress.RefreshProgressBarDynamic(value);
	}

	private void OnDailyActivityRefresh()
	{
		RefreshDailyTaskView();
		SetDailyActivityValue();
		DailyPanelProgress.Init();
		if (CurrentMainTab == DailyActivityDefine.EDailyActivityMainTab.Daily)
		{
			MarkTabOpened(DailyActivityDefine.EDailyActivityMainTab.Daily);
		}
		RefreshMainTabData();
	}

	private void OnDailyTaskChangeRefresh()
	{
		RefreshDailyTaskView();
	}

	private void OnDailyValueChange(int value)
	{
		RefreshDailyActivityPanel();
		RefreshMainTabData();
	}

	private void OnDailyRewardTake(IReadOnlyList<int> _)
	{
		RefreshMainTabData();
	}

	private DailyActivityTaskItem CreateDailyTaskItem()
	{
		DailyActivityTaskItem dailyActivityTaskItem = new DailyActivityTaskItem();
		dailyActivityTaskItem.SetClickReceiveCb(DailyTaskReward);
		return dailyActivityTaskItem;
	}

	private void OnRewardPopUpChange()
	{
		RewardPopupData rewardData = DailyActivityModel.Instance.RewardData;
		RewardPopup.Refresh(rewardData);
	}

	private void InitWeeklyActivityPanel()
	{
		GetText(10).SetText("0", true);
		int weeklyCurrentScore = WeeklyChallengeModel.Instance.WeeklyCurrentScore;
		GetText(9).SetText(weeklyCurrentScore.ToString(), true);
		WeeklyPanelProgress.Init();
	}

	private WeeklyChallengeItem CreateWeeklyChallengeItem()
	{
		return new WeeklyChallengeItem();
	}

	private List<WeeklyChallengeTaskData> BuildWeeklyChallengeTaskDataList()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<int> obj = WeeklyChallengeModel.Instance.WeeklyPlayIds ?? new List<int>();
		List<WeeklyChallengeTaskData> list = new List<WeeklyChallengeTaskData>();
		foreach (int item in obj)
		{
			Nullable playConfigById = WeeklyChallengeConfig.Instance.GetPlayConfigById(item);
			if (playConfigById.HasValue)
			{
				WeeklyFrameHelp value = playConfigById.Value;
				int unlockCondition = value.UnlockCondition;
				bool isUnlocked = unlockCondition <= 0 || LevelGeneralController.Instance.CheckCondition(unlockCondition.ToString(), null, true);
				list.Add(new WeeklyChallengeTaskData
				{
					ConfigId = item,
					IsUnlocked = isUnlocked
				});
			}
		}
		list.Sort((WeeklyChallengeTaskData a, WeeklyChallengeTaskData b) =>
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			Nullable playConfigById2 = WeeklyChallengeConfig.Instance.GetPlayConfigById(a.ConfigId);
			Nullable playConfigById3 = WeeklyChallengeConfig.Instance.GetPlayConfigById(b.ConfigId);
			int num2;
			WeeklyFrameHelp valueOrDefault;
			if (!playConfigById3.HasValue)
			{
				num2 = 0;
			}
			else
			{
				valueOrDefault = playConfigById3.GetValueOrDefault();
				num2 = valueOrDefault.Sort;
			}
			int num3;
			if (!playConfigById2.HasValue)
			{
				num3 = 0;
			}
			else
			{
				valueOrDefault = playConfigById2.GetValueOrDefault();
				num3 = valueOrDefault.Sort;
			}
			int num4 = num2 - num3;
			return (num4 != 0) ? num4 : (b.ConfigId - a.ConfigId);
		});
		if (list.Count < 3)
		{
			for (int num = list.Count; num < 3; num++)
			{
				list.Add(new WeeklyChallengeTaskData
				{
					ConfigId = 0,
					IsUnlocked = false
				});
			}
		}
		return list;
	}

	private void RefreshWeeklyLoopView()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UiAsyncTask task = new UiAsyncTask("RefreshWeekly", [AsyncStateMachine(typeof(_003C_003CRefreshWeeklyLoopView_003Eb__51_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshWeeklyLoopView_003Eb__51_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshWeeklyLoopView_003Eb__51_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshWeeklyLoopViewAsync_003Ed__52))]
	private UniTask RefreshWeeklyLoopViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshWeeklyLoopViewAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshWeeklyLoopViewAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWeeklyChallengeRefresh()
	{
		RefreshWeeklyLoopView();
		if (CurrentMainTab == DailyActivityDefine.EDailyActivityMainTab.Weekly)
		{
			WeeklyPanelProgress.Init();
		}
		RefreshMainTabData();
	}

	private void OnWeeklyScoreChanged()
	{
		if (CurrentMainTab == DailyActivityDefine.EDailyActivityMainTab.Weekly)
		{
			int weeklyCurrentScore = WeeklyChallengeModel.Instance.WeeklyCurrentScore;
			GetText(9).SetText(weeklyCurrentScore.ToString(), true);
			WeeklyPanelProgress.RefreshProgressBarDynamic(weeklyCurrentScore);
		}
	}

	private void OnWeeklyRewardStateChanged()
	{
		RefreshMainTabData();
		if (CurrentMainTab == DailyActivityDefine.EDailyActivityMainTab.Weekly)
		{
			WeeklyPanelProgress.Init();
		}
	}

	private UUIItem? GetActivityMainTabByIndex(int index)
	{
		if (MainTabLayout == null)
		{
			return null;
		}
		return MainTabLayout.GetLayoutItemByIndex(index)?.GetRootItem();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length >= 2)
		{
			string text = configParams[0].ToString();
			int num = int.Parse(configParams[1]);
			switch (text)
			{
			case "Task":
			{
				UUIItem gridByDisplayIndex = TaskLoopView.GetGridByDisplayIndex(num);
				if (gridByDisplayIndex != null)
				{
					return new UUIItem[2] { gridByDisplayIndex, gridByDisplayIndex };
				}
				break;
			}
			case "Gift":
			{
				UUIItem rewardItemByIndex = DailyPanelProgress.GetRewardItemByIndex(num);
				if (rewardItemByIndex != null)
				{
					return new UUIItem[2] { rewardItemByIndex, rewardItemByIndex };
				}
				break;
			}
			case "ActivityMainTab":
			{
				UUIItem activityMainTabByIndex = GetActivityMainTabByIndex(num);
				if (activityMainTabByIndex == null)
				{
					return null;
				}
				return new UUIItem[2] { activityMainTabByIndex, activityMainTabByIndex };
			}
			}
		}
		Log.Instance.Error((ELogModule)50, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}
}
