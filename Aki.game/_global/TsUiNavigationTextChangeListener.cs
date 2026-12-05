using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationTextChangeListener.TsUiNavigationTextChangeListener_C")]
public class TsUiNavigationTextChangeListener : UUINavigationTextChangeListener, IUnrealUObject, IUnrealObject
{
	private TsUiNavigationBehaviorListener? Listener;

	public UUIText? Text;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationTextChangeListener.TsUiNavigationTextChangeListener_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void AwakeBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationTextChangeListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AwakeBP"), StaticClass(), ref num, ref num2))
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
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.GameInstance != null)
		{
			Listener = ((UActorComponent)this).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) as TsUiNavigationBehaviorListener;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void StartBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationTextChangeListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("StartBP"), StaticClass(), ref num, ref num2))
		{
			StartBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void StartBP_Implementation()
	{
		if (GlobalData.GameInstance != null)
		{
			NotifyDefaultText();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnNotifyTextChangeBP(string NotifyText)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiNavigationTextChangeListener) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnNotifyTextChangeBP"), StaticClass(), ref num, ref num2))
		{
			OnNotifyTextChangeBP_Implementation(NotifyText);
			return;
		}
		__OnNotifyTextChangeBP_FunctionParams* ptr = (__OnNotifyTextChangeBP_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&((__OnNotifyTextChangeBP_FunctionParams)ptr).NotifyText), NotifyText);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void OnNotifyTextChangeBP_Implementation(string NotifyText)
	{
		if (GlobalData.GameInstance != null && Listener != null)
		{
			Listener.NotifyTextChangeByComponent(NotifyText);
		}
	}

	private void NotifyDefaultText()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Listener != null && ((UUINavigationTextChangeListener)this).TextActor != null)
		{
			UActorComponent componentByClass = ((UUINavigationTextChangeListener)this).TextActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()));
			Text = (UUIText?)(object)((componentByClass is UUIText) ? componentByClass : null);
			if (Text != null)
			{
				Listener.NotifyTextChangeByComponent(Text.GetText());
			}
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiNavigation/New/TsUiNavigationTextChangeListener.TsUiNavigationTextChangeListener_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiNavigationTextChangeListener()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiNavigationTextChangeListener(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiNavigationTextChangeListener(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_AwakeBP_Implementation()
	{
		AwakeBP_Implementation();
	}

	protected virtual void __CPPCALL_StartBP_Implementation()
	{
		StartBP_Implementation();
	}

	protected unsafe virtual void __CPPCALL_OnNotifyTextChangeBP_Implementation(__OnNotifyTextChangeBP_FunctionParams* __Params)
	{
		string notifyText = FString.ToString((void*)(&((__OnNotifyTextChangeBP_FunctionParams)__Params).NotifyText));
		OnNotifyTextChangeBP_Implementation(notifyText);
	}
}
