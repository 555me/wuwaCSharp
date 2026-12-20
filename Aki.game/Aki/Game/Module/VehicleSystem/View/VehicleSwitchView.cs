using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.VehicleSystem.Data;
using Aki.Game.Module.VehicleSystem.View.Item;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.VehicleSystem.View;

public class VehicleSwitchView : UiViewBase, IUiViewCameraBehavior
{
	public class OpenParams
	{
		public int SelectedFunctionId { get; init; }
	}

	private static class EComponents
	{
		public const int UiItem_Caption = 0;

		public const int Content = 1;

		public const int PnlSystem = 2;

		public const int PnlVehicleSelect = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDestroyComponents_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VehicleSwitchView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VehicleSwitchView vehicleSwitchView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (vehicleSwitchView.SystemLayout != null)
					{
						vehicleSwitchView.SystemLayout.ClearChildren();
						vehicleSwitchView.SystemLayout = null;
					}
					List<UniTask> list = new List<UniTask>();
					if (vehicleSwitchView.CaptionItem != null)
					{
						list.Add(UniTask<bool>.op_Implicit(vehicleSwitchView.CaptionItem.DestroyAsync()));
						vehicleSwitchView.CaptionItem = null;
					}
					if (vehicleSwitchView.SelectedSystemPanel != null)
					{
						list.Add(UniTask<bool>.op_Implicit(vehicleSwitchView.SelectedSystemPanel.DestroyAsync()));
						vehicleSwitchView.SelectedSystemPanel = null;
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyComponents_003Ed__27>(ref val2, ref this);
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
	private struct _003CExecuteSwitch_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VehicleSwitchView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<bool[]> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VehicleSwitchView vehicleSwitchView = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0152;
					}
					vehicleSwitchView.IsSwitching = true;
					VehicleSystemController.Instance.SwitchToFunctionId = vehicleSwitchView.SwitchToFunctionId;
					vehicleSwitchView.UiViewSequence.HideSequenceName = string.Empty;
					val2 = VehicleSystemController.Instance.OpenView(vehicleSwitchView.SwitchToFunctionId).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteSwitch_003Ed__30>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val2.GetResult())
				{
					VehicleSystemController.Instance.SwitchToFunctionId = 0;
					List<UniTask<bool>> list = new List<UniTask<bool>>(1) { vehicleSwitchView.CloseMeAsync() };
					UiViewBase functionView = VehicleSystemController.Instance.GetFunctionView(vehicleSwitchView.SelectedFunctionId);
					if (functionView != null)
					{
						list.Add(UiManager.Instance.CloseViewByIdAsync(functionView.GetViewId()));
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CExecuteSwitch_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0152;
				}
				vehicleSwitchView.IsSwitching = false;
				VehicleSystemController.Instance.SwitchToFunctionId = 0;
				goto end_IL_000e;
				IL_0152:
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
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VehicleSwitchView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VehicleSwitchView vehicleSwitchView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				Awaiter val3;
				if (num != 1)
				{
					if (vehicleSwitchView.OpenParam is OpenParams openParams)
					{
						vehicleSwitchView.SelectedFunctionId = openParams.SelectedFunctionId;
					}
					VehicleSystemDisplayData vehicleSystemDisplayData;
					(vehicleSystemDisplayData, vehicleSwitchView.DisplayDataList) = VehicleSystemModel.Instance.GetVehicleSystemDisplayDataList(vehicleSwitchView.SelectedFunctionId);
					if (vehicleSystemDisplayData == null)
					{
						val = vehicleSwitchView.CloseMeAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_00bb;
					}
					vehicleSwitchView.CaptionItem = new PopupCaptionItem();
					vehicleSwitchView.CaptionItem.SetCloseCallBack(vehicleSwitchView.OnCloseBtnClick);
					UUIHorizontalLayout content = vehicleSwitchView.Content;
					Func<VehicleSwitchSystemItem> gridProxyCreateFunction = vehicleSwitchView.CreateSystemGridProxy;
					AActor owner = ((UActorComponent)vehicleSwitchView.PnlSystem).GetOwner();
					vehicleSwitchView.SystemLayout = new GenericLayout<VehicleSwitchSystemItem, VehicleSystemDisplayData>((UUILayoutBase)(object)content, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					vehicleSwitchView.SelectedSystemPanel = new VehicleSwitchSelectedSystemPanelItem(vehicleSystemDisplayData);
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						vehicleSwitchView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)vehicleSwitchView.UiItem_Caption).GetOwner()),
						vehicleSwitchView.SystemLayout.RefreshByDataAsync(vehicleSwitchView.DisplayDataList),
						vehicleSwitchView.SelectedSystemPanel.CreateThenShowByActorAsync(((UActorComponent)vehicleSwitchView.PnlVehicleSelect).GetOwner())
					});
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				goto end_IL_000e;
				IL_00bb:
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

	private int SelectedFunctionId;

	private int SwitchToFunctionId;

	private bool IsSwitching;

	private List<VehicleSystemDisplayData> DisplayDataList;

	private PopupCaptionItem CaptionItem;

	private GenericLayout<VehicleSwitchSystemItem, VehicleSystemDisplayData> SystemLayout;

	private VehicleSwitchSelectedSystemPanelItem SelectedSystemPanel;

	private UUIItem UiItem_Caption => GetItem(0);

	private UUIHorizontalLayout Content => GetHorizontalLayout(1);

	private UUIItem PnlSystem => GetItem(2);

	private UUIItem PnlVehicleSelect => GetItem(3);

	public VehicleSwitchView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)Content).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		((UUIInturnAnimController)((componentByClass is UUIInturnAnimController) ? componentByClass : null)).Play("", -1, false);
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(DestroyComponents());
		DisplayDataList.Clear();
		DisplayDataList = null;
	}

	void IUiViewCameraBehavior.PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
	}

	void IUiViewCameraBehavior.PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
	}

	private void Refresh()
	{
		SystemLayout.RefreshByData(DisplayDataList);
	}

	[AsyncStateMachine(typeof(_003CDestroyComponents_003Ed__27))]
	private UniTask DestroyComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyComponents_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyComponents_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private VehicleSwitchSystemItem CreateSystemGridProxy()
	{
		return new VehicleSwitchSystemItem(OnSwitch);
	}

	private void OnSwitch(int functionId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (!IsSwitching)
		{
			SwitchToFunctionId = functionId;
			UniTaskExtensions.Forget(ExecuteSwitch());
		}
	}

	[AsyncStateMachine(typeof(_003CExecuteSwitch_003Ed__30))]
	private UniTask ExecuteSwitch()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteSwitch_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteSwitch_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (ClosePromise == null && !WaitToDestroy && !IsDestroyOrDestroying && !IsPendingDestroy)
		{
			if (VehicleSystemModel.Instance.IsVehicleFunction((int)functionType))
			{
				Refresh();
			}
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
