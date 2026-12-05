using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiAutoPlayLevelSequenceComponent.TsUiAutoPlayLevelSequenceComponent_C")]
public class TsUiAutoPlayLevelSequenceComponent : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	private LevelSequencePlayer? LevelSequencePlayer;

	private List<string>? AutoPlayList;

	private EPlayState? PlayState;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiAutoPlayLevelSequenceComponent.TsUiAutoPlayLevelSequenceComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void AwakeBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiAutoPlayLevelSequenceComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AwakeBP"), StaticClass(), ref num, ref num2))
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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)this).RootUIComp));
		PlayState = EPlayState.None;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnUIActiveInHierarchyBP(bool activeOrInactive)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiAutoPlayLevelSequenceComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnUIActiveInHierarchyBP"), StaticClass(), ref num, ref num2))
		{
			OnUIActiveInHierarchyBP_Implementation(activeOrInactive);
			return;
		}
		__OnUIActiveInHierarchyBP_FunctionParams* ptr = (__OnUIActiveInHierarchyBP_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__OnUIActiveInHierarchyBP_FunctionParams)ptr).activeOrInactive = activeOrInactive;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void OnUIActiveInHierarchyBP_Implementation(bool activeOrInactive)
	{
		PlayState = (activeOrInactive ? EPlayState.Play : EPlayState.Stop);
		if (PlayState == EPlayState.Stop)
		{
			TryRefresh();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void OnPreDestroyBP()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiAutoPlayLevelSequenceComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("OnPreDestroyBP"), StaticClass(), ref num, ref num2))
		{
			OnPreDestroyBP_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void OnPreDestroyBP_Implementation()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void UpdateBP(float DeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsUiAutoPlayLevelSequenceComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("UpdateBP"), StaticClass(), ref num, ref num2))
		{
			UpdateBP_Implementation(DeltaTime);
			return;
		}
		__UpdateBP_FunctionParams* ptr = (__UpdateBP_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__UpdateBP_FunctionParams)ptr).DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void UpdateBP_Implementation(float DeltaTime)
	{
		TryRefresh();
	}

	private void TryRefresh()
	{
		if (PlayState != EPlayState.None)
		{
			if (PlayState == EPlayState.Play)
			{
				TryPlay();
				PlayState = EPlayState.None;
			}
			else if (PlayState == EPlayState.Stop)
			{
				TryStop();
				PlayState = EPlayState.None;
			}
		}
	}

	private void TryPlay()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)this).GetOwner();
		AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		if (val == null)
		{
			return;
		}
		TMap<string, FSequenceInfo> levelSequences = val.GetUIItem().LevelSequences;
		if (AutoPlayList == null)
		{
			AutoPlayList = new List<string>();
		}
		AutoPlayList.Clear();
		Enumerator<string, FSequenceInfo> enumerator = levelSequences.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (text2, val3) = enumerator.Current;
				if (val3.PlaySetting.bAutoPlay)
				{
					LevelSequencePlayer.PlaySequencePurely(text2);
					AutoPlayList.Add(text2);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void TryStop()
	{
		if (AutoPlayList == null)
		{
			return;
		}
		AActor owner = ((UActorComponent)this).GetOwner();
		AUIBaseActor val = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		if (val == null)
		{
			return;
		}
		foreach (string autoPlay in AutoPlayList)
		{
			val.StopSequenceByKey(autoPlay);
		}
		AutoPlayList = null;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/UiComponent/TsUiAutoPlayLevelSequenceComponent.TsUiAutoPlayLevelSequenceComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsUiAutoPlayLevelSequenceComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsUiAutoPlayLevelSequenceComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsUiAutoPlayLevelSequenceComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_AwakeBP_Implementation()
	{
		AwakeBP_Implementation();
	}

	protected unsafe virtual void __CPPCALL_OnUIActiveInHierarchyBP_Implementation(__OnUIActiveInHierarchyBP_FunctionParams* __Params)
	{
		OnUIActiveInHierarchyBP_Implementation(((__OnUIActiveInHierarchyBP_FunctionParams)__Params).activeOrInactive);
	}

	protected virtual void __CPPCALL_OnPreDestroyBP_Implementation()
	{
		OnPreDestroyBP_Implementation();
	}

	protected unsafe virtual void __CPPCALL_UpdateBP_Implementation(__UpdateBP_FunctionParams* __Params)
	{
		UpdateBP_Implementation(((__UpdateBP_FunctionParams)__Params).DeltaTime);
	}
}
