using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleArrowCollectionSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int CollectionSelectList = 1;

		public const int CollectionItem = 2;

		public const int RefreshItem = 3;

		public const int SelectItem = 4;

		public const int CollectionBagList = 5;

		public const int CollectionEmpty = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCollectionSelectPanel_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowCollectionSelectView _003C_003E4__this;

		private MotorcycleArrowCollectionItem _003CcollectionItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowCollectionSelectView motorcycleArrowCollectionSelectView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					_003CcollectionItem_003E5__2 = new MotorcycleArrowCollectionItem();
					UUIItem val = LguiUtil.Instance.CopyItem(motorcycleArrowCollectionSelectView.CollectionItem, (USceneComponent?)(object)motorcycleArrowCollectionSelectView.CollectionListParent);
					motorcycleArrowCollectionSelectView.CollectionItemList.Add(_003CcollectionItem_003E5__2);
					UniTask val2 = _003CcollectionItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCollectionSelectPanel_003Ed__19>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				_003CcollectionItem_003E5__2.OnSelectCallback = motorcycleArrowCollectionSelectView.OnSelectCollection;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcollectionItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcollectionItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowCollectionSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowCollectionSelectView CS_0024_003C_003E8__locals36 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0166;
					}
					CS_0024_003C_003E8__locals36.ViewModel = (MotorcycleArrowCollectionSelectViewModel)CS_0024_003C_003E8__locals36.OpenParam;
					val2 = ((UiPanelBase)CS_0024_003C_003E8__locals36).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				CS_0024_003C_003E8__locals36.PopupCaption = new PopupCaptionItem(CS_0024_003C_003E8__locals36.GetItem(0));
				CS_0024_003C_003E8__locals36.PopupCaption.SetCloseCallBack(CS_0024_003C_003E8__locals36.OnBtnClose);
				CS_0024_003C_003E8__locals36.PopupCaption.SetHelpBtnActive(state: false);
				CS_0024_003C_003E8__locals36.CollectionListParent = CS_0024_003C_003E8__locals36.GetItem(1);
				CS_0024_003C_003E8__locals36.CollectionItem = CS_0024_003C_003E8__locals36.GetItem(2);
				List<UniTask> list = new List<UniTask>();
				for (int i = 0; i < CS_0024_003C_003E8__locals36.ViewModel.CollectionList.Count; i++)
				{
					list.Add(CS_0024_003C_003E8__locals36.CreateCollectionSelectPanel());
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0166;
				IL_0166:
				val.GetResult();
				CS_0024_003C_003E8__locals36.CollectionItem.SetUIActive(false);
				UUIItem item = CS_0024_003C_003E8__locals36.GetItem(3);
				CS_0024_003C_003E8__locals36.RefreshButton = new ButtonItem(item);
				CS_0024_003C_003E8__locals36.RefreshButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals36.OnClickRefreshBuff();
				});
				if (CS_0024_003C_003E8__locals36.ViewModel.CollectionList.Count == 1 || CS_0024_003C_003E8__locals36.ViewModel.MaxRefreshCount <= 0)
				{
					CS_0024_003C_003E8__locals36.RefreshButton.SetActive(visibility: false);
				}
				UUIItem item2 = CS_0024_003C_003E8__locals36.GetItem(4);
				CS_0024_003C_003E8__locals36.ConfirmButton = new ButtonItem(item2);
				CS_0024_003C_003E8__locals36.ConfirmButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals36.OnClickBtnSure();
				});
				CS_0024_003C_003E8__locals36.CollectionEmpty = CS_0024_003C_003E8__locals36.GetItem(6);
				CS_0024_003C_003E8__locals36.UpdateCollectionEmptyState();
				CS_0024_003C_003E8__locals36.ItemMultiTemplateScrollView = new MultiTemplateScrollView(CS_0024_003C_003E8__locals36.GetMultiTemplateScrollViewComponent(5));
				CS_0024_003C_003E8__locals36.InitScrollViewData();
				MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(CS_0024_003C_003E8__locals36.ScrollDataList)
				{
					ScrollToGridIndex = 0
				};
				CS_0024_003C_003E8__locals36.ItemMultiTemplateScrollView.RefreshByData(context);
				CS_0024_003C_003E8__locals36.SequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals36.RootItem);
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
	private struct _003CRequestUpdateCollectionListAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowCollectionSelectView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowCollectionSelectView motorcycleArrowCollectionSelectView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = motorcycleArrowCollectionSelectView.ViewModel.RequestUpdateCollectionList().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestUpdateCollectionListAsync_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					motorcycleArrowCollectionSelectView.ViewModel.RemainRefreshCount = motorcycleArrowCollectionSelectView.ViewModel.RemainRefreshCount - 1;
					motorcycleArrowCollectionSelectView.UpdateData(bRefresh: true);
					UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSureBuffSelect_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleArrowCollectionSelectView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleArrowCollectionSelectView motorcycleArrowCollectionSelectView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = motorcycleArrowCollectionSelectView.ViewModel.RequestCollectionSelect().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSureBuffSelect_003Ed__24>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				motorcycleArrowCollectionSelectView.CloseMeWithCallBack();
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

	public MotorcycleArrowCollectionSelectViewModel ViewModel;

	public PopupCaptionItem PopupCaption;

	public UUIItem CollectionListParent;

	public List<MotorcycleArrowCollectionItem> CollectionItemList = new List<MotorcycleArrowCollectionItem>();

	public UUIItem CollectionItem;

	public ButtonItem RefreshButton;

	public ButtonItem ConfirmButton;

	private MultiTemplateScrollView? ItemMultiTemplateScrollView;

	public UUIItem CollectionEmpty;

	private LevelSequencePlayer? SequencePlayer;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIMultiTemplateScrollViewComponent)),
			(6, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SequencePlayer.PlaySequencePurely("Start");
		UpdateData(bRefresh: false);
	}

	protected override void OnAfterDestroy()
	{
		ViewModel.OnViewClose();
	}

	private void InitScrollViewData()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		List<int> sortedMotorFightItemTypeList = ViewModel.GetSortedMotorFightItemTypeList();
		for (int i = 0; i < sortedMotorFightItemTypeList.Count; i++)
		{
			int num = sortedMotorFightItemTypeList[i];
			CollectionTypeItemData collectionTypeItemData = new CollectionTypeItemData();
			collectionTypeItemData.Data = MotorcycleArrowConfig.Instance.GetCollectionTypeConfigById(num).Value;
			ScrollDataList.Add(collectionTypeItemData);
			List<MotorcycleArrowCollectionItemData> motorFightItemDataListByType = ViewModel.GetMotorFightItemDataListByType(num);
			if (motorFightItemDataListByType != null)
			{
				for (int j = 0; j < motorFightItemDataListByType.Count; j++)
				{
					MotorcycleArrowCollectionItemData data = motorFightItemDataListByType[j];
					CollectionGridItemData collectionGridItemData = new CollectionGridItemData();
					collectionGridItemData.Data = data;
					collectionGridItemData.OnClickCb = OnItemClick;
					ScrollDataList.Add(collectionGridItemData);
				}
			}
		}
	}

	public void OnBtnClose()
	{
		if (ViewModel.CollectionList.Count <= 0)
		{
			CloseMeWithCallBack();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateCollectionSelectPanel_003Ed__19))]
	private UniTask CreateCollectionSelectPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCollectionSelectPanel_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCollectionSelectPanel_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnItemClick(MotorcycleArrowCollectionItemData data, CollectionGridItem item)
	{
		item.SetToggleState(state: false);
		UiManager.Instance.OpenView(EUiViewName.MotorcycleArrowCollectionTipsView, data);
	}

	public void OnClickRefreshBuff()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RequestUpdateCollectionListAsync());
	}

	[AsyncStateMachine(typeof(_003CRequestUpdateCollectionListAsync_003Ed__22))]
	private UniTask RequestUpdateCollectionListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestUpdateCollectionListAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestUpdateCollectionListAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnClickBtnSure()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel.CollectionList.Count <= 0)
		{
			CloseMeWithCallBack();
		}
		else
		{
			UniTaskExtensions.Forget(SureBuffSelect());
		}
	}

	[AsyncStateMachine(typeof(_003CSureBuffSelect_003Ed__24))]
	public UniTask SureBuffSelect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSureBuffSelect_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSureBuffSelect_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateData(bool bRefresh)
	{
		List<MotorcycleArrowCollectionItemData> collectionList = ViewModel.CollectionList;
		ViewModel.SetSelectCollectionItem(null);
		for (int i = 0; i < CollectionItemList.Count; i++)
		{
			MotorcycleArrowCollectionItem motorcycleArrowCollectionItem = CollectionItemList[i];
			MotorcycleArrowCollectionItemData motorcycleArrowCollectionItemData = ((i < collectionList.Count) ? collectionList[i] : null);
			motorcycleArrowCollectionItem.SetActive(motorcycleArrowCollectionItemData != null);
			if (motorcycleArrowCollectionItemData != null)
			{
				motorcycleArrowCollectionItem.UpdateData(motorcycleArrowCollectionItemData, bRefresh);
				motorcycleArrowCollectionItem.SetSelect(select: false);
			}
		}
		UpdateSureBtnEnable();
		UpdateRefreshBtn();
	}

	public void UpdateSureBtnEnable()
	{
		bool enableClick = ViewModel.CurSelectCollectionItem != null || ViewModel.CollectionList.Count <= 0;
		ConfirmButton?.SetEnableClick(enableClick);
	}

	public void UpdateRefreshBtn()
	{
		bool enableClick = ViewModel.RemainRefreshCount > 0;
		RefreshButton?.SetLocalTextNew("PrefabTextItem_1210882995_Text", ViewModel.RemainRefreshCount, ViewModel.MaxRefreshCount);
		RefreshButton?.SetEnableClick(enableClick);
	}

	public void UpdateCollectionPanelSelectState()
	{
		MotorcycleArrowCollectionItemData curSelectCollectionItem = ViewModel.CurSelectCollectionItem;
		for (int i = 0; i < CollectionItemList.Count; i++)
		{
			MotorcycleArrowCollectionItem motorcycleArrowCollectionItem = CollectionItemList[i];
			motorcycleArrowCollectionItem.SetSelect(curSelectCollectionItem == motorcycleArrowCollectionItem.CollectionData);
		}
	}

	public void OnSelectCollection(MotorcycleArrowCollectionItemData data)
	{
		ViewModel.SetSelectCollectionItem(data);
		UpdateCollectionPanelSelectState();
		UpdateSureBtnEnable();
	}

	public void UpdateCollectionEmptyState()
	{
		CollectionEmpty.SetUIActive(ViewModel.IsMotorFightItemEmpty());
	}

	public void CloseMeWithCallBack()
	{
		CloseMe((bool success) =>
		{
			if (success)
			{
				ViewModel.OnViewClose();
			}
		});
	}
}
