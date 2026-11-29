using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TabComponentWithTitle<TTabItem> : UiPanelBase where TTabItem : CommonTabItemBase
{
	private class ETabComponentWithTitle
	{
		public const int Title = 0;

		public const int ScrollView = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTabItemAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TabComponentWithTitle<TTabItem> _003C_003E4__this;

		public int length;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabComponentWithTitle<TTabItem> tabComponentWithTitle = _003C_003E4__this;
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
							Index = i,
							Data = tabComponentWithTitle.TabComponentData.GetCommonData(i)
						});
					}
					UniTask val = tabComponentWithTitle.RefreshTabItemByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabItemAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003CRefreshTabItemByDataAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TabComponentWithTitle<TTabItem> _003C_003E4__this;

		public List<CommonTabItemData> array;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabComponentWithTitle<TTabItem> tabComponentWithTitle = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = tabComponentWithTitle.TabComponent.RefreshTabItemAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabItemByDataAsync_003Ed__13>(ref val2, ref this);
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

	protected CommonTabTitle? TabTitle;

	private readonly CommonTabComponentData<TTabItem> TabComponentData;

	private TabComponent<TTabItem>? TabComponent;

	private UUIScrollViewWithScrollbarComponent? ScrollView;

	public TabComponentWithTitle(UUIItem uiItem, CommonTabComponentData<TTabItem> data)
	{
		TabComponentData = data;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		ScrollView = GetScrollViewWithScrollbar(1);
		TabComponent = new TabComponent<TTabItem>(((UUIScrollViewComponent)ScrollView).Content.Get().GetUIItem(), ProxyCreate, ToggleCallBack, null);
		TabTitle = new CommonTabTitle(GetItem(0));
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (TabTitle != null)
		{
			TabTitle.Destroy();
			TabTitle = null;
		}
	}

	private void ToggleCallBack(int index)
	{
		CommonTabData commonTabData = TabComponentData.GetCommonData(index);
		if (commonTabData != null)
		{
			TabTitle.UpdateIcon(commonTabData.GetSmallIcon());
			TabTitle.UpdateTitle(commonTabData.GetTitleData());
		}
		TabComponentData.ToggleCallBack(index);
	}

	private TTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return TabComponentData.ProxyCreate(uiItem, index.GetValueOrDefault());
	}

	public void RefreshTabItem(int length, Action? callBack = null)
	{
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		for (int i = 0; i < length; i++)
		{
			CommonTabItemData commonTabItemData = new CommonTabItemData();
			commonTabItemData.Index = i;
			commonTabItemData.Data = TabComponentData.GetCommonData(i);
			list.Add(commonTabItemData);
		}
		TabComponent.RefreshTabItem(list, callBack);
	}

	[AsyncStateMachine(typeof(TabComponentWithTitle<>._003CRefreshTabItemAsync_003Ed__12))]
	public UniTask RefreshTabItemAsync(int length)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabItemAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabItemAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(TabComponentWithTitle<>._003CRefreshTabItemByDataAsync_003Ed__13))]
	public UniTask RefreshTabItemByDataAsync(List<CommonTabItemData> array)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabItemByDataAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.array = array;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabItemByDataAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SelectToggleByIndex(int index, bool bIgnored = false)
	{
		TabComponent.SelectToggleByIndex(index, bIgnored);
	}

	public int GetSelectedIndex()
	{
		return TabComponent.GetSelectedIndex();
	}

	public void ScrollToToggleByIndex(int index)
	{
		TTabItem tabItem = TabComponent.GetTabItemByIndex(index);
		TTimerAction val2 = default;
		((ULGUIBehaviour)ScrollView).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val = val2;
			if (val == null)
			{
				val2 = (float __) =>
				{
					ScrollView.ScrollTo(tabItem.GetRootItem(), false);
				};
				TTimerAction val3 = val2;
				val2 = val2;
				val = val3;
			}
			gameplayTimeInstance.Next(val, (Stat)null, (string)null);
			((FScriptDelegate)((ULGUIBehaviour)ScrollView).OnLateUpdate).Unbind();
		}));
	}

	public TTabItem? GetTabItemByIndex(int index)
	{
		return TabComponent.GetTabItemByIndex(index);
	}

	public Dictionary<int, TTabItem> GetTabItemMap()
	{
		return TabComponent.GetTabItemMap();
	}

	public CommonTabData? GetTabComponentData(int index)
	{
		return TabComponentData.GetCommonData(index);
	}

	public void RefreshTitleByIndex(int index)
	{
		CommonTabData commonTabData = TabComponentData.GetCommonData(index);
		if (commonTabData != null)
		{
			TabTitle.UpdateTitle(commonTabData.GetTitleData());
		}
	}

	public TabComponent<TTabItem>? GetTabComponent()
	{
		return TabComponent;
	}

	public void SetCanChange(Func<int, bool> callback)
	{
		TabComponent.SetCanChange((int index, bool? forceSwitch) => callback(index));
	}
}
