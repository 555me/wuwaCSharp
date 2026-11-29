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

namespace CSharpScript.Game.Module.NetworkDetection;

public class NetworkDetectionSelectServerItem : UiPanelBase, IDynamicScrollItem<ILoginServersData>
{
	private enum EComponents
	{
		ComfirmBtn = 0,
		ServerName = 1,
		ServerInfo = 2,
		Gou = 3,
		RoleNode = 4,
		RoleLevel = 5,
		SuggestLabel = 7
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkDetectionSelectServerItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NetworkDetectionSelectServerItem CS_0024_003C_003E8__locals2 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals2.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true), (Action)(() =>
					{
						EventSystem.Instance.Add(EEventName.OnNetworkDetectionSelectServerItem, (Action)CS_0024_003C_003E8__locals2.OnSelectServerItem);
					}));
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

	protected override void OnStart()
	{
		GetItem(7).SetUIActive(false);
		GetItem(4).SetUIActive(false);
	}

	private void OnExtendToggleComfirmBtn(EToggleState state)
	{
		if (Data != null)
		{
			NetworkDetectionModel.Instance.CurrentUiSelectSeverData = Data;
			EventSystem.Instance.Emit(EEventName.OnNetworkDetectionSelectServerItem);
		}
	}

	private void OnSelectServerItem()
	{
		RefreshToggleState();
	}

	private void RefreshToggleState()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)((NetworkDetectionModel.Instance.CurrentUiSelectSeverData == Data) ? 1 : 0), false, false, false);
	}

	public void Update(ILoginServersData data, int index)
	{
		Data = data;
		GetText(1).SetText(data.name, true);
		RefreshToggleState();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnNetworkDetectionSelectServerItem, (Action)OnSelectServerItem);
		Data = null;
	}
}
