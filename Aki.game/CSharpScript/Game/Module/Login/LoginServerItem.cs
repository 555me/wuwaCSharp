using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginServerItem : UiPanelBase, IDynamicScrollItem<ILoginServersData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LoginServerItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoginServerItem loginServerItem = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = loginServerItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__3>(ref val2, ref this);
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
						EventSystem.Instance.Add(EEventName.OnSelectServerItem, (Action)loginServerItem.OnSelectServerItem);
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

	private ILoginServersData? Data;

	private string Region = "";

	public AUIBaseActor GetUsingItem(ILoginServersData data)
	{
		AActor owner = ((UActorComponent)GetRootItem()).GetOwner();
		return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__3))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearItem()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectServerItem, (Action)OnSelectServerItem);
		Destroy();
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnExtendToggleComfirmBtn));
		BtnBindInfo = list2;
	}

	private void OnExtendToggleComfirmBtn(EToggleState state)
	{
		if (Data != null)
		{
			LoginServerModel.Instance.CurrentUiSelectSeverData = Data;
			EventSystem.Instance.Emit(EEventName.OnSelectServerItem);
		}
	}

	private void OnSelectServerItem()
	{
		RefreshToggleState();
	}

	private void RefreshToggleState()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			bool flag = LoginServerModel.Instance.CurrentUiSelectSeverData == Data;
			extendToggle.SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		}
	}

	public void Update(ILoginServersData data, int index)
	{
		Data = data;
		Region = data.Region;
		UUIText text = GetText(1);
		if (text != null)
		{
			text.SetText(data.name, true);
		}
		bool uIActive = LoginServerModel.Instance.OnBeginSuggestServerData == Data;
		UUIItem item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UpdatePlayerInfo();
		RefreshToggleState();
	}

	public void UpdatePlayerInfo()
	{
		string sdkUid = LoginModel.Instance.GetSdkLoginConfig()?.Uid ?? "";
		int loginLevel = LoginServerModel.Instance.GetLoginLevel(sdkUid, Region);
		bool flag = loginLevel > 0;
		UUIItem item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText text = GetText(5);
			if (text != null)
			{
				LguiUtil.Instance.SetLocalText(text, "OverSeaServerLv", new _003C_003Ez__ReadOnlySingleElementList<object>(loginLevel));
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		Data = null;
	}
}
