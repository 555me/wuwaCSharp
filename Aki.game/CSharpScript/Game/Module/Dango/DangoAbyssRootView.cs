using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango;

public class DangoAbyssRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int BtnClose = 0;

		public const int DangoScrollView = 1;

		public const int DangoItem = 2;

		public const int AttributePanel = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssRootView dangoAbyssRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					dangoAbyssRootView.InfoPanel = new DangoAbyssRoleInfoItem();
					dangoAbyssRootView.InfoPanel.ViewModel = dangoAbyssRootView.ViewModel;
					list.Add(dangoAbyssRootView.InfoPanel.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssRootView.GetItem(3)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	private int ActivityId;

	private GenericLayout<DangoItem, DangoAbyssDefine.DangoListRoleData>? Layout;

	private DangoAbyssRoleInfoItem? InfoPanel;

	private readonly PluginEquipViewModel ViewModel = new PluginEquipViewModel();

	private int DLSSPastValue;

	private const int MODELINDEX = 0;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssRoleInfoUpdate, (Action)OnAbyssRoleInfoUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssRoleInfoUpdate, (Action)OnAbyssRoleInfoUpdate);
	}

	protected override void OnHandleLoadScene()
	{
		DangoAbyssController.Instance.InitAbyssDangoObserver(0);
	}

	protected override void OnHandleReleaseScene()
	{
		DangoAbyssController.Instance.DestroyAbyssDangoObserver(0);
	}

	private void OnAbyssRoleInfoUpdate()
	{
		InfoPanel.OnDangoInfoUpdate();
	}

	private DangoItem InitItem()
	{
		return new DangoItem
		{
			ViewModel = ViewModel
		};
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
		DLSSPastValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.NGX.DLSS.Enable");
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Enable 0", (APlayerController)null);
		DangoRootViewData dangoRootViewData = OpenParam as DangoRootViewData;
		ActivityId = dangoRootViewData.ActivityId;
		int num = dangoRootViewData.DangoId;
		if (num == 0)
		{
			AbyssDangoRoleData[] allDangoList = GetActivityData().GetAllDangoList();
			if (allDangoList.Length != 0)
			{
				num = allDangoList[0].GetId();
			}
		}
		ViewModel.SetDangoId(num);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		Func<DangoItem> gridProxyCreateFunction = InitItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Layout = new GenericLayout<DangoItem, DangoAbyssDefine.DangoListRoleData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private DangoAbyssActivityData GetActivityData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId) as DangoAbyssActivityData;
	}

	protected override void OnBeforeShow()
	{
		ViewModel.Bind(OnDataUpdate);
		if (GetActivityData().GetAllDangoList().Length == 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)28, "没有团子数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int dangoId = ViewModel.GetDangoId();
		AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(dangoId);
		OnSelectDango(dangoAbyssRoleData);
		RefreshLayout();
	}

	private void OnDataUpdate(EPluginEquipViewData key)
	{
		switch (key)
		{
		case EPluginEquipViewData.DangoId:
			OnDangoIdUpdate();
			break;
		case EPluginEquipViewData.SlotIndex:
			OnSlotIndexUpdate();
			break;
		case EPluginEquipViewData.PluginItem:
			break;
		}
	}

	protected override void OnAfterDestroy()
	{
		ViewModel.UnBind(OnDataUpdate);
	}

	private void RefreshLayout()
	{
		List<DangoAbyssDefine.DangoListRoleData> list = new List<DangoAbyssDefine.DangoListRoleData>();
		AbyssDangoRoleData[] allDangoList = GetActivityData().GetAllDangoList();
		foreach (AbyssDangoRoleData abyssDangoRoleData in allDangoList)
		{
			DangoAbyssDefine.DangoListRoleData dangoListRoleData = new DangoAbyssDefine.DangoListRoleData();
			dangoListRoleData.Data = abyssDangoRoleData;
			dangoListRoleData.Id = abyssDangoRoleData.GetId();
			dangoListRoleData.OnClickCallBack = OnItemClick;
			list.Add(dangoListRoleData);
		}
		Layout.RefreshByData(list);
	}

	private void OnItemClick(DangoAbyssDefine.DangoListRoleData data)
	{
		OnSelectDango(data.Data);
	}

	private void OnSelectDango(AbyssDangoRoleData? dangoData)
	{
		if (dangoData != null)
		{
			int id = dangoData.GetId();
			ViewModel.SetDangoId(id);
			DangoAbyssController.Instance.RefreshAbyssDangoModel(0, id, "MonsterCase", null);
			EventSystem.Instance.Emit(EEventName.OnAbyssPluginDangoSelect, id);
		}
	}

	private void OnDangoIdUpdate()
	{
		int dangoId = ViewModel.GetDangoId();
		DangoAbyssModel.Instance.SetDangoHasCheck(dangoId);
		EventSystem.Instance.Emit(EEventName.RefreshAbyssDevelopRedDot);
		Layout.RefreshWithoutDataSync();
	}

	private void OnSlotIndexUpdate()
	{
		ViewModel.GetSlotIndex();
	}

	protected override void OnBeforeDestroy()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.NGX.DLSS.Enable {DLSSPastValue}", (APlayerController)null);
	}
}
