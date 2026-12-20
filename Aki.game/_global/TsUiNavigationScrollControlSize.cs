using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiNavigation/TsUiNavigationScrollControlSize.TsUiNavigationScrollControlSize_C")]
public class TsUiNavigationScrollControlSize : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	private UUIScrollViewWithScrollbarComponent? ScrollView;

	private UUISizeControlByOther? SizeController;

	private float ScrollValue;

	private UUIItem? ContentItem;

	private bool UseScroll;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiNavigation/TsUiNavigationScrollControlSize.TsUiNavigationScrollControlSize_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ScrollViewActor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? ScrollViewActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollViewActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScrollViewActor), (IUnrealUObject)(object)value);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void AwakeBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationScrollControlSize) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AwakeBP"), StaticClass(), ref num, ref num2))
		{
			AwakeBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void AwakeBP_Implementation()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)this).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISizeControlByOther.StaticClass())) : null);
		SizeController = (UUISizeControlByOther?)(object)((obj is UUISizeControlByOther) ? obj : null);
		if (SizeController == null)
		{
			Log.Instance.Error((ELogModule)152, (ELogAuthor)10, "该组件需要放在有SizeControlByOther的Actor上", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AActor? scrollViewActor = ScrollViewActor;
		UActorComponent obj2 = ((scrollViewActor != null) ? scrollViewActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIScrollViewWithScrollbarComponent.StaticClass())) : null);
		ScrollView = (UUIScrollViewWithScrollbarComponent?)(object)((obj2 is UUIScrollViewWithScrollbarComponent) ? obj2 : null);
		UUIScrollViewWithScrollbarComponent? scrollView = ScrollView;
		object contentItem;
		if (scrollView == null)
		{
			contentItem = null;
		}
		else
		{
			AUIBaseActor content = ((UUIScrollViewComponent)scrollView).GetContent();
			contentItem = ((content != null) ? content.GetUIItem() : null);
		}
		ContentItem = (UUIItem?)contentItem;
		if (ScrollView != null && ContentItem != null)
		{
			UUISizeControlByOther? sizeController = SizeController;
			AActor? scrollViewActor2 = ScrollViewActor;
			sizeController.SetTargetActor((AUIBaseActor)(object)((scrollViewActor2 is AUIBaseActor) ? scrollViewActor2 : null));
			UseScroll = true;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void LateUpdateBP(float deltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationScrollControlSize) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("LateUpdateBP"), StaticClass(), ref num, ref num2))
		{
			LateUpdateBP_Implementation(deltaTime);
			return;
		}
		__LateUpdateBP_FunctionParams* ptr = (__LateUpdateBP_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__LateUpdateBP_FunctionParams)ptr).DeltaTime = deltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void LateUpdateBP_Implementation(float deltaTime)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (ScrollView != null && SizeController != null)
		{
			if (ScrollValue == 0f)
			{
				ScrollValue = (((UUIScrollViewComponent)ScrollView).Vertical ? ((ULGUIBehaviour)ScrollView).RootUIComp.Get().GetHeight() : ((ULGUIBehaviour)ScrollView).RootUIComp.Get().GetWidth());
			}
			float num;
			if (!((UUIScrollViewComponent)ScrollView).Vertical)
			{
				UUIItem? contentItem = ContentItem;
				num = ((contentItem != null) ? contentItem.GetWidth() : 0f);
			}
			else
			{
				UUIItem? contentItem2 = ContentItem;
				num = ((contentItem2 != null) ? contentItem2.GetHeight() : 0f);
			}
			float num2 = num;
			if (num2 <= ScrollValue && UseScroll)
			{
				UseScroll = false;
				SizeController.SetTargetActor(TWeakObjectPtr<AUIBaseActor>.op_Implicit(((UUIScrollViewComponent)ScrollView).Content));
			}
			else if (num2 > ScrollValue && !UseScroll)
			{
				UseScroll = true;
				UUISizeControlByOther? sizeController = SizeController;
				AActor? scrollViewActor = ScrollViewActor;
				sizeController.SetTargetActor((AUIBaseActor)(object)((scrollViewActor is AUIBaseActor) ? scrollViewActor : null));
			}
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnDisableBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationScrollControlSize) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnDisableBP"), StaticClass(), ref num, ref num2))
		{
			OnDisableBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnDisableBP_Implementation()
	{
		ScrollValue = 0f;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiNavigation/TsUiNavigationScrollControlSize.TsUiNavigationScrollControlSize_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiNavigationScrollControlSize()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiNavigationScrollControlSize(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiNavigationScrollControlSize(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_AwakeBP_Implementation()
	{
		AwakeBP_Implementation();
	}

	protected unsafe virtual void __CPPCALL_LateUpdateBP_Implementation(__LateUpdateBP_FunctionParams* __Params)
	{
		LateUpdateBP_Implementation(((__LateUpdateBP_FunctionParams)__Params).DeltaTime);
	}

	protected virtual void __CPPCALL_OnDisableBP_Implementation()
	{
		OnDisableBP_Implementation();
	}
}
