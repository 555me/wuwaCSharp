using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TabComponentWithCaptionItem<TTabItem> : UiPanelBase where TTabItem : CommonTabItemBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int ScrollView = 1;

		public const int TabRootNode = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePopupToggleTab_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TabComponentWithCaptionItem<TTabItem> _003C_003E4__this;

		public Action<EToggleState> callback;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabComponentWithCaptionItem<TTabItem> tabComponentWithCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = tabComponentWithCaptionItem.CaptionItem.CreateToggleTab(callback);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePopupToggleTab_003Ed__20>(ref val2, ref this);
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
	private struct _003CRefreshTabItemAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TabComponentWithCaptionItem<TTabItem> _003C_003E4__this;

		public List<CommonTabItemData> array;

		public bool resetSelect;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabComponentWithCaptionItem<TTabItem> tabComponentWithCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = tabComponentWithCaptionItem.TabComponent.RefreshTabItemAsync(array, resetSelect);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabItemAsync_003Ed__17>(ref val2, ref this);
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
	private struct _003CRefreshTabItemByLengthAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TabComponentWithCaptionItem<TTabItem> _003C_003E4__this;

		public int length;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabComponentWithCaptionItem<TTabItem> tabComponentWithCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<CommonTabItemData> array = tabComponentWithCaptionItem.CreateTabItemDataByLength(length);
					UniTask val = tabComponentWithCaptionItem.RefreshTabItemAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabItemByLengthAsync_003Ed__19>(ref val2, ref this);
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
	private struct _003CSetCurrencyItemList_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TabComponentWithCaptionItem<TTabItem> _003C_003E4__this;

		public IEnumerable<int> itemIdList;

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
			TabComponentWithCaptionItem<TTabItem> tabComponentWithCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = tabComponentWithCaptionItem.CaptionItem.SetCurrencyItemList(NoLinq.ToArray<int>(itemIdList));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCurrencyItemList_003Ed__38>(ref val2, ref this);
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
	private struct _003CShowItemAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TabComponentWithCaptionItem<TTabItem> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TabComponentWithCaptionItem<TTabItem> tabComponentWithCaptionItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val = tabComponentWithCaptionItem.SequencePlayer.PlaySequenceAsync("Start", stopPromise, blockClick: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowItemAsync_003Ed__27>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private readonly CommonTabComponentData<TTabItem>? TabComponentData;

	private TabComponent<TTabItem>? TabComponentInternal;

	private UUIScrollViewWithScrollbarComponent? ScrollView;

	private LevelSequencePlayer? SequencePlayer;

	private Action? OnCloseCallBack;

	public bool NeedCaptionSwitchWithToggle = true;

	public TabComponent<TTabItem>? TabComponent => TabComponentInternal;

	public TabComponentWithCaptionItem(UUIItem uiItem, CommonTabComponentData<TTabItem> data, Action closeCallBack, bool bAsync = false)
	{
		TabComponentData = data;
		OnCloseCallBack = closeCallBack;
		if (!bAsync)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnCloseCallBack);
		ScrollView = GetScrollViewWithScrollbar(1);
		TabComponentInternal = new TabComponent<TTabItem>(((UUIScrollViewComponent)ScrollView).Content.Get().GetUIItem(), ProxyCreate, ToggleCallBack, null);
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	private TTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return TabComponentData.ProxyCreate(uiItem, index.GetValueOrDefault());
	}

	private void ToggleCallBack(int index)
	{
		CommonTabData commonTabData = TabComponentData.GetCommonData(index);
		if (commonTabData != null && NeedCaptionSwitchWithToggle)
		{
			CaptionItem.SetTitleByTitleData(commonTabData.GetTitleData());
			CaptionItem.SetTitleIcon(commonTabData.GetSmallIcon());
		}
		TabComponentData.ToggleCallBack(index);
	}

	public void SetCloseCallBack(Action callBack)
	{
		OnCloseCallBack = callBack;
	}

	public void RefreshTabItem(List<CommonTabItemData> dataArray, Action? callBack = null)
	{
		TabComponent.RefreshTabItem(dataArray, callBack);
	}

	[AsyncStateMachine(typeof(TabComponentWithCaptionItem<>._003CRefreshTabItemAsync_003Ed__17))]
	public UniTask RefreshTabItemAsync(List<CommonTabItemData> array, bool resetSelect = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabItemAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.array = array;
		obj.resetSelect = resetSelect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabItemAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshTabItemByLength(int length, Action? callBack = null)
	{
		List<CommonTabItemData> dataArray = CreateTabItemDataByLength(length);
		RefreshTabItem(dataArray, callBack);
	}

	[AsyncStateMachine(typeof(TabComponentWithCaptionItem<>._003CRefreshTabItemByLengthAsync_003Ed__19))]
	public UniTask RefreshTabItemByLengthAsync(int length)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabItemByLengthAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.length = length;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabItemByLengthAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(TabComponentWithCaptionItem<>._003CCreatePopupToggleTab_003Ed__20))]
	public UniTask CreatePopupToggleTab(Action<EToggleState> callback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePopupToggleTab_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.callback = callback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePopupToggleTab_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public EToggleState GetCaptionToggleState()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CaptionItem.GetToggleState();
	}

	public void SetPopupToggleName(string name)
	{
		CaptionItem?.SetToggleName(name);
	}

	public void SetPopupToggleVisible(bool visible)
	{
		CaptionItem?.SetToggleVisible(visible);
	}

	public List<CommonTabItemData> CreateTabItemDataByLength(int length)
	{
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		for (int i = 0; i < length; i++)
		{
			CommonTabItemData commonTabItemData = new CommonTabItemData();
			commonTabItemData.Index = i;
			commonTabItemData.Data = TabComponentData.GetCommonData(i);
			list.Add(commonTabItemData);
		}
		return list;
	}

	public void SelectToggleByIndex(int index, bool bIgnored = false)
	{
		TabComponent.SelectToggleByIndex(index, bIgnored);
	}

	public void ShowItem()
	{
		SequencePlayer.PlayLevelSequenceByName("Start", blockClick: true);
	}

	[AsyncStateMachine(typeof(TabComponentWithCaptionItem<>._003CShowItemAsync_003Ed__27))]
	public UniTask ShowItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowItemAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowItemAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void HideItem()
	{
		SequencePlayer.PlayLevelSequenceByName("Close", blockClick: true);
	}

	public int GetSelectedIndex()
	{
		return TabComponent.GetSelectedIndex();
	}

	public void ScrollToToggleByIndex(int index)
	{
		TTabItem tabItemByIndex = TabComponent.GetTabItemByIndex(index);
		ScrollView.ScrollTo(tabItemByIndex.GetRootItem(), false);
	}

	public void LateScrollToToggleByIndex(int index)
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

	public TabComponent<TTabItem>? GetTabComponent()
	{
		return TabComponent;
	}

	public void SetCanChange(Func<int, bool?, bool> callback)
	{
		TabComponent.SetCanChange(callback);
	}

	public void SetTabRootActive(bool active)
	{
		GetItem(2).SetUIActive(active);
	}

	public void SetRootActive(bool active)
	{
		GetItem(2).SetUIActive(active);
		CaptionItem?.SetUiActive(active);
	}

	[AsyncStateMachine(typeof(TabComponentWithCaptionItem<>._003CSetCurrencyItemList_003Ed__38))]
	public UniTask SetCurrencyItemList(IEnumerable<int> itemIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCurrencyItemList_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIdList = itemIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCurrencyItemList_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public List<CommonCurrencyItem>? GetCurrencyItemList()
	{
		return CaptionItem.GetCurrencyItemList();
	}

	public void SetHelpButtonShowState(bool state)
	{
		CaptionItem.SetHelpBtnActive(state);
	}

	public void SetHelpButtonCallBack(Action call)
	{
		CaptionItem.SetHelpCallBack(call);
	}

	public void SetCloseBtnRaycast(bool state)
	{
		CaptionItem.SetCloseBtnRaycast(state);
	}

	public void SetCloseBtnShowState(bool state)
	{
		CaptionItem.SetCloseBtnShowState(state);
	}

	public void SetHomeBtnShowState(bool state)
	{
		CaptionItem.SetHomeBtnShowState(state);
	}

	public void SetTabComponentShowState(bool state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)ScrollView).RootUIComp.Get().SetUIActive(state);
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponentInternal != null)
		{
			TabComponentInternal.Destroy();
			TabComponentInternal = null;
		}
		if (CaptionItem != null)
		{
			CaptionItem.Destroy();
			CaptionItem = null;
		}
	}

	public void SetTitle(string title)
	{
		CaptionItem?.SetTitle(title);
	}

	public void SetTitleByTextIdAndArgNew(string textId, params string[] args)
	{
		PopupCaptionItem? captionItem = CaptionItem;
		if (captionItem != null)
		{
			captionItem.SetTitleByTextIdAndArgNew(textId, args);
		}
	}

	public void SetTitleIcon(string iconPath)
	{
		CaptionItem.SetTitleIcon(iconPath);
	}

	public void SetTitleIconVisible(bool state)
	{
		CaptionItem?.SetTitleIconVisible(state);
	}

	public UUIItem? GetCostContent()
	{
		return CaptionItem?.GetCostContent();
	}

	public UUIScrollViewWithScrollbarComponent? GetScrollView()
	{
		return ScrollView;
	}

	public void SetScrollViewVisible(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).RootUIComp.Get().SetUIActive(state);
	}

	protected override bool DestroyOverride()
	{
		return true;
	}
}
