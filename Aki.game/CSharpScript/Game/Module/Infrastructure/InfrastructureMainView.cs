using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureMainView(UiViewInfo info) : UiTickViewBase(info)
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int PanelMissionVertical = 1;

		public const int PanelMission = 2;

		public const int BtnLimitedReward = 3;

		public const int BtnExchange = 4;

		public const int BtnArchive = 5;

		public const int PanelTimeTips = 6;

		public const int TextTimeTips = 7;

		public const int TextMainName = 8;

		public const int PanelBuildProgress = 9;

		public const int TextBuildProgress = 10;

		public const int SpriteBuildProgressBar = 11;

		public const int TextBuildProgressPercent = 12;

		public const int PanelBuildDone = 13;

		public const int TextBuildDoneTime = 14;

		public const int FireExpPanel = 15;

		public const int BtnTerminal = 16;

		public const int PanelArtText = 17;

		public const int PanelProgressAnim = 18;

		public const int PanelBuildTarget = 20;

		public const int CG = 21;

		public const int PanelLineFrame = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateArchiveBtnAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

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
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = infrastructureMainView.ArchiveBtn.CreateThenShowByActorAsync(((UActorComponent)infrastructureMainView.GetButton(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateArchiveBtnAsync_003Ed__24>(ref val2, ref this);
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
				infrastructureMainView.ArchiveBtn.SetFunction(infrastructureMainView.OnArchiveClick);
				infrastructureMainView.ArchiveBtn.SetTextShowState(state: false);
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
	private struct _003CCreateBuildTargetPanelAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = infrastructureMainView.BuildTargetPanel.CreateByActorAsync(((UActorComponent)infrastructureMainView.GetItem(20)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBuildTargetPanelAsync_003Ed__19>(ref val2, ref this);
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
	private struct _003CCreateCaption_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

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
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = infrastructureMainView.ItemCaption.CreateThenShowByActorAsync(((UActorComponent)infrastructureMainView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCaption_003Ed__17>(ref val2, ref this);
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
	private struct _003CCreateExchangeBtnAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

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
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = infrastructureMainView.ExchangeBtn.CreateThenShowByActorAsync(((UActorComponent)infrastructureMainView.GetButton(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateExchangeBtnAsync_003Ed__23>(ref val2, ref this);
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
				infrastructureMainView.ExchangeBtn.SetFunction(infrastructureMainView.OnExchangeClick);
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
	private struct _003CCreateFireExpPanel_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = infrastructureMainView.FireExpPanel.CreateThenShowByActorAsync(((UActorComponent)infrastructureMainView.GetItem(15)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateFireExpPanel_003Ed__20>(ref val2, ref this);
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
	private struct _003CCreateLimitedRewardBtnAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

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
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = infrastructureMainView.LimitedRewardBtn.CreateThenShowByActorAsync(((UActorComponent)infrastructureMainView.GetButton(3)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLimitedRewardBtnAsync_003Ed__22>(ref val2, ref this);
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
				infrastructureMainView.LimitedRewardBtn.SetFunction(infrastructureMainView.OnLimitedRewardClick);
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
	private struct _003CCreateMissionItemLayout_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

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
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = infrastructureMainView.MissionPanel.CreateByActorAsync(((UActorComponent)infrastructureMainView.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMissionItemLayout_003Ed__18>(ref val2, ref this);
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
	private struct _003CLoadMaterialAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected Obj, but got Unknown
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					InfrastructureMainView infrastructureMainView2 = _003C_003E4__this;
					UniTaskCompletionSource loadPromise = new UniTaskCompletionSource();
					infrastructureMainView.CancelLoad();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("M_VideoTexture");
					infrastructureMainView.HandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(resourcePath, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
					{
						((UUIBatchGeometryRenderable)infrastructureMainView2.GetTexture(21)).SetCustomUIMaterial(material);
						loadPromise.TrySetResult();
					}), (EResourceLoadPriority)102, infrastructureMainView.MemoryTag);
					UniTask task = loadPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMaterialAsync_003Ed__25>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Invalid comparison between Unknown and I4
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrastructureMainView infrastructureMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				int fireLevel;
				Nullable levelConfigById;
				UniTask[] array;
				MediaPlayer mediaPlayer;
				InfrLevel value;
				string videoName;
				switch (num)
				{
				default:
					infrastructureMainView.MediaPlayer = new MediaPlayer(infrastructureMainView.GetTexture(21));
					val2 = UniTask.WhenAll(new UniTask[8]
					{
						UniTask<bool>.op_Implicit(InfrastructureController.Instance.RequestInfrastructureInfoRequest()),
						infrastructureMainView.CreateMissionItemLayout(),
						infrastructureMainView.CreateBuildTargetPanelAsync(),
						infrastructureMainView.CreateCaption(),
						infrastructureMainView.CreateFireExpPanel(),
						infrastructureMainView.CreateLimitedRewardBtnAsync(),
						infrastructureMainView.CreateExchangeBtnAsync(),
						infrastructureMainView.CreateArchiveBtnAsync()
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0104;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0104;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0173;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_017a:
					fireLevel = InfrastructureModel.Instance.FireLevel;
					levelConfigById = InfrastructureConfig.Instance.GetLevelConfigById(fireLevel);
					array = new UniTask[2]
					{
						infrastructureMainView.RefreshCaption(),
						default
					};
					mediaPlayer = infrastructureMainView.MediaPlayer;
					value = levelConfigById.Value;
					videoName = value.VideoName;
					value = levelConfigById.Value;
					array[1] = mediaPlayer.LoadVideoAndPlay(videoName, value.VideoPath, isLooping: true);
					val2 = UniTask.WhenAll(array);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					break;
					IL_0104:
					val.GetResult();
					if ((int)Info.Instance.PlatformType == 2)
					{
						val2 = infrastructureMainView.LoadMaterialAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0173;
					}
					goto IL_017a;
					IL_0173:
					val.GetResult();
					goto IL_017a;
				}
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
	private struct _003CRefreshCaption_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrastructureMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrastructureMainView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals4.ItemCaption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals4.CloseMe();
					});
					CS_0024_003C_003E8__locals4.ItemCaption.SetHelpCallBack(() =>
					{
						int helpIdActivity = InfrastructureConfig.Instance.GetHelpIdActivity();
						HelpController.Instance.OpenHelpById(helpIdActivity);
					});
					UniTask val = CS_0024_003C_003E8__locals4.ItemCaption.SetCurrencyItemList(new int[3] { 80700001, 80700002, 80700003 });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshCaption_003Ed__21>(ref val2, ref this);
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

	private readonly PopupCaptionItem ItemCaption = new PopupCaptionItem();

	private readonly InfrastructureMissionPanel MissionPanel = new InfrastructureMissionPanel();

	private readonly InfrastructureMissionPanel BuildTargetPanel = new InfrastructureMissionPanel();

	private readonly InfrastructureFireExpPanel FireExpPanel = new InfrastructureFireExpPanel();

	private readonly ButtonItem LimitedRewardBtn = new ButtonItem();

	private readonly ButtonItem ExchangeBtn = new ButtonItem();

	private readonly ButtonItem ArchiveBtn = new ButtonItem();

	private bool NeedPlayBuildSuccessSeq;

	private bool NeedFocusBuildQuest;

	private LevelSequencePlayer SeqPlayer;

	private MediaPlayer MediaPlayer;

	private int HandleId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (16, new Action(OnTerminalClick));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<float>(EEventName.InfrastructureFireExpAdd, OnFireExpAdd);
		EventSystem.Instance.Add<int, PayShopDefine.EPayShopTabType, int>(EEventName.RefreshGoods, OnExchangeBtnRefresh);
		EventSystem.Instance.Add(EEventName.InfrastructureActivityTaskDataUpdate, (Action)OnActivityTaskDataUpdate);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnViewportSizeChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InfrastructureFireExpAdd, (Delegate)new Action<float>(OnFireExpAdd));
		EventSystem.Instance.Remove(EEventName.RefreshGoods, (Delegate)new Action<int, PayShopDefine.EPayShopTabType, int>(OnExchangeBtnRefresh));
		EventSystem.Instance.Remove(EEventName.InfrastructureActivityTaskDataUpdate, (Action)OnActivityTaskDataUpdate);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewportSizeChanged);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateCaption_003Ed__17))]
	private UniTask CreateCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCaption_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCaption_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateMissionItemLayout_003Ed__18))]
	private UniTask CreateMissionItemLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMissionItemLayout_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMissionItemLayout_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateBuildTargetPanelAsync_003Ed__19))]
	private UniTask CreateBuildTargetPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBuildTargetPanelAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBuildTargetPanelAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateFireExpPanel_003Ed__20))]
	private UniTask CreateFireExpPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFireExpPanel_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFireExpPanel_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshCaption_003Ed__21))]
	private UniTask RefreshCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshCaption_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshCaption_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateLimitedRewardBtnAsync_003Ed__22))]
	private UniTask CreateLimitedRewardBtnAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLimitedRewardBtnAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLimitedRewardBtnAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateExchangeBtnAsync_003Ed__23))]
	private UniTask CreateExchangeBtnAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateExchangeBtnAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateExchangeBtnAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateArchiveBtnAsync_003Ed__24))]
	private UniTask CreateArchiveBtnAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateArchiveBtnAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateArchiveBtnAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMaterialAsync_003Ed__25))]
	private UniTask LoadMaterialAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMaterialAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMaterialAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelLoad()
	{
		if (HandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
			HandleId = -1;
		}
	}

	protected override void OnStart()
	{
		RefreshParam();
		RefreshSequence();
		RefreshBuildProgress();
		RefreshFireExp();
		RefreshArchiveBtn();
	}

	private void RefreshViewportSize()
	{
		float width = UiLayer.Instance.UiRootItem.GetWidth();
		float height = UiLayer.Instance.UiRootItem.GetHeight();
		int[] array = ConfigCommonParamById.GetIntArrayConfig("InfMainVideoAspect") as int[];
		float num = (float)array[0] / (float)array[1];
		UUITexture texture = GetTexture(21);
		if (width / height < num)
		{
			((UUIItem)texture).SetHeight(height);
			((UUIItem)texture).SetWidth(height * num);
		}
		else
		{
			((UUIItem)texture).SetHeight(width / num);
			((UUIItem)texture).SetWidth(width);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshMission();
		RefreshLimitTask();
		RefreshShopBtn();
		RefreshArchiveBtn();
		if (InfrastructureModel.Instance.NeedHighlightTrackedRoad || NeedFocusBuildQuest)
		{
			NeedFocusBuildQuest = false;
			BuildTargetPanel.PlayFocusSequence();
			InfrastructureModel.Instance.SetNeedHighlightTrackedRoad(value: false);
		}
		RefreshViewportSize();
	}

	protected override void OnAfterShow()
	{
		InfrastructureModel.Instance.CloseLoadingPanel();
		if (NeedPlayBuildSuccessSeq)
		{
			NeedPlayBuildSuccessSeq = false;
			if (InfrastructureModel.Instance.FireLevel == InfrastructureConfig.Instance.GetMaxLevel())
			{
				SeqPlayer.PlayLevelSequenceByName("Completed");
			}
			else
			{
				SeqPlayer.PlayLevelSequenceByName("Refresh");
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		MediaPlayer?.Clear();
		MediaPlayer = null;
		CancelLoad();
	}

	private void RefreshParam()
	{
		NeedPlayBuildSuccessSeq = (OpenParam as InfrastructureDefine.IInfrMainViewOpenParam)?.NeedPlayBuildSuccessSeq == true;
		NeedFocusBuildQuest = (OpenParam as InfrastructureDefine.IInfrMainViewOpenParam)?.NeedFocusBuildQuest ?? false;
	}

	private void RefreshSequence()
	{
		SeqPlayer = new LevelSequencePlayer(GetItem(18));
		SeqPlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	private void RefreshMission()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		InfrastructureModel instance = InfrastructureModel.Instance;
		int fireLevel = instance.FireLevel;
		Nullable levelConfigById = InfrastructureConfig.Instance.GetLevelConfigById(fireLevel);
		bool flag = true;
		if (levelConfigById.HasValue && fireLevel < InfrastructureConfig.Instance.GetMaxLevel())
		{
			MissionPanel.Refresh(new IInfrastructureMissionPanelData
			{
				Index = InfrastructureDefine.EMainMissionIndex.Quest
			}, isSelected: false, 0);
			MissionPanel.SetUiActive(visibility: true);
		}
		else
		{
			MissionPanel.SetUiActive(visibility: false);
			flag = false;
		}
		int value = ConfigCommonParamById.GetIntConfig("InfrTeachStageEndQuestId").Value;
		bool flag2 = (int)QuestNewModel.Instance.GetQuestState(value) == 3;
		bool flag3 = true;
		if ((instance.TracedRoadId != 0 || instance.RecommendRoadId != 0) & flag2)
		{
			BuildTargetPanel.Refresh(new IInfrastructureMissionPanelData
			{
				Index = InfrastructureDefine.EMainMissionIndex.BuildTarget
			}, isSelected: false, 0);
			BuildTargetPanel.SetUiActive(visibility: true);
		}
		else
		{
			BuildTargetPanel.SetUiActive(visibility: false);
			flag3 = false;
		}
		GetItem(22).SetUIActive(flag | flag3);
	}

	private void RefreshBuildProgress()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		int fireLevel = InfrastructureModel.Instance.FireLevel;
		long fireExp = InfrastructureModel.Instance.FireExp;
		Nullable levelConfigById = InfrastructureConfig.Instance.GetLevelConfigById(fireLevel);
		int maxLevel = InfrastructureConfig.Instance.GetMaxLevel();
		bool flag = fireLevel >= maxLevel;
		GetItem(9).SetUIActive(!flag);
		GetItem(13).SetUIActive(flag);
		UUIText? text = GetText(10);
		InfrLevel value = levelConfigById.Value;
		text.ShowTextNew(value.Name);
		if (flag)
		{
			DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds(InfrastructureModel.Instance.FireLevelReachTime * TimeUtil.Instance.InverseMillisecond).LocalDateTime;
			GetText(14).SetText(TimeUtil.Instance.DateFormat3(localDateTime), true);
			return;
		}
		Nullable levelConfigById2 = InfrastructureConfig.Instance.GetLevelConfigById(fireLevel + 1);
		value = levelConfigById.Value;
		float num = fireExp - value.Exp;
		value = levelConfigById2.Value;
		int exp = value.Exp;
		value = levelConfigById.Value;
		float num2 = Math.Min(1f, num / (float)(exp - value.Exp));
		GetText(12).SetText($"{Math.Floor(num2 * 100f)}%", true);
		GetSprite(11).SetFillAmount(num2);
	}

	private void RefreshLimitTask()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		InfrastructureActivityData activityData = InfrastructureModel.Instance.GetActivityData();
		if (activityData == null)
		{
			GetItem(6).SetUIActive(false);
			return;
		}
		ICountDown activityCountDownData = activityData.GetActivityCountDownData();
		if (activityCountDownData.RemainingTime <= 0.0)
		{
			GetItem(6).SetUIActive(false);
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		if (activityData.EndOpenTime <= 0)
		{
			GetItem(6).SetUIActive(false);
		}
		GetText(7).SetText(activityCountDownData.CountDownText ?? "", true);
		List<InfrastructureLimitTaskData> activityTaskDataList = activityData.GetActivityTaskDataList();
		int count = activityTaskDataList.FindAll((InfrastructureLimitTaskData item) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)item.Status == 2;
		}).Count;
		LimitedRewardBtn.SetText($"{count}/{activityTaskDataList.Count}");
		LimitedRewardBtn.BindRedDot(ERedDotName.InfrLimitedTask);
	}

	private void RefreshShopBtn()
	{
		InfrastructureModel instance = InfrastructureModel.Instance;
		int allShopCurrencyNum = instance.GetAllShopCurrencyNum();
		ExchangeBtn.SetText($"{instance.MoneyHistorySpent}/{allShopCurrencyNum}");
		ExchangeBtn.BindRedDot(ERedDotName.InfrShop);
	}

	private void RefreshArchiveBtn()
	{
		ArchiveBtn.BindRedDot(ERedDotName.InfrArchive);
	}

	private void RefreshFireExp()
	{
		FireExpPanel.SetOnClickHelpCb(() =>
		{
			int helpIdRoadProcess = InfrastructureConfig.Instance.GetHelpIdRoadProcess();
			HelpController.Instance.OpenHelpById(helpIdRoadProcess);
		});
	}

	private void OnLimitedRewardClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.InfrLimitTaskMainView, new InfrastructureDefine.InfrLimitTaskOpenParam
		{
			OpenSource = InfrastructureDefine.EInfrViewOpenSource.Main
		});
	}

	private void OnExchangeClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.InfrastructureShopMainView, new InfrastructureDefine.InfrShopOpenParam
		{
			OpenSource = InfrastructureDefine.EInfrViewOpenSource.Main
		});
	}

	private void OnArchiveClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.InfrArchiveMainView, new InfrastructureDefine.InfrArchiveOpenParam
		{
			OpenSource = InfrastructureDefine.EInfrViewOpenSource.Main
		});
	}

	private void OnFireExpAdd(float expAdded)
	{
		FireExpPanel.UpdateExp();
	}

	private void OnTerminalClick()
	{
		UiManager.Instance.OpenView(EUiViewName.InfrRoadNetworkMainView);
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Refresh" || sequenceName == "Completed")
		{
			UiManager.Instance.OpenView(EUiViewName.InfrastructureSettleView, (OpenParam as InfrastructureDefine.IInfrMainViewOpenParam).SettleInfo);
		}
	}

	private void OnExchangeBtnRefresh(int goodsId, PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		RefreshShopBtn();
	}

	private void OnActivityTaskDataUpdate()
	{
		RefreshLimitTask();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "Mission")
		{
			int num = int.Parse(configParams[1]);
			if (num != 0 && num != 1)
			{
				return null;
			}
			UUIItem val = ((num == 0) ? MissionPanel.GetRootItem() : BuildTargetPanel.GetRootItem());
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}

	private void OnViewportSizeChanged()
	{
		RefreshViewportSize();
	}
}
