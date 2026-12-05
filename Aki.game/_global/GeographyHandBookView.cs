using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GeographyHandBookView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCommonTabTitle_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographyHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographyHandBookView CS_0024_003C_003E8__locals13 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals13.Interval = ConfigCommonParamById.GetIntConfig("panel_interval_time");
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(CS_0024_003C_003E8__locals13.ProxyCreate, CS_0024_003C_003E8__locals13.ToggleCallBack, CS_0024_003C_003E8__locals13.GetCommonData);
					CS_0024_003C_003E8__locals13.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(CS_0024_003C_003E8__locals13.GetItem(0), data, CS_0024_003C_003E8__locals13.OnClickCloseButton);
					CS_0024_003C_003E8__locals13.TabComponent.SetCanChange((int index, bool? _) => CS_0024_003C_003E8__locals13.CanToggleChange());
					CS_0024_003C_003E8__locals13.TabComponent.SetHelpButtonShowState(state: false);
					int count = CS_0024_003C_003E8__locals13.TabDataList.Count;
					List<CommonTabItemData> array = CS_0024_003C_003E8__locals13.TabComponent.CreateTabItemDataByLength(count);
					UniTask val = CS_0024_003C_003E8__locals13.TabComponent.RefreshTabItemAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCommonTabTitle_003Ed__22>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographyHandBookView _003C_003E4__this;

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
			GeographyHandBookView geographyHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					geographyHandBookView.InitTabData();
					geographyHandBookView.InitSelectedTabIndex();
					UniTask val = geographyHandBookView.InitCommonTabTitle();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	private IReadOnlyList<GeographyTabType>? TabDataList;

	private double? LastClickTime;

	private int? Interval;

	private int CurSelectTabIndex;

	private int SelectedId;

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	protected UiCameraHandleData? RoleRootUiCameraHandleData;

	protected GenericLayout<GeographyHandBookItem, IGeographyHandBookItemData>? GenericLayout;

	private List<GeographyType> GeographyTypeList;

	private List<GeographyHandBookItem> GeographyHandBookItemList;

	public GeographyHandBookView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		GeographyTypeList = new List<GeographyType>();
		GeographyHandBookItemList = new List<GeographyHandBookItem>();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIText)),
			(3, typeof(UUIScrollViewWithScrollbarComponent))
		};
	}

	protected override void OnStart()
	{
		InitVerticalLayout();
	}

	private void OnHandBookDataUpdate(EHandBookTabType eHandBookTabType, int i)
	{
		Refresh();
	}

	protected void Refresh()
	{
		RefreshVerticalLayout();
		RefreshCollectText();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Add<EHandBookTabType, int>(EEventName.OnHandBookDataUpdate, OnHandBookDataUpdate);
		EventSystem.Instance.Add(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
		EventSystem.Instance.Add(EEventName.OnPhotoSelect, (Delegate)new Action<int>(OnGeographyPhotoSelect));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Remove(EEventName.OnHandBookDataUpdate, (Delegate)new Action<EHandBookTabType, int>(OnHandBookDataUpdate));
		EventSystem.Instance.Remove(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
		EventSystem.Instance.Remove(EEventName.OnPhotoSelect, (Delegate)new Action<int>(OnGeographyPhotoSelect));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTabData()
	{
		TabDataList = ConfigGeographyTabTypeAll.GetConfigList(true);
	}

	private void InitSelectedTabIndex()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		List<GeographyType> list = ConfigCommon.ToList<GeographyType>(HandBookConfig.Instance.GetGeographyTypeConfigList());
		if (list == null)
		{
			return;
		}
		list.Sort(SortIndex);
		GeographyTypeList = list;
		if (!(OpenParam is IGeographyHandBookViewParam { SelectedId: >0 } geographyHandBookViewParam))
		{
			return;
		}
		Nullable geographyHandBookConfig = HandBookConfig.Instance.GetGeographyHandBookConfig(geographyHandBookViewParam.SelectedId);
		if (!geographyHandBookConfig.HasValue)
		{
			return;
		}
		SelectedId = geographyHandBookViewParam.SelectedId;
		CurSelectTabIndex = -1;
		for (int i = 0; i < TabDataList.Count; i++)
		{
			GeographyTabType val = TabDataList[i];
			int id = val.Id;
			GeographyHandBook value = geographyHandBookConfig.Value;
			if (id == value.GeographyTabType)
			{
				CurSelectTabIndex = i;
				break;
			}
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		RefreshToggleState();
		TabComponent.SelectToggleByIndex(CurSelectTabIndex);
		if (SelectedId > 0)
		{
			Nullable config = HandBookConfig.Instance.GetGeographyHandBookConfig(SelectedId);
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				TryScrollToHandBookItem(config.Value, toggleItem: true);
				SelectedId = 0;
			}), (Stat)null, (string)null);
		}
	}

	private void RefreshToggleState()
	{
		bool flag = true;
		foreach (GeographyHandBookItem layoutItem in GenericLayout.GetLayoutItemList())
		{
			foreach (GeographyHandBookChildItem childItem in layoutItem.GetChildItemList())
			{
				UUIExtendToggle tog = childItem.GetTog();
				if (flag && childItem.GetIsUnlock())
				{
					tog.SetToggleStateForce((EToggleState)1, false, true, false);
					flag = false;
				}
				else
				{
					tog.SetToggleStateForce((EToggleState)0, false, true, false);
				}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitCommonTabTitle_003Ed__22))]
	protected UniTask InitCommonTabTitle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCommonTabTitle_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCommonTabTitle_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private CommonTabData? GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GeographyTabType val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TypeName));
	}

	private void ToggleCallBack(int index)
	{
		LastClickTime = Time.Instance.Now;
		CurSelectTabIndex = index;
		Refresh();
	}

	protected bool CanToggleChange()
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime >= (double?)Interval)
		{
			return true;
		}
		return false;
	}

	protected void InitVerticalLayout()
	{
		GenericLayout = new GenericLayout<GeographyHandBookItem, IGeographyHandBookItemData>((UUILayoutBase)(object)GetVerticalLayout(1), InitGeographyHandBookItem);
	}

	protected void RefreshVerticalLayout()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		List<IGeographyHandBookItemData> list = new List<IGeographyHandBookItemData>();
		GeographyTabType val = TabDataList[CurSelectTabIndex];
		foreach (GeographyType geographyType in GeographyTypeList)
		{
			GeographyType current = geographyType;
			IReadOnlyList<GeographyHandBook> configList = ConfigGeographyHandBookByTabTypeAndType.GetConfigList(val.Id, current.Id, true);
			if (configList != null && configList.Count > 0)
			{
				GeographyHandBookItemData item = new GeographyHandBookItemData
				{
					TabType = TabDataList[CurSelectTabIndex],
					Type = current,
					HandBookList = (ConfigCommon.ToList<GeographyHandBook>(configList) ?? new List<GeographyHandBook>())
				};
				list.Add(item);
			}
		}
		GeographyHandBookItemList = new List<GeographyHandBookItem>();
		GenericLayout.RefreshByData(list, () =>
		{
			UUIItem itemByIndex = GenericLayout.GetItemByIndex(0);
			if (itemByIndex != null)
			{
				GetScrollViewWithScrollbar(3).ScrollTo(itemByIndex, false);
			}
			RefreshToggleState();
		});
	}

	private GeographyHandBookItem InitGeographyHandBookItem()
	{
		GeographyHandBookItem geographyHandBookItem = new GeographyHandBookItem();
		GeographyHandBookItemList.Add(geographyHandBookItem);
		return geographyHandBookItem;
	}

	private int SortIndex(GeographyType a, GeographyType b)
	{
		return a.Id - b.Id;
	}

	private int SortGeographyHandBookIndex(GeographyHandBook a, GeographyHandBook b)
	{
		return a.Id - b.Id;
	}

	private void OnClickCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.GeographyHandBookView);
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Geography);
		LguiUtil.Instance.SetLocalText(GetText(2), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			collectProgress[0],
			collectProgress[1]
		}));
	}

	protected void OnHandBookRead(EHandBookTabType type, int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (type != EHandBookTabType.Geography)
		{
			return;
		}
		List<GeographyHandBookItem> layoutItemList = GenericLayout.GetLayoutItemList();
		int count = layoutItemList.Count;
		for (int i = 0; i < count; i++)
		{
			List<GeographyHandBookChildItem> childItemList = layoutItemList[i].GetChildItemList();
			int count2 = childItemList.Count;
			for (int j = 0; j < count2; j++)
			{
				GeographyHandBookChildItem geographyHandBookChildItem = childItemList[j];
				GeographyHandBook val = (GeographyHandBook)geographyHandBookChildItem.GetData().Config;
				if (val.Id == id)
				{
					geographyHandBookChildItem.SetNewState(isNew: false);
					return;
				}
			}
		}
	}

	protected void OnGeographyPhotoSelect(int configId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		List<GeographyHandBook> list = ConfigCommon.ToList<GeographyHandBook>(HandBookConfig.Instance.GetAllGeographyHandBookConfig());
		if (list == null)
		{
			return;
		}
		list.Sort(SortGeographyHandBookIndex);
		int count = list.Count;
		Nullable val = null;
		for (int i = 0; i < count; i++)
		{
			GeographyHandBook value = list[i];
			if (value.Id == configId)
			{
				val = value;
				break;
			}
		}
		CurSelectTabIndex = -1;
		if (TabDataList != null)
		{
			for (int j = 0; j < TabDataList.Count; j++)
			{
				GeographyTabType val2 = TabDataList[j];
				int id = val2.Id;
				GeographyHandBook value2 = val.Value;
				if (id == value2.GeographyTabType)
				{
					CurSelectTabIndex = j;
					break;
				}
			}
		}
		TabComponent.SelectToggleByIndex(CurSelectTabIndex);
		TryScrollToHandBookItem(val.Value);
	}

	private void TryScrollToHandBookItem(GeographyHandBook itemConfig, bool toggleItem = false)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		List<GeographyHandBookItem> layoutItemList = GenericLayout.GetLayoutItemList();
		int count = layoutItemList.Count;
		for (int i = 0; i < count; i++)
		{
			List<GeographyHandBookChildItem> childItemList = layoutItemList[i].GetChildItemList();
			int count2 = childItemList.Count;
			for (int j = 0; j < count2; j++)
			{
				GeographyHandBookChildItem geographyHandBookChildItem = childItemList[j];
				GeographyHandBook val = (GeographyHandBook)geographyHandBookChildItem.GetData().Config;
				if (val.Id == itemConfig.Id && val.Type == itemConfig.Type)
				{
					geographyHandBookChildItem.SetToggleState((EToggleState)1);
					scrollViewWithScrollbar.ScrollTo(geographyHandBookChildItem.GetRootItem(), false);
					if (toggleItem)
					{
						geographyHandBookChildItem.ToggleClick();
					}
				}
				else
				{
					geographyHandBookChildItem.SetToggleState((EToggleState)0);
				}
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		RoleRootUiCameraHandleData = null;
		if (GenericLayout != null)
		{
			GenericLayout.ClearChildren();
			GenericLayout = null;
		}
		GeographyTypeList = new List<GeographyType>();
		GeographyHandBookItemList = new List<GeographyHandBookItem>();
	}
}
