using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class TouchUiEditProxy
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TouchUiEditProxy _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TouchUiEditProxy touchUiEditProxy = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<string> list = new List<string>();
					string[] resIdList = touchUiEditProxy.DataFacade.GetResIdList();
					foreach (string item in resIdList)
					{
						list.Add(item);
					}
					UniTask val = touchUiEditProxy.Container.LoadPanel(touchUiEditProxy.View.GetAttachRoot(), list.ToArray(), touchUiEditProxy.DataFacade.GetGroupConfig().Value);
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

	private ITouchUiEditView? View;

	private readonly Dictionary<int, ITouchUiEditItem> EditableItemMap = new Dictionary<int, ITouchUiEditItem>();

	private readonly List<ITouchUiEditItem> AllItemList = new List<ITouchUiEditItem>();

	private int OffsetDeltaX;

	private int OffsetDeltaY;

	private readonly ITouchUiEditContainer Container;

	private readonly ITouchUiEditDataFacade DataFacade;

	private readonly Func<UUIItem, ITouchUiEditData?, ITouchUiEditItem> ItemCreator;

	private ITouchUiEditItem? CurrentSelectedItem => TouchUiEditViewModel.GetCurrentSelectedItem();

	public TouchUiEditProxy(ITouchUiEditContainer container, ITouchUiEditDataFacade dataFacade, Func<UUIItem, ITouchUiEditData?, ITouchUiEditItem> itemCreator)
	{
		Container = container;
		DataFacade = dataFacade;
		ItemCreator = itemCreator;
	}

	public void SetView(ITouchUiEditView view)
	{
		View = view;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	public UniTask OnBeforeStartAsync()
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

	public void OnStart()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		TouchUiEditViewModel.SetRootItem(Container.GetRootItem());
		string[] resIdList = DataFacade.GetResIdList();
		HashSet<UUIItem> hashSet = new HashSet<UUIItem>();
		Nullable groupConfig = DataFacade.GetGroupConfig();
		int num;
		if (!groupConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			CommonTouchUiEditGroup valueOrDefault = groupConfig.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		int num2 = num;
		string[] array = resIdList;
		foreach (string resId in array)
		{
			IReadOnlyList<CommonTouchUiEdit> configListByPanelResId = CommonTouchUiEditConfig.Instance.GetConfigListByPanelResId(resId);
			if (configListByPanelResId == null)
			{
				continue;
			}
			foreach (CommonTouchUiEdit item3 in configListByPanelResId)
			{
				CommonTouchUiEdit current = item3;
				if (current.EditGroup != num2)
				{
					continue;
				}
				int itemIndex = current.ItemIndex;
				int subPanelIndex = current.SubPanelIndex;
				UUIItem item = Container.GetItem(resId, itemIndex, subPanelIndex);
				if (item != null)
				{
					hashSet.Add(item);
					ITouchUiEditData data = DataFacade.GetData(resId, itemIndex);
					ITouchUiEditItem touchUiEditItem = ItemCreator(item, data);
					touchUiEditItem.SetData(data);
					int storageId = DataFacade.GetStorageId(resId, itemIndex);
					if (storageId != 0)
					{
						EditableItemMap[storageId] = touchUiEditItem;
					}
					AllItemList.Add(touchUiEditItem);
					ITouchUiEditData? data2 = touchUiEditItem.Data;
					if (data2 != null && data2.DefaultSelect)
					{
						TouchUiEditViewModel.SetCurrentSelectedItem(touchUiEditItem);
					}
				}
			}
			UUIItem[] registryItemList = Container.GetRegistryItemList(resId);
			foreach (UUIItem val in registryItemList)
			{
				if (!hashSet.Contains(val))
				{
					ITouchUiEditItem item2 = ItemCreator(val, null);
					AllItemList.Add(item2);
				}
			}
		}
		BindTouchEvents();
	}

	public void OnBeforeDestroy()
	{
		UnBindTouchEvents();
		TouchUiEditViewModel.SetCurrentSelectedItem(null);
		foreach (ITouchUiEditItem allItem in AllItemList)
		{
			allItem.OnViewDestroy();
		}
		EditableItemMap.Clear();
		AllItemList.Clear();
		Container.OnViewDestroy();
	}

	public void OnTick(float deltaTime)
	{
		if (View != null && CurrentSelectedItem != null && (OffsetDeltaX != 0 || OffsetDeltaY != 0))
		{
			CurrentSelectedItem.SetOffset(CurrentSelectedItem.Data.OffsetX + (float)OffsetDeltaX, CurrentSelectedItem.Data.OffsetY + (float)OffsetDeltaY);
		}
	}

	public void SetOffsetDeltaX(int offset)
	{
		OffsetDeltaX = offset;
	}

	public void SetOffsetDeltaY(int offset)
	{
		OffsetDeltaY = offset;
	}

	public void SetScale(float scale)
	{
		CurrentSelectedItem?.SetScale(scale);
	}

	public void SetAlpha(float alpha)
	{
		CurrentSelectedItem?.SetAlpha(alpha);
	}

	public void SetHierarchyIndex(int index)
	{
		CurrentSelectedItem?.SetHierarchyIndex(index);
	}

	public void Save(bool checkOverlap = true)
	{
		if (checkOverlap && CheckOverLap())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CheckOverlap);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				SaveImp();
				(View as UiViewBase)?.CloseMe();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			SaveImp();
			(View as UiViewBase)?.CloseMe();
		}
	}

	public void Reset()
	{
		foreach (ITouchUiEditItem value2 in EditableItemMap.Values)
		{
			(string, int)? resPair = DataFacade.GetResPair(value2.Data.StorageId);
			if (resPair.HasValue)
			{
				(string, int) value = resPair.Value;
				string item = value.Item1;
				int item2 = value.Item2;
				ITouchUiEditData defaultData = DataFacade.GetDefaultData(item, item2);
				if (defaultData != null)
				{
					value2.SetScale(defaultData.Scale);
					value2.SetOffset(defaultData.OffsetX, defaultData.OffsetY);
					value2.SetAlpha(defaultData.Alpha);
					value2.SetHierarchyIndex(defaultData.HierarchyIndex);
				}
			}
		}
	}

	public void ResetEditData()
	{
		DataFacade.ResetEditData();
	}

	public bool IsEdited()
	{
		foreach (ITouchUiEditItem value in EditableItemMap.Values)
		{
			if (value.IsEdited())
			{
				return true;
			}
		}
		return false;
	}

	private void SaveImp()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		List<ITouchUiEditData> list = new List<ITouchUiEditData>();
		foreach (ITouchUiEditItem value in EditableItemMap.Values)
		{
			list.Add(value.Data);
		}
		DataFacade.SaveData(list.ToArray());
		Nullable groupConfig = DataFacade.GetGroupConfig();
		int num;
		if (!groupConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			CommonTouchUiEditGroup valueOrDefault = groupConfig.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		int num2 = num;
		if (num2 == 0)
		{
			Log.Instance.Error((ELogModule)285, (ELogAuthor)96, "保存改键数据出错，分组Id无效", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnTouchUiEditSave, (ECommonTouchUiEditGroup)num2);
		}
	}

	private bool CheckOverLap()
	{
		for (int i = 0; i < AllItemList.Count; i++)
		{
			ITouchUiEditItem touchUiEditItem = AllItemList[i];
			ITouchUiEditData? data = touchUiEditItem.Data;
			if (data == null || !data.ShouldCheckOverlap || !touchUiEditItem.RootItem.IsUIActiveInHierarchy() || !touchUiEditItem.RootItem.IsRaycastTarget())
			{
				continue;
			}
			for (int j = i + 1; j < AllItemList.Count; j++)
			{
				ITouchUiEditItem touchUiEditItem2 = AllItemList[j];
				if (touchUiEditItem.RootItem.GetOverlapWith(touchUiEditItem2.RootItem))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void BindTouchEvents()
	{
		InputDistributeController.Instance.BindTouches(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, OnTouch);
	}

	private void UnBindTouchEvents()
	{
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }), OnTouch);
	}

	private void OnTouchTrigger(bool bPress, int touchId)
	{
		TouchFingerData touchFingerData = TouchFingerManager.Instance.GetTouchFingerData((EFingerIndex)touchId);
		if (touchFingerData != null)
		{
			if (bPress)
			{
				TouchUiEditViewModel.AddTouchFingerData(touchFingerData);
			}
			else
			{
				TouchUiEditViewModel.RemoveTouchFingerData(touchFingerData);
			}
		}
	}

	private void OnTouchMove(int touchId)
	{
		if (CurrentSelectedItem != null && TouchUiEditViewModel.GetTouchFingerDataCount() >= 2)
		{
			TouchFingerData touchFingerData = TouchUiEditViewModel.GetTouchFingerData(0);
			TouchFingerData? touchFingerData2 = TouchUiEditViewModel.GetTouchFingerData(1);
			EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
			EFingerIndex fingerIndex2 = touchFingerData2.GetFingerIndex();
			float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(fingerIndex, fingerIndex2);
			float num = MathUtils.Instance.RangeClamp(fingerExpandCloseValue, (float)DataFacade.MinTouchMoveDifference, (float)DataFacade.MaxTouchMoveDifference, DataFacade.MinTouchMoveValue, DataFacade.MaxTouchMoveValue);
			float num2 = CurrentSelectedItem.Data.Scale + num * DataFacade.ControlScaleRate;
			UUISliderComponent scaleSlider = View.GetScaleSlider();
			float scale = num2;
			if (scaleSlider != null)
			{
				float minValue = scaleSlider.MinValue;
				float maxValue = scaleSlider.MaxValue;
				scale = MathUtils.Instance.Clamp(num2, minValue, maxValue);
			}
			CurrentSelectedItem.SetScale(scale);
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		InputDistributeDefine.ETouchType touchType = touchData.TouchType;
		int touchId = int.Parse(touchIdName);
		switch (touchType)
		{
		case InputDistributeDefine.ETouchType.TouchBegin:
			OnTouchTrigger(bPress: true, touchId);
			break;
		case InputDistributeDefine.ETouchType.TouchEnd:
			OnTouchTrigger(bPress: false, touchId);
			break;
		case InputDistributeDefine.ETouchType.TouchMove:
			OnTouchMove(touchId);
			break;
		}
	}
}
