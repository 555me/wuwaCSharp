using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FurniturePresetView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyFurniturePresetAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurniturePresetView _003C_003E4__this;

		private IFurniturePresetViewOpenData _003CopenData_003E5__2;

		private FurnitureAreaData _003CareaData_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurniturePresetView furniturePresetView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0079;
				}
				if (!furniturePresetView.IsApplying && furniturePresetView.FurniturePresetItem != null)
				{
					_003CopenData_003E5__2 = furniturePresetView.OpenParam as IFurniturePresetViewOpenData;
					_003CareaData_003E5__3 = _003CopenData_003E5__2?.AreaData;
					if (_003CareaData_003E5__3 != null)
					{
						furniturePresetView.IsApplying = true;
						UiLayer.Instance.SetShowMaskLayer("ApplyFurniturePresetAsync", show: true);
						goto IL_0079;
					}
				}
				goto end_IL_000e;
				IL_0079:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = FurnitureController.Instance.ApplyFurniturePresetAsync(_003CareaData_003E5__3);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyFurniturePresetAsync_003Ed__6>(ref val2, ref this);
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
						UiLayer.Instance.SetShowMaskLayer("ApplyFurniturePresetAsync", show: false);
						furniturePresetView.IsApplying = false;
					}
				}
				if (_003CopenData_003E5__2?.OnApplyDelegate != null)
				{
					_003CopenData_003E5__2.OnApplyDelegate(_003CareaData_003E5__3);
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("DIY_Foolproof_Success_Tip");
				furniturePresetView.CloseMe();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CopenData_003E5__2 = null;
				_003CareaData_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CopenData_003E5__2 = null;
			_003CareaData_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurniturePresetView _003C_003E4__this;

		private IFurniturePresetViewOpenData _003CopenData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurniturePresetView furniturePresetView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				_003CopenData_003E5__2 = furniturePresetView.OpenParam as IFurniturePresetViewOpenData;
				if (_003CopenData_003E5__2 != null)
				{
					furniturePresetView.FurniturePresetItem = new FurniturePresetItem();
					UniTask val2 = furniturePresetView.FurniturePresetItem.CreateThenShowByResourceIdAsync("UiItem_PopupPreset", furniturePresetView.GetItem(2));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
				val.GetResult();
				furniturePresetView.FurniturePresetItem.OnApplyDelegate = furniturePresetView.OnClickApplyButton;
				furniturePresetView.FurniturePresetItem.Refresh(_003CopenData_003E5__2.AreaData);
				LguiUtil.Instance.SetLocalTextNew(furniturePresetView.GetText(0), "DIY_Foolproof_ConfirmWindow_Title");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CopenData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CopenData_003E5__2 = null;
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

	private FurniturePresetItem? FurniturePresetItem;

	private bool IsApplying;

	public FurniturePresetView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickCloseButton)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickApplyButton(FurnitureAreaData areaData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ApplyFurniturePresetAsync();
	}

	[AsyncStateMachine(typeof(_003CApplyFurniturePresetAsync_003Ed__6))]
	private UniTask ApplyFurniturePresetAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyFurniturePresetAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyFurniturePresetAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}
}
