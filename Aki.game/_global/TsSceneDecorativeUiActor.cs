using System;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/Scene3DUI/TsSceneDecorativeUiActor.TsSceneDecorativeUiActor_C")]
public class TsSceneDecorativeUiActor : TsSceneUiTag, IUnrealUObject, IUnrealObject
{
	private bool IsControlledInternal;

	private bool InShowInternal;

	private AActor? EditorUiActor;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/Scene3DUI/TsSceneDecorativeUiActor.TsSceneDecorativeUiActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ShowDistance;

	private static int __PropertyOffset_IsFaceToCharacter;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ShowDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsFaceToCharacter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFaceToCharacter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFaceToCharacter) = value;
		}
	}

	public bool IsControlled
	{
		get
		{
			return IsControlledInternal;
		}
		set
		{
			IsControlledInternal = value;
		}
	}

	public bool InShow
	{
		get
		{
			return InShowInternal;
		}
		set
		{
			InShowInternal = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Create3dUi()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSceneDecorativeUiActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Create3dUi"), StaticClass(), ref num, ref num2))
		{
			Create3dUi_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Create3dUi_Implementation()
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Destroy3dUi()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSceneDecorativeUiActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Destroy3dUi"), StaticClass(), ref num, ref num2))
		{
			Destroy3dUi_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Destroy3dUi_Implementation()
	{
		if (EditorUiActor != null)
		{
			ActorSystem.Instance.Put("TsSceneDecorativeUiActor.Destroy3dUi", EditorUiActor, (TClearFunction)null);
			EditorUiActor = null;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DrawDistance()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsSceneDecorativeUiActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DrawDistance"), StaticClass(), ref num, ref num2))
		{
			DrawDistance_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DrawDistance_Implementation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		int num = 12;
		int num2 = 5;
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, ((AActor)this).D_K2_GetActorLocation(), ShowDistance, num, (Nullable)ColorUtils.LinearRed, (float)num2, 0f);
	}

	protected override bool OnCanTick()
	{
		if (IsControlled)
		{
			return false;
		}
		return CalculateSquaredDistance() <= (double)(ShowDistance * ShowDistance);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/Scene3DUI/TsSceneDecorativeUiActor.TsSceneDecorativeUiActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsSceneDecorativeUiActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsSceneDecorativeUiActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsSceneDecorativeUiActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_Create3dUi_Implementation()
	{
		Create3dUi_Implementation();
	}

	protected virtual void __CPPCALL_Destroy3dUi_Implementation()
	{
		Destroy3dUi_Implementation();
	}

	protected virtual void __CPPCALL_DrawDistance_Implementation()
	{
		DrawDistance_Implementation();
	}
}
