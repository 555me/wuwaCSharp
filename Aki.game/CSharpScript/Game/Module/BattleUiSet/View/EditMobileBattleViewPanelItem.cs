using System;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUiSet.View;

public class EditMobileBattleViewPanelItem : UiPanelBase
{
	public BattleUiSetPanelItemData? PanelItemData;

	private AUIBaseActor? BattleViewBaseActor;

	protected UUIItem? PanelItem;

	private FVectorDouble ResultLocation;

	private Nullable LocalOffsetVector;

	private UUIDraggableComponent? Draggable;

	private UUIButtonComponent? Button;

	private UUIExtendToggle? ExtendToggle;

	protected override void OnStart()
	{
		if (!(OpenParam is PanelItemParams panelItemParams))
		{
			throw new InvalidCastException();
		}
		Initialize(panelItemParams.PanelItemData, panelItemParams.PanelItem, panelItemParams.BattleViewBaseActor);
	}

	private void Initialize(BattleUiSetPanelItemData panelItemData, UUIItem panelItem, AUIBaseActor battleViewBaseActor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		PanelItemData = panelItemData;
		PanelItem = panelItem;
		BattleViewBaseActor = battleViewBaseActor;
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		Draggable = (UUIDraggableComponent?)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		UActorComponent componentByClass2 = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
		Button = (UUIButtonComponent?)(object)((componentByClass2 is UUIButtonComponent) ? componentByClass2 : null);
		UActorComponent componentByClass3 = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		ExtendToggle = (UUIExtendToggle?)(object)((componentByClass3 is UUIExtendToggle) ? componentByClass3 : null);
		AddEvents();
		if (PanelItemData != null)
		{
			Refresh();
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
		PanelItemData = null;
		Draggable = null;
		Button = null;
		ExtendToggle = null;
		BattleViewBaseActor = null;
		PanelItem = null;
	}

	private void AddEvents()
	{
		if (Draggable != null)
		{
			Draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
			Draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
			Draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnded);
		}
		if (Button != null)
		{
			Button.OnPointDownCallBack.Bind((Action)OnButtonPress);
			Button.OnPointUpCallBack.Bind((Action)OnButtonRelease);
		}
		if (ExtendToggle != null)
		{
			ExtendToggle.OnStateChange.Add((Action<EToggleState>)OnExtendToggleStateChanged);
			ExtendToggle.CanExecuteChange.Bind((Func<bool>)OnCheckCanExecuteChange);
		}
	}

	private void RemoveEvents()
	{
		if (Draggable != null)
		{
			((FScriptDelegate)Draggable.OnPointerDragCallBack).Unbind();
		}
		if (Button != null)
		{
			((FScriptDelegate)Button.OnPointDownCallBack).Unbind();
			((FScriptDelegate)Button.OnPointUpCallBack).Unbind();
		}
		if (ExtendToggle != null)
		{
			ExtendToggle.OnStateChange.Remove((Action<EToggleState>)OnExtendToggleStateChanged);
			((FScriptDelegate)ExtendToggle.CanExecuteChange).Unbind();
		}
	}

	private void OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (PanelItemData != null && LocalOffsetVector.HasValue && BattleUiSetModel.Instance.GetTouchFingerDataCount() < 2)
		{
			FVector localPointInPlane = eventData.GetLocalPointInPlane();
			AActor owner = ((UActorComponent)eventData.dragComponent).GetOwner();
			FVectorDouble val = ((owner is AUIBaseActor) ? owner : null).D_GetActorScale3D();
			double num = (double)(localPointInPlane.X - LocalOffsetVector.Value.X) * val.X;
			double num2 = (double)(localPointInPlane.Y - LocalOffsetVector.Value.Y) * val.Z;
			if (num != 0.0 || num2 != 0.0)
			{
				ref FVectorDouble resultLocation = ref ResultLocation;
				FVectorDouble val2 = new FVectorDouble(num, num2, 0.0);
				ResultLocation = (ref resultLocation) + (ref val2);
				SetRelativeLocation(in ResultLocation);
				LocalOffsetVector = localPointInPlane;
			}
		}
	}

	public void RefreshRelativeLocation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SetRelativeLocation(GetRelativeLocation());
	}

	public void SetRelativeLocation(in FVectorDouble relativeLocation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = (ResultLocation = ClampBound(relativeLocation));
		PanelItemData.EditOffsetX = RootItem.GetAnchorOffsetX();
		PanelItemData.EditOffsetY = RootItem.GetAnchorOffsetY();
		FHitResult val2 = null;
		((USceneComponent)RootItem).D_K2_SetRelativeLocation(val, false, ref val2, false);
	}

	public FVectorDouble GetRelativeLocation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ResultLocation;
	}

	public void OnSave()
	{
		if (PanelItemData != null)
		{
			PanelItemData.EditOffsetX = RootItem.GetAnchorOffsetX();
			PanelItemData.EditOffsetY = RootItem.GetAnchorOffsetY();
		}
	}

	private FVectorDouble ClampBound(FVectorDouble relativeLocation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		double x = ((AActor)RootActor).D_GetActorScale3D().X;
		FVector2D pivot = RootItem.GetPivot();
		float y = pivot.Y;
		float x2 = pivot.X;
		UUIItem uIItem = BattleViewBaseActor.GetUIItem();
		float width = uIItem.Width;
		float height = uIItem.Height;
		float num = width / 2f;
		float num2 = height / 2f;
		double num3 = (double)RootItem.Width * x;
		double num4 = (double)RootItem.Height * x;
		double num5 = (double)(0f - num) + num3 * (double)x2;
		double num6 = (double)num - num3 * (double)(1f - x2);
		double num7 = (double)(0f - num2) + num4 * (double)y;
		double num8 = (double)num2 - num4 * (double)(1f - y);
		relativeLocation.X = MathCommon.Clamp(relativeLocation.X, num5, num6);
		relativeLocation.Y = MathCommon.Clamp(relativeLocation.Y, num7, num8);
		return relativeLocation;
	}

	private void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (PanelItemData != null && PanelItemData.CanEdit)
		{
			LocalOffsetVector = eventData.GetLocalPointInPlane();
			FVector relativeLocation = ((USceneComponent)RootItem).RelativeLocation;
			ResultLocation = new FVectorDouble(ref relativeLocation);
			BattleUiSetModel.Instance.SetPanelItemSelected(PanelItemData);
		}
	}

	private void OnDragEnded(ULGUIPointerEventData? ulguiPointerEventData)
	{
		LocalOffsetVector = null;
	}

	private void OnButtonPress()
	{
		if (PanelItemData == null)
		{
			GenericPromptController.Instance.ShowPromptByCode("NotEdit");
			return;
		}
		if (!PanelItemData.CanEdit)
		{
			GenericPromptController.Instance.ShowPromptByCode("NotEdit");
			return;
		}
		LocalOffsetVector = null;
		BattleUiSetModel.Instance.SetPanelItemSelected(PanelItemData);
	}

	private void OnButtonRelease()
	{
		LocalOffsetVector = null;
	}

	private void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (PanelItemData != null && PanelItemData.CanEdit && (int)state == 1)
		{
			BattleUiSetModel.Instance.SetPanelItemSelected(PanelItemData);
		}
	}

	private bool OnCheckCanExecuteChange()
	{
		if (PanelItemData == null)
		{
			GenericPromptController.Instance.ShowPromptByCode("NotEdit");
			return false;
		}
		if (!PanelItemData.CanEdit)
		{
			GenericPromptController.Instance.ShowPromptByCode("NotEdit");
			return false;
		}
		BattleUiSetPanelItemData selectedPanelItemData = BattleUiSetModel.Instance.SelectedPanelItemData;
		if (selectedPanelItemData == null)
		{
			return true;
		}
		return selectedPanelItemData.ConfigId != PanelItemData.ConfigId;
	}

	public void Refresh()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (PanelItemData != null)
		{
			float size = PanelItemData.Size;
			RootItem.SetUIItemScale(new FVector(size));
			RootItem.SetAnchorOffsetX(PanelItemData.OffsetX);
			RootItem.SetAnchorOffsetY(PanelItemData.OffsetY);
			RootItem.SetUIItemAlpha(PanelItemData.Alpha);
			RootItem.SetHierarchyIndex(PanelItemData.HierarchyIndex);
			FVector relativeLocation = ((USceneComponent)RootItem).RelativeLocation;
			ResultLocation = new FVectorDouble(ref relativeLocation);
		}
	}

	public void Reset()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (PanelItemData != null)
		{
			float sourceSize = PanelItemData.SourceSize;
			RootItem.SetUIItemScale(new FVector(sourceSize));
			RootItem.SetAnchorOffsetX(PanelItemData.SourceOffsetX);
			RootItem.SetAnchorOffsetY(PanelItemData.SourceOffsetY);
			RootItem.SetUIItemAlpha(PanelItemData.SourceAlpha);
			RootItem.SetHierarchyIndex(PanelItemData.SourceHierarchyIndex);
			FVector relativeLocation = ((USceneComponent)RootItem).RelativeLocation;
			ResultLocation = new FVectorDouble(ref relativeLocation);
		}
	}

	public void SetSelected(bool bSelected)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (ExtendToggle != null)
		{
			if (bSelected)
			{
				ExtendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
			else
			{
				ExtendToggle.SetToggleState((EToggleState)0, false, false, false);
			}
		}
	}

	public void ApplyTopIndex()
	{
		GetRootItem().SetHierarchyIndex(30);
	}
}
