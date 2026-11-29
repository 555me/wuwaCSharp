using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Module.QuestMultiLine.View.Items;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View;

public class QuestMultiLineView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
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
						goto IL_01eb;
					}
					questMultiLineView.TimePoints = questMultiLineView.OpenParam.TimePoints;
					questMultiLineView.ShowTimePointId = questMultiLineView.OpenParam.ShowTimePointId;
					questMultiLineView.PlayTimePointComponentAnim = questMultiLineView.OpenParam.PlayTimePointComponentAnim;
					questMultiLineView.StartSequenceFinishedResolve = new UniTaskCompletionSource();
					questMultiLineView.StartSequenceFinishedTask = questMultiLineView.StartSequenceFinishedResolve.Task;
					List<UniTask> list = new List<UniTask>();
					questMultiLineView.TimeLinePanel = new QuestMultiLineTimeLinePanel();
					list.Add(questMultiLineView.TimeLinePanel.CreateByActorAsync(((UActorComponent)questMultiLineView.GetItem(2)).GetOwner()));
					questMultiLineView.MapPanel = new QuestMultiLineMapPanel();
					list.Add(questMultiLineView.MapPanel.CreateThenShowByActorAsync(((UActorComponent)questMultiLineView.GetItem(0)).GetOwner()));
					questMultiLineView.TipsPanel = new QuestMultiLineTipsPanel();
					list.Add(questMultiLineView.TipsPanel.CreateByActorAsync(((UActorComponent)questMultiLineView.GetItem(4)).GetOwner()));
					questMultiLineView.SelectPanel = new QuestMultiLineSelectPanel();
					list.Add(questMultiLineView.SelectPanel.CreateByActorAsync(((UActorComponent)questMultiLineView.GetItem(3)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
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
				QuestMultiLineTimePointData? questMultiLineTimePointData = questMultiLineView.ResolveCurrentTimePoint();
				questMultiLineView.EarlyPrepare = questMultiLineTimePointData != null && questMultiLineTimePointData.Id == 2;
				if (questMultiLineView.EarlyPrepare)
				{
					val2 = questMultiLineView.PrepareViewAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_01eb;
				}
				goto end_IL_000e;
				IL_01eb:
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
	private struct _003COnEnsureBranch_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		public int branchId;

		public int branchPageId;

		private Action _003CrestoreZoomPivot_003E5__2;

		private Awaiter _003C_003Eu__1;

		private QuestMultiLineComponentData _003CmainRole_003E5__3;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0322: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				switch (num)
				{
				default:
					questMultiLineView.SelectPanel?.SetUiActive(visibility: false);
					val = questMultiLineView.BranchPlayPromise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnEnsureBranch_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_0092;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f0;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0189;
				case 3:
					try
					{
						if (num != 3)
						{
							val2 = questMultiLineView.PlaySequenceAsync("Camera_In");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnEnsureBranch_003Ed__49>(ref val, ref this);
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
					finally
					{
						if (num < 0)
						{
							_003CrestoreZoomPivot_003E5__2?.Invoke();
						}
					}
					val2 = LevelLoadingController.Instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, null, 0f, (object)(EFadeInScreenShowType)1, true, true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnEnsureBranch_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_02c6;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02c6;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01a7:
					_003CmainRole_003E5__3 = null;
					goto case 3;
					IL_02c6:
					val.GetResult();
					val2 = QuestMultiLineController.Instance.SendSelectBranchRequest(branchPageId, branchId);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnEnsureBranch_003Ed__49>(ref val, ref this);
						return;
					}
					break;
					IL_0092:
					val.GetResult();
					val2 = questMultiLineView.PlayUiOutAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnEnsureBranch_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_00f0;
					IL_0189:
					val.GetResult();
					_003CrestoreZoomPivot_003E5__2 = questMultiLineView.MapPanel.ApplyZoomPivotOnComponent(_003CmainRole_003E5__3);
					goto IL_01a7;
					IL_00f0:
					val.GetResult();
					_003CrestoreZoomPivot_003E5__2 = null;
					if (questMultiLineView.MapPanel != null)
					{
						_003CmainRole_003E5__3 = questMultiLineView.FindBranchMainRole(branchId);
						if (_003CmainRole_003E5__3 != null)
						{
							val2 = questMultiLineView.MapPanel.PanMapToCenterOnComponentAsync(_003CmainRole_003E5__3, clampToSafeArea: false);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnEnsureBranch_003Ed__49>(ref val, ref this);
								return;
							}
							goto IL_0189;
						}
						goto IL_01a7;
					}
					goto case 3;
				}
				val.GetResult();
				questMultiLineView.CloseMe();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrestoreZoomPivot_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrestoreZoomPivot_003E5__2 = null;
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
	private struct _003CPlayFightLightAsync_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = questMultiLineView.PlaySequenceAsync("Fight_Light");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayFightLightAsync_003Ed__55>(ref val2, ref this);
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
	private struct _003CPlayStartSequencerAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		public QuestMultiLineTimePointData curShowTimePoint;

		private QuestMultiLineMapPanel _003CmapPanel_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_003b;
				}
				if (questMultiLineView.MapPanel != null && questMultiLineView.TimeLinePanel != null && questMultiLineView.Sequencer != null)
				{
					_003CmapPanel_003E5__2 = questMultiLineView.MapPanel;
					goto IL_003b;
				}
				goto end_IL_000e;
				IL_003b:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = questMultiLineView.Sequencer.PlayAsync(curShowTimePoint, new AnimationSequencerContext
						{
							MapPanel = _003CmapPanel_003E5__2,
							TimeLinePanel = questMultiLineView.TimeLinePanel,
							View = questMultiLineView
						});
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStartSequencerAsync_003Ed__22>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						_003CmapPanel_003E5__2.RefreshComponentsClickable();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmapPanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmapPanel_003E5__2 = null;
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
	private struct _003CPlayUiOutAsync_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = questMultiLineView.PlaySequenceAsync("UI_Out");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUiOutAsync_003Ed__56>(ref val2, ref this);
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
	private struct _003CPrepareNormalTimePointView_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		public QuestMultiLineTimePointData curShowTimePoint;

		private List<QuestMultiLineComponentData> _003Ccomponents_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					questMultiLineView.TimeLinePanel?.SetUiActive(visibility: true);
					questMultiLineView.SelectPanel?.SetUiActive(visibility: false);
					val2 = questMultiLineView.RefreshTimeLine(questMultiLineView.TimePoints ?? new List<QuestMultiLineTimePointData>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareNormalTimePointView_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01cb;
					}
					IL_012d:
					val.GetResult();
					questMultiLineView.MapPanel.SetComponentFunction(questMultiLineView.OnClickComponent);
					if (questMultiLineView.PlayTimePointComponentAnim)
					{
						if (questMultiLineView.Sequencer == null)
						{
							questMultiLineView.Sequencer = new QuestMultiLineAnimationSequencer();
						}
						val2 = questMultiLineView.MapPanel.DrawComponentMovePath(_003Ccomponents_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareNormalTimePointView_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_01cb;
					}
					questMultiLineView.RefreshAreaStatus(new Dictionary<int, bool>());
					questMultiLineView.MapPanel.RefreshFullScreenNiagara(!string.IsNullOrEmpty(curShowTimePoint.ScreenEffect), curShowTimePoint.ScreenEffect);
					break;
					IL_00aa:
					val.GetResult();
					_003Ccomponents_003E5__2 = curShowTimePoint.UnlockComponents ?? new List<QuestMultiLineComponentData>();
					val2 = questMultiLineView.MapPanel.RefreshComponents(_003Ccomponents_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareNormalTimePointView_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_012d;
					IL_01cb:
					val.GetResult();
					questMultiLineView.MapPanel.HideAllForSequencer();
					questMultiLineView.MapPanel.SetComponentsClickable(clickable: false);
					questMultiLineView.TimeLinePanel.SetUiActive(visibility: false);
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponents_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponents_003E5__2 = null;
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
	private struct _003CPrepareViewAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		private QuestMultiLineTimePointData _003CcurShowTimePoint_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b1;
				}
				_003CcurShowTimePoint_003E5__2 = CS_0024_003C_003E8__locals11.ResolveCurrentTimePoint();
				if (_003CcurShowTimePoint_003E5__2 != null)
				{
					CS_0024_003C_003E8__locals11.FirstShowTimePoint = _003CcurShowTimePoint_003E5__2;
					if (QuestMultiLineUtils.IsBranchSelectTimePoint(_003CcurShowTimePoint_003E5__2))
					{
						CS_0024_003C_003E8__locals11.RefreshBranchSelectView(_003CcurShowTimePoint_003E5__2);
						goto IL_00b8;
					}
					UniTask val2 = CS_0024_003C_003E8__locals11.PrepareNormalTimePointView(_003CcurShowTimePoint_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareViewAsync_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00b1;
				}
				goto end_IL_000e;
				IL_00b8:
				CS_0024_003C_003E8__locals11.TimeLinePanel.SelectTimePoint(_003CcurShowTimePoint_003E5__2);
				QuestMultiLineModel.Instance.ClearTimePointRedDot(_003CcurShowTimePoint_003E5__2.Id);
				if (!QuestMultiLineUtils.IsBranchSelectTimePoint(_003CcurShowTimePoint_003E5__2))
				{
					CS_0024_003C_003E8__locals11.TimeLinePanel.ScrollTimePointToViewportCenter(_003CcurShowTimePoint_003E5__2);
				}
				CS_0024_003C_003E8__locals11.SelectPanel.SetClickFunction(CS_0024_003C_003E8__locals11.OnSelectBranch);
				CS_0024_003C_003E8__locals11.SelectPanel.SetEnsureFunction((int branchPageId, int branchId) =>
				{
					//IL_0003: Unknown result type (might be due to invalid IL or missing references)
					CS_0024_003C_003E8__locals11.OnEnsureBranch(branchPageId, branchId);
				});
				CS_0024_003C_003E8__locals11.RefreshTaskDescPanel(_003CcurShowTimePoint_003E5__2, playAnim: false);
				goto end_IL_000e;
				IL_00b1:
				val.GetResult();
				goto IL_00b8;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurShowTimePoint_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurShowTimePoint_003E5__2 = null;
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
	private struct _003CRefreshMap_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		private QuestMultiLineTimePointData _003CcurShowTimePoint_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CcurShowTimePoint_003E5__2 = questMultiLineView.GetCurShowTimePoint();
					List<QuestMultiLineComponentData> components = _003CcurShowTimePoint_003E5__2?.UnlockComponents ?? new List<QuestMultiLineComponentData>();
					UniTask val = questMultiLineView.MapPanel.RefreshComponents(components);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshMap_003Ed__37>(ref val2, ref this);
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
				questMultiLineView.MapPanel.SetComponentFunction(questMultiLineView.OnClickComponent);
				questMultiLineView.MapPanel.PlayAllComponentsAppearStart();
				Dictionary<int, bool> fightAreas = _003CcurShowTimePoint_003E5__2?.FightingAreaMap ?? new Dictionary<int, bool>();
				questMultiLineView.RefreshAreaStatus(fightAreas);
				if (questMultiLineView.HasActiveFightArea(fightAreas))
				{
					questMultiLineView.PlayFightLightAsync();
				}
				questMultiLineView.MapPanel.RefreshFullScreenNiagara(!string.IsNullOrEmpty(_003CcurShowTimePoint_003E5__2.ScreenEffect), _003CcurShowTimePoint_003E5__2.ScreenEffect);
				if (_003CcurShowTimePoint_003E5__2 != null)
				{
					questMultiLineView.RefreshTaskDescPanel(_003CcurShowTimePoint_003E5__2);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurShowTimePoint_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurShowTimePoint_003E5__2 = null;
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
	private struct _003CRefreshNormalTimePointView_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		public QuestMultiLineTimePointData curShowTimePoint;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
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
						goto IL_014f;
					}
					questMultiLineView.TimeLinePanel?.SetUiActive(visibility: true);
					questMultiLineView.SelectPanel?.SetUiActive(visibility: false);
					questMultiLineView.PlaySequenceAsync("TimeLine_In");
					val2 = questMultiLineView.RefreshTimeLine(questMultiLineView.TimePoints ?? new List<QuestMultiLineTimePointData>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNormalTimePointView_003Ed__33>(ref val, ref this);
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
				if (!questMultiLineView.PlayTimePointComponentAnim)
				{
					val2 = questMultiLineView.MapPanel.RefreshComponents(curShowTimePoint.UnlockComponents ?? new List<QuestMultiLineComponentData>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNormalTimePointView_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_014f;
				}
				questMultiLineView.RunSequencerAsync(curShowTimePoint);
				goto end_IL_000e;
				IL_014f:
				val.GetResult();
				questMultiLineView.MapPanel.SetComponentFunction(questMultiLineView.OnClickComponent);
				questMultiLineView.MapPanel.PlayAllComponentsAppearStart();
				Dictionary<int, bool> fightAreas = curShowTimePoint.FightingAreaMap ?? new Dictionary<int, bool>();
				questMultiLineView.RefreshAreaStatus(fightAreas);
				if (questMultiLineView.HasActiveFightArea(fightAreas))
				{
					questMultiLineView.PlayFightLightAsync();
				}
				questMultiLineView.MapPanel.RefreshFullScreenNiagara(!string.IsNullOrEmpty(curShowTimePoint.ScreenEffect), curShowTimePoint.ScreenEffect);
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
	private struct _003CRefreshTimeLine_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		public List<QuestMultiLineTimePointData> timePoints;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				}
				if (questMultiLineView.TimeLinePanel != null)
				{
					UniTask val2 = questMultiLineView.TimeLinePanel.RefreshTimeLine(timePoints);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTimeLine_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				goto end_IL_000e;
				IL_0078:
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
	private struct _003CRefreshView_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		private QuestMultiLineTimePointData _003CcurShowTimePoint_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a2;
				}
				_003CcurShowTimePoint_003E5__2 = CS_0024_003C_003E8__locals10.ResolveCurrentTimePoint();
				if (_003CcurShowTimePoint_003E5__2 != null)
				{
					if (QuestMultiLineUtils.IsBranchSelectTimePoint(_003CcurShowTimePoint_003E5__2))
					{
						CS_0024_003C_003E8__locals10.RefreshBranchSelectView(_003CcurShowTimePoint_003E5__2);
						goto IL_00a9;
					}
					UniTask val2 = CS_0024_003C_003E8__locals10.RefreshNormalTimePointView(_003CcurShowTimePoint_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshView_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_00a2;
				}
				goto end_IL_000e;
				IL_00a9:
				CS_0024_003C_003E8__locals10.TimeLinePanel.SelectTimePoint(_003CcurShowTimePoint_003E5__2);
				QuestMultiLineModel.Instance.ClearTimePointRedDot(_003CcurShowTimePoint_003E5__2.Id);
				if (!QuestMultiLineUtils.IsBranchSelectTimePoint(_003CcurShowTimePoint_003E5__2))
				{
					CS_0024_003C_003E8__locals10.TimeLinePanel.ScrollTimePointToViewportCenter(_003CcurShowTimePoint_003E5__2);
				}
				CS_0024_003C_003E8__locals10.SelectPanel.SetClickFunction(CS_0024_003C_003E8__locals10.OnSelectBranch);
				CS_0024_003C_003E8__locals10.SelectPanel.SetEnsureFunction((int branchPageId, int branchId) =>
				{
					//IL_0003: Unknown result type (might be due to invalid IL or missing references)
					CS_0024_003C_003E8__locals10.OnEnsureBranch(branchPageId, branchId);
				});
				CS_0024_003C_003E8__locals10.RefreshTaskDescPanel(_003CcurShowTimePoint_003E5__2);
				goto end_IL_000e;
				IL_00a2:
				val.GetResult();
				goto IL_00a9;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurShowTimePoint_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurShowTimePoint_003E5__2 = null;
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
	private struct _003CRunBranchSelectSequencerAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		public List<QuestMultiLineComponentData> components;

		public List<int> fightAreas;

		private QuestMultiLineMapPanel _003CmapPanel_003E5__2;

		private QuestMultiLineTimeLinePanel _003CtimeLinePanel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (questMultiLineView.MapPanel != null && questMultiLineView.TimeLinePanel != null)
					{
						_003CmapPanel_003E5__2 = questMultiLineView.MapPanel;
						_003CtimeLinePanel_003E5__3 = questMultiLineView.TimeLinePanel;
						if (questMultiLineView.Sequencer == null)
						{
							questMultiLineView.Sequencer = new QuestMultiLineAnimationSequencer();
						}
						questMultiLineView.Sequencer.Stop();
						val2 = _003CmapPanel_003E5__2.RefreshComponents(components);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunBranchSelectSequencerAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_00cd;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00cd:
					val.GetResult();
					_003CmapPanel_003E5__2.SetComponentsClickable(clickable: false);
					val2 = _003CmapPanel_003E5__2.DrawComponentMovePath(components);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunBranchSelectSequencerAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_0142;
					IL_0142:
					val.GetResult();
					_003CmapPanel_003E5__2.HideAllForSequencer();
					_003CmapPanel_003E5__2.SetComponentFunction(questMultiLineView.OnClickComponent);
					val2 = questMultiLineView.Sequencer.PlayBranchSelectAsync(components, fightAreas, new AnimationSequencerContext
					{
						MapPanel = _003CmapPanel_003E5__2,
						TimeLinePanel = _003CtimeLinePanel_003E5__3,
						View = questMultiLineView
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunBranchSelectSequencerAsync_003Ed__36>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmapPanel_003E5__2 = null;
				_003CtimeLinePanel_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmapPanel_003E5__2 = null;
			_003CtimeLinePanel_003E5__3 = null;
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
	private struct _003CRunDebugBranchConfirmAnim_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		public int? branchId;

		private Action _003CrestoreZoomPivot_003E5__2;

		private Awaiter _003C_003Eu__1;

		private QuestMultiLineComponentData _003CmainRole_003E5__3;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (questMultiLineView.MapPanel != null)
					{
						val2 = questMultiLineView.PlayUiOutAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunDebugBranchConfirmAnim_003Ed__59>(ref val, ref this);
							return;
						}
						goto IL_0084;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0084;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0127;
				case 2:
					break;
					IL_0145:
					_003CmainRole_003E5__3 = null;
					break;
					IL_0127:
					val.GetResult();
					_003CrestoreZoomPivot_003E5__2 = questMultiLineView.MapPanel.ApplyZoomPivotOnComponent(_003CmainRole_003E5__3);
					goto IL_0145;
					IL_0084:
					val.GetResult();
					_003CrestoreZoomPivot_003E5__2 = null;
					if (!branchId.HasValue)
					{
						break;
					}
					_003CmainRole_003E5__3 = questMultiLineView.FindBranchMainRole(branchId.Value);
					if (_003CmainRole_003E5__3 != null)
					{
						val2 = questMultiLineView.MapPanel.PanMapToCenterOnComponentAsync(_003CmainRole_003E5__3, clampToSafeArea: false);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunDebugBranchConfirmAnim_003Ed__59>(ref val, ref this);
							return;
						}
						goto IL_0127;
					}
					goto IL_0145;
				}
				try
				{
					if (num != 2)
					{
						val2 = questMultiLineView.PlaySequenceAsync("Camera_In");
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunDebugBranchConfirmAnim_003Ed__59>(ref val, ref this);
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
				finally
				{
					if (num < 0)
					{
						_003CrestoreZoomPivot_003E5__2?.Invoke();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrestoreZoomPivot_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrestoreZoomPivot_003E5__2 = null;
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
	private struct _003CRunSequencerAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestMultiLineView _003C_003E4__this;

		public QuestMultiLineTimePointData curShowTimePoint;

		private QuestMultiLineMapPanel _003CmapPanel_003E5__2;

		private QuestMultiLineTimeLinePanel _003CtimeLinePanel_003E5__3;

		private List<QuestMultiLineComponentData> _003Ccomponents_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestMultiLineView questMultiLineView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (questMultiLineView.MapPanel != null && questMultiLineView.TimeLinePanel != null)
					{
						_003CmapPanel_003E5__2 = questMultiLineView.MapPanel;
						_003CtimeLinePanel_003E5__3 = questMultiLineView.TimeLinePanel;
						if (questMultiLineView.Sequencer == null)
						{
							questMultiLineView.Sequencer = new QuestMultiLineAnimationSequencer();
						}
						_003Ccomponents_003E5__4 = curShowTimePoint.UnlockComponents ?? new List<QuestMultiLineComponentData>();
						val2 = _003CmapPanel_003E5__2.RefreshComponents(_003Ccomponents_003E5__4);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunSequencerAsync_003Ed__34>(ref val, ref this);
							return;
						}
						goto IL_00e0;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e0;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0149;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01de;
				case 3:
					break;
					IL_00e0:
					val.GetResult();
					val2 = _003CmapPanel_003E5__2.DrawComponentMovePath(_003Ccomponents_003E5__4);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunSequencerAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0149;
					IL_01de:
					val.GetResult();
					if (questMultiLineView.Sequencer != null)
					{
						break;
					}
					goto end_IL_000e;
					IL_0149:
					val.GetResult();
					_003CmapPanel_003E5__2.HideAllForSequencer();
					_003CmapPanel_003E5__2.SetComponentFunction(questMultiLineView.OnClickComponent);
					_003CmapPanel_003E5__2.SetComponentsClickable(clickable: false);
					_003CtimeLinePanel_003E5__3.SetUiActive(visibility: false);
					val = questMultiLineView.StartSequenceFinishedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunSequencerAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_01de;
				}
				try
				{
					if (num != 3)
					{
						val2 = questMultiLineView.Sequencer.PlayAsync(curShowTimePoint, new AnimationSequencerContext
						{
							MapPanel = _003CmapPanel_003E5__2,
							TimeLinePanel = _003CtimeLinePanel_003E5__3,
							View = questMultiLineView
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunSequencerAsync_003Ed__34>(ref val, ref this);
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
				finally
				{
					if (num < 0)
					{
						_003CmapPanel_003E5__2.RefreshComponentsClickable();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmapPanel_003E5__2 = null;
				_003CtimeLinePanel_003E5__3 = null;
				_003Ccomponents_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmapPanel_003E5__2 = null;
			_003CtimeLinePanel_003E5__3 = null;
			_003Ccomponents_003E5__4 = null;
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

	private const int EARLY_PREPARE_TIME_POINT_ID = 2;

	private List<QuestMultiLineTimePointData>? TimePoints;

	private int ShowTimePointId;

	private bool PlayTimePointComponentAnim;

	private QuestMultiLineMapPanel? MapPanel;

	private QuestMultiLineTimeLinePanel? TimeLinePanel;

	private QuestMultiLineSelectPanel? SelectPanel;

	private QuestMultiLineTipsPanel? TipsPanel;

	private QuestMultiLineAnimationSequencer? Sequencer;

	private UniTask BranchPlayPromise = UniTask.CompletedTask;

	private UniTask StartSequenceFinishedTask = UniTask.CompletedTask;

	private UniTaskCompletionSource? StartSequenceFinishedResolve;

	private bool EarlyPrepare;

	private QuestMultiLineTimePointData? FirstShowTimePoint;

	public new QuestMultiLineViewParams? OpenParam => base.OpenParam as QuestMultiLineViewParams;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareViewAsync_003Ed__19))]
	private UniTask PrepareViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareViewAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareViewAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareNormalTimePointView_003Ed__20))]
	private UniTask PrepareNormalTimePointView(QuestMultiLineTimePointData curShowTimePoint)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareNormalTimePointView_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curShowTimePoint = curShowTimePoint;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareNormalTimePointView_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayEnterAnimations()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		QuestMultiLineTimePointData firstShowTimePoint = FirstShowTimePoint;
		FirstShowTimePoint = null;
		if (firstShowTimePoint == null || QuestMultiLineUtils.IsBranchSelectTimePoint(firstShowTimePoint))
		{
			return;
		}
		if (PlayTimePointComponentAnim)
		{
			PlayStartSequencerAsync(firstShowTimePoint);
			return;
		}
		PlaySequenceAsync("TimeLine_In");
		MapPanel.PlayAllComponentsAppearStart();
		Dictionary<int, bool> fightAreas = firstShowTimePoint?.FightingAreaMap ?? new Dictionary<int, bool>();
		RefreshAreaStatus(fightAreas);
		if (HasActiveFightArea(fightAreas))
		{
			PlayFightLightAsync();
		}
		string title = firstShowTimePoint.Title;
		string desc = firstShowTimePoint.Desc;
		if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(desc))
		{
			PlaySequenceAsync("Tips_In");
		}
	}

	[AsyncStateMachine(typeof(_003CPlayStartSequencerAsync_003Ed__22))]
	private UniTask PlayStartSequencerAsync(QuestMultiLineTimePointData curShowTimePoint)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStartSequencerAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curShowTimePoint = curShowTimePoint;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStartSequencerAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<List<QuestMultiLineTimePointData>>(EEventName.QuestMultiLineTimePointChange, OnTimePointChange);
	}

	protected override void OnRemoveEventListener()
	{
		Sequencer?.Stop();
		UniTaskCompletionSource? startSequenceFinishedResolve = StartSequenceFinishedResolve;
		if (startSequenceFinishedResolve != null)
		{
			startSequenceFinishedResolve.TrySetResult();
		}
		StartSequenceFinishedResolve = null;
		EventSystem.Instance.Remove(EEventName.QuestMultiLineTimePointChange, (Delegate)new Action<List<QuestMultiLineTimePointData>>(OnTimePointChange));
	}

	protected override void OnAfterPlayStartSequence()
	{
		base.OnAfterPlayStartSequence();
		UniTaskCompletionSource? startSequenceFinishedResolve = StartSequenceFinishedResolve;
		if (startSequenceFinishedResolve != null)
		{
			startSequenceFinishedResolve.TrySetResult();
		}
		StartSequenceFinishedResolve = null;
		if (EarlyPrepare)
		{
			PlayEnterAnimations();
		}
	}

	protected override void OnStart()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		PopupCaptionItem popupCaptionItem = new PopupCaptionItem(GetItem(1));
		popupCaptionItem.SetCloseCallBack(OnCloseBtnClick);
		popupCaptionItem.SetHelpCallBack(OnHelpBtnClick);
		popupCaptionItem.CreateHomeBtn(EUiViewName.QuestMultiLineView, null, snapSize: true);
		TimeLinePanel?.SetTimePointFunction(OnClickTimePoint);
		TipsPanel?.SetUiActive(visibility: false);
		TipsPanel?.SetHideCallback(OnTipsHide);
		TipsPanel?.SetHideSelfBtnInterceptor(OnTipsHideSelfBtnIntercept);
		if (!EarlyPrepare)
		{
			RefreshView();
		}
	}

	protected override void OnAfterShow()
	{
		MapPanel?.MapShow();
	}

	protected override void OnBeforeHide()
	{
		MapPanel?.MapHide();
	}

	protected override void OnTick(float delta)
	{
		MapPanel?.OnTick(delta);
	}

	[AsyncStateMachine(typeof(_003CRefreshView_003Ed__30))]
	private UniTask RefreshView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshView_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshView_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private QuestMultiLineTimePointData? ResolveCurrentTimePoint()
	{
		QuestMultiLineTimePointData curShowTimePoint = GetCurShowTimePoint();
		if (curShowTimePoint != null)
		{
			return curShowTimePoint;
		}
		Log.Instance.Error((ELogModule)344, (ELogAuthor)106, "没有解锁的时间点", default(ReadOnlySpan<(string, object)>));
		if (TimePoints == null || TimePoints.Count <= 0)
		{
			return null;
		}
		return TimePoints[0];
	}

	private void RefreshBranchSelectView(QuestMultiLineTimePointData curShowTimePoint)
	{
		TimeLinePanel?.SetUiActive(visibility: false);
		SelectPanel?.SetUiActive(visibility: true);
		RefreshSelectPanel(curShowTimePoint);
		RefreshComponents(new List<QuestMultiLineComponentData>());
		RefreshAreaStatus(new Dictionary<int, bool>());
		MapPanel.RefreshFullScreenNiagara(isActive: false, curShowTimePoint.ScreenEffect);
	}

	[AsyncStateMachine(typeof(_003CRefreshNormalTimePointView_003Ed__33))]
	private UniTask RefreshNormalTimePointView(QuestMultiLineTimePointData curShowTimePoint)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNormalTimePointView_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curShowTimePoint = curShowTimePoint;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNormalTimePointView_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunSequencerAsync_003Ed__34))]
	private UniTask RunSequencerAsync(QuestMultiLineTimePointData curShowTimePoint)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunSequencerAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.curShowTimePoint = curShowTimePoint;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunSequencerAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTaskDescPanel(QuestMultiLineTimePointData curShowTimePoint, bool playAnim = true)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(5);
		if (item == null)
		{
			return;
		}
		if (QuestMultiLineUtils.IsBranchSelectTimePoint(curShowTimePoint))
		{
			item.SetUIActive(false);
			return;
		}
		string title = curShowTimePoint.Title;
		string desc = curShowTimePoint.Desc;
		if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(desc))
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), title);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), desc);
		if (playAnim)
		{
			PlaySequenceAsync("Tips_In");
		}
	}

	[AsyncStateMachine(typeof(_003CRunBranchSelectSequencerAsync_003Ed__36))]
	private UniTask RunBranchSelectSequencerAsync(List<QuestMultiLineComponentData> components, List<int> fightAreas)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRunBranchSelectSequencerAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.components = components;
		obj.fightAreas = fightAreas;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunBranchSelectSequencerAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshMap_003Ed__37))]
	private UniTask RefreshMap()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshMap_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshMap_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshTimeLine_003Ed__38))]
	private UniTask RefreshTimeLine(List<QuestMultiLineTimePointData> timePoints)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTimeLine_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.timePoints = timePoints;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTimeLine_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshComponents(List<QuestMultiLineComponentData> components)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		MapPanel.RefreshComponents(components);
		MapPanel.SetComponentFunction(OnClickComponent);
	}

	private void RefreshAreaStatus(Dictionary<int, bool> fightAreas)
	{
		MapPanel.RefreshFightArea(fightAreas);
	}

	private bool HasActiveFightArea(Dictionary<int, bool> fightAreas)
	{
		foreach (bool value in fightAreas.Values)
		{
			if (value)
			{
				return true;
			}
		}
		return false;
	}

	private void ShowComponentTips(QuestMultiLineComponentData componentData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		TipsPanel?.RefreshTips(componentData);
		if (TipsPanel != null)
		{
			TipsPanel.ShowAndPlayStartAsync();
		}
	}

	private void RefreshSelectPanel(QuestMultiLineTimePointData timePointData)
	{
		SelectPanel.RefreshPanel(timePointData);
	}

	private QuestMultiLineTimePointData? GetCurShowTimePoint()
	{
		if (TimePoints == null)
		{
			return null;
		}
		foreach (QuestMultiLineTimePointData timePoint in TimePoints)
		{
			if (timePoint.Id == ShowTimePointId)
			{
				return timePoint;
			}
		}
		for (int num = TimePoints.Count - 1; num >= 0; num--)
		{
			QuestMultiLineTimePointData questMultiLineTimePointData = TimePoints[num];
			if (questMultiLineTimePointData.IsUnLock)
			{
				ShowTimePointId = questMultiLineTimePointData.Id;
				return questMultiLineTimePointData;
			}
		}
		return null;
	}

	private void OnHelpBtnClick()
	{
		if (Sequencer == null || !Sequencer.IsPlaying)
		{
			HelpController.Instance.OpenHelpById(617);
		}
	}

	private void OnCloseBtnClick()
	{
		Sequencer?.Stop();
		MapPanel?.StopComponentMoveAlongPath();
		CloseMe();
	}

	private void OnClickTimePoint(QuestMultiLineTimePointData timePoint)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if ((Sequencer == null || !Sequencer.IsPlaying) && timePoint.Id != ShowTimePointId)
		{
			PlayTimePointComponentAnim = false;
			ShowTimePointId = timePoint.Id;
			RefreshMap();
		}
	}

	private void OnSelectBranch(int branchPageId, int branchId)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		List<QuestMultiLineBranchData> branchData = GetCurShowTimePoint().BranchPageData.BranchData;
		QuestMultiLineBranchData questMultiLineBranchData = null;
		foreach (QuestMultiLineBranchData item2 in branchData)
		{
			if (item2.BranchId == branchId)
			{
				questMultiLineBranchData = item2;
				break;
			}
		}
		if (questMultiLineBranchData != null && MapPanel != null)
		{
			bool flag = branchId == branchData[0].BranchId;
			PlaySequenceAsync(flag ? "Select_L" : "Select_R");
			List<int> list = new List<int>();
			int[] fightingAreas = questMultiLineBranchData.FightingAreas;
			foreach (int item in fightingAreas)
			{
				list.Add(item);
			}
			BranchPlayPromise = RunBranchSelectSequencerAsync(questMultiLineBranchData.Components, list);
		}
	}

	[AsyncStateMachine(typeof(_003COnEnsureBranch_003Ed__49))]
	private UniTask OnEnsureBranch(int branchPageId, int branchId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnEnsureBranch_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.branchPageId = branchPageId;
		obj.branchId = branchId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnEnsureBranch_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private QuestMultiLineComponentData? FindBranchMainRole(int branchId)
	{
		List<QuestMultiLineBranchData> list = GetCurShowTimePoint()?.BranchPageData?.BranchData;
		if (list == null)
		{
			return null;
		}
		foreach (QuestMultiLineBranchData item in list)
		{
			if (item.BranchId != branchId)
			{
				continue;
			}
			foreach (QuestMultiLineComponentData component in item.Components)
			{
				if (component.Type == 1)
				{
					return component;
				}
			}
			return null;
		}
		return null;
	}

	private void OnTimePointChange(List<QuestMultiLineTimePointData> timePoints)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		TimePoints = timePoints;
		if (Sequencer == null || !Sequencer.IsPlaying)
		{
			RefreshView();
		}
	}

	private void OnClickComponent(QuestMultiLineComponentData componentData)
	{
		if (Sequencer == null || !Sequencer.IsPlaying)
		{
			QuestMultiLineTimePointData curShowTimePoint = GetCurShowTimePoint();
			if (curShowTimePoint == null || !QuestMultiLineUtils.IsBranchSelectTimePoint(curShowTimePoint))
			{
				ShowComponentTips(componentData);
			}
		}
	}

	private void OnTipsHide()
	{
		MapPanel?.ClearAllComponentSelection();
	}

	private bool OnTipsHideSelfBtnIntercept()
	{
		return MapPanel?.TryClickComponentAtMousePosition() ?? false;
	}

	[AsyncStateMachine(typeof(_003CPlayFightLightAsync_003Ed__55))]
	public UniTask PlayFightLightAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayFightLightAsync_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayFightLightAsync_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayUiOutAsync_003Ed__56))]
	private UniTask PlayUiOutAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUiOutAsync_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUiOutAsync_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void DebugDrawPath(IReadOnlyList<Vector> points)
	{
	}

	public void DebugPlayBranchConfirmAnim(int? branchId = null)
	{
	}

	[AsyncStateMachine(typeof(_003CRunDebugBranchConfirmAnim_003Ed__59))]
	private UniTask RunDebugBranchConfirmAnim(int? branchId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunDebugBranchConfirmAnim_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.branchId = branchId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunDebugBranchConfirmAnim_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "QuestMultiLineView 引导 ExtraParam 不能为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (configParams[0] == "TimePoint")
		{
			if (configParams.Length < 2)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "QuestMultiLineView TimePoint 引导参数缺失", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			if (!int.TryParse(configParams[1], out var result) || result <= 0)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "QuestMultiLineView TimePoint 引导参数非法", new ReadOnlySpan<(string, object)>(("param", (object)configParams[1])));
				return null;
			}
			UUIItem val = TimeLinePanel?.GetGuideTimePointUiItem(result - 1);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (configParams[0] == "Component")
		{
			if (configParams.Length < 2)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "QuestMultiLineView Component 引导参数缺失", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			if (!int.TryParse(configParams[1], out var result2) || result2 <= 0)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "QuestMultiLineView Component 引导参数非法", new ReadOnlySpan<(string, object)>(("param", (object)configParams[1])));
				return null;
			}
			UUIItem val2 = MapPanel?.GetGuideComponentUiItem(result2);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		Log.Instance.Error((ELogModule)52, (ELogAuthor)96, "QuestMultiLineView 引导 ExtraParam 类型未知", new ReadOnlySpan<(string, object)>(("key", (object)configParams[0])));
		return null;
	}
}
