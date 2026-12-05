using System;
using CSharpScript.Game.Module.GenericPrompt;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.InputSetting;

public class CommonTouchUiEditItem : ITouchUiEditItem, IStaticVariableResetter
{
	private static TWeakObjectPtr<UClass>[] disableChildCompClasses;

	private ItemDataCache? Cache;

	private FVector ScaleVector = new FVector(1f, 1f, 1f);

	private FVector LocalOffsetVector;

	private FVector ResultLocation;

	private readonly float OriginalAnchorOffsetX;

	private readonly float OriginalAnchorOffsetY;

	public ITouchUiEditData? Data { get; set; }

	public UUIItem RootItem { get; set; }

	static CommonTouchUiEditItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public CommonTouchUiEditItem(UUIItem rootItem, ITouchUiEditData? data)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		RootItem = rootItem;
		AActor owner = ((UActorComponent)RootItem).GetOwner();
		UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		UActorComponent componentByClass2 = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
		UUIButtonComponent val2 = (UUIButtonComponent)(object)((componentByClass2 is UUIButtonComponent) ? componentByClass2 : null);
		UActorComponent componentByClass3 = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		UUIExtendToggle val3 = (UUIExtendToggle)(object)((componentByClass3 is UUIExtendToggle) ? componentByClass3 : null);
		if (data != null && data.Editable)
		{
			RootItem.SetRaycastTarget(true);
			for (int i = 0; i < disableChildCompClasses.Length; i++)
			{
				UClass val4 = TWeakObjectPtr<UClass>.op_Implicit(disableChildCompClasses[i]);
				TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(owner, TSubclassOf<UActorComponent>.op_Implicit(val4), false);
				for (int j = 0; j < componentsInChildren.Num(); j++)
				{
					UActorComponent val5 = componentsInChildren.Get(j);
					AActor obj = ((val5 != null) ? val5.GetOwner() : null);
					UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
					UActorComponent obj3 = ((obj2 is UUIItem) ? obj2 : null);
					if (obj3 != null)
					{
						((UUIItem)obj3).SetRaycastTarget(false);
					}
				}
			}
		}
		if (val == null && data != null && data.Editable)
		{
			UActorComponent val6 = owner.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			val = (UUIDraggableComponent)(object)((val6 is UUIDraggableComponent) ? val6 : null);
		}
		if (val != null)
		{
			val.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
			val.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
			val.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnd);
		}
		if (val2 == null && data != null && data.Editable)
		{
			UActorComponent val7 = owner.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			val2 = (UUIButtonComponent)(object)((val7 is UUIButtonComponent) ? val7 : null);
		}
		if (val2 != null)
		{
			val2.OnPointDownCallBack.Bind((Action)OnButtonPress);
			val2.OnPointUpCallBack.Bind((Action)OnButtonRelease);
		}
		if (val3 != null)
		{
			val3.OnStateChange.Add((Action<EToggleState>)OnExtendToggleStateChanged);
			val3.CanExecuteChange.Bind((Func<bool>)OnCheckCanExecuteChange);
		}
		OriginalAnchorOffsetX = RootItem.GetAnchorOffsetX();
		OriginalAnchorOffsetY = RootItem.GetAnchorOffsetY();
	}

	public void SetData(ITouchUiEditData? data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		FVector lGUISpaceAbsolutePosition = RootItem.GetLGUISpaceAbsolutePosition();
		ResultLocation = new FVector(lGUISpaceAbsolutePosition.X + (data?.OffsetX ?? 0f), lGUISpaceAbsolutePosition.Y + (data?.OffsetY ?? 0f), lGUISpaceAbsolutePosition.Z);
		ApplyDataChange();
		CacheData(data);
	}

	private void CacheData(ITouchUiEditData? data)
	{
		Cache = new ItemDataCache();
		Cache.OffsetX = data?.OffsetX ?? 0f;
		Cache.OffsetY = data?.OffsetY ?? 0f;
		Cache.Scale = data?.Scale ?? 1f;
		Cache.Alpha = data?.Alpha ?? 1f;
		Cache.HierarchyIndex = data?.HierarchyIndex ?? 0;
	}

	public bool IsEdited()
	{
		if (MathUtils.Instance.IsNearlyEqual((double)(Data?.OffsetX ?? 0f), (double)(Cache?.OffsetX ?? 0f), (double?)0.01) && MathUtils.Instance.IsNearlyEqual((double)(Data?.OffsetY ?? 0f), (double)(Cache?.OffsetY ?? 0f), (double?)0.01) && MathUtils.Instance.IsNearlyEqual((double)(Data?.Scale ?? 1f), (double)(Cache?.Scale ?? 1f), (double?)0.01) && MathUtils.Instance.IsNearlyEqual((double)(Data?.Alpha ?? 1f), (double)(Cache?.Alpha ?? 1f), (double?)0.01))
		{
			return !MathUtils.Instance.IsNearlyEqual((double)(Data?.HierarchyIndex ?? 0), (double)(Cache?.HierarchyIndex ?? 0), (double?)0.01);
		}
		return true;
	}

	public void SetOffset(float x, float y)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		float num = x - Data.OffsetX;
		float num2 = y - Data.OffsetY;
		if (num != 0f || num2 != 0f)
		{
			ResultLocation.X += num;
			ResultLocation.Y += num2;
			ResultLocation.Z = 0f;
			FixLocation(ResultLocation);
		}
	}

	public void SetScale(float scale)
	{
		ScaleVector.X = scale;
		ScaleVector.Y = scale;
		ScaleVector.Z = scale;
		SetDataProperty("Scale", scale);
	}

	public void SetAlpha(float alpha)
	{
		if (!MathUtils.Instance.IsNearlyEqual((double)alpha, (double)Data.Alpha, (double?)null))
		{
			SetDataProperty("Alpha", alpha);
		}
	}

	public void SetHierarchyIndex(int index)
	{
		SetDataProperty("HierarchyIndex", index);
	}

	public void OnViewDestroy()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)RootItem).GetOwner();
		if (owner != null)
		{
			UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
			UUIDraggableComponent val = (UUIDraggableComponent)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
			if (val != null)
			{
				((FScriptDelegate)val.OnPointerDragCallBack).Unbind();
				((FScriptDelegate)val.OnPointerBeginDragCallBack).Unbind();
				((FScriptDelegate)val.OnPointerEndDragCallBack).Unbind();
			}
			UActorComponent componentByClass2 = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIButtonComponent.StaticClass()));
			UUIButtonComponent val2 = (UUIButtonComponent)(object)((componentByClass2 is UUIButtonComponent) ? componentByClass2 : null);
			if (val2 != null)
			{
				((FScriptDelegate)val2.OnPointDownCallBack).Unbind();
				((FScriptDelegate)val2.OnPointUpCallBack).Unbind();
			}
			UActorComponent componentByClass3 = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
			UUIExtendToggle val3 = (UUIExtendToggle)(object)((componentByClass3 is UUIExtendToggle) ? componentByClass3 : null);
			if (val3 != null)
			{
				val3.OnStateChange.Remove((Action<EToggleState>)OnExtendToggleStateChanged);
				((FScriptDelegate)val3.CanExecuteChange).Unbind();
			}
		}
	}

	private void SetDataProperty(string property, object value)
	{
		if (Data != null)
		{
			switch (property)
			{
			case "Scale":
				Data.Scale = (float)value;
				break;
			case "Alpha":
				Data.Alpha = (float)value;
				break;
			case "HierarchyIndex":
				Data.HierarchyIndex = (int)value;
				break;
			}
		}
		ApplyDataChange();
	}

	private void ApplyDataChange()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null && Data != null)
		{
			RootItem.SetAnchorOffsetX(OriginalAnchorOffsetX + Data.OffsetX);
			RootItem.SetAnchorOffsetY(OriginalAnchorOffsetY + Data.OffsetY);
			ScaleVector.X = Data.Scale;
			ScaleVector.Y = Data.Scale;
			RootItem.SetUIItemScale(ScaleVector);
			RootItem.SetUIItemAlpha(Data.Alpha);
			RootItem.SetHierarchyIndex(Data.HierarchyIndex);
			TouchUiEditViewModel.NotifySelectedItemChange(this);
		}
	}

	public void OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		_ = LocalOffsetVector;
		if (TouchUiEditViewModel.GetTouchFingerDataCount() < 2)
		{
			FVector localPointInPlane = eventData.GetLocalPointInPlane();
			AActor owner = ((UActorComponent)eventData.dragComponent).GetOwner();
			FVectorDouble val = ((owner is AUIBaseActor) ? owner : null).D_GetActorScale3D();
			FVector val2 = FVectorDouble.op_Implicit(ref val);
			float num = (localPointInPlane.X - LocalOffsetVector.X) * val2.X;
			float num2 = (localPointInPlane.Y - LocalOffsetVector.Y) * val2.Z;
			if (num != 0f && num2 != 0f)
			{
				ResultLocation.X += num;
				ResultLocation.Y += num2;
				ResultLocation.Z = 0f;
				FixLocation(ResultLocation);
				LocalOffsetVector = localPointInPlane;
			}
		}
	}

	public void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		LocalOffsetVector = eventData.GetLocalPointInPlane();
		FVector lGUISpaceAbsolutePosition = RootItem.GetLGUISpaceAbsolutePosition();
		ResultLocation = new FVector(lGUISpaceAbsolutePosition.X, lGUISpaceAbsolutePosition.Y, lGUISpaceAbsolutePosition.Z);
	}

	public void OnDragEnd(ULGUIPointerEventData? eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		LocalOffsetVector = default;
	}

	private void OnButtonPress()
	{
		OnButtonPress(null);
	}

	public void OnButtonPress(ULGUIPointerEventData? eventData)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			GenericPromptController.Instance.ShowPromptByCode("NotEdit");
			return;
		}
		LocalOffsetVector = default;
		FVector lGUISpaceAbsolutePosition = RootItem.GetLGUISpaceAbsolutePosition();
		ResultLocation = new FVector(lGUISpaceAbsolutePosition.X, lGUISpaceAbsolutePosition.Y, lGUISpaceAbsolutePosition.Z);
		TouchUiEditViewModel.SetCurrentSelectedItem(this);
	}

	private void OnButtonRelease()
	{
		OnButtonRelease(null);
	}

	public void OnButtonRelease(ULGUIPointerEventData? eventData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		LocalOffsetVector = default;
	}

	public void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (Data != null && (int)state == 1)
		{
			TouchUiEditViewModel.SetCurrentSelectedItem(this);
		}
	}

	public bool OnCheckCanExecuteChange()
	{
		if (Data == null)
		{
			GenericPromptController.Instance.ShowPromptByCode("NotEdit");
			return false;
		}
		ITouchUiEditItem currentSelectedItem = TouchUiEditViewModel.GetCurrentSelectedItem();
		if (currentSelectedItem == null)
		{
			return true;
		}
		return currentSelectedItem != this;
	}

	private FVector ClampBound(FVector location)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)RootItem).GetOwner();
		double x = ((owner is AUIBaseActor) ? owner : null).D_GetActorScale3D().X;
		FVector2D pivot = RootItem.GetPivot();
		float y = pivot.Y;
		float x2 = pivot.X;
		UUIItem? rootItem = TouchUiEditViewModel.GetRootItem();
		float width = rootItem.Width;
		float height = rootItem.Height;
		double num = (double)RootItem.Width * x;
		double num2 = (double)RootItem.Height * x;
		double num3 = 0.0 + num * (double)x2;
		double num4 = (double)width - num * (double)(1f - x2);
		double num5 = 0.0 + num2 * (double)y;
		double num6 = (double)height - num2 * (double)(1f - y);
		location.X = (float)MathUtils.Instance.Clamp((double)location.X, num3, num4);
		location.Y = (float)MathUtils.Instance.Clamp((double)location.Y, num5, num6);
		return location;
	}

	private void FixLocation(FVector location)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		FVector val = ClampBound(location);
		float anchorOffsetX = RootItem.GetAnchorOffsetX();
		float anchorOffsetY = RootItem.GetAnchorOffsetY();
		RootItem.SetLGUISpaceAbsolutePosition(ref val);
		float anchorOffsetX2 = RootItem.GetAnchorOffsetX();
		float anchorOffsetY2 = RootItem.GetAnchorOffsetY();
		Data.OffsetX += anchorOffsetX2 - anchorOffsetX;
		Data.OffsetY += anchorOffsetY2 - anchorOffsetY;
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		disableChildCompClasses = new TWeakObjectPtr<UClass>[2]
		{
			ClassExtension.ToWeakClass(UUIDraggableComponent.StaticClass()),
			ClassExtension.ToWeakClass(UUISelectableComponent.StaticClass())
		};
	}

	public static void ResetStaticDefaultValue()
	{
		disableChildCompClasses = null;
	}
}
