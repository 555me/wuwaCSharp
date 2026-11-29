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

public class HandBookQuestView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EHandBookQuestViewDefine
	{
		public const int TitleItem = 0;

		public const int ScrollView = 1;

		public const int CollectCountText = 2;

		public const int ScrollViewItem = 3;

		public const int EmptyItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCommonTabTitle_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HandBookQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HandBookQuestView CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals12.Interval = ConfigCommonParamById.GetIntConfig("panel_interval_time");
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(CS_0024_003C_003E8__locals12.ProxyCreate, CS_0024_003C_003E8__locals12.ToggleCallBack, CS_0024_003C_003E8__locals12.GetCommonData);
					CS_0024_003C_003E8__locals12.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(CS_0024_003C_003E8__locals12.GetItem(0), data, CS_0024_003C_003E8__locals12.OnClickCloseButton);
					CS_0024_003C_003E8__locals12.TabComponent.SetCanChange((int index, bool? _) => CS_0024_003C_003E8__locals12.CanToggleChange());
					int count = CS_0024_003C_003E8__locals12.TabDataList.Count;
					List<CommonTabItemData> array = CS_0024_003C_003E8__locals12.TabComponent.CreateTabItemDataByLength(count);
					UniTask val = CS_0024_003C_003E8__locals12.TabComponent.RefreshTabItemAsync(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCommonTabTitle_003Ed__19>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HandBookQuestView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HandBookQuestView handBookQuestView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					handBookQuestView.InitTabData();
					UniTask val = handBookQuestView.InitCommonTabTitle();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	protected UiCameraHandleData? RoleRootUiCameraHandleData;

	protected GenericScrollViewNew<HandBookQuestItem, PlotType>? GenericScroll;

	private IReadOnlyList<PlotType>? TypeList;

	private List<HandBookQuestItem> HandBookItemList = new List<HandBookQuestItem>();

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private int CurSelectTabIndex;

	private IReadOnlyList<HandBookQuestTab>? TabDataList;

	private double? LastClickTime;

	private int? Interval;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TabComponent?.SetHelpButtonShowState(state: false);
		Refresh();
		AddEvent();
	}

	private void OnHandBookDataUpdate(EHandBookTabType eHandBookTabType, int i)
	{
		Refresh();
	}

	protected void Refresh()
	{
		RefreshLoopScrollView();
		RefreshCollectText();
	}

	protected void AddEvent()
	{
		EventSystem.Instance.Add(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Add<EHandBookTabType, int>(EEventName.OnHandBookDataUpdate, OnHandBookDataUpdate);
		EventSystem.Instance.Add(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
		EventSystem.Instance.Add(EEventName.OnPhotoSelect, (Delegate)new Action<int>(OnPhotoSelect));
	}

	protected void RemoveEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Remove(EEventName.OnHandBookDataUpdate, (Delegate)new Action<EHandBookTabType, int>(OnHandBookDataUpdate));
		EventSystem.Instance.Remove(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
		EventSystem.Instance.Remove(EEventName.OnPhotoSelect, (Delegate)new Action<int>(OnPhotoSelect));
	}

	protected override void OnBeforeShow()
	{
		bool flag = true;
		foreach (HandBookQuestItem handBookItem in HandBookItemList)
		{
			foreach (HandBookQuestChildItem childItem in handBookItem.GetChildItemList())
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
		TabComponent.SelectToggleByIndex(CurSelectTabIndex);
	}

	[AsyncStateMachine(typeof(_003CInitCommonTabTitle_003Ed__19))]
	protected UniTask InitCommonTabTitle()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCommonTabTitle_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCommonTabTitle_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		LastClickTime = Time.Instance.Now;
		CurSelectTabIndex = index;
		Refresh();
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetScrollViewWithScrollbar(1)).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		((UUIInturnAnimController)((componentByClass is UUIInturnAnimController) ? componentByClass : null)).Play("", -1, false);
	}

	private CommonTabData? GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		HandBookQuestTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.Name));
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

	protected void RefreshLoopScrollView()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (TypeList == null)
		{
			TypeList = HandBookConfig.Instance.GetPlotTypeConfigList();
		}
		List<PlotType> list = new List<PlotType>();
		HandBookQuestTab val = TabDataList[CurSelectTabIndex];
		int type = val.Type;
		foreach (PlotType type2 in TypeList)
		{
			PlotType current = type2;
			if (current.Type != type)
			{
				continue;
			}
			IReadOnlyList<PhotographHandBook> plotHandBookConfigByType = HandBookConfig.Instance.GetPlotHandBookConfigByType(current.Id);
			if (plotHandBookConfigByType == null)
			{
				continue;
			}
			bool flag = true;
			foreach (PhotographHandBook item3 in plotHandBookConfigByType)
			{
				PhotographHandBook current2 = item3;
				flag = (HandBookModel.Instance.GetHandBookInfo((EHandBookTabType)current.Type, current2.Id) == null) & flag;
			}
			if (!flag)
			{
				list.Add(current);
			}
		}
		list.Sort(SortIndex);
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		if (GenericScroll == null)
		{
			Func<HandBookQuestItem> gridProxyCreateFunction = InitHandBookQuestItem;
			AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
			GenericScroll = new GenericScrollViewNew<HandBookQuestItem, PlotType>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		}
		if (list.Count <= 0)
		{
			GenericScroll.SetActive(bActive: false);
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			return;
		}
		GenericScroll.SetActive(bActive: true);
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		GenericScroll.RefreshByData(list, () =>
		{
			UUIItem val2 = GenericScroll?.GetItemByIndex(0);
			if (val2 != null)
			{
				GenericScroll?.ScrollTo(val2);
			}
		});
	}

	private HandBookQuestItem InitHandBookQuestItem()
	{
		HandBookQuestItem handBookQuestItem = new HandBookQuestItem();
		HandBookItemList.Add(handBookQuestItem);
		return handBookQuestItem;
	}

	private int SortIndex(PlotType a, PlotType b)
	{
		return a.Id - b.Id;
	}

	private void OnClickCloseButton()
	{
		CloseMe();
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Quest);
		LguiUtil.Instance.SetLocalText(GetText(2), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			collectProgress[0],
			collectProgress[1]
		}));
	}

	protected void OnHandBookRead(EHandBookTabType type, int id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		HandBookQuestTab val = TabDataList[CurSelectTabIndex];
		if (type != (EHandBookTabType)val.Type)
		{
			return;
		}
		int count = HandBookItemList.Count;
		for (int i = 0; i < count; i++)
		{
			List<HandBookQuestChildItem> childItemList = HandBookItemList[i].GetChildItemList();
			int count2 = childItemList.Count;
			for (int j = 0; j < count2; j++)
			{
				HandBookQuestChildItem handBookQuestChildItem = childItemList[j];
				HandBookCommonItemData? data = handBookQuestChildItem.GetData();
				if (data != null && data.ConfigId == id)
				{
					handBookQuestChildItem.SetNewState(isNew: false);
					return;
				}
			}
		}
	}

	protected void OnPhotoSelect(int configId)
	{
		foreach (HandBookQuestItem handBookItem in HandBookItemList)
		{
			foreach (HandBookQuestChildItem childItem in handBookItem.GetChildItemList())
			{
				childItem.GetTog().SetToggleStateForce((EToggleState)0, false, true, false);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		RoleRootUiCameraHandleData = null;
		GenericScroll = null;
		TypeList = null;
		HandBookItemList = new List<HandBookQuestItem>();
		RemoveEvent();
	}

	private void InitTabData()
	{
		TabDataList = HandBookConfig.Instance.GetQuestTabList();
	}
}
