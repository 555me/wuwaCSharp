using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUiSet.View;

public class BattleUiSetView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EChildType
	{
		BattleViewItem,
		AlphaSlider,
		SizeSlider,
		DownButton,
		UpButton,
		RightButton,
		LeftButton,
		ResetButton,
		SaveButton,
		CloseButton,
		DraggableComponent,
		SettingItem,
		SelectedItem
	}

	private enum EDirection
	{
		None,
		Up,
		Down,
		Left,
		Right
	}

	private EditMobileBattleView? EditMobileBattleView;

	public EditMobileBattleViewPanelItem? SelectedPanelItem;

	private readonly HashSet<EditMobileBattleViewPanelItem> SelectedPanelItemSet = new HashSet<EditMobileBattleViewPanelItem>();

	private EDirection Direction;

	private Nullable LocalOffsetVector;

	private FVector ResultLocation;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISliderComponent));
		num2++;
		span[num2] = (2, typeof(UUISliderComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickedResetButton));
		num++;
		span2[num] = (8, new Action(OnClickedSaveButton));
		num++;
		span2[num] = (9, new Action(OnClickedCloseButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		SelectedPanelItem = null;
		SelectedPanelItemSet.Clear();
		EditMobileBattleView?.Destroy();
		EditMobileBattleView = null;
	}

	protected override void OnAddEventListener()
	{
		GetSlider(2).OnValueChangeCb.Bind((Action<float>)OnSizeSliderValueChanged);
		GetSlider(1).OnValueChangeCb.Bind((Action<float>)OnAlphaSliderValueChanged);
		UUIButtonComponent? button = GetButton(3);
		button.OnPointDownCallBack.Bind((Action)OnPressDownButton);
		button.OnPointCancelCallBack.Bind((Action)OnReleaseDownButton);
		button.OnPointUpCallBack.Bind((Action)OnReleaseDownButton);
		UUIButtonComponent? button2 = GetButton(4);
		button2.OnPointDownCallBack.Bind((Action)OnPressUpButton);
		button2.OnPointCancelCallBack.Bind((Action)OnReleaseUpButton);
		button2.OnPointUpCallBack.Bind((Action)OnReleaseUpButton);
		UUIButtonComponent? button3 = GetButton(6);
		button3.OnPointDownCallBack.Bind((Action)OnPressLeftButton);
		button3.OnPointCancelCallBack.Bind((Action)OnReleaseLeftButton);
		button3.OnPointUpCallBack.Bind((Action)OnReleaseLeftButton);
		UUIButtonComponent? button4 = GetButton(5);
		button4.OnPointDownCallBack.Bind((Action)OnPressRightButton);
		button4.OnPointCancelCallBack.Bind((Action)OnReleaseRightButton);
		button4.OnPointUpCallBack.Bind((Action)OnReleaseRightButton);
		UUIDraggableComponent? draggable = GetDraggable(10);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		InputDistributeController.Instance.BindTouches(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, OnTouch);
		EventSystem.Instance.Add(EEventName.OnSelectedEditPanelItem, (Delegate)new Action<BattleUiSetPanelItemData>(OnSelectedEditPanelItem));
	}

	protected override void OnRemoveEventListener()
	{
		((FScriptDelegate)GetSlider(2).OnValueChangeCb).Unbind();
		((FScriptDelegate)GetSlider(1).OnValueChangeCb).Unbind();
		UUIButtonComponent? button = GetButton(3);
		((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button.OnPointUpCallBack).Unbind();
		UUIButtonComponent? button2 = GetButton(4);
		((FScriptDelegate)button2.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button2.OnPointUpCallBack).Unbind();
		UUIButtonComponent? button3 = GetButton(6);
		((FScriptDelegate)button3.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button3.OnPointUpCallBack).Unbind();
		UUIButtonComponent? button4 = GetButton(5);
		((FScriptDelegate)button4.OnPointDownCallBack).Unbind();
		((FScriptDelegate)button4.OnPointUpCallBack).Unbind();
		UUIDraggableComponent? draggable = GetDraggable(10);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }), OnTouch);
		EventSystem.Instance.Remove(EEventName.OnSelectedEditPanelItem, (Delegate)new Action<BattleUiSetPanelItemData>(OnSelectedEditPanelItem));
	}

	public void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		InputDistributeDefine.ETouchType touchType = touchData.TouchType;
		int touchId = int.Parse(touchIdName);
		switch (touchType)
		{
		case InputDistributeDefine.ETouchType.TouchBegin:
			TouchTrigger(bTouchPress: true, touchId);
			break;
		case InputDistributeDefine.ETouchType.TouchEnd:
			TouchTrigger(bTouchPress: false, touchId);
			break;
		case InputDistributeDefine.ETouchType.TouchMove:
			TouchMoved(touchId);
			break;
		}
	}

	private void TouchTrigger(bool bTouchPress, int touchId)
	{
		TouchFingerData touchFingerData = TouchFingerManager.Instance.GetTouchFingerData((EFingerIndex)touchId);
		if (touchFingerData != null)
		{
			if (bTouchPress)
			{
				BattleUiSetModel.Instance.AddTouchFingerData(touchFingerData);
			}
			else
			{
				BattleUiSetModel.Instance.RemoveTouchFingerData(touchFingerData);
			}
		}
	}

	private void TouchMoved(int touchId)
	{
		BattleUiSetModel instance = BattleUiSetModel.Instance;
		BattleUiSetPanelItemData selectedPanelItemData = instance.SelectedPanelItemData;
		if (selectedPanelItemData != null && instance.GetTouchFingerDataCount() >= 2)
		{
			TouchFingerData touchFingerData = instance.GetTouchFingerData(EFingerIndex.One);
			TouchFingerData? touchFingerData2 = instance.GetTouchFingerData(EFingerIndex.Two);
			EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
			EFingerIndex fingerIndex2 = touchFingerData2.GetFingerIndex();
			float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(fingerIndex, fingerIndex2);
			float num = MathUtils.Instance.RangeClamp(fingerExpandCloseValue, instance.MinTouchMoveDifference, instance.MaxTouchMoveDifference, instance.MinTouchMoveValue, instance.MaxTouchMoveValue);
			float num2 = selectedPanelItemData.EditSize + num * instance.ControlScaleRate;
			UUISliderComponent? slider = GetSlider(2);
			float minValue = slider.MinValue;
			float maxValue = slider.MaxValue;
			float num3 = MathCommon.Clamp(num2, minValue, maxValue);
			RefreshSelectedPanelItemScale(num3);
			slider.SetValue(num3, true);
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		base.OnTick(delta);
		if (Direction == EDirection.None)
		{
			return;
		}
		BattleUiSetPanelItemData selectedPanelItemData = BattleUiSetModel.Instance.SelectedPanelItemData;
		if (selectedPanelItemData == null || !selectedPanelItemData.CanEdit)
		{
			return;
		}
		EditMobileBattleViewPanelItem panelItem = EditMobileBattleView.GetPanelItem(selectedPanelItemData);
		if (panelItem != null)
		{
			FVectorDouble relativeLocation = panelItem.GetRelativeLocation();
			switch (Direction)
			{
			case EDirection.Up:
				relativeLocation.Y++;
				panelItem.SetRelativeLocation(in relativeLocation);
				break;
			case EDirection.Down:
				relativeLocation.Y--;
				panelItem.SetRelativeLocation(in relativeLocation);
				break;
			case EDirection.Left:
				relativeLocation.X--;
				panelItem.SetRelativeLocation(in relativeLocation);
				break;
			case EDirection.Right:
				relativeLocation.X++;
				panelItem.SetRelativeLocation(in relativeLocation);
				break;
			}
		}
	}

	private void OnPressDownButton()
	{
		Direction = EDirection.Down;
	}

	private void OnReleaseDownButton()
	{
		Direction = EDirection.None;
	}

	private void OnPressUpButton()
	{
		Direction = EDirection.Up;
	}

	private void OnReleaseUpButton()
	{
		Direction = EDirection.None;
	}

	private void OnPressLeftButton()
	{
		Direction = EDirection.Left;
	}

	private void OnReleaseLeftButton()
	{
		Direction = EDirection.None;
	}

	private void OnPressRightButton()
	{
		Direction = EDirection.Right;
	}

	private void OnReleaseRightButton()
	{
		Direction = EDirection.None;
	}

	public void ClampBound(ref FVector relativeLocation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(11);
		float num = (float)((UActorComponent)item).GetOwner().D_GetActorScale3D().X;
		FVector2D pivot = item.GetPivot();
		float y = pivot.Y;
		float x = pivot.X;
		AActor owner = ((UActorComponent)RootItem.GetRenderCanvas()).GetOwner();
		UUIItem uIItem = ((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem();
		float width = uIItem.Width;
		float height = uIItem.Height;
		float num2 = width * 0.5f;
		float num3 = height * 0.5f;
		float num4 = item.Width * num;
		float num5 = item.Height * num;
		relativeLocation.X = MathCommon.Clamp(relativeLocation.X, 0f - num2 + num4 * x, num2 - num4 * (1f - x));
		relativeLocation.Y = MathCommon.Clamp(relativeLocation.Y, 0f - num3 + num5 * y, num3 - num5 * (1f - y));
	}

	public void SetRelativeLocation(FVector relativeLocation)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(11);
		ClampBound(ref relativeLocation);
		item.SetUIRelativeLocation(relativeLocation);
	}

	private void OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		AActor owner = ((UActorComponent)eventData.dragComponent).GetOwner();
		string displayName = ((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().GetDisplayName();
		UUIItem item = GetItem(11);
		if (displayName != item.GetDisplayName())
		{
			return;
		}
		if (LocalOffsetVector.HasValue)
		{
			AActor owner2 = ((UActorComponent)eventData.dragComponent).GetOwner();
			FVectorDouble val = ((owner2 is AUIBaseActor) ? owner2 : null).D_GetActorScale3D();
			float num = localPointInPlane.X - LocalOffsetVector.Value.X;
			float num2 = localPointInPlane.Y - LocalOffsetVector.Value.Y;
			if (num == 0f || num2 == 0f)
			{
				return;
			}
			ResultLocation.X += num * (float)val.X;
			ResultLocation.Y += num2 * (float)val.Y;
			SetRelativeLocation(ResultLocation);
		}
		LocalOffsetVector = localPointInPlane;
	}

	private void OnDragBegin(ULGUIPointerEventData? ulguiPointerEventData)
	{
		LocalOffsetVector = null;
	}

	private void OnDragEnded(ULGUIPointerEventData? ulguiPointerEventData)
	{
		LocalOffsetVector = null;
	}

	private void OnSelectedEditPanelItem(BattleUiSetPanelItemData panelItemData)
	{
		SelectedPanelItem?.SetSelected(bSelected: false);
		EditMobileBattleViewPanel panel = EditMobileBattleView.GetPanel(panelItemData.PanelIndex);
		EditMobileBattleViewPanelItem editMobileBattleViewPanelItem = (SelectedPanelItem = panel?.GetPanelItem(panelItemData.PanelItemIndex));
		if (editMobileBattleViewPanelItem != null)
		{
			editMobileBattleViewPanelItem.SetSelected(bSelected: true);
			RefreshSetting(panelItemData);
			SetSelectedPanelItem(editMobileBattleViewPanelItem);
			SelectedPanelItemSet.Add(editMobileBattleViewPanelItem);
			if (panel == null || panel.PanelData?.IsOnlyPanelEdit != true)
			{
				editMobileBattleViewPanelItem.ApplyTopIndex();
			}
		}
		EditMobileBattleView.RefreshHierarchyIndex();
	}

	private void SetSelectedPanelItem(EditMobileBattleViewPanelItem panelItem)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem rootItem = panelItem.GetRootItem();
		UUIItem? item = GetItem(12);
		((UActorComponent)item).GetOwner().K2_AttachToActor(((UActorComponent)rootItem).GetOwner(), FName.op_Implicit((string)null), (EAttachmentRule)2, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
		item.SetAnchorAlign((UIAnchorHorizontalAlign)4, (UIAnchorVerticalAlign)4);
		item.SetStretchLeft(0f);
		item.SetStretchRight(0f);
		item.SetStretchTop(0f);
		item.SetStretchBottom(0f);
		item.SetUIActive(true);
	}

	private void OnSizeSliderValueChanged(float value)
	{
		RefreshSelectedPanelItemScale(value);
	}

	private void RefreshSelectedPanelItemScale(float value)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		BattleUiSetPanelItemData selectedPanelItemData = BattleUiSetModel.Instance.SelectedPanelItemData;
		if (SelectedPanelItem != null && selectedPanelItemData != null && selectedPanelItemData.CanEdit)
		{
			selectedPanelItemData.EditSize = value;
			SelectedPanelItem.GetRootItem().SetUIItemScale(new FVector(value));
			SelectedPanelItem.RefreshRelativeLocation();
		}
	}

	private void OnAlphaSliderValueChanged(float value)
	{
		BattleUiSetPanelItemData selectedPanelItemData = BattleUiSetModel.Instance.SelectedPanelItemData;
		if (SelectedPanelItem != null && selectedPanelItemData != null && selectedPanelItemData.CanEdit)
		{
			selectedPanelItemData.EditAlpha = value;
			SelectedPanelItem.GetRootItem().SetUIItemAlpha(value);
		}
	}

	protected override void OnStart()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ResultLocation = ((USceneComponent)GetItem(11)).RelativeLocation;
		InitializeSettingSliders();
		EditMobileBattleView = new EditMobileBattleView(GetItem(0));
	}

	private void InitializeSettingSliders()
	{
		foreach (BattleUiSetPanelItemData value in BattleUiSetModel.Instance.GetPanelItemDataMap().Values)
		{
			if (value.IsDefaultSelected)
			{
				RefreshSetting(value);
				break;
			}
		}
	}

	private void OnClickedResetButton()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ButtonReset);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			EditMobileBattleView.ResetAllPanelItem();
			BattleUiSetModel instance = BattleUiSetModel.Instance;
			ResetSetting(instance.SelectedPanelItemData);
			instance.ResetSettings();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickedSaveButton()
	{
		foreach (EditMobileBattleViewPanelItem item in SelectedPanelItemSet)
		{
			BattleUiSetPanelItemData panelItemData = item.PanelItemData;
			if (panelItemData != null && !panelItemData.IsCheckOverlap)
			{
				continue;
			}
			UUIItem rootItem = item.GetRootItem();
			if (EditMobileBattleView.IsAnyItemOverlap(rootItem))
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CheckOverlap);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					EditMobileBattleView.SavePanelItem();
					BattleUiSetModel.Instance.SaveSettings();
					UiManager.Instance.CloseView(EUiViewName.BattleUiSetView);
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				return;
			}
		}
		EditMobileBattleView.SavePanelItem();
		BattleUiSetModel.Instance.SaveSettings();
		UiManager.Instance.CloseView(EUiViewName.BattleUiSetView);
	}

	private void OnClickedCloseButton()
	{
		if (IsEdited())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ButtonNotSave);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				BattleUiSetModel.Instance.ReInitSettings();
				UiManager.Instance.CloseView(EUiViewName.BattleUiSetView);
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				BattleUiSetModel.Instance.SaveSettings();
				UiManager.Instance.CloseView(EUiViewName.BattleUiSetView);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			BattleUiSetModel.Instance.ReInitSettings();
			UiManager.Instance.CloseView(EUiViewName.BattleUiSetView);
		}
	}

	private bool IsEdited()
	{
		foreach (BattleUiSetPanelItemData value in BattleUiSetModel.Instance.GetPanelItemDataMap().Values)
		{
			if (value.IsEdited())
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshSetting(BattleUiSetPanelItemData panelItemData)
	{
		UUISliderComponent? slider = GetSlider(2);
		UUISliderComponent slider2 = GetSlider(1);
		slider.SetValue(panelItemData.EditSize, true);
		slider2.SetValue(panelItemData.EditAlpha, true);
	}

	private void ResetSetting(BattleUiSetPanelItemData? panelItemData)
	{
		if (panelItemData != null)
		{
			UUISliderComponent? slider = GetSlider(2);
			UUISliderComponent slider2 = GetSlider(1);
			slider.SetValue(panelItemData.SourceSize, true);
			slider2.SetValue(panelItemData.SourceAlpha, true);
		}
	}
}
