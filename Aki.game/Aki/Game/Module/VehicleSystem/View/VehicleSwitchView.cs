using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.VehicleSystem.Data;
using Aki.Game.Module.VehicleSystem.View.Item;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.VehicleSystem.View;

public class VehicleSwitchView : UiViewBase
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

		public const int PnlLoading = 4;
	}

	private static class EUiSequenceType
	{
		public const string LoadingStart = "Loading_Start";

		public const string LoadingClose = "Loading_Close";
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDestroyComponents_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VehicleSwitchView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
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
					if (vehicleSwitchView.LoadingPanel != null)
					{
						list.Add(UniTask<bool>.op_Implicit(vehicleSwitchView.LoadingPanel.DestroyAsync()));
						vehicleSwitchView.LoadingPanel = null;
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDestroyComponents_003Ed__30>(ref val2, ref this);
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
	private struct _003CExecuteSwitch_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VehicleSwitchView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VehicleSwitchView vehicleSwitchView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				UiViewBase functionView;
				switch (num)
				{
				default:
					vehicleSwitchView.IsSwitching = true;
					val3 = vehicleSwitchView.LoadingPanel.RefreshAsync(vehicleSwitchView.SwitchToFunctionId);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteSwitch_003Ed__33>(ref val2, ref this);
						return;
					}
					goto IL_008a;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0104;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0181;
					}
					IL_0104:
					val2.GetResult();
					functionView = VehicleSystemController.Instance.GetFunctionView(vehicleSwitchView.SelectedFunctionId);
					if (functionView == null)
					{
						break;
					}
					val = UiManager.Instance.CloseViewByIdAsync(functionView.GetViewId()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteSwitch_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_0181;
					IL_008a:
					val2.GetResult();
					val3 = vehicleSwitchView.UiViewSequence.PlaySequenceAsync("Loading_Start", new CustomPromise<bool>(), blockClick: true);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteSwitch_003Ed__33>(ref val2, ref this);
						return;
					}
					goto IL_0104;
					IL_0181:
					val.GetResult();
					break;
				}
				vehicleSwitchView.UiViewSequence.CloseSequenceName = string.Empty;
				vehicleSwitchView.UiViewSequence.PlaySequence("Loading_Close", blockClick: true);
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
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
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
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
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
					vehicleSwitchView.LoadingPanel = new VehicleSwitchLoadingPanelItem();
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						vehicleSwitchView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)vehicleSwitchView.UiItem_Caption).GetOwner()),
						vehicleSwitchView.SystemLayout.RefreshByDataAsync(vehicleSwitchView.DisplayDataList),
						vehicleSwitchView.SelectedSystemPanel.CreateThenShowByActorAsync(((UActorComponent)vehicleSwitchView.PnlVehicleSelect).GetOwner()),
						vehicleSwitchView.LoadingPanel.CreateThenShowByActorAsync(((UActorComponent)vehicleSwitchView.PnlLoading).GetOwner())
					});
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val3, ref this);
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

	private VehicleSwitchLoadingPanelItem LoadingPanel;

	private UUIItem UiItem_Caption => GetItem(0);

	private UUIHorizontalLayout Content => GetHorizontalLayout(1);

	private UUIItem PnlSystem => GetItem(2);

	private UUIItem PnlVehicleSelect => GetItem(3);

	private UUIItem PnlLoading => GetItem(4);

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
		int num = 5;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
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
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
	}

	private void Refresh()
	{
		SystemLayout.RefreshByData(DisplayDataList);
	}

	[AsyncStateMachine(typeof(_003CDestroyComponents_003Ed__30))]
	private UniTask DestroyComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDestroyComponents_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDestroyComponents_003Ed__30>(ref obj);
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

	[AsyncStateMachine(typeof(_003CExecuteSwitch_003Ed__33))]
	private UniTask ExecuteSwitch()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteSwitch_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteSwitch_003Ed__33>(ref obj);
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

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (ClosePromise == null && !WaitToDestroy && !IsDestroyOrDestroying && sequenceName == string.Empty && eventName == "Sequence_Close")
		{
			UniTaskExtensions.Forget<bool>(VehicleSystemController.Instance.SwitchToView(SwitchToFunctionId));
		}
	}
}
