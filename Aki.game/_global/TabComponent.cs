using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TabComponent<TTabItem> : UiPanelBase where TTabItem : CommonTabItemBase
{
	private class ETabComponent
	{
		public const int Layout = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTabItemAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool resetSelect;

		public TabComponent<TTabItem> _003C_003E4__this;

		public List<CommonTabItemData> array;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabComponent<TTabItem> tabComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (resetSelect)
					{
						if (tabComponent.CurrentIndex != -1)
						{
							tabComponent.Layout.GetLayoutItemByIndex(tabComponent.CurrentIndex)?.SetForceSwitch((EToggleState)0);
						}
						tabComponent.CurrentIndex = -1;
					}
					UniTask val = tabComponent.Layout.RefreshByDataAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabItemAsync_003Ed__16>(ref val2, ref this);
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
	private struct _003CRefreshTabItemByLengthAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int length;

		public TabComponent<TTabItem> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabComponent<TTabItem> tabComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<CommonTabItemData> list = new List<CommonTabItemData>();
					for (int i = 0; i < length; i++)
					{
						list.Add(new CommonTabItemData
						{
							Index = i
						});
					}
					UniTask val = tabComponent.RefreshTabItemAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabItemByLengthAsync_003Ed__18>(ref val2, ref this);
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

	private GenericLayout<TTabItem, CommonTabItemData>? Layout;

	private int CurrentIndex = -1;

	private UUIItem? LayoutOriginItem;

	private Func<int, bool?, bool>? CanExecuteChangeInternal;

	public readonly Func<UUIItem?, int?, TTabItem> ProxyCreate;

	public readonly Action<int> ToggleCallBack;

	public TabComponent(UUIItem uiItem, Func<UUIItem?, int?, TTabItem> proxyCreate, Action<int> toggleCallBack, UUIItem? layoutOriginItem)
	{
		ProxyCreate = proxyCreate;
		ToggleCallBack = toggleCallBack;
		LayoutOriginItem = layoutOriginItem;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUILayoutBase));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		object obj;
		if (LayoutOriginItem == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)LayoutOriginItem).GetOwner();
			obj = ((owner is AUIBaseActor) ? owner : null);
		}
		AUIBaseActor gridActor = (AUIBaseActor)obj;
		Layout = new GenericLayout<TTabItem, CommonTabItemData>(GetLayoutBase(0), InitTabItem, gridActor);
	}

	protected override void OnBeforeDestroy()
	{
		LayoutOriginItem = null;
	}

	private TTabItem InitTabItem()
	{
		TTabItem val = ProxyCreate(null, null);
		val.InitTabItem();
		val.SetSelectedCallBack(ToggleEvent);
		val.SetCanExecuteChange(CanExecuteChange);
		return val;
	}

	private void ToggleEvent(int index)
	{
		SwitchLastToggle();
		CurrentIndex = index;
		ToggleCallBack(index);
	}

	private void SwitchLastToggle()
	{
		if (CurrentIndex != -1)
		{
			Layout.GetLayoutItemByKey(CurrentIndex)?.SetForceSwitch((EToggleState)0);
		}
	}

	private bool CanExecuteChange(int index, bool forceSwitch)
	{
		if (CurrentIndex == index && !forceSwitch)
		{
			return false;
		}
		if (CanExecuteChangeInternal != null)
		{
			return CanExecuteChangeInternal(index, forceSwitch);
		}
		return true;
	}

	public void RefreshTabItem(List<CommonTabItemData> array, Action? callBack = null)
	{
		if (CurrentIndex != -1)
		{
			Layout.GetLayoutItemByIndex(CurrentIndex)?.SetForceSwitch((EToggleState)0);
		}
		CurrentIndex = -1;
		Layout.RefreshByData(array, callBack);
	}

	[AsyncStateMachine(typeof(TabComponent<>._003CRefreshTabItemAsync_003Ed__16))]
	public UniTask RefreshTabItemAsync(List<CommonTabItemData> array, bool resetSelect = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabItemAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.array = array;
		obj.resetSelect = resetSelect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabItemAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshTabItemByLength(int length, Action? callBack = null)
	{
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		for (int i = 0; i < length; i++)
		{
			CommonTabItemData commonTabItemData = new CommonTabItemData();
			commonTabItemData.Index = i;
			list.Add(commonTabItemData);
		}
		RefreshTabItem(list, callBack);
	}

	[AsyncStateMachine(typeof(TabComponent<>._003CRefreshTabItemByLengthAsync_003Ed__18))]
	public UniTask RefreshTabItemByLengthAsync(int length)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabItemByLengthAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabItemByLengthAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetLastSelectTab()
	{
		Layout.GetLayoutItemByKey(CurrentIndex)?.SetForceSwitch((EToggleState)0);
	}

	public void SelectToggleByIndex(int index, bool bIgnored = false, bool bFire = true)
	{
		if (bIgnored)
		{
			ResetSelectIndex();
		}
		if (index != CurrentIndex)
		{
			Layout.GetLayoutItemByKey(index)?.SetForceSwitch((EToggleState)1, bFire);
		}
	}

	public int GetSelectedIndex()
	{
		return CurrentIndex;
	}

	public int TryGetSelectedIndex(int defaultValue)
	{
		if (CurrentIndex == -1)
		{
			return defaultValue;
		}
		return CurrentIndex;
	}

	public void ResetSelectIndex()
	{
		ResetLastSelectTab();
		CurrentIndex = -1;
	}

	public TTabItem? GetTabItemByIndex(int index)
	{
		return Layout.GetLayoutItemByKey(index);
	}

	public Dictionary<int, TTabItem> GetTabItemMap()
	{
		Dictionary<int, TTabItem> dictionary = new Dictionary<int, TTabItem>();
		foreach (KeyValuePair<object, TTabItem> item in Layout.GetLayoutItemMap())
		{
			dictionary.Add((int)item.Key, item.Value);
		}
		return dictionary;
	}

	public GenericLayout<TTabItem, CommonTabItemData>? GetLayout()
	{
		return Layout;
	}

	public void SetCanChange(Func<int, bool?, bool> callback)
	{
		CanExecuteChangeInternal = callback;
	}
}
