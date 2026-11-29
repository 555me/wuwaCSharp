using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomInteractDetailPanelGroup
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateWithParent_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractDetailPanelGroup _003C_003E4__this;

		public UUIItem parent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractDetailPanelGroup phantomInteractDetailPanelGroup = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomInteractDetailPanelGroup.SpecialContentPanel = new PhantomInteractDetailPanel(isSpecialContent: true);
					phantomInteractDetailPanelGroup.NormalContentPanel = new PhantomInteractDetailPanel(isSpecialContent: false);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						phantomInteractDetailPanelGroup.SpecialContentPanel.CreateByResourceIdAsync("UiItem_VisionEditTip", parent),
						phantomInteractDetailPanelGroup.NormalContentPanel.CreateByResourceIdAsync("UiItem_VisionEditTip", parent)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateWithParent_003Ed__4>(ref val2, ref this);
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
	private struct _003CRefreshPanelAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractDetailViewModel viewModel;

		public PhantomInteractDetailPanelGroup _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractDetailPanelGroup phantomInteractDetailPanelGroup = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					bool isSpecial = viewModel.IsSpecial;
					PhantomInteractDetailPanel phantomInteractDetailPanel = (isSpecial ? phantomInteractDetailPanelGroup.SpecialContentPanel : phantomInteractDetailPanelGroup.NormalContentPanel);
					phantomInteractDetailPanelGroup.SpecialContentPanel?.SetUiActive(visibility: false);
					phantomInteractDetailPanelGroup.NormalContentPanel?.SetUiActive(visibility: false);
					phantomInteractDetailPanelGroup.IsSpecial = isSpecial;
					if (phantomInteractDetailPanelGroup.CurrentMonsterId != viewModel.MonsterId)
					{
						phantomInteractDetailPanelGroup.CurrentMonsterId = viewModel.MonsterId;
						phantomInteractDetailPanel?.PlaySwitchAnimation();
						if (phantomInteractDetailPanel != null)
						{
							UniTask val = phantomInteractDetailPanel.Refresh(viewModel);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPanelAsync_003Ed__6>(ref val2, ref this);
								return;
							}
							goto IL_00f1;
						}
					}
					else
					{
						phantomInteractDetailPanel?.Refresh(viewModel);
					}
					goto IL_010a;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00f1;
				IL_00f1:
				val2.GetResult();
				goto IL_010a;
				IL_010a:
				phantomInteractDetailPanelGroup.SpecialContentPanel?.SetUiActive(phantomInteractDetailPanelGroup.IsSpecial);
				phantomInteractDetailPanelGroup.NormalContentPanel?.SetUiActive(!phantomInteractDetailPanelGroup.IsSpecial);
				phantomInteractDetailPanelGroup.SpecialContentPanel?.SetScrollListenerActive(phantomInteractDetailPanelGroup.IsSpecial);
				phantomInteractDetailPanelGroup.NormalContentPanel?.SetScrollListenerActive(!phantomInteractDetailPanelGroup.IsSpecial);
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

	private PhantomInteractDetailPanel? SpecialContentPanel;

	private PhantomInteractDetailPanel? NormalContentPanel;

	private int CurrentMonsterId;

	private bool IsSpecial;

	[AsyncStateMachine(typeof(_003CCreateWithParent_003Ed__4))]
	public UniTask CreateWithParent(UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateWithParent_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateWithParent_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshDetailPanel(bool isShow, PhantomInteractDetailViewModel? viewModel = null)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!isShow)
		{
			SpecialContentPanel?.SetScrollListenerActive(active: false);
			NormalContentPanel?.SetScrollListenerActive(active: false);
			SpecialContentPanel?.SetUiActive(visibility: false);
			NormalContentPanel?.SetUiActive(visibility: false);
			CurrentMonsterId = 0;
		}
		else if (viewModel != null)
		{
			RefreshPanelAsync(viewModel);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshPanelAsync_003Ed__6))]
	private UniTask RefreshPanelAsync(PhantomInteractDetailViewModel viewModel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPanelAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.viewModel = viewModel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPanelAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
