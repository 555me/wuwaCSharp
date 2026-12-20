using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.Plot.PlotView;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Plot.Sequence.Assistant;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotViewHud : UiTickViewBase, ISimulatePlot
{
	private enum ECompDefine
	{
		NpcName,
		NpcTitle,
		Content,
		LineItem,
		PlotItem,
		LeftPoint,
		RightPoint,
		CenterPoint,
		TextScrollView,
		OptionPanel,
		OptionLayout,
		OptionItem,
		OptionLimitBar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePlotContainerAsync_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UUIItem> _003C_003Et__builder;

		public PlotViewHud _003C_003E4__this;

		private PlotMechaPortraitContainer _003Ccontainer_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewHud plotViewHud = _003C_003E4__this;
			UUIItem result;
			try
			{
				if (num != 0)
				{
					_003Ccontainer_003E5__2 = new PlotMechaPortraitContainer();
					plotViewHud.PlotMechaPortraitContainer = _003Ccontainer_003E5__2;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003Ccontainer_003E5__2.CreateForPlotViewHudAsync(plotViewHud.GetRootItem());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePlotContainerAsync_003Ed__56>(ref val2, ref this);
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
				catch (Exception ex)
				{
					Log.Instance.Error((ELogModule)115, (ELogAuthor)119, "剧情通讯容器创建异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
					result = null;
					goto end_IL_000e;
				}
				UUIItem? plotCommunicationParent = _003Ccontainer_003E5__2.GetPlotCommunicationParent();
				if (plotCommunicationParent == null)
				{
					Log.Instance.Error((ELogModule)115, (ELogAuthor)119, "剧情通讯容器创建失败或挂点无效", default(ReadOnlySpan<(string, object)>));
				}
				result = plotCommunicationParent;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontainer_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontainer_003E5__2 = null;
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
	private struct _003CDestroyPlotContainerAsync_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewHud _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewHud plotViewHud = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0083;
				}
				PlotMechaPortraitContainer plotMechaPortraitContainer = plotViewHud.PlotMechaPortraitContainer;
				plotViewHud.PlotMechaPortraitContainer = null;
				plotViewHud.PlotMechaPortraitContainerTask = null;
				if (plotMechaPortraitContainer != null)
				{
					val = plotMechaPortraitContainer.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDestroyPlotContainerAsync_003Ed__57>(ref val, ref this);
						return;
					}
					goto IL_0083;
				}
				goto end_IL_000e;
				IL_0083:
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
	private struct _003CGetCommunicationParentAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UUIItem> _003C_003Et__builder;

		public PlotViewHud _003C_003E4__this;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewHud plotViewHud = _003C_003E4__this;
			UUIItem result;
			try
			{
				Awaiter<UUIItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				if (plotViewHud.CurrentCommunicationConfig != null && !plotViewHud.WaitToDestroy && !plotViewHud.IsDestroyOrDestroying)
				{
					if (!plotViewHud.PlotMechaPortraitContainerTask.HasValue)
					{
						Log.Instance.Error((ELogModule)115, (ELogAuthor)119, "剧情通讯容器尚未触发创建", default(ReadOnlySpan<(string, object)>));
						goto IL_00c3;
					}
					val = plotViewHud.PlotMechaPortraitContainerTask.Value.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003CGetCommunicationParentAsync_003Ed__62>(ref val, ref this);
						return;
					}
					goto IL_00bb;
				}
				result = null;
				goto end_IL_000e;
				IL_00bb:
				val.GetResult();
				goto IL_00c3;
				IL_00c3:
				result = plotViewHud.GetCommunicationParent();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CGetEntitySequenceButtonRootAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UUIItem> _003C_003Et__builder;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UUIItem result;
			try
			{
				Awaiter<UUIItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				if (UiManager.Instance.GetViewByName(EUiViewName.BattleView) is BattleView battleView)
				{
					val = battleView.GetTopPanelEntitySequenceButtonRootAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003CGetEntitySequenceButtonRootAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "实体剧情加速按钮挂载失败，BattleView不存在", default(ReadOnlySpan<(string, object)>));
				result = null;
				goto end_IL_0007;
				IL_00a1:
				UUIItem result2 = val.GetResult();
				if (result2 == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("IsInTouch", Info.Instance.IsInTouch());
					buffer[1] = ("IsInGamepad", Info.Instance.IsInGamepad());
					instance.Error((ELogModule)115, (ELogAuthor)27, "实体剧情加速按钮挂载失败，BattleView顶部挂点不存在", (ReadOnlySpan<(string, object)>)buffer);
				}
				result = result2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewHud _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewHud plotViewHud = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006d;
				}
				if (plotViewHud.IsControlEntitySequenceBridge())
				{
					UniTask val2 = plotViewHud.OpenEntitySequenceViewAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_006d;
				}
				goto end_IL_000e;
				IL_006d:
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewHud _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewHud plotViewHud = _003C_003E4__this;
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
						goto IL_00dd;
					}
					plotViewHud.CurrentCommunicationConfig = null;
					plotViewHud.NeedRefreshCommunication = false;
					val2 = plotViewHud.CommonLogic.DestroyPortraitItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__44>(ref val, ref this);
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
				val2 = plotViewHud.DestroyPlotContainerAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__44>(ref val, ref this);
					return;
				}
				goto IL_00dd;
				IL_00dd:
				val.GetResult();
				plotViewHud.SyncMechaHudCommunicationState();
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
	private struct _003COpenEntitySequenceViewAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewHud _003C_003E4__this;

		private int _003Ctoken_003E5__2;

		private EntitySequenceView _003CentitySequenceView_003E5__3;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewHud plotViewHud = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<UUIItem> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0128;
					}
					_003Ctoken_003E5__2 = ++plotViewHud.EntitySequenceAttachToken;
					val2 = plotViewHud.GetEntitySequenceButtonRootAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003COpenEntitySequenceViewAsync_003Ed__35>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UUIItem result = val2.GetResult();
				if (result != null && _003Ctoken_003E5__2 == plotViewHud.EntitySequenceAttachToken && !plotViewHud.IsDestroyOrDestroying)
				{
					_003CentitySequenceView_003E5__3 = new EntitySequenceView();
					plotViewHud.EntitySequenceView = _003CentitySequenceView_003E5__3;
					UniTask val3 = _003CentitySequenceView_003E5__3.OpenAsync(result);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenEntitySequenceViewAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0128;
				}
				goto end_IL_000e;
				IL_0128:
				val.GetResult();
				(UiManager.Instance.GetViewByName(EUiViewName.BattleView) as BattleView).AddChild(_003CentitySequenceView_003E5__3);
				if (_003Ctoken_003E5__2 != plotViewHud.EntitySequenceAttachToken || plotViewHud.IsDestroyOrDestroying)
				{
					if (plotViewHud.EntitySequenceView == _003CentitySequenceView_003E5__3)
					{
						plotViewHud.EntitySequenceView = null;
					}
					UniTaskExtensions.Forget(_003CentitySequenceView_003E5__3.CloseAsync());
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CentitySequenceView_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CentitySequenceView_003E5__3 = null;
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
	private struct _003CRebuildCommunicationAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewHud _003C_003E4__this;

		public SetHeadIconVisible config;

		public bool useMecha;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewHud CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = CS_0024_003C_003E8__locals9.CommonLogic.RebuildPortraitItemAsync(CS_0024_003C_003E8__locals9.RootItem, config.HeadStyleConfig, useMecha, () => !CS_0024_003C_003E8__locals9.PendingCloseCommunication.HasValue);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildCommunicationAsync_003Ed__61>(ref val2, ref this);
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
						CS_0024_003C_003E8__locals9.IsRebuildingCommunication = false;
						(SetHeadIconVisible, Action)? pendingCloseCommunication = CS_0024_003C_003E8__locals9.PendingCloseCommunication;
						if (pendingCloseCommunication.HasValue)
						{
							(SetHeadIconVisible, Action) valueOrDefault = pendingCloseCommunication.GetValueOrDefault();
							CS_0024_003C_003E8__locals9.PendingCloseCommunication = null;
							CS_0024_003C_003E8__locals9.IsPortraitOperationRunning = false;
							CS_0024_003C_003E8__locals9.HandlePortraitVisible(valueOrDefault.Item1, valueOrDefault.Item2);
						}
						else
						{
							CS_0024_003C_003E8__locals9.OnPortraitOperationFinished();
						}
					}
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
	private struct _003CRefreshEntitySequenceParentAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewHud _003C_003E4__this;

		private int _003Ctoken_003E5__2;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewHud plotViewHud = _003C_003E4__this;
			try
			{
				Awaiter<UUIItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				if (plotViewHud.EntitySequenceView != null)
				{
					_003Ctoken_003E5__2 = ++plotViewHud.EntitySequenceAttachToken;
					val = plotViewHud.GetEntitySequenceButtonRootAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003CRefreshEntitySequenceParentAsync_003Ed__48>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				UUIItem result = val.GetResult();
				if (result != null && _003Ctoken_003E5__2 == plotViewHud.EntitySequenceAttachToken && plotViewHud.EntitySequenceView != null)
				{
					plotViewHud.EntitySequenceView.SetParentUiItem(result);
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

	private const float TRANSLUCENT_ALPHA = 0.6f;

	private const string CONTROL_ENTITY_OPTION_PAUSE = "ControlEntityHudOption";

	private PlotTextCommonLogic CommonLogic;

	private TimerHandle? DelayTimer;

	private TimerHandle? AudioEndDelayTimer;

	private bool IsSubtitleFinishDelay;

	private bool IsAudioFinishDelay;

	private bool IsInSubtitle;

	private bool IsInOption;

	private bool IsHang;

	private bool HasBindActionGamepad;

	private bool HasBindActionOther;

	private bool PauseByControlEntityOption;

	private int CurrentSequenceSubtitleId = -1;

	private bool IsControlEntityHudVisible = true;

	private EntitySequenceView? EntitySequenceView;

	private int EntitySequenceAttachToken;

	private SetHeadIconVisible? CurrentCommunicationConfig;

	private bool UseMechaCommunication;

	private bool ShouldAttachToMechaHud;

	private bool IsPortraitOperationRunning;

	private bool NeedRefreshCommunication;

	private bool IsRebuildingCommunication;

	private (SetHeadIconVisible Config, Action Callback)? PendingCloseCommunication;

	private PlotMechaPortraitContainer? PlotMechaPortraitContainer;

	private Nullable PlotMechaPortraitContainerTask;

	public ITalkItem? CurrentSubtitle => CommonLogic.CurrentContent;

	public void SimulateClickSubtitle()
	{
	}

	public void SimulateClickOption()
	{
	}

	public PlotViewHud(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUILayoutBase));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISliderComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIScrollViewComponent scrollView = GetScrollView(8);
		if (scrollView != null)
		{
			scrollView.SetCanScroll(false);
		}
		if (scrollView != null)
		{
			scrollView.SetRayCastTargetForScrollView(false);
		}
		CommonLogic = new PlotTextCommonLogic(GetItem(4), GetText(0), GetText(1), GetText(2), GetItem(3), scrollView, this, GetLayoutBase(10), GetItem(11), GetSlider(12), UiViewSequence);
		CommonLogic.SetPlotContentAnimFinishCallback(HandleSubtitleAnimFinished);
		CommonLogic.SetPlotAudioEndCallback(HandlePlotAudioEnd);
		CommonLogic.SetPlotContentUpdateCallback(OnPlotContentUpdated);
		SetPlotPosition();
		SetTextWidth();
		IsHang = false;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenEntitySequenceViewAsync_003Ed__35))]
	private UniTask OpenEntitySequenceViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenEntitySequenceViewAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenEntitySequenceViewAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetEntitySequenceButtonRootAsync_003Ed__36))]
	private UniTask<UUIItem?> GetEntitySequenceButtonRootAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CGetEntitySequenceButtonRootAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UUIItem>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetEntitySequenceButtonRootAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandleSubtitleAnimFinished()
	{
		if (!IsControlEntitySequenceBridge())
		{
			DelayHandleSubtitleActions();
		}
	}

	private void DelayHandleSubtitleActions()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (!IsControlEntitySequenceBridge())
		{
			RemoveDelayTimer();
			float val = PlotModel.Instance.PlotGlobalConfig.EndWaitTimeLevelD * 1000f;
			DelayTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				DelayTimer = null;
				IsSubtitleFinishDelay = true;
				TrySubmitSubtitle();
			}), Math.Max(CommonLogic.PlayDelayTime.GetValueOrDefault(), val), (Stat)null, (string)null, true, 1f);
		}
	}

	private void HandlePlotAudioEnd(float tailTime)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		if (IsControlEntitySequenceBridge())
		{
			return;
		}
		RemoveAudioEndDelayTimer();
		if (tailTime <= 20f)
		{
			IsAudioFinishDelay = true;
			TrySubmitSubtitle();
			return;
		}
		AudioEndDelayTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			AudioEndDelayTimer = null;
			IsAudioFinishDelay = true;
			TrySubmitSubtitle();
		}), tailTime, (Stat)null, (string)null, true, 1f);
	}

	private void TrySubmitSubtitle()
	{
		if (IsSubtitleFinishDelay && IsAudioFinishDelay && !IsControlEntitySequenceBridge())
		{
			HandleSubtitleActions();
		}
	}

	private void HandleSubtitleActions()
	{
		RemoveDelayTimer();
		RemoveAudioEndDelayTimer();
		IsSubtitleFinishDelay = false;
		IsAudioFinishDelay = false;
		IsInSubtitle = false;
		if (!IsControlEntitySequenceBridge())
		{
			FlowController.Instance.FlowShowTalk.SubmitSubtitle(CommonLogic.CurrentContent);
		}
	}

	private void RemoveDelayTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(DelayTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayTimer);
		}
		DelayTimer = null;
	}

	private void RemoveAudioEndDelayTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(AudioEndDelayTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(AudioEndDelayTimer);
		}
		AudioEndDelayTimer = null;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__44))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<ITalkItem>(EEventName.UpdatePlotSubtitle, UpdatePlotSubtitle);
		EventSystem.Instance.Add<SetHeadIconVisible, Action>(EEventName.UpdatePortraitVisible, HandlePortraitVisible);
		EventSystem.Instance.Add(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
		EventSystem.Instance.Add<bool>(EEventName.HangPlotViewHud, OnHang);
		EventSystem.Instance.Add<UiParam>(EEventName.UpdatePlotUiParam, UpdateUiParam);
		EventSystem.Instance.Add(EEventName.ShowPlotSubtitleOptions, (Action)ShowOptions);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		SequenceController.Instance.Event.Add(ESequenceEventName.UpdateSeqSubtitle, (Delegate)new Action<PlotSubtitleConfig>(UpdateSequenceSubtitle));
		SequenceController.Instance.Event.Add(ESequenceEventName.HandlePlotOptionSelected, (Delegate)new Action<int>(HandlePlotOptionSelected));
		SequenceController.Instance.Event.Add(ESequenceEventName.HandleSeqSubtitleEnd, (Delegate)new Action<int, bool>(HandleSeqSubtitleEnd));
		SequenceController.Instance.Event.Add(ESequenceEventName.HandleSubSequenceStop, (Delegate)new Action(HandleSubSequenceStop));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<ITalkItem>(EEventName.UpdatePlotSubtitle, UpdatePlotSubtitle);
		EventSystem.Instance.Remove<SetHeadIconVisible, Action>(EEventName.UpdatePortraitVisible, HandlePortraitVisible);
		EventSystem.Instance.Remove(EEventName.ClearPlotSubtitle, (Action)ClearPlotSubtitle);
		EventSystem.Instance.Remove<bool>(EEventName.HangPlotViewHud, OnHang);
		EventSystem.Instance.Remove<UiParam>(EEventName.UpdatePlotUiParam, UpdateUiParam);
		EventSystem.Instance.Remove(EEventName.ShowPlotSubtitleOptions, (Action)ShowOptions);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		SequenceController.Instance.Event.Remove(ESequenceEventName.UpdateSeqSubtitle, (Delegate)new Action<PlotSubtitleConfig>(UpdateSequenceSubtitle));
		SequenceController.Instance.Event.Remove(ESequenceEventName.HandlePlotOptionSelected, (Delegate)new Action<int>(HandlePlotOptionSelected));
		SequenceController.Instance.Event.Remove(ESequenceEventName.HandleSeqSubtitleEnd, (Delegate)new Action<int, bool>(HandleSeqSubtitleEnd));
		SequenceController.Instance.Event.Remove(ESequenceEventName.HandleSubSequenceStop, (Delegate)new Action(HandleSubSequenceStop));
	}

	private void OnInputControllerChange(EInputControllerType _1, EInputControllerType _2)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (HasBindActionGamepad || HasBindActionOther)
		{
			HandleActionBinding(bBind: false);
			HandleActionBinding(bBind: true);
		}
		EntitySequenceView?.RefreshActionBinding();
		UniTaskExtensions.Forget(RefreshEntitySequenceParentAsync());
	}

	[AsyncStateMachine(typeof(_003CRefreshEntitySequenceParentAsync_003Ed__48))]
	private UniTask RefreshEntitySequenceParentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshEntitySequenceParentAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshEntitySequenceParentAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowOptions()
	{
		IsInOption = true;
		CommonLogic.ShowOptions();
		BindInput();
	}

	private void ClearOptions()
	{
		IsInOption = false;
		CommonLogic.ClearOptions();
		UnbindInput();
	}

	private void UpdateSequenceSubtitle(PlotSubtitleConfig inPlotSubtitleInfo)
	{
		if (IsControlEntitySequenceBridge())
		{
			ITalkItem subtitles = inPlotSubtitleInfo.Subtitles;
			if (subtitles != null)
			{
				SetControlEntityHudVisible(visible: true);
				CurrentSequenceSubtitleId = subtitles.Id;
				UpdatePlotSubtitle(subtitles);
			}
		}
	}

	private void UpdatePlotSubtitle(ITalkItem inPlotSubtitleInfo)
	{
		if (!IsHang)
		{
			RemoveDelayTimer();
			RemoveAudioEndDelayTimer();
			IsSubtitleFinishDelay = false;
			IsAudioFinishDelay = false;
			IsInSubtitle = true;
			ClearOptions();
			CommonLogic.UpdatePlotSubtitle(inPlotSubtitleInfo);
		}
	}

	protected virtual void OnPlotContentUpdated(string text)
	{
	}

	private void HandlePortraitVisible(SetHeadIconVisible headIconInfo, Action callback)
	{
		if (!headIconInfo.Visible && IsRebuildingCommunication)
		{
			PendingCloseCommunication = (headIconInfo, callback);
			return;
		}
		if (headIconInfo.Visible && CurrentCommunicationConfig == null)
		{
			bool flag = SceneTeamModel.Instance.GetCurrentTeamItem?.IsMecha() ?? false;
			if (flag && PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD)
			{
				UseMechaCommunication = true;
			}
			ShouldAttachToMechaHud = flag && PlotController.Instance.PlotViewManager.IsMechaHudShowNotified;
			if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD)
			{
				EnsurePlotContainer();
			}
		}
		CurrentCommunicationConfig = (headIconInfo.Visible ? headIconInfo : null);
		if (headIconInfo.Visible && PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD && ShouldAttachToMechaHud)
		{
			SyncMechaHudCommunicationState();
		}
		NeedRefreshCommunication = false;
		IsPortraitOperationRunning = true;
		CommonLogic.HandlePortraitVisible(RootItem, headIconInfo, () =>
		{
			OnPortraitOperationFinished(callback);
		}, UseMechaCommunication);
	}

	private void EnsurePlotContainer()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!PlotMechaPortraitContainerTask.HasValue)
		{
			PlotMechaPortraitContainerTask = CreatePlotContainerAsync().Preserve();
		}
	}

	[AsyncStateMachine(typeof(_003CCreatePlotContainerAsync_003Ed__56))]
	private UniTask<UUIItem?> CreatePlotContainerAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePlotContainerAsync_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UUIItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePlotContainerAsync_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDestroyPlotContainerAsync_003Ed__57))]
	private UniTask DestroyPlotContainerAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyPlotContainerAsync_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyPlotContainerAsync_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SyncMechaHudCommunicationState()
	{
		bool communicationVisible = CurrentCommunicationConfig != null && UseMechaCommunication && ShouldAttachToMechaHud && CanDisplayCommunication();
		(HudUnitManager.Instance.Get(typeof(MechaHudHandle)) as MechaHudHandle)?.SetCommunicationVisible(communicationVisible);
	}

	private void OnPortraitOperationFinished(Action? plotCallback = null)
	{
		IsPortraitOperationRunning = false;
		RefreshCommunicationVisibility();
		try
		{
			plotCallback?.Invoke();
		}
		finally
		{
			CheckCommunicationState();
		}
	}

	private void CheckCommunicationState()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!IsPortraitOperationRunning && NeedRefreshCommunication && CurrentCommunicationConfig != null && CanRunPortraitOperation())
		{
			NeedRefreshCommunication = false;
			IsPortraitOperationRunning = true;
			IsRebuildingCommunication = true;
			UniTaskExtensions.Forget(RebuildCommunicationAsync(CurrentCommunicationConfig, UseMechaCommunication));
		}
	}

	[AsyncStateMachine(typeof(_003CRebuildCommunicationAsync_003Ed__61))]
	private UniTask RebuildCommunicationAsync(SetHeadIconVisible config, bool useMecha)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildCommunicationAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.useMecha = useMecha;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildCommunicationAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetCommunicationParentAsync_003Ed__62))]
	public UniTask<UUIItem?> GetCommunicationParentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetCommunicationParentAsync_003Ed__62 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UUIItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetCommunicationParentAsync_003Ed__62>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem? GetCommunicationParent()
	{
		if (CurrentCommunicationConfig == null || WaitToDestroy || IsDestroyOrDestroying)
		{
			return null;
		}
		if (!ShouldAttachToMechaHud)
		{
			return PlotMechaPortraitContainer?.GetPlotCommunicationParent();
		}
		return GetMechaCommunicationParent();
	}

	private bool CanRunPortraitOperation()
	{
		if (IsShowOrShowing)
		{
			return !WaitToDestroy;
		}
		return false;
	}

	public bool CanDisplayCommunication()
	{
		if (!WaitToDestroy && !IsDestroyOrDestroying)
		{
			return IsUiActiveInHierarchy();
		}
		return false;
	}

	private UUIItem? GetMechaCommunicationParent()
	{
		return (HudUnitManager.Instance.Get(typeof(MechaHudHandle)) as MechaHudHandle)?.GetCommunicateBoxContainer();
	}

	private void RefreshCommunicationVisibility()
	{
		if (UseMechaCommunication)
		{
			bool flag = CanDisplayCommunication();
			if (!flag || !IsPortraitOperationRunning)
			{
				CommonLogic.SetPortraitItemActive(flag);
			}
			SyncMechaHudCommunicationState();
		}
	}

	public void HandleMechaHudVisibleChanged(bool shown)
	{
		if (WaitToDestroy || IsDestroyOrDestroying || CurrentCommunicationConfig == null)
		{
			return;
		}
		bool flag = ShouldAttachToMechaHud != shown;
		ShouldAttachToMechaHud = shown;
		if (flag)
		{
			if (!shown)
			{
				UUIItem plotRoot = GetCommunicationParent() ?? RootItem;
				CommonLogic.MoveMechaPortraitToPlotHud(plotRoot);
			}
			if (shown && !UseMechaCommunication)
			{
				UseMechaCommunication = true;
			}
			SyncMechaHudCommunicationState();
			NeedRefreshCommunication = true;
			CheckCommunicationState();
		}
	}

	public void StopVoiceOnInterrupt(ExecuteActionArgs args)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CommonLogic?.ClearCurPlayAudio(args);
	}

	private void ClearPlotSubtitle()
	{
		IsInSubtitle = false;
		CommonLogic.ClearPlotContent();
		ClearOptions();
		RemoveDelayTimer();
		RemoveAudioEndDelayTimer();
		IsSubtitleFinishDelay = false;
		IsAudioFinishDelay = false;
		ResumeSequenceForControlEntityOption();
		CurrentSequenceSubtitleId = -1;
	}

	private void ClearSubtitleDisplayOnEnd()
	{
		IsInSubtitle = false;
		CommonLogic.ClearPlotContent(keepCurrentContent: true);
		RemoveDelayTimer();
		RemoveAudioEndDelayTimer();
		IsSubtitleFinishDelay = false;
		IsAudioFinishDelay = false;
		CurrentSequenceSubtitleId = -1;
	}

	private void HandleSeqSubtitleEnd(int id, bool isSkip)
	{
		if (!IsControlEntitySequenceBridge())
		{
			return;
		}
		ITalkItem currentSubtitle = CurrentSubtitle;
		if (((currentSubtitle != null) ? currentSubtitle.Id : CurrentSequenceSubtitleId) != id)
		{
			return;
		}
		if (isSkip)
		{
			ClearPlotSubtitle();
			SetControlEntityHudVisible(visible: false);
			return;
		}
		ITalkItem val = currentSubtitle ?? PlotModel.Instance.CurTalkItem;
		if (val != null && CheckHasSubtitleOptions(val))
		{
			ClearSubtitleDisplayOnEnd();
			PauseSequenceForControlEntityOption();
			ShowOptions();
		}
		else
		{
			ClearPlotSubtitle();
			SetControlEntityHudVisible(visible: false);
		}
	}

	private void HandlePlotOptionSelected(int inOptionIndex)
	{
		if (IsControlEntitySequenceBridge())
		{
			ClearPlotSubtitle();
			SetControlEntityHudVisible(visible: false);
		}
	}

	private void HandleSubSequenceStop()
	{
		if (IsControlEntitySequenceBridge())
		{
			ClearPlotSubtitle();
			SetControlEntityHudVisible(visible: false);
		}
	}

	private void OnHang(bool isHang = false)
	{
		OnHang(isHang, true);
	}

	private void OnHang(bool isHang = false, bool bSetActive = true)
	{
		if (IsHang == isHang || (!isHang && IsHideOrHiding))
		{
			return;
		}
		IsHang = isHang;
		if (isHang)
		{
			if (bSetActive)
			{
				SetUiActive(visibility: false);
			}
			PauseSubtitle();
			PauseOptions();
			FlowController.Instance.CountDownSkip(enable: true);
		}
		else
		{
			if (bSetActive)
			{
				SetUiActive(visibility: true);
			}
			ResumeSubtitle();
			ResumeOptions();
			FlowController.Instance.CountDownSkip(enable: false);
		}
		RefreshCommunicationVisibility();
	}

	protected override void OnAfterPlayStartSequence()
	{
		AttachView();
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: true);
		OnHang(PlotModel.Instance?.HangViewHud ?? false, bSetActive: false);
		SetEnableTranslucent(PlotModel.Instance.TranslucentHud);
		IsControlEntityHudVisible = true;
		RefreshCommunicationVisibility();
		CheckCommunicationState();
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.PlotViewChange, ViewInfo.Name, p2: false);
		OnHang(isHang: true, bSetActive: false);
		IsControlEntityHudVisible = false;
	}

	protected override void OnAfterHide()
	{
		RefreshCommunicationVisibility();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		(HudUnitManager.Instance.Get(typeof(MechaHudHandle)) as MechaHudHandle)?.SetCommunicationVisible(visible: false);
		UniTaskExtensions.Forget(DestroyPlotContainerAsync());
		EntitySequenceAttachToken++;
		CommonLogic?.Clear();
		RemoveDelayTimer();
		RemoveAudioEndDelayTimer();
		FlowController.Instance.CountDownSkip(enable: false);
		ResumeSequenceForControlEntityOption();
		IsControlEntityHudVisible = false;
		if (EntitySequenceView != null)
		{
			UniTaskExtensions.Forget(EntitySequenceView.CloseAsync());
			EntitySequenceView = null;
		}
	}

	private bool IsControlEntitySequenceBridge()
	{
		return PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.ControlEntity;
	}

	private bool CheckHasSubtitleOptions(ITalkItem subtitle)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)subtitle.Type.GetValueOrDefault() != 3)
		{
			return (subtitle.Options?.Count ?? 0) > 0;
		}
		return true;
	}

	private void PauseSequenceForControlEntityOption()
	{
		if (!PauseByControlEntityOption)
		{
			PauseByControlEntityOption = true;
			SequenceController.Instance.PauseSequence("ControlEntityHudOption");
		}
	}

	private void ResumeSequenceForControlEntityOption()
	{
		if (PauseByControlEntityOption)
		{
			PauseByControlEntityOption = false;
			SequenceController.Instance.ResumeSequence("ControlEntityHudOption");
		}
	}

	private void SetControlEntityHudVisible(bool visible)
	{
		if (!IsControlEntitySequenceBridge() || IsControlEntityHudVisible == visible)
		{
			return;
		}
		IsControlEntityHudVisible = visible;
		SetUiActive(visible);
		if (visible)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
	}

	private void SetPlotPosition()
	{
		if (OpenParam is UiParam { Position: not null, ViewName: not null, ViewName: var viewName } uiParam && !(viewName == EUiViewName.BattleView))
		{
			UUIItem item = GetItem(4);
			if (uiParam.Position == EPlotLowLevelPosition.Right)
			{
				item.SetUIParent(GetItem(6), false);
			}
			else if (uiParam.Position == EPlotLowLevelPosition.Center)
			{
				item.SetUIParent(GetItem(7), false);
			}
			else
			{
				item.SetUIParent(GetItem(5), false);
			}
			item.SetAnchorOffsetX(0f);
		}
	}

	private void SetTextWidth()
	{
		if (!Info.Instance.IsInTouch() && OpenParam is UiParam { TextWidth: not null } uiParam)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetWidth((float)uiParam.TextWidth.Value);
			}
		}
	}

	private void AttachView()
	{
		if (!(OpenParam is UiParam { ViewName: not null } uiParam))
		{
			return;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(uiParam.ViewName.Value);
		if (viewByName == null)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotViewHud] 父界面已经不在，子界面直接关闭", new ReadOnlySpan<(string, object)>(("parent", (object)uiParam.ViewName)));
			CloseMe();
			return;
		}
		viewByName.AddChild(this);
		if (viewByName.IsHideOrHiding)
		{
			Hide();
		}
	}

	private void UpdateUiParam(UiParam param)
	{
		OpenParam = param;
		AttachView();
		SetTextWidth();
		SetPlotPosition();
	}

	private void PauseSubtitle()
	{
		if (PlotModel.Instance.CurTalkItem != null)
		{
			CommonLogic.PauseSubtitle();
			if (DelayTimer != null)
			{
				DelayTimer.Pause();
			}
			TimerHandle? audioEndDelayTimer = AudioEndDelayTimer;
			if (audioEndDelayTimer != null)
			{
				audioEndDelayTimer.Pause();
			}
		}
	}

	private void ResumeSubtitle()
	{
		if (PlotModel.Instance.CurTalkItem == null)
		{
			return;
		}
		if (!IsInSubtitle)
		{
			UpdatePlotSubtitle(PlotModel.Instance.CurTalkItem);
			return;
		}
		CommonLogic.ResumeSubtitle(PlotModel.Instance.CurTalkItem);
		if (DelayTimer != null)
		{
			DelayTimer.Resume();
		}
		if (TimerSystem.GameplayTimeInstance.Has(AudioEndDelayTimer) && AudioEndDelayTimer.IsPause())
		{
			AudioEndDelayTimer.Resume();
		}
	}

	private void PauseOptions()
	{
		if (IsInOption)
		{
			CommonLogic.MuteTimeLimitedOption = true;
			UnbindInput();
		}
	}

	private void ResumeOptions()
	{
		if (PlotModel.Instance.InOptions)
		{
			if (!IsInOption)
			{
				ShowOptions();
				return;
			}
			CommonLogic.MuteTimeLimitedOption = false;
			BindInput();
		}
	}

	private void BindInput()
	{
		if (!PlotModel.Instance.TimeLimitedOptionTag)
		{
			PlotModel.Instance.TimeLimitedOptionTag = true;
			InputDistributeController.Instance.RefreshInputTag();
			BattleUiModel.Instance.ChildViewData?.HideBattleView(EBattleUiVisibleReason.Plot, new _003C_003Ez__ReadOnlyArray<EBattleUiChild>(new EBattleUiChild[2]
			{
				EBattleUiChild.Joystick,
				EBattleUiChild.ScreenEffect
			}));
			HandleActionBinding(bBind: true);
		}
	}

	private void UnbindInput()
	{
		if (PlotModel.Instance.TimeLimitedOptionTag)
		{
			PlotModel.Instance.TimeLimitedOptionTag = false;
			InputDistributeController.Instance.RefreshInputTag();
			BattleUiModel.Instance.ChildViewData?.ShowBattleView(EBattleUiVisibleReason.Plot);
			HandleActionBinding(bBind: false);
		}
	}

	private void HandleActionBinding(bool bBind)
	{
		if (bBind)
		{
			if (Info.Instance.IsInGamepad())
			{
				if (!HasBindActionGamepad)
				{
					InputDistributeController.Instance.BindActionIgnoreLimit("D级限时选项-1", SelectedOne);
					InputDistributeController.Instance.BindActionIgnoreLimit("D级限时选项-2", SelectedTwo);
					InputDistributeController.Instance.BindActionIgnoreLimit("D级限时选项-3", SelectedThree);
					HasBindActionGamepad = true;
				}
			}
			else if (!HasBindActionOther)
			{
				InputDistributeController.Instance.BindActionIgnoreLimit("切换角色1", SelectedOne);
				InputDistributeController.Instance.BindActionIgnoreLimit("切换角色2", SelectedTwo);
				InputDistributeController.Instance.BindActionIgnoreLimit("切换角色3", SelectedThree);
				HasBindActionOther = true;
			}
		}
		else
		{
			if (HasBindActionGamepad)
			{
				HasBindActionGamepad = false;
				InputDistributeController.Instance.UnBindActionIgnoreLimit("D级限时选项-1", SelectedOne);
				InputDistributeController.Instance.UnBindActionIgnoreLimit("D级限时选项-2", SelectedTwo);
				InputDistributeController.Instance.UnBindActionIgnoreLimit("D级限时选项-3", SelectedThree);
			}
			if (HasBindActionOther)
			{
				HasBindActionOther = false;
				InputDistributeController.Instance.UnBindActionIgnoreLimit("切换角色1", SelectedOne);
				InputDistributeController.Instance.UnBindActionIgnoreLimit("切换角色2", SelectedTwo);
				InputDistributeController.Instance.UnBindActionIgnoreLimit("切换角色3", SelectedThree);
			}
		}
	}

	private void SelectedOne(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		SelectedOption(0);
	}

	private void SelectedTwo(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		SelectedOption(1);
	}

	private void SelectedThree(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		SelectedOption(2);
	}

	private void SelectedOption(int index)
	{
		if (CommonLogic.Options == null)
		{
			return;
		}
		PlotOptionItem[] options = CommonLogic.Options;
		int num = -1;
		for (int i = 0; i < options.Length; i++)
		{
			if (options[i].OptionIndex == index)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			throw new InvalidOperationException("Sequence contains no matching element");
		}
		options[num].OptionClick(true);
	}

	public void SetEnableTranslucent(bool enable)
	{
		if (enable)
		{
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetAlpha(0.6f);
			}
		}
		else
		{
			UUIItem? rootItem2 = GetRootItem();
			if (rootItem2 != null)
			{
				rootItem2.SetAlpha(1f);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		CommonLogic.OnTick(delta);
	}
}
