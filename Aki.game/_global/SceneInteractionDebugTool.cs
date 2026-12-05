using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Scene/Interaction/SceneInteractionDebugTool.SceneInteractionDebugTool_C")]
public class SceneInteractionDebugTool : AActor, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Scene/Interaction/SceneInteractionDebugTool.SceneInteractionDebugTool_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	private static int __PropertyOffset_Config;

	private SWaterEffectObject? _Config;

	private static int __PropertyOffset_TargetActor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SWaterEffectObject Config
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Config ?? (_Config = new SWaterEffectObject(((UnrealObject)this).NativePtr + __PropertyOffset_Config, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SWaterEffectObject.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Config, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? TargetActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetActor), (IUnrealUObject)(object)value);
		}
	}

	private SceneObjectWaterEffect? Interaction { get; set; }

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void AttachInteraction()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugTool) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("AttachInteraction"), StaticClass(), ref num, ref num2))
		{
			AttachInteraction_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void AttachInteraction_Implementation()
	{
		if (TargetActor == null)
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "SceneInteractionDebugTool缺少目标对象", default(ReadOnlySpan<(string, object)>));
		}
		if (Interaction != null)
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)26, "SceneInteractionDebugTool勿重复添加", default(ReadOnlySpan<(string, object)>));
		}
		Interaction = new SceneObjectWaterEffect();
		Interaction.Start(Config, TargetActor.K2_GetRootComponent());
		SceneInteractionManager.Get().RegisterWaterEffectObject(Interaction);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RemoveInteraction()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(SceneInteractionDebugTool) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RemoveInteraction"), StaticClass(), ref num, ref num2))
		{
			RemoveInteraction_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void RemoveInteraction_Implementation()
	{
		if (Interaction != null)
		{
			SceneInteractionManager.Get().UnregisterWaterEffectObject(Interaction);
			Interaction = null;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Scene/Interaction/SceneInteractionDebugTool.SceneInteractionDebugTool_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public SceneInteractionDebugTool()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public SceneInteractionDebugTool(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected SceneInteractionDebugTool(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_AttachInteraction_Implementation()
	{
		AttachInteraction_Implementation();
	}

	protected virtual void __CPPCALL_RemoveInteraction_Implementation()
	{
		RemoveInteraction_Implementation();
	}
}
