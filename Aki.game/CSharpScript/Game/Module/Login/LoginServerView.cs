using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.NetworkDetection;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginServerView : UiViewBase
{
	public enum EComponents
	{
		ExitBtn,
		ComfirmBtn,
		ScrollView,
		ScrollItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginServerView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginServerView loginServerView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					loginServerView.LoginServerDynItem = new LoginServerDynItem();
					loginServerView.ScrollView = new DynamicScrollView<LoginServerItem, LoginServerDynItem, ILoginServersData>(loginServerView.GetUIDynScrollViewComponent(2), loginServerView.GetItem(3), loginServerView.LoginServerDynItem, loginServerView.OnItemCreate);
					UniTask val = loginServerView.ScrollView.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private DynamicScrollView<LoginServerItem, LoginServerDynItem, ILoginServersData>? ScrollView;

	private LoginServerDynItem LoginServerDynItem;

	public LoginServerView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIDynScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickExitBtn));
		num++;
		span2[num] = (1, new Action(OnClickComfirmBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LoginServerModel.Instance.CurrentUiSelectSeverData = LoginServerModel.Instance.CurrentSelectServerData;
		List<ILoginServersData> loginServersByClientRegion = LoginServerModel.Instance.GetLoginServersByClientRegion();
		ScrollView.RefreshByData(loginServersByClientRegion.ToArray());
		TryMoveToItem(loginServersByClientRegion);
	}

	private LoginServerItem OnItemCreate(ILoginServersData data, UUIItem uiItem, int index)
	{
		return new LoginServerItem();
	}

	private void OnClickExitBtn()
	{
		CloseMe();
	}

	private void OnClickComfirmBtn()
	{
		ILoginServersData currentUiSelectSeverData = LoginServerModel.Instance.CurrentUiSelectSeverData;
		if (currentUiSelectSeverData != null)
		{
			LoginServerModel.Instance.CurrentSelectServerData = currentUiSelectSeverData;
			LoginModel.Instance.SetServerName(currentUiSelectSeverData.name);
			LoginModel.Instance.SetServerIp(currentUiSelectSeverData.ip, 3);
			LoginModel.Instance.SetServerId(currentUiSelectSeverData.id);
			LauncherNetworkDetectionController.Instance.LoginNetworkDetectionConfig = null;
			EventSystem.Instance.Emit(EEventName.OnConfirmServerItem);
			CloseMe();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnGetLoginPlayerInfo, (Action)OnGetLoginPlayerInfo);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnGetLoginPlayerInfo, (Action)OnGetLoginPlayerInfo);
	}

	private void OnGetLoginPlayerInfo()
	{
		if (ScrollView != null)
		{
			int scrollItemCount = ScrollView.GetScrollItemCount();
			for (int i = 0; i < scrollItemCount; i++)
			{
				ScrollView.GetScrollItemFromIndex(i)?.UpdatePlayerInfo();
			}
		}
	}

	private void TryMoveToItem(List<ILoginServersData> dataList)
	{
		if (dataList != null && dataList.Count != 0)
		{
			int recommendedServerIndex = GetRecommendedServerIndex(dataList);
			UUIDynScrollViewComponent? uIDynScrollViewComponent = GetUIDynScrollViewComponent(2);
			if (uIDynScrollViewComponent != null)
			{
				uIDynScrollViewComponent.ScrollToItemIndex(recommendedServerIndex, true, 0f, false);
			}
		}
	}

	private int GetRecommendedServerIndex(List<ILoginServersData> dataList)
	{
		ILoginServersData currentUiSelectSeverData = LoginServerModel.Instance.CurrentUiSelectSeverData;
		if (currentUiSelectSeverData == null)
		{
			return 0;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList[i] == currentUiSelectSeverData)
			{
				return i;
			}
		}
		return 0;
	}

	protected override void OnBeforeDestroy()
	{
		if (ScrollView != null)
		{
			ScrollView.ClearChildren();
			ScrollView = null;
		}
	}
}
