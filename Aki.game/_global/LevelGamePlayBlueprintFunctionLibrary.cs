using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.ConsciousnessManifest;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Module.Scan;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGamePlayBlueprintFunctionLibrary.LevelGamePlayBlueprintFunctionLibrary_C")]
public class LevelGamePlayBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanEnterConsciousnessManifest_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsConsciousnessManifestActive_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EnterConsciousnessManifest_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ExitConsciousnessManifest_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public int reason;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CanFireConsciousnessResonance_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetConsciousnessBubbleShotPlanId_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetConsciousnessBubbleShotTargetLocation_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetConsciousnessBubbleColor_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __RegisterConsciousnessBubbleBullet_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public int bulletEntityId;

		[FieldOffset(12)]
		public int planId;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetConsciousnessManifestMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetConsciousnessManifestRadius_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetConsciousnessManifestProfileSet_FunctionParams
	{
		[FieldOffset(0)]
		public nint profileSet;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ClearConsciousnessManifestProfileSet_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetActiveConsciousnessManifestProfile_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ApplyScanEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint inActor;

		[FieldOffset(8)]
		public int type;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ClearAllScanEffects_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SceneInteractionBind_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public FString seqName;

		[FieldOffset(24)]
		public FString eventName;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetScanMaxDistance_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetScanInteractionEffectMaxDistance_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __PolygonsOpenPathsDifferenceViaSplines_FunctionParams
	{
		[FieldOffset(0)]
		public byte subjects;

		[FieldOffset(16)]
		public byte openPaths;

		[FieldOffset(32)]
		public float strokeWidth;

		[FieldOffset(36)]
		public byte joinType;

		[FieldOffset(37)]
		public byte endType;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __DifferenceSelectedActorsSplines_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UseNewScanSystem_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StartScan_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGamePlayBlueprintFunctionLibrary.LevelGamePlayBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static ConsciousnessManifestComponent? GetConsciousnessManifestComponent(AActor? actor)
	{
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			EntityHandle? entityByActor = ActorUtils.GetEntityByActor(actor);
			if (entityByActor == null)
			{
				return null;
			}
			WorldEntity? entity = entityByActor.Entity;
			if (entity == null)
			{
				return null;
			}
			return ((Entity)entity).GetComponent<ConsciousnessManifestComponent>();
		}
		return null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool CanEnterConsciousnessManifest(AActor actor)
	{
		return GetConsciousnessManifestComponent(actor)?.CanEnter() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsConsciousnessManifestActive(AActor actor)
	{
		return GetConsciousnessManifestComponent(actor)?.Context.IsActive ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool EnterConsciousnessManifest(AActor actor)
	{
		return GetConsciousnessManifestComponent(actor)?.Enter() ?? false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ExitConsciousnessManifest(AActor actor, int reason)
	{
		GetConsciousnessManifestComponent(actor)?.Exit((EConsciousnessManifestExitReason)reason);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool CanFireConsciousnessResonance(AActor actor)
	{
		ConsciousnessManifestComponent consciousnessManifestComponent = GetConsciousnessManifestComponent(actor);
		if (consciousnessManifestComponent != null)
		{
			return ConsciousnessManifestBubbleShotUtils.CanFire(((EntityComponent)consciousnessManifestComponent).Entity, consciousnessManifestComponent.Context);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetConsciousnessBubbleShotPlanId(AActor actor)
	{
		return (GetConsciousnessManifestComponent(actor)?.Context.CurrentBubbleShotPlan?.PlanId).GetValueOrDefault();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble GetConsciousnessBubbleShotTargetLocation(AActor actor)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ConsciousnessManifestContext consciousnessManifestContext = GetConsciousnessManifestComponent(actor)?.Context;
		return consciousnessManifestContext?.CurrentBubbleShotPlan?.HitWorldPosition ?? consciousnessManifestContext?.AimResult.AimPoint ?? default(FVectorDouble);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetConsciousnessBubbleColor(AActor actor)
	{
		return (int)(GetConsciousnessManifestComponent(actor)?.Context.BubbleColor ?? BPE_BubbleColor.Golden);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool RegisterConsciousnessBubbleBullet(AActor actor, int bulletEntityId, int planId)
	{
		ConsciousnessManifestComponent consciousnessManifestComponent = GetConsciousnessManifestComponent(actor);
		if (consciousnessManifestComponent != null)
		{
			return ConsciousnessManifestBubbleShotUtils.RegisterFiredBullet(((EntityComponent)consciousnessManifestComponent).Entity, consciousnessManifestComponent.Context, bulletEntityId, planId);
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetConsciousnessManifestMode(AActor actor)
	{
		return (int)(GetConsciousnessManifestComponent(actor)?.Context.Mode ?? EConsciousnessManifestMode.None);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float GetConsciousnessManifestRadius(AActor actor)
	{
		return GetConsciousnessManifestComponent(actor)?.Context.CurrentScanRadius ?? 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool SetConsciousnessManifestProfileSet(PDA_ConsciousnessManifestProfileSet_C? profileSet)
	{
		return ConsciousnessManifestProfileRegistry.Instance.SetProfileSet(profileSet);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ClearConsciousnessManifestProfileSet()
	{
		ConsciousnessManifestProfileRegistry.Instance.ClearProfileSet();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static PDA_ConsciousnessManifestProfile_C? GetActiveConsciousnessManifestProfile(AActor actor)
	{
		return GetConsciousnessManifestComponent(actor)?.Context.ActiveProfile;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool ApplyScanEffect(AActor inActor, int type)
	{
		return LevelGamePlayController.Instance.HandleScanResponse(inActor, type);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ClearAllScanEffects()
	{
		LevelGamePlayController.Instance.HandleClearAllScanEffect();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SceneInteractionBind(AActor actor, string seqName, string eventName)
	{
		SceneInteractionManager.Get().EmitActor(actor, seqName, eventName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetScanMaxDistance()
	{
		return LevelGamePlayConfig.Instance?.ScanMaxDistance ?? 0;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int GetScanInteractionEffectMaxDistance()
	{
		return LevelGamePlayConfig.Instance?.ScanShowInteractionEffectMaxDistance ?? 0;
	}

	private static FKuroGeometryGeneralPolygonList GetPolygonListFromSplines(TArray<USplineComponent> splines)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		TArray<FKuroGeometrySimplePolygon> val = new TArray<FKuroGeometrySimplePolygon>();
		for (int i = 0; i < splines.Num(); i++)
		{
			USplineComponent val2 = splines.Get(i);
			if (val2 != null && ((UnrealObject)val2).IsValid())
			{
				FKuroGeometrySimplePolygon val3 = new FKuroGeometrySimplePolygon();
				FKuroSplineSamplingOptions val4 = new FKuroSplineSamplingOptions();
				val4.SampleSpacing = (EKuroMathSampleSpacing)3;
				UKuroSimplePolygonLibrary.SampleSplineToPolygon(val2, ref val3, val4);
				val.Add(val3);
			}
		}
		return UKuroPolygonListLibrary.CreatePolygonListFromSimplePolygons(ref val);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FKuroGeometryGeneralPolygonList PolygonsOpenPathsDifferenceViaSplines(ref TArray<USplineComponent> subjects, ref TArray<USplineComponent> openPaths, float strokeWidth, EJoinType joinType, EEndType endType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FKuroGeometryGeneralPolygonList polygonListFromSplines = GetPolygonListFromSplines(subjects);
		FKuroGeometryGeneralPolygonList polygonListFromSplines2 = GetPolygonListFromSplines(openPaths);
		return UKuroPolygonListLibrary.PolygonsOpenPathsDifference(polygonListFromSplines, polygonListFromSplines2, (double)strokeWidth, joinType, endType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FKuroGeometryGeneralPolygonList DifferenceSelectedActorsSplines()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return new FKuroGeometryGeneralPolygonList();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool UseNewScanSystem()
	{
		return LevelGamePlayController.Instance.UseNewScanSystem;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void StartScan()
	{
		ScanController.Instance.StartScan();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/LevelGamePlay/LevelGamePlayBlueprintFunctionLibrary.LevelGamePlayBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LevelGamePlayBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LevelGamePlayBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LevelGamePlayBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_CanEnterConsciousnessManifest_Implementation(__CanEnterConsciousnessManifest_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = CanEnterConsciousnessManifest(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_IsConsciousnessManifestActive_Implementation(__IsConsciousnessManifestActive_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = IsConsciousnessManifestActive(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_EnterConsciousnessManifest_Implementation(__EnterConsciousnessManifest_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = EnterConsciousnessManifest(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_ExitConsciousnessManifest_Implementation(__ExitConsciousnessManifest_FunctionParams* __Params)
	{
		ExitConsciousnessManifest(BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor), __Params->reason);
	}

	protected unsafe static void __CPPCALL_CanFireConsciousnessResonance_Implementation(__CanFireConsciousnessResonance_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = CanFireConsciousnessResonance(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_GetConsciousnessBubbleShotPlanId_Implementation(__GetConsciousnessBubbleShotPlanId_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = GetConsciousnessBubbleShotPlanId(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_GetConsciousnessBubbleShotTargetLocation_Implementation(__GetConsciousnessBubbleShotTargetLocation_FunctionParams* __Params)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		Unsafe.Write(&__Params->__Result, GetConsciousnessBubbleShotTargetLocation(orCreateUObjectByNativePointer));
	}

	protected unsafe static void __CPPCALL_GetConsciousnessBubbleColor_Implementation(__GetConsciousnessBubbleColor_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = GetConsciousnessBubbleColor(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_RegisterConsciousnessBubbleBullet_Implementation(__RegisterConsciousnessBubbleBullet_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = RegisterConsciousnessBubbleBullet(orCreateUObjectByNativePointer, __Params->bulletEntityId, __Params->planId);
	}

	protected unsafe static void __CPPCALL_GetConsciousnessManifestMode_Implementation(__GetConsciousnessManifestMode_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = GetConsciousnessManifestMode(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_GetConsciousnessManifestRadius_Implementation(__GetConsciousnessManifestRadius_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		__Params->__Result = GetConsciousnessManifestRadius(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_SetConsciousnessManifestProfileSet_Implementation(__SetConsciousnessManifestProfileSet_FunctionParams* __Params)
	{
		PDA_ConsciousnessManifestProfileSet_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<PDA_ConsciousnessManifestProfileSet_C>(__Params->profileSet);
		__Params->__Result = SetConsciousnessManifestProfileSet(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_ClearConsciousnessManifestProfileSet_Implementation(__ClearConsciousnessManifestProfileSet_FunctionParams* __Params)
	{
		ClearConsciousnessManifestProfileSet();
	}

	protected unsafe static void __CPPCALL_GetActiveConsciousnessManifestProfile_Implementation(__GetActiveConsciousnessManifestProfile_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		nint* num = &__Params->__Result;
		PDA_ConsciousnessManifestProfile_C? activeConsciousnessManifestProfile = GetActiveConsciousnessManifestProfile(orCreateUObjectByNativePointer);
		*num = ((activeConsciousnessManifestProfile != null) ? ((UnrealObject)activeConsciousnessManifestProfile).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_ApplyScanEffect_Implementation(__ApplyScanEffect_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->inActor);
		__Params->__Result = ApplyScanEffect(orCreateUObjectByNativePointer, __Params->type);
	}

	protected unsafe static void __CPPCALL_ClearAllScanEffects_Implementation(__ClearAllScanEffects_FunctionParams* __Params)
	{
		ClearAllScanEffects();
	}

	protected unsafe static void __CPPCALL_SceneInteractionBind_Implementation(__SceneInteractionBind_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		string seqName = FString.ToString((void*)(&__Params->seqName));
		string eventName = FString.ToString((void*)(&__Params->eventName));
		SceneInteractionBind(orCreateUObjectByNativePointer, seqName, eventName);
	}

	protected unsafe static void __CPPCALL_GetScanMaxDistance_Implementation(__GetScanMaxDistance_FunctionParams* __Params)
	{
		__Params->__Result = GetScanMaxDistance();
	}

	protected unsafe static void __CPPCALL_GetScanInteractionEffectMaxDistance_Implementation(__GetScanInteractionEffectMaxDistance_FunctionParams* __Params)
	{
		__Params->__Result = GetScanInteractionEffectMaxDistance();
	}

	protected unsafe static void __CPPCALL_PolygonsOpenPathsDifferenceViaSplines_Implementation(__PolygonsOpenPathsDifferenceViaSplines_FunctionParams* __Params)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		TArray<USplineComponent> subjects = new TArray<USplineComponent>((nint)(&__Params->subjects), true, true);
		TArray<USplineComponent> openPaths = new TArray<USplineComponent>((nint)(&__Params->openPaths), true, true);
		EJoinType joinType = (EJoinType)__Params->joinType;
		EEndType endType = (EEndType)__Params->endType;
		UScriptStructStackOnlyPtr val = FKuroGeometryGeneralPolygonList.StaticStruct();
		byte* num = &__Params->__Result;
		FKuroGeometryGeneralPolygonList val2 = PolygonsOpenPathsDifferenceViaSplines(ref subjects, ref openPaths, __Params->strokeWidth, joinType, endType);
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (val2 != null) ? ((UnrealObject)val2).NativePtr : 0, 1, false);
		if (subjects != null)
		{
			((UnrealProxyObject)subjects).CopyTo((nint)(&__Params->subjects), default(UScriptStructStackOnlyPtr));
		}
		if (openPaths != null)
		{
			((UnrealProxyObject)openPaths).CopyTo((nint)(&__Params->openPaths), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_DifferenceSelectedActorsSplines_Implementation(__DifferenceSelectedActorsSplines_FunctionParams* __Params)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		UScriptStructStackOnlyPtr val = FKuroGeometryGeneralPolygonList.StaticStruct();
		byte* num = &__Params->__Result;
		FKuroGeometryGeneralPolygonList val2 = DifferenceSelectedActorsSplines();
		UnrealReflectionUtils.CopyNativeStruct(val, (nint)num, (val2 != null) ? ((UnrealObject)val2).NativePtr : 0, 1, false);
	}

	protected unsafe static void __CPPCALL_UseNewScanSystem_Implementation(__UseNewScanSystem_FunctionParams* __Params)
	{
		__Params->__Result = UseNewScanSystem();
	}

	protected unsafe static void __CPPCALL_StartScan_Implementation(__StartScan_FunctionParams* __Params)
	{
		StartScan();
	}
}
