using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Calabash.New.VisionRefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRefineTabView : UiTabViewBase
{
	private enum EComponent
	{
		RootChoosePanel,
		ItemRefineSlot,
		BtnRefine,
		PanelMaterial,
		PanelRefineMainMultiAttribute,
		BtnTip,
		LayoutMaterial,
		ItemCaption,
		CostItem,
		UpLeftTabRoot,
		UpLeftTabItem,
		RefineSubRoot,
		RefineSubInfo,
		RefineSubVertical,
		RefineSubVerticalToggle,
		RefineMainRoot2,
		RefineMainGrid,
		RefineMainGridItem,
		RefineMainInfo,
		RefineMainDeleteButton,
		RefineInvalidTipsItem,
		RefineMainRoot1,
		RefineMainSlot,
		PanelRefineMainSingleAttribute,
		RefineSubUpperVert
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass107_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnVisionRefineSubPreviewResult_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass107_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass107_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = CalabashController.Instance.RequestPhantomVicePolishAckRequest(obj.selectedUid, ack: false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnVisionRefineSubPreviewResult_003Eb__0_003Ed>(ref val2, ref this);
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
		private struct _003C_003COnVisionRefineSubPreviewResult_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass107_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass107_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = CalabashController.Instance.RequestPhantomVicePolishAckRequest(obj.selectedUid, ack: true);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnVisionRefineSubPreviewResult_003Eb__1_003Ed>(ref val2, ref this);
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

		public int selectedUid;

		[AsyncStateMachine(typeof(_003C_003COnVisionRefineSubPreviewResult_003Eb__0_003Ed))]
		internal UniTask _003COnVisionRefineSubPreviewResult_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnVisionRefineSubPreviewResult_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnVisionRefineSubPreviewResult_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003COnVisionRefineSubPreviewResult_003Eb__1_003Ed))]
		internal UniTask _003COnVisionRefineSubPreviewResult_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnVisionRefineSubPreviewResult_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnVisionRefineSubPreviewResult_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitChoosePanelAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.ChoosePanel = new VisionRefineChoosePanel();
					visionRefineTabView.ChoosePanel.CurrentRefineType = visionRefineTabView.CurrentRefineType;
					visionRefineTabView.ChoosePanel.OnClickCloseCallBack = visionRefineTabView.OnClickCloseChoosePanel;
					visionRefineTabView.ChoosePanel.OnChangeCallBack = visionRefineTabView.OnChangeSelection;
					visionRefineTabView.ChoosePanel.OnChangeMultiCallback = visionRefineTabView.OnChangeMultiSelection;
					visionRefineTabView.ChoosePanel.OnCostTabChangeCallback = visionRefineTabView.OnCostTabChangeCallback;
					visionRefineTabView.ChoosePanel.OnGetMainPropItemIdCallback = visionRefineTabView.OnGetMainPropItemIdCallback;
					UniTask val = visionRefineTabView.ChoosePanel.CreateByResourceIdAsync("UiItem_VisionRefineListCost", visionRefineTabView.GetItem(0));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChoosePanelAsync_003Ed__33>(ref val2, ref this);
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
	private struct _003CInitCostItemAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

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
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.CostItem = new VisionRefineCostItem();
					UniTask val = visionRefineTabView.CostItem.CreateThenShowByActorAsync(((UActorComponent)visionRefineTabView.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCostItemAsync_003Ed__36>(ref val2, ref this);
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
	private struct _003CInitInvalidTipsAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.InvalidTips = new VisionRefineInvalidTips();
					UniTask val = visionRefineTabView.InvalidTips.CreateByActorAsync(((UActorComponent)visionRefineTabView.GetItem(20)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitInvalidTipsAsync_003Ed__41>(ref val2, ref this);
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
	private struct _003CInitMainSlotItemAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.RefineMainSlotItem = new VisionRefineSlotItem(visionRefineTabView.OnClickRefineMainSlot);
					UniTask val = visionRefineTabView.RefineMainSlotItem.CreateThenShowByActorAsync(((UActorComponent)visionRefineTabView.GetItem(22)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMainSlotItemAsync_003Ed__31>(ref val2, ref this);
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
	private struct _003CInitMultiAttributePanelAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.RefineMainMultiAttributePanel = new VisionRefineAttributePanelLite();
					visionRefineTabView.RefineMainMultiAttributePanel.BindClickCallBack(visionRefineTabView.OnClickAttributeSelect);
					UniTask val = visionRefineTabView.RefineMainMultiAttributePanel.CreateThenShowByActorAsync(((UActorComponent)visionRefineTabView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitMultiAttributePanelAsync_003Ed__35>(ref val2, ref this);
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
				visionRefineTabView.RefineMainMultiAttributePanel.RefreshTitle("Text_VisionRefineAttributePanelTitle_Text");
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
	private struct _003CInitRefineMainGridAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.RefineMainGrid = new GenericLayout<VisionRefineSlotItem, VisionRefineSlotItemData>((UUILayoutBase)(object)visionRefineTabView.GetGridLayout(16), visionRefineTabView.InitRefineMainGridItem);
					UniTask val = visionRefineTabView.RefineMainGrid.RefreshByDataAsync(visionRefineTabView.BuildRefineMainGridData());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRefineMainGridAsync_003Ed__40>(ref val2, ref this);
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
	private struct _003CInitSingleAttributePanelAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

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
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.RefineMainSingleAttributePanel = new VisionRefineAttributePanelLite();
					visionRefineTabView.RefineMainSingleAttributePanel.BindClickCallBack(visionRefineTabView.OnClickAttributeSelect);
					UniTask val = visionRefineTabView.RefineMainSingleAttributePanel.CreateThenShowByActorAsync(((UActorComponent)visionRefineTabView.GetItem(23)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSingleAttributePanelAsync_003Ed__34>(ref val2, ref this);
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
				visionRefineTabView.RefineMainSingleAttributePanel.RefreshTitle("Text_VisionRefineAttributePanelTitle_Text");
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
	private struct _003CInitSubSlotItemAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.RefineSubSlotItem = new VisionRefineSlotItem(visionRefineTabView.OnClickRefineSubSlot);
					UniTask val = visionRefineTabView.RefineSubSlotItem.CreateThenShowByActorAsync(((UActorComponent)visionRefineTabView.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSubSlotItemAsync_003Ed__32>(ref val2, ref this);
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
	private struct _003CInitSubVerticalAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.RefineSubVertical = new GenericLayout<VisionRefineAttributeItem, VisionRefineAttributeItemData>((UUILayoutBase)(object)visionRefineTabView.GetVerticalLayout(13), visionRefineTabView.InitSingleVerticalItem);
					UniTask val = visionRefineTabView.RefineSubVertical.RefreshByDataAsync(visionRefineTabView.BuildRefineSubVerticalData());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSubVerticalAsync_003Ed__38>(ref val2, ref this);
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
	private struct _003CInitUpLeftTabAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionRefineTabView.UpLeftTab = new GenericLayout<VisionRefineRefineTab, VisionRefineRefineTabData>((UUILayoutBase)(object)visionRefineTabView.GetHorizontalLayout(9), visionRefineTabView.InitUpLeftTabItem);
					UniTask val = visionRefineTabView.UpLeftTab.RefreshByDataAsync(visionRefineTabView.BuildUpLeftTabData());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitUpLeftTabAsync_003Ed__37>(ref val2, ref this);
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
	private struct _003CLoadRefineSubUpperVertAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private UUILayoutBase _003Cparent_003E5__2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiItem_RefiningAttribute");
					_003Cparent_003E5__2 = visionRefineTabView.GetLayoutBase(24);
					val = visionRefineTabView.LoadPrefabAsync(resourcePath, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)_003Cparent_003E5__2).RootUIComp)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadRefineSubUpperVertAsync_003Ed__39>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				visionRefineTabView.RefineSubUpperVert = new GenericLayout<VisionRefineMainAttributeItem, VisionRefineAttributeItemData>(_003Cparent_003E5__2, () => new VisionRefineMainAttributeItem(), (AUIBaseActor?)(object)((result is AUIBaseActor) ? result : null));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparent_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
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
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineTabView visionRefineTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIButtonComponent? button = visionRefineTabView.GetButton(5);
					if (button != null)
					{
						((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
					}
					visionRefineTabView.MaterialLayout = new GenericLayout<VisionRefineMaterialItem, ISelectedData>((UUILayoutBase)(object)visionRefineTabView.GetHorizontalLayout(6), visionRefineTabView.InitMaterialItem);
					UniTask val = UniTask.WhenAll(new UniTask[11]
					{
						visionRefineTabView.InitMainSlotItemAsync(),
						visionRefineTabView.InitSubSlotItemAsync(),
						visionRefineTabView.InitChoosePanelAsync(),
						visionRefineTabView.InitSingleAttributePanelAsync(),
						visionRefineTabView.InitMultiAttributePanelAsync(),
						visionRefineTabView.InitCostItemAsync(),
						visionRefineTabView.InitUpLeftTabAsync(),
						visionRefineTabView.InitSubVerticalAsync(),
						visionRefineTabView.LoadRefineSubUpperVertAsync(),
						visionRefineTabView.InitRefineMainGridAsync(),
						visionRefineTabView.InitInvalidTipsAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__30>(ref val2, ref this);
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

	private VisionRefineSlotItem? RefineMainSlotItem;

	private VisionRefineSlotItem? RefineSubSlotItem;

	private VisionRefineChoosePanel? ChoosePanel;

	private VisionRefineAttributePanelLite? RefineMainSingleAttributePanel;

	private VisionRefineAttributePanelLite? RefineMainMultiAttributePanel;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<VisionRefineMaterialItem, ISelectedData>? MaterialLayout;

	private ERefineViewState? StateView;

	private IRefineAttrItemData? SelectMainAttributeInternalSingle;

	private readonly Dictionary<EVisionRefineCostType, IRefineAttrItemData> SelectMainAttributeInternalMulti = new Dictionary<EVisionRefineCostType, IRefineAttrItemData>();

	private readonly HashSet<int> SelectLockedSubProp = new HashSet<int>();

	private bool HasInitChoosePanel;

	private VisionRefineCostItem? CostItem;

	private EVisionRefineRefineType CurrentRefineType;

	private GenericLayout<VisionRefineRefineTab, VisionRefineRefineTabData>? UpLeftTab;

	private GenericLayout<VisionRefineAttributeItem, VisionRefineAttributeItemData>? RefineSubVertical;

	private GenericLayout<VisionRefineSlotItem, VisionRefineSlotItemData>? RefineMainGrid;

	private VisionRefineInvalidTips? InvalidTips;

	private GenericLayout<VisionRefineMainAttributeItem, VisionRefineAttributeItemData>? RefineSubUpperVert;

	private IRefineAttrItemData? SelectMainAttribute
	{
		get
		{
			if (ExtraParamsExactly != null && ExtraParamsExactly.IsSingleMode == true)
			{
				return SelectMainAttributeInternalSingle;
			}
			EVisionRefineCostType? eVisionRefineCostType = ChoosePanel?.CurrentCostType;
			if (!eVisionRefineCostType.HasValue)
			{
				return null;
			}
			if (SelectMainAttributeInternalMulti.TryGetValue(eVisionRefineCostType.Value, out IRefineAttrItemData value))
			{
				return value;
			}
			return null;
		}
		set
		{
			if (ExtraParamsExactly != null && ExtraParamsExactly.IsSingleMode == true)
			{
				SelectMainAttributeInternalSingle = value;
				return;
			}
			EVisionRefineCostType? eVisionRefineCostType = ChoosePanel?.CurrentCostType;
			if (eVisionRefineCostType.HasValue)
			{
				if (value == null)
				{
					SelectMainAttributeInternalMulti.Remove(eVisionRefineCostType.Value);
				}
				else
				{
					SelectMainAttributeInternalMulti[eVisionRefineCostType.Value] = value;
				}
			}
		}
	}

	private PhantomItemData? SelectedVision
	{
		get
		{
			if (CurrentRefineType == EVisionRefineRefineType.Main)
			{
				return null;
			}
			return ChoosePanel?.GetSelection();
		}
	}

	private List<ISelectedData>? SelectedVisionValidList => (ChoosePanel?.CurrentSelectedList)?.FindAll((ISelectedData target) =>
	{
		if (SelectMainAttribute == null)
		{
			return true;
		}
		PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(target.IncId);
		return phantomDataBase != null && SelectMainAttribute.PropItemId != phantomDataBase.GetPhantomFirstMainProp().PhantomPropId;
	});

	private IVisionRefineTabViewParam? ExtraParamsExactly
	{
		get
		{
			if (ExtraParams == null)
			{
				return null;
			}
			return ExtraParams as IVisionRefineTabViewParam;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIHorizontalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIVerticalLayout)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIGridLayout)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIText)),
			(19, typeof(UUIButtonComponent)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUILayoutBase))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickTip)),
			(2, new Action(OnClickRefine)),
			(19, new Action(OnClickRefineMainDelete))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__30))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMainSlotItemAsync_003Ed__31))]
	private UniTask InitMainSlotItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMainSlotItemAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMainSlotItemAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSubSlotItemAsync_003Ed__32))]
	private UniTask InitSubSlotItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSubSlotItemAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSubSlotItemAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitChoosePanelAsync_003Ed__33))]
	private UniTask InitChoosePanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChoosePanelAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChoosePanelAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSingleAttributePanelAsync_003Ed__34))]
	private UniTask InitSingleAttributePanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSingleAttributePanelAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSingleAttributePanelAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitMultiAttributePanelAsync_003Ed__35))]
	private UniTask InitMultiAttributePanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitMultiAttributePanelAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitMultiAttributePanelAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCostItemAsync_003Ed__36))]
	private UniTask InitCostItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCostItemAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCostItemAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitUpLeftTabAsync_003Ed__37))]
	private UniTask InitUpLeftTabAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitUpLeftTabAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitUpLeftTabAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSubVerticalAsync_003Ed__38))]
	private UniTask InitSubVerticalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSubVerticalAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSubVerticalAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRefineSubUpperVertAsync_003Ed__39))]
	private UniTask LoadRefineSubUpperVertAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRefineSubUpperVertAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRefineSubUpperVertAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRefineMainGridAsync_003Ed__40))]
	private UniTask InitRefineMainGridAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRefineMainGridAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRefineMainGridAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitInvalidTipsAsync_003Ed__41))]
	private UniTask InitInvalidTipsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitInvalidTipsAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitInvalidTipsAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private VisionRefineMaterialItem InitMaterialItem()
	{
		return new VisionRefineMaterialItem();
	}

	private VisionRefineRefineTab InitUpLeftTabItem()
	{
		return new VisionRefineRefineTab();
	}

	private VisionRefineAttributeItem InitSingleVerticalItem()
	{
		return new VisionRefineAttributeItem
		{
			OnSelectedCallback = OnClickSubAttributeSelected,
			OnDeselectedCallback = OnClickSubAttributeDeselected
		};
	}

	private VisionRefineSlotItem InitRefineMainGridItem()
	{
		return new VisionRefineSlotItem(OnClickRefineMainGrid)
		{
			OnGetMainPropItemIdCallback = OnGetMainPropItemIdCallback,
			OnIsShouldElementItemDownCallback = OnIsShouldElementItemDownCallback
		};
	}

	protected override void OnStart()
	{
		SetCaptionItem(active: false);
		LevelSequencePlayer levelSequencePlayer = GetTabBehavior<UiTabSequence>()?.GetLevelSequencePlayer();
		if (levelSequencePlayer != null)
		{
			levelSequencePlayer.BindSequenceStartEvent(OnSequenceTabStart);
			levelSequencePlayer.BindSequenceCloseEvent(OnSequenceTabFinish);
		}
		SetViewState(ERefineViewState.Root);
		ClearSelectMainAttribute();
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<PhantomPolishResponse>(EEventName.OnVisionRefineResult, OnResponseVisionRefine);
		EventSystem.Instance.Add<PhantomBatchPolishResponse>(EEventName.OnVisionRefineBatchMainResult, OnVisionRefineBatchMainResult);
		EventSystem.Instance.Add<PhantomVicePolishResponse>(EEventName.OnVisionRefineSubPreviewResult, OnVisionRefineSubPreviewResult);
		EventSystem.Instance.Add<PhantomVicePolishAckResponse, bool>(EEventName.OnVisionRefineSubResult, OnVisionRefineSubResult);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Add<int, int>(EEventName.OnPhantomStackMerge, OnPhantomStackMerge);
	}

	private void OnPhantomStackMerge(int mergedIncrId, int representativeIncrId)
	{
		ChoosePanel?.RedirectSelectionOnStackMerge(mergedIncrId, representativeIncrId);
		IVisionRefineTabViewParam extraParamsExactly = ExtraParamsExactly;
		if (extraParamsExactly != null && extraParamsExactly.UniqueId == mergedIncrId)
		{
			extraParamsExactly.UniqueId = representativeIncrId;
		}
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		if (ExtraParamsExactly == null)
		{
			return;
		}
		IVisionRefineTabViewParam extraParamsExactly = ExtraParamsExactly;
		if (extraParamsExactly.UniqueId.HasValue)
		{
			PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(extraParamsExactly.UniqueId.Value);
			if (phantomItemData == null)
			{
				Log instance = Log.Instance;
				(string, object) reference = ("uid", extraParamsExactly.UniqueId.Value);
				instance.Error((ELogModule)161, (ELogAuthor)65, "当前声骸没有对应背包数据", new ReadOnlySpan<(string, object)>(in reference));
				return;
			}
			ChoosePanel?.SetSelectionDummy(phantomItemData);
			ChoosePanel?.SetSelection(phantomItemData);
		}
		if (ExtraParamsExactly.RefineType.HasValue)
		{
			CurrentRefineType = ExtraParamsExactly.RefineType.Value;
			ChoosePanel.CurrentRefineType = ExtraParamsExactly.RefineType.Value;
		}
		SetViewState(extraParamsExactly.ViewState, force: true);
	}

	protected override void OnBeforeShow()
	{
		HasInitChoosePanel = false;
		if (CurrentRefineType != EVisionRefineRefineType.Sub)
		{
			ChoosePanel?.RemoveInvalidSelections();
		}
		RefreshSlotPanel();
		RefreshChoosePanel();
		RefreshCostItemList();
		ALGUIManagerActor.ForceClearBatchDestroyUIBaseActors();
		int hierarchyIndex = RootItem.GetHierarchyIndex();
		RootItem.SetAsLastHierarchy();
		RootItem.SetHierarchyIndex(hierarchyIndex);
	}

	protected override void OnAfterShow()
	{
		PhantomBattleModel.Instance.RecordVisionRefineRedDot(value: false);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<PhantomPolishResponse>(EEventName.OnVisionRefineResult, OnResponseVisionRefine);
		EventSystem.Instance.Remove<PhantomBatchPolishResponse>(EEventName.OnVisionRefineBatchMainResult, OnVisionRefineBatchMainResult);
		EventSystem.Instance.Remove<PhantomVicePolishResponse>(EEventName.OnVisionRefineSubPreviewResult, OnVisionRefineSubPreviewResult);
		EventSystem.Instance.Remove<PhantomVicePolishAckResponse, bool>(EEventName.OnVisionRefineSubResult, OnVisionRefineSubResult);
		EventSystem.Instance.Remove<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Remove(EEventName.OnPhantomStackMerge, (Delegate)new Action<int, int>(OnPhantomStackMerge));
	}

	private void RefreshChoosePanel()
	{
		if (ExtraParamsExactly == null || ExtraParamsExactly.IsSingleMode != true)
		{
			HasInitChoosePanel = true;
			List<PhantomItemData> phantomItemDataList = InventoryModel.Instance.GetPhantomItemDataList();
			ChoosePanel.RefreshList(phantomItemDataList);
		}
	}

	private void SetViewState(ERefineViewState newState, bool force = false)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (StateView == newState && !force)
		{
			return;
		}
		ChoosePanel?.SetActive(newState == ERefineViewState.Choose);
		MaterialLayout?.SetActive(newState != ERefineViewState.Attribute);
		CostItem?.SetActive(newState == ERefineViewState.Attribute);
		UpLeftTab?.SetActive(newState != ERefineViewState.Choose);
		if (newState != ERefineViewState.Choose)
		{
			GenericLayout<VisionRefineRefineTab, VisionRefineRefineTabData>? upLeftTab = UpLeftTab;
			if (upLeftTab != null)
			{
				UniTaskExtensions.Forget(upLeftTab.RefreshByDataAsync(BuildUpLeftTabData()));
			}
		}
		if (StateView.HasValue)
		{
			switch (newState)
			{
			case ERefineViewState.Choose:
				ShowChooseState(StateView.Value);
				break;
			case ERefineViewState.Root:
				ShowRootState(StateView.Value);
				break;
			case ERefineViewState.Attribute:
				ShowAttributeState(StateView.Value);
				break;
			}
		}
		StateView = newState;
		RefreshSlotPanel();
		ChoosePanel?.ShowTipsComponent(null);
		if (newState == ERefineViewState.Choose)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "VisionRefineChooseStart");
		}
	}

	private void ShowChooseState(ERefineViewState oldState)
	{
		if (!HasInitChoosePanel)
		{
			RefreshChoosePanel();
		}
		switch (oldState)
		{
		case ERefineViewState.Root:
			UiViewSequence.PlaySequence("SwitchA_1");
			ChoosePanel.UiViewSequence.PlaySequence("SwitchA");
			EventSystem.Instance.Emit(EEventName.CalabashEnterInternalView);
			break;
		case ERefineViewState.Attribute:
			UiViewSequence.PlaySequence("SwitchB_2");
			ChoosePanel.UiViewSequence.PlaySequence("SwitchA");
			SetCaptionItem(active: false);
			break;
		}
	}

	private void ShowRootState(ERefineViewState oldState)
	{
		switch (oldState)
		{
		case ERefineViewState.Choose:
			UiViewSequence.PlaySequence("SwitchA_2");
			ChoosePanel.UiViewSequence.PlaySequence("SwitchB");
			ChoosePanel.UiViewSequence.AddSequenceFinishEvent("SwitchB", OnSequenceHideFinish);
			EventSystem.Instance.Emit(EEventName.CalabashQuitInternalView);
			break;
		case ERefineViewState.Attribute:
			UiViewSequence.PlaySequence("SwitchC_1");
			EventSystem.Instance.Emit(EEventName.CalabashQuitInternalView);
			SetCaptionItem(active: false);
			break;
		}
	}

	private void ShowAttributeState(ERefineViewState oldState)
	{
		SetCaptionItem(active: true, oldState == ERefineViewState.Root);
		switch (oldState)
		{
		case ERefineViewState.Root:
			UiViewSequence.PlaySequence("SwitchC_2");
			EventSystem.Instance.Emit(EEventName.CalabashEnterInternalView);
			break;
		case ERefineViewState.Choose:
			UiViewSequence.AddSequenceFinishEvent("SwitchB_1", OnSequenceConfirmFinish);
			UiViewSequence.PlaySequence("SwitchB_1");
			ChoosePanel.UiViewSequence.PlaySequence("SwitchB");
			break;
		}
	}

	private void RefreshSlotInteractive()
	{
		bool btnInteractive = true;
		if (ExtraParamsExactly != null)
		{
			IVisionRefineTabViewParam extraParamsExactly = ExtraParamsExactly;
			if (extraParamsExactly.SlotInteractive.HasValue)
			{
				btnInteractive = extraParamsExactly.SlotInteractive.Value;
			}
		}
		((CurrentRefineType == EVisionRefineRefineType.Main) ? RefineMainSlotItem : RefineSubSlotItem).SetBtnInteractive(btnInteractive);
	}

	private void RefreshSlotPanel()
	{
		RefreshSlotPanelMain();
		RefreshSlotPanelSub();
		RefreshInvalidTip();
		RefreshCurrency();
	}

	private void RefreshCurrency()
	{
		if (ExtraParamsExactly != null && ExtraParamsExactly.IsSingleMode == true)
		{
			List<int> list = BuildItemListForCurrency();
			ExtraParamsExactly.CurrencyChangeCallback?.Invoke(list.ToArray());
			ChoosePanel?.RefreshCurrency(null);
		}
		else
		{
			List<int> list2 = BuildItemListForCurrency();
			ChoosePanel?.RefreshCurrency(list2.ToArray());
		}
	}

	private List<int> BuildItemListForCurrency()
	{
		List<int> list = new List<int>();
		switch (CurrentRefineType)
		{
		case EVisionRefineRefineType.Main:
		{
			Dictionary<int, int> visionRefineMaterialDefaultCost = PhantomBattleModel.Instance.GetVisionRefineMaterialDefaultCost();
			if (visionRefineMaterialDefaultCost == null)
			{
				break;
			}
			foreach (KeyValuePair<int, int> item in visionRefineMaterialDefaultCost)
			{
				list.Add(item.Key);
			}
			break;
		}
		case EVisionRefineRefineType.Sub:
		{
			Dictionary<int, int> visionRefineSubMaterialDefaultCost = PhantomBattleModel.Instance.GetVisionRefineSubMaterialDefaultCost();
			if (visionRefineSubMaterialDefaultCost == null)
			{
				break;
			}
			foreach (KeyValuePair<int, int> item2 in visionRefineSubMaterialDefaultCost)
			{
				list.Add(item2.Key);
			}
			break;
		}
		}
		return list;
	}

	private void RefreshInvalidTip()
	{
		if (CurrentRefineType == EVisionRefineRefineType.Main)
		{
			RefreshInvalidTipMain();
		}
		else if (CurrentRefineType == EVisionRefineRefineType.Sub)
		{
			RefreshInvalidTipSub();
		}
	}

	private void RefreshInvalidTipMain()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		List<ISelectedData> list = ChoosePanel?.CurrentSelectedList;
		if (list == null || list.Count == 0)
		{
			InvalidTips?.SetUiActive(visibility: false);
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
			return;
		}
		int num = 0;
		foreach (ISelectedData item in list)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(item.IncId);
			if (phantomBattleData != null && phantomBattleData.GetVisionIfCanRefine(CurrentRefineType))
			{
				num++;
			}
		}
		if (num == 0)
		{
			InvalidTips?.SetUiActive(visibility: true);
			InvalidTips?.RefreshExternalByData(new VisionRefineInvalidTipsData
			{
				LockDescriptionTextId = "Text_VisionRefineMain_InvalidReason_Text"
			});
			UUIButtonComponent? button2 = GetButton(2);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
		}
		else
		{
			InvalidTips?.SetUiActive(visibility: false);
			UUIButtonComponent? button3 = GetButton(2);
			if (button3 != null)
			{
				((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
			}
		}
	}

	private void RefreshInvalidTipSub()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedVision == null)
		{
			InvalidTips?.SetUiActive(visibility: false);
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
			return;
		}
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(SelectedVision.GetUniqueId());
		bool flag = phantomBattleData == null || !phantomBattleData.GetVisionIfCanRefine(CurrentRefineType);
		InvalidTips?.SetUiActive(flag);
		UUIButtonComponent? button2 = GetButton(2);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!flag);
		}
		if (flag)
		{
			InvalidTips?.RefreshExternalByData(new VisionRefineInvalidTipsData
			{
				LockDescriptionTextId = "Text_VisionRefineSub_InvalidReason_Text"
			});
		}
	}

	private void RefreshSlotPanelMain()
	{
		if (CurrentRefineType != EVisionRefineRefineType.Main)
		{
			UUIItem? item = GetItem(21);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(15);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			RefineMainSingleAttributePanel?.SetActive(visibility: false);
		}
		else
		{
			RefreshMainViewStates();
			RefreshMainSingleAttributePanel();
			RefreshMainGrid();
			RefreshMainSlotItem();
			RefreshMainMaterial();
		}
	}

	private void RefreshMainViewStates()
	{
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(StateView != ERefineViewState.Choose);
		}
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(StateView == ERefineViewState.Choose);
		}
		RefineMainMultiAttributePanel?.SetActive(StateView == ERefineViewState.Choose);
		if (StateView == ERefineViewState.Choose)
		{
			RefineMainMultiAttributePanel?.RefreshItemSwitch(SelectMainAttribute);
		}
	}

	private void RefreshMainSingleAttributePanel()
	{
		bool flag = StateView == ERefineViewState.Attribute && ExtraParamsExactly != null;
		RefineMainSingleAttributePanel?.SetActive(flag);
		RefineMainSingleAttributePanel?.RefreshInteractive(active: true);
		if (!flag)
		{
			return;
		}
		RefineMainSingleAttributePanel?.RefreshItemSwitch(SelectMainAttribute);
		int? num = ExtraParamsExactly?.UniqueId;
		if (num.HasValue)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(num.Value);
			if (phantomBattleData == null || !phantomBattleData.GetVisionIfCanRefine(CurrentRefineType))
			{
				RefineMainSingleAttributePanel?.RefreshInteractive(active: false);
			}
		}
	}

	private void RefreshMainGrid()
	{
		RefineMainGrid?.SetActive(StateView == ERefineViewState.Choose);
		if (StateView != ERefineViewState.Choose)
		{
			return;
		}
		List<VisionRefineSlotItem> list = RefineMainGrid?.GetLayoutItemList();
		if (list != null)
		{
			List<int> list2 = BuildSelectedUnitIncIdList(ChoosePanel.CurrentSelectedList);
			int num = 0;
			foreach (VisionRefineSlotItem item in list)
			{
				if (num < list2.Count)
				{
					int uniqueId = list2[num];
					PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(uniqueId);
					PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(uniqueId);
					item.RefreshByData(phantomItemData, isConfirm: false, phantomDataBase.GetCost());
					item.SetBtnInteractive(interActive: true);
				}
				else
				{
					item.SetBtnInteractive(interActive: false);
					item.RefreshEmpty();
				}
				num++;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(18), "Text_ItemRecycleChosenTotal_text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			ChoosePanel?.GetSelectedUnitCount() ?? 0,
			10
		}));
	}

	private void RefreshMainSlotItem()
	{
		RefreshSlotInteractive();
		if (StateView == ERefineViewState.Attribute && ExtraParamsExactly != null)
		{
			int? uniqueId = ExtraParamsExactly.UniqueId;
			RefreshSlotItem(uniqueId, isConfirm: true);
		}
		else
		{
			RefreshSlotItem(null, isConfirm: true);
		}
	}

	private void RefreshMainMaterial()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(StateView == ERefineViewState.Root);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(StateView != ERefineViewState.Root);
		}
		Dictionary<int, int> visionRefineMaterialDefaultCost = PhantomBattleModel.Instance.GetVisionRefineMaterialDefaultCost();
		if (StateView == ERefineViewState.Root)
		{
			List<ISelectedData> list = new List<ISelectedData>();
			if (visionRefineMaterialDefaultCost != null)
			{
				foreach (KeyValuePair<int, int> item4 in visionRefineMaterialDefaultCost)
				{
					SelectedData item3 = new SelectedData
					{
						ItemId = item4.Key,
						IncId = 0,
						Count = 0,
						SelectedCount = 0
					};
					list.Add(item3);
				}
			}
			MaterialLayout.RefreshByData(list);
			return;
		}
		List<ISelectedData> selectedVisionValidList = SelectedVisionValidList;
		if (selectedVisionValidList == null)
		{
			return;
		}
		List<int> uniqueIdList = BuildSelectedUnitIncIdList(selectedVisionValidList);
		Dictionary<int, int> visionListRefineMainMaterialCost = PhantomBattleModel.Instance.GetVisionListRefineMainMaterialCost(uniqueIdList);
		if (visionListRefineMainMaterialCost == null)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (visionRefineMaterialDefaultCost != null)
			{
				foreach (KeyValuePair<int, int> item5 in visionRefineMaterialDefaultCost)
				{
					dictionary[item5.Key] = 0;
				}
			}
			RefreshCost(dictionary);
		}
		else
		{
			RefreshCost(visionListRefineMainMaterialCost);
		}
	}

	private void RefreshSlotPanelSub()
	{
		if (CurrentRefineType != EVisionRefineRefineType.Sub)
		{
			UUIItem? item = GetItem(11);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		RefreshSlotInteractive();
		RefreshMaterialPanel();
		RefreshSubAttributePanel();
		RefreshSubSlot();
	}

	private void RefreshMaterialPanel()
	{
		bool flag = StateView == ERefineViewState.Root && SelectedVision == null;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		Dictionary<int, int> dictionary = PhantomBattleModel.Instance.GetVisionRefineSubMaterialDefaultCost();
		if (SelectedVision != null)
		{
			dictionary = PhantomBattleModel.Instance.GetVisionRefineSubMaterialCost(SelectLockedSubProp.Count);
		}
		if (flag)
		{
			List<ISelectedData> list = new List<ISelectedData>();
			if (dictionary != null)
			{
				foreach (KeyValuePair<int, int> item5 in dictionary)
				{
					SelectedData item3 = new SelectedData
					{
						ItemId = item5.Key,
						IncId = 0,
						Count = ((SelectedVision != null) ? item5.Value : 0),
						SelectedCount = 0
					};
					list.Add(item3);
				}
			}
			MaterialLayout.RefreshByData(list);
		}
		else if (dictionary != null)
		{
			RefreshCost(dictionary);
		}
		else
		{
			UUIItem? item4 = GetItem(8);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}

	private void RefreshSubAttributePanel()
	{
		bool flag = StateView == ERefineViewState.Choose || SelectedVision != null;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (SelectedVision == null)
		{
			SelectLockedSubProp.Clear();
		}
		if (flag)
		{
			RefineSubVertical?.RefreshByData(BuildRefineSubVerticalData());
			RefineSubUpperVert?.RefreshByData(BuildRefineMainVerticalData());
		}
		UUIItem? item2 = GetItem(24);
		if (item2 != null)
		{
			item2.SetUIActive(flag && StateView != ERefineViewState.Attribute);
		}
	}

	private void RefreshSubSlot()
	{
		if (SelectedVision != null)
		{
			int uniqueId = SelectedVision.GetUniqueId();
			RefreshSlotItem(uniqueId, StateView == ERefineViewState.Attribute);
		}
		else
		{
			RefineSubSlotItem.RefreshEmpty();
		}
		RefreshCostItemList();
	}

	private void RefreshSlotItem(int? uid, bool isConfirm)
	{
		VisionRefineSlotItem visionRefineSlotItem = ((CurrentRefineType == EVisionRefineRefineType.Main) ? RefineMainSlotItem : RefineSubSlotItem);
		if (!uid.HasValue)
		{
			visionRefineSlotItem.RefreshEmpty();
			return;
		}
		PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(uid.Value);
		PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(uid.Value);
		visionRefineSlotItem.RefreshByData(phantomItemData, isConfirm, phantomDataBase.GetCost());
	}

	private void RefreshCost(Dictionary<int, int> materialCost)
	{
		if (materialCost.Count == 1)
		{
			foreach (KeyValuePair<int, int> item in materialCost)
			{
				CostItem?.SetCost(item.Key, item.Value);
			}
			return;
		}
		Log.Instance.Error((ELogModule)161, (ELogAuthor)88, "检查数据重构的材料消耗配置，目前只展示一个材料消耗", default(ReadOnlySpan<(string, object)>));
	}

	private void OnSequenceTabStart(string sequenceName)
	{
		if (sequenceName == "Start".ToString() || sequenceName == "ShowView".ToString() || sequenceName == "Sle".ToString())
		{
			UiLayer.Instance.SetShowMaskLayer(EUiTabViewName.VisionRefineTabView, show: true);
		}
	}

	private void OnSequenceTabFinish(string sequenceName)
	{
		if (sequenceName == "Start".ToString() || sequenceName == "ShowView".ToString() || sequenceName == "Sle".ToString())
		{
			UiLayer.Instance.SetShowMaskLayer(EUiTabViewName.VisionRefineTabView, show: false);
		}
	}

	private void OnSequenceHideFinish(string _)
	{
		ChoosePanel.SetActive(visibility: false);
		ChoosePanel.UiViewSequence.RemoveSequenceFinishEvent("SwitchB", OnSequenceHideFinish);
	}

	private void OnSequenceConfirmFinish(string _)
	{
		ChoosePanel.SetActive(visibility: false);
		UiViewSequence.RemoveSequenceFinishEvent("SwitchB_1", OnSequenceConfirmFinish);
	}

	private void OnChangeSelection(PhantomItemData? selectedData)
	{
		SelectLockedSubProp.Clear();
		RefreshSlotPanel();
	}

	private void OnChangeMultiSelection(List<ISelectedData>? selectedDataList)
	{
		RefreshSlotPanel();
	}

	public bool OnClickCloseRoot()
	{
		if (StateView == ERefineViewState.Attribute)
		{
			SetViewState(ERefineViewState.Choose);
			return true;
		}
		return false;
	}

	private void OnClickConfirm(IRefineAttrItemData? data)
	{
		SelectMainAttribute = data;
		RefreshSlotPanel();
		RefreshChoosePanel();
	}

	private int[] GetSelectedPropItemIdList()
	{
		List<int> list = new List<int>();
		foreach (int item in BuildSelectedUnitIncIdList(ChoosePanel?.CurrentSelectedList))
		{
			PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(item);
			if (phantomDataBase != null)
			{
				list.Add(phantomDataBase.GetPhantomFirstMainProp().PhantomPropId);
			}
		}
		return list.ToArray();
	}

	private void OnCostTabChangeCallback()
	{
		RefineMainMultiAttributePanel.RefreshItemSwitch(null);
		RefreshSlotPanel();
	}

	private int? OnGetMainPropItemIdCallback()
	{
		return SelectMainAttribute?.PropItemId;
	}

	private bool OnIsShouldElementItemDownCallback()
	{
		return true;
	}

	private void OnClickTip()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionRefineMaterialHint);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickRefine()
	{
		ChoosePanel?.ShowTipsComponent(null);
		if (CurrentRefineType == EVisionRefineRefineType.Main)
		{
			HandleMainRefine();
		}
		else if (CurrentRefineType == EVisionRefineRefineType.Sub)
		{
			HandleSubRefine();
		}
	}

	private void HandleMainRefine()
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		if (ExtraParamsExactly != null && ExtraParamsExactly.IsSingleMode == true)
		{
			if (StateView != ERefineViewState.Attribute)
			{
				return;
			}
		}
		else if (StateView != ERefineViewState.Choose)
		{
			SetViewState(ERefineViewState.Choose);
			return;
		}
		if (ChoosePanel?.CurrentSelectedList == null || ChoosePanel.CurrentSelectedList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PrefabTextItem_PhantomRefineLackTip_Text");
			return;
		}
		List<ISelectedData> selectedVisionValidList = SelectedVisionValidList;
		if (selectedVisionValidList == null || selectedVisionValidList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_VisionRefineMain_BlockedTips_Text");
		}
		else
		{
			if (!CheckMaterial() || !CheckAttribute())
			{
				return;
			}
			if (ExtraParamsExactly != null && ExtraParamsExactly.IsSingleMode == true)
			{
				int? num = null;
				foreach (ISelectedData item in selectedVisionValidList)
				{
					num = item.IncId;
				}
				if (num.HasValue)
				{
					CalabashController.Instance.RequestPhantomPolishRequest(num.Value, SelectMainAttribute.PropItemId);
					SelectMainAttribute = null;
				}
			}
			else
			{
				UniTaskExtensions.Forget(CalabashController.Instance.RequestPhantomBatchPolishRequest(selectedVisionValidList.ToArray(), SelectMainAttribute.PropItemId));
			}
		}
	}

	private void HandleSubRefine()
	{
		if (SelectedVision == null)
		{
			if (StateView == ERefineViewState.Root)
			{
				SetViewState(ERefineViewState.Choose);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PrefabTextItem_PhantomRefineLackTip_Text");
			}
		}
		else
		{
			if (!CheckMaterial())
			{
				return;
			}
			int? num = null;
			List<string> list = new List<string>();
			int count = SelectLockedSubProp.Count;
			Dictionary<int, int> visionRefineSubMaterialCost = PhantomBattleModel.Instance.GetVisionRefineSubMaterialCost(count);
			int num2 = 0;
			if (visionRefineSubMaterialCost != null)
			{
				foreach (KeyValuePair<int, int> item in visionRefineSubMaterialCost)
				{
					num2 = item.Value;
				}
			}
			if (SelectLockedSubProp.Count <= 0)
			{
				num = 447;
				list.Add(num2.ToString());
			}
			else
			{
				num = 450;
				list.Add(count.ToString());
				list.Add(num2.ToString());
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)num.Value);
			confirmBoxDataNew.TextArgs = list.ToArray();
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				List<int> list2 = new List<int>();
				foreach (int item2 in SelectLockedSubProp)
				{
					list2.Add(item2);
				}
				UniTaskExtensions.Forget(CalabashController.Instance.RequestPhantomVicePolishRequest(SelectedVision.GetUniqueId(), list2.ToArray()));
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnClickRefineMainDelete()
	{
		ChoosePanel?.ShowTipsComponent(null);
		ChoosePanel?.ClearCurrentCostMultiChoose();
		SelectMainAttribute = null;
		RefreshSlotPanel();
		RefreshChoosePanel();
	}

	private void OnClickRefineSubSlot(bool isAddVision, int _1)
	{
		if (!isAddVision || StateView != ERefineViewState.Choose)
		{
			if (!isAddVision)
			{
				ChoosePanel.ClearSelection();
			}
			if (StateView != ERefineViewState.Choose)
			{
				SetViewState(ERefineViewState.Choose);
			}
		}
	}

	private void OnClickRefineMainSlot(bool _0, int _1)
	{
		if (StateView != ERefineViewState.Choose)
		{
			SetViewState(ERefineViewState.Choose);
		}
	}

	private void OnClickRefineMainGrid(bool isAddVision, int gridIndex)
	{
		List<int> list = BuildSelectedUnitIncIdList(ChoosePanel?.CurrentSelectedList);
		if (gridIndex >= 0 && gridIndex < list.Count)
		{
			PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(list[gridIndex]);
			if (isAddVision)
			{
				ChoosePanel.ShowTipsComponent(phantomItemData);
				return;
			}
			ChoosePanel?.ReduceSelectionByIncId(list[gridIndex]);
			ChoosePanel?.ShowTipsComponent(null);
		}
	}

	private List<int> BuildSelectedUnitIncIdList(List<ISelectedData>? selectedList)
	{
		List<int> list = new List<int>();
		if (selectedList == null)
		{
			return list;
		}
		foreach (ISelectedData selected in selectedList)
		{
			int unitCount = PhantomStackUtil.GetUnitCount(selected);
			for (int i = 0; i < unitCount; i++)
			{
				list.Add(selected.IncId);
			}
		}
		return list;
	}

	private void OnClickCloseChoosePanel()
	{
		SetViewState(ERefineViewState.Root);
	}

	private void OnClickAttributeSelect()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (ChoosePanel == null)
		{
			return;
		}
		ChoosePanel?.ShowTipsComponent(null);
		EVisionRefineCostType? currentCostType = ChoosePanel.CurrentCostType;
		if (!currentCostType.HasValue)
		{
			return;
		}
		int num = 0;
		switch (currentCostType.Value)
		{
		case EVisionRefineCostType.Cost1:
			num = 1;
			break;
		case EVisionRefineCostType.Cost3:
			num = 3;
			break;
		case EVisionRefineCostType.Cost4:
			num = 4;
			break;
		}
		int? num2 = null;
		bool dataConfirmed = false;
		if (ExtraParamsExactly == null || ExtraParamsExactly.IsSingleMode != true)
		{
			PhantomItemData phantomItemData = null;
			foreach (PhantomItemData phantomItemData2 in InventoryModel.Instance.GetPhantomItemDataList())
			{
				PhantomItem value = phantomItemData2.GetConfig().As<PhantomItem>().Value;
				if (value.QualityId >= 5)
				{
					value = phantomItemData2.GetConfig().As<PhantomItem>().Value;
					int rarity = value.Rarity;
					PhantomRarity value2 = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
					if (value2.Cost == num)
					{
						phantomItemData = phantomItemData2;
						break;
					}
				}
			}
			if (phantomItemData != null)
			{
				num2 = phantomItemData.GetUniqueId();
			}
		}
		else
		{
			num2 = ExtraParamsExactly.UniqueId;
			dataConfirmed = true;
		}
		if (num2.HasValue)
		{
			Action<IRefineAttrItemData> callback = OnClickConfirm;
			Func<int[]> getSelectedPropItemIdList = GetSelectedPropItemIdList;
			IRefineAttrItemData selectMainAttribute = SelectMainAttribute;
			RefineAttrSelectViewOpenParam param = new RefineAttrSelectViewOpenParam
			{
				GetSelectedPropItemIdList = getSelectedPropItemIdList,
				Callback = callback,
				DataConfirmed = dataConfirmed,
				IncId = num2.Value,
				SelectAttribute = selectMainAttribute
			};
			UiManager.Instance.OpenView(EUiViewName.VisionRefineAttributeSelectView, param);
		}
	}

	private bool OnClickSubAttributeSelected(int index)
	{
		ChoosePanel?.ShowTipsComponent(null);
		if (SelectLockedSubProp.Count == 4)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_VisionRefineSubLockAll_Text");
			return false;
		}
		SelectLockedSubProp.Add(index);
		Dictionary<int, int> visionRefineSubMaterialCost = PhantomBattleModel.Instance.GetVisionRefineSubMaterialCost(SelectLockedSubProp.Count);
		if (visionRefineSubMaterialCost != null)
		{
			RefreshCost(visionRefineSubMaterialCost);
		}
		return true;
	}

	private bool OnClickSubAttributeDeselected(int index)
	{
		ChoosePanel?.ShowTipsComponent(null);
		if (SelectLockedSubProp.Count == 0)
		{
			return false;
		}
		SelectLockedSubProp.Remove(index);
		Dictionary<int, int> visionRefineSubMaterialCost = PhantomBattleModel.Instance.GetVisionRefineSubMaterialCost(SelectLockedSubProp.Count);
		if (visionRefineSubMaterialCost != null)
		{
			RefreshCost(visionRefineSubMaterialCost);
		}
		return true;
	}

	private void OnClickCancel()
	{
		if (StateView != ERefineViewState.Choose)
		{
			SetViewState(ERefineViewState.Choose);
		}
	}

	private void OnItemFuncValueChange(int uniqueId)
	{
		ChoosePanel?.OnItemFuncValueChange(uniqueId);
		RefreshSlotPanel();
	}

	private void OnResponseVisionRefine(PhantomPolishResponse response)
	{
		VisionRefineResultViewParam visionRefineResultViewParam = new VisionRefineResultViewParam
		{
			Response = response,
			ResponseBatch = null,
			ShowTips = true,
			PropIndexId = SelectMainAttribute?.PropIndexId
		};
		if (ExtraParamsExactly != null)
		{
			IVisionRefineTabViewParam extraParamsExactly = ExtraParamsExactly;
			if (extraParamsExactly.ResultShowTips.HasValue)
			{
				visionRefineResultViewParam.ShowTips = extraParamsExactly.ResultShowTips.Value;
			}
		}
		UiManager.Instance.OpenView(EUiViewName.VisionRefineResultView, visionRefineResultViewParam, (bool result, int id) =>
		{
			if (result)
			{
				(UiManager.Instance.GetView(id) as VisionRefineResultView).OnCloseCallback = OnCloseResultView;
				if (((ExtraParamsExactly != null) ? ExtraParamsExactly.IsSingleMode : new bool?(false)) != true)
				{
					ChoosePanel?.ClearSelection();
					SetViewState(ERefineViewState.Root);
					UUIItem? item = GetItem(3);
					if (item != null)
					{
						item.SetAlpha(1f);
					}
				}
				SelectMainAttribute = null;
			}
		});
	}

	private void OnCloseResultView(bool result)
	{
		if (result && ((ExtraParamsExactly != null) ? ExtraParamsExactly.IsSingleMode : new bool?(false)) != true)
		{
			SetViewState(ERefineViewState.Choose);
		}
	}

	private void OnVisionRefineBatchMainResult(PhantomBatchPolishResponse response)
	{
		VisionRefineResultViewParam param = new VisionRefineResultViewParam
		{
			Response = null,
			ResponseBatch = response,
			ShowTips = false,
			PropIndexId = SelectMainAttribute?.PropIndexId
		};
		UiManager.Instance.OpenView(EUiViewName.VisionRefineResultView, param, (bool result, int id) =>
		{
			if (result)
			{
				SelectMainAttribute = null;
				ChoosePanel?.ClearCurrentCostMultiChoose();
			}
		});
	}

	private void OnVisionRefineSubPreviewResult(PhantomVicePolishResponse response)
	{
		_003C_003Ec__DisplayClass107_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass107_0();
		CS_0024_003C_003E8__locals4.selectedUid = SelectedVision.GetUniqueId();
		VisionRefineBatchResultViewData visionRefineBatchResultViewData = new VisionRefineBatchResultViewData();
		visionRefineBatchResultViewData.LeftAttrList = BuildRefineSubVerticalLeftData();
		visionRefineBatchResultViewData.RightAttrList = BuildRefineSubVerticalRightData(response);
		visionRefineBatchResultViewData.OnClickCancel = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass107_0._003C_003COnVisionRefineSubPreviewResult_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass107_0._003C_003COnVisionRefineSubPreviewResult_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass107_0._003C_003COnVisionRefineSubPreviewResult_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		visionRefineBatchResultViewData.OnClickConfirm = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass107_0._003C_003COnVisionRefineSubPreviewResult_003Eb__1_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass107_0._003C_003COnVisionRefineSubPreviewResult_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass107_0._003C_003COnVisionRefineSubPreviewResult_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		visionRefineBatchResultViewData.UniqueId = CS_0024_003C_003E8__locals4.selectedUid;
		visionRefineBatchResultViewData.HasRecommendData = (ExtraParamsExactly?.RecommendRefineSubList?.Count).GetValueOrDefault() > 0;
		UiManager.Instance.OpenView(EUiViewName.VisionRefineSubResultView, visionRefineBatchResultViewData);
	}

	private void OnVisionRefineSubResult(PhantomVicePolishAckResponse response, bool ack)
	{
		if (ack)
		{
			SelectLockedSubProp.Clear();
		}
	}

	private bool CheckMaterial()
	{
		if (CurrentRefineType == EVisionRefineRefineType.Main)
		{
			List<ISelectedData> selectedVisionValidList = SelectedVisionValidList;
			if (selectedVisionValidList == null)
			{
				return false;
			}
			List<int> uniqueIdList = BuildSelectedUnitIncIdList(selectedVisionValidList);
			if (!PhantomBattleModel.Instance.IsVisionListRefineMainMaterialEnough(uniqueIdList))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PrefabTextItem_PhantomRefineMaterialLackTip_Text");
				return false;
			}
			return true;
		}
		if (CurrentRefineType == EVisionRefineRefineType.Sub)
		{
			int count = SelectLockedSubProp.Count;
			if (count >= 5)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Text_VisionRefineSubLockAll_Text");
				return false;
			}
			if (!PhantomBattleModel.Instance.IsVisionRefineSubMaterialEnough(count))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PrefabTextItem_PhantomRefineMaterialLackTip_Text");
				return false;
			}
			return true;
		}
		return false;
	}

	private bool CheckAttribute()
	{
		if (SelectMainAttribute == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PrefabTextItem_PhantomRefineAttributeLackTip_Text");
			return false;
		}
		return true;
	}

	private void SetCaptionItem(bool active, bool? activeSequence = null)
	{
		if (GetItem(7).bIsUIActive == active)
		{
			return;
		}
		if (ExtraParamsExactly != null)
		{
			IVisionRefineTabViewParam extraParamsExactly = ExtraParamsExactly;
			if (extraParamsExactly.ActiveCaptionItem.HasValue)
			{
				GetItem(7).SetUIActive(extraParamsExactly.ActiveCaptionItem.Value);
				return;
			}
		}
		if (CaptionItem == null)
		{
			CaptionItem = new PopupCaptionItem(GetItem(7));
			CaptionItem.SetCloseCallBack(OnClickCancel);
		}
		CaptionItem.SetUiActive(active);
		if (active && activeSequence == true)
		{
			UiViewSequence.PlaySequence("CaptionIn");
		}
	}

	private List<VisionRefineRefineTabData> BuildUpLeftTabData()
	{
		List<VisionRefineRefineTabData> list = new List<VisionRefineRefineTabData>();
		if (CalabashDefine.visionRefineRefineMap != null)
		{
			foreach (KeyValuePair<EVisionRefineRefineType, string> kvp in CalabashDefine.visionRefineRefineMap)
			{
				VisionRefineRefineTabData visionRefineRefineTabData = new VisionRefineRefineTabData();
				visionRefineRefineTabData.IsChosen = kvp.Key == CurrentRefineType;
				visionRefineRefineTabData.RefineType = kvp.Key;
				visionRefineRefineTabData.TabTextId = kvp.Value;
				visionRefineRefineTabData.CanChangeExecute = (EVisionRefineRefineType type) => type != CurrentRefineType;
				visionRefineRefineTabData.OnClick = () =>
				{
					OnClickRefreshRefineTab(kvp.Key);
					CurrentRefineType = kvp.Key;
					ChoosePanel.CurrentRefineType = kvp.Key;
					RefreshSlotPanel();
					RefreshChoosePanel();
				};
				list.Add(visionRefineRefineTabData);
			}
		}
		return list;
	}

	private void RefreshCostItemList()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.CalabashRootView) is CalabashRootView calabashRootView)
		{
			bool flag = CurrentRefineType == EVisionRefineRefineType.Sub && SelectedVision != null;
			calabashRootView.ShowCostItemCaption(flag ? BuildItemListForCurrency().ToArray() : Array.Empty<int>());
		}
	}

	private void OnClickRefreshRefineTab(EVisionRefineRefineType current)
	{
		if (UpLeftTab == null)
		{
			return;
		}
		foreach (VisionRefineRefineTab layoutItem in UpLeftTab.GetLayoutItemList())
		{
			if (layoutItem.CheckChosen(current))
			{
				layoutItem.OnSelected(fireEvent: false);
			}
			else
			{
				layoutItem.OnDeselected(fireEvent: false);
			}
		}
	}

	private List<VisionRefineAttributeItemData> BuildRefineSubVerticalData()
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		List<VisionRefineAttributeItemData> list = new List<VisionRefineAttributeItemData>();
		if (SelectedVision == null)
		{
			VisionRefineAttributeItemData visionRefineAttributeItemData = new VisionRefineAttributeItemData();
			for (int i = 0; i < 5; i++)
			{
				visionRefineAttributeItemData.NameTextId = "ErrorCode_200347_Text";
				visionRefineAttributeItemData.CanInteractive = false;
				visionRefineAttributeItemData.ForceCheckboxActive = false;
				list.Add(visionRefineAttributeItemData);
			}
			return list;
		}
		int uniqueId = SelectedVision.GetUniqueId();
		List<VisionSubPropData> list2 = PhantomBattleModel.Instance.GetPhantomDataBase(uniqueId)?.GetEquipmentViewPreviewData();
		for (int j = 0; j < 5; j++)
		{
			VisionRefineAttributeItemData visionRefineAttributeItemData2 = new VisionRefineAttributeItemData();
			if (list2 != null && j < list2.Count && list2[j] != null && list2[j].PhantomSubProp != null)
			{
				visionRefineAttributeItemData2.NameTextId = list2[j].GetSubPropName();
				visionRefineAttributeItemData2.NumberText = list2[j].GetAttributeValueString();
				visionRefineAttributeItemData2.IsChosen = SelectLockedSubProp.Contains(j);
				int phantomPropId = list2[j].PhantomSubProp.PhantomPropId;
				PhantomSubProperty subConfig = PhantomBattleConfig.Instance.GetPhantomSubPropertyById(phantomPropId);
				visionRefineAttributeItemData2.IsRecommend = ExtraParamsExactly?.RecommendRefineSubList != null && ExtraParamsExactly.RecommendRefineSubList.Find((AttrRecommendInfo value) => value.GetAttrId() == subConfig.PropId && value.GetAddType() == subConfig.AddType) != null;
				visionRefineAttributeItemData2.CanInteractive = list2.Count == 5;
				visionRefineAttributeItemData2.ForceCheckboxActive = true;
			}
			else
			{
				visionRefineAttributeItemData2.NameTextId = "Text_VisionRefineSubAttriLocked_Text";
				visionRefineAttributeItemData2.CanInteractive = false;
				visionRefineAttributeItemData2.ForceCheckboxActive = false;
			}
			list.Add(visionRefineAttributeItemData2);
		}
		return list;
	}

	private VisionRefineAttributeItemData[] BuildRefineSubVerticalLeftData()
	{
		return CalabashController.Instance.BuildRefineSubVerticalLeftDataByUid(SelectedVision?.GetUniqueId(), SelectLockedSubProp, ExtraParamsExactly?.RecommendRefineSubList);
	}

	private VisionRefineAttributeItemData[] BuildRefineSubVerticalRightData(PhantomVicePolishResponse response)
	{
		List<PhantomPropInfo> unAckInfo = new List<PhantomPropInfo>((IEnumerable<PhantomPropInfo>)response.PhantomSubProp);
		return CalabashController.Instance.BuildRefineSubVerticalRightDataByUid(SelectedVision?.GetUniqueId(), unAckInfo, SelectLockedSubProp, ExtraParamsExactly?.RecommendRefineSubList);
	}

	private List<VisionRefineSlotItemData> BuildRefineMainGridData()
	{
		List<VisionRefineSlotItemData> list = new List<VisionRefineSlotItemData>();
		for (int i = 0; i < 10; i++)
		{
			list.Add(new VisionRefineSlotItemData());
		}
		return list;
	}

	private List<VisionRefineAttributeItemData> BuildRefineMainVerticalData()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		List<VisionRefineAttributeItemData> list = new List<VisionRefineAttributeItemData>();
		if (SelectedVision == null)
		{
			return list;
		}
		int uniqueId = SelectedVision.GetUniqueId();
		List<AttrListScrollData> list2 = PhantomBattleModel.Instance.GetPhantomDataBase(uniqueId)?.GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType);
		if (list2 == null || list2.Count <= 0)
		{
			return list;
		}
		foreach (AttrListScrollData item in list2)
		{
			VisionRefineAttributeItemData visionRefineAttributeItemData = new VisionRefineAttributeItemData();
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(item.Id);
			if (propertyIndexInfo.HasValue)
			{
				PropertyIndex value = propertyIndexInfo.Value;
				visionRefineAttributeItemData.NameTextId = value.Name;
				value = propertyIndexInfo.Value;
				visionRefineAttributeItemData.IconPath = value.Icon;
				visionRefineAttributeItemData.NumberText = AttributeModel.Instance.GetFormatAttributeValueString(item.Id, item.BaseValue, item.IsRatio);
				list.Add(visionRefineAttributeItemData);
			}
		}
		return list;
	}

	private void ClearSelectMainAttribute()
	{
		SelectMainAttributeInternalSingle = null;
		SelectMainAttributeInternalMulti.Clear();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Filter")
		{
			UUIItem val = ChoosePanel?.GetFilterToggleItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
