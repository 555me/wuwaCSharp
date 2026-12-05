using System;
using System.Runtime.InteropServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;
using CSharpScript.Core.Common;
using CSharpScript.Game.Render;
using CSharpScript.Game.Render.DebugDraw;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using Google.Protobuf;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Effect/EffectBlueprintFunctionLibrary.EffectBlueprintFunctionLibrary_C")]
public class EffectBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetMaterialControllerDataSync_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(8)]
		public FString materialDataPath;

		[FieldOffset(24)]
		public bool isGroup;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RecycleEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint view;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AddDebugLineFromPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public FVector location;

		[FieldOffset(12)]
		public FLinearColor color;

		[FieldOffset(28)]
		public float width;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ClearDebugDraw_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ValidateKuroAnimNotify_FunctionParams
	{
		[FieldOffset(0)]
		public nint asset;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ValidateKuroAnimNotifyState_FunctionParams
	{
		[FieldOffset(0)]
		public nint asset;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetVisualizeCharacterWaterEffectTrace_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEffectSpawnLogEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool enabled;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BeginDebugDrawFoliageDetect_FunctionParams
	{
		[FieldOffset(0)]
		public FLinearColor color;

		[FieldOffset(16)]
		public float width;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __EndDebugDrawFoliageDetect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __RefreshFoliageDetectConfig_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEffectInPoolEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEffectOutPoolEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EnableSceneObjectWaterEffectShowDebugTrace_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetTsWriteTimeToCollectionEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EffectCgMode_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetScreenEffectSystem_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ChangeMaterialTextures_FunctionParams
	{
		[FieldOffset(0)]
		public nint actor;

		[FieldOffset(8)]
		public FString assetPath;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Effect/EffectBlueprintFunctionLibrary.EffectBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetMaterialControllerDataSync(int entityId, string materialDataPath, bool isGroup)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		if (materialDataPath.Length <= 0 || materialDataPath == "None")
		{
			return;
		}
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityById(entityId)?.Entity;
		CharRenderingComponent component = ((worldEntity == null) ? null : ((Entity)worldEntity).GetComponent<CharacterActorComponent>()?.Actor?.CharRenderingComponent);
		if (component == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)20, "无法找到角色渲染组件", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			return;
		}
		if (isGroup)
		{
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerDataGroup_C>(materialDataPath, (Action<PD_CharacterControllerDataGroup_C, string>)((PD_CharacterControllerDataGroup_C? asset, string _) =>
			{
				if (asset == null)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "无法找到材质效果组", new ReadOnlySpan<(string, object)>(("materialDataPath", (object)materialDataPath)));
				}
				else
				{
					component?.AddMaterialControllerDataGroup((UObject?)(object)asset);
				}
			}), 100, "js_undefined");
		}
		else
		{
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(materialDataPath, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? asset, string _) =>
			{
				if (asset == null)
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)4, "无法找到材质效果", new ReadOnlySpan<(string, object)>(("materialDataPath", (object)materialDataPath)));
				}
				else
				{
					component?.AddMaterialControllerData((UObject?)(object)asset);
				}
			}), 100, "js_undefined");
		}
		MaterialPush val = MaterialPush.Create();
		val.MaterialInfo = new MaterialInfo();
		val.MaterialInfo.AssetName = materialDataPath;
		val.MaterialInfo.IsGroup = isGroup;
		CombatNet.Instance.Send((EPushMessageId)27552, (Entity)(object)worldEntity, (IMessage)(object)val);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RecycleEffect(EffectViewComponent view)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float AddDebugLineFromPlayer(FVector location, FLinearColor color, float width)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return DebugDrawManager.AddDebugLineFromPlayer(Vector.Create((IVector)(object)location), color, width);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ClearDebugDraw()
	{
		DebugDrawManager.ClearDebugDraw();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool ValidateKuroAnimNotify(UKuroAnimNotify asset)
	{
		return asset.K2_ValidateAssets();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool ValidateKuroAnimNotifyState(UKuroAnimNotifyState asset)
	{
		return asset.K2_ValidateAssets();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetVisualizeCharacterWaterEffectTrace(bool enable)
	{
		SceneCharacterInteraction.SetTraceDebug(enable);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEffectSpawnLogEnabled(bool enabled)
	{
		EffectGlobal.Instance.EnableSpawnLog = enabled;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void BeginDebugDrawFoliageDetect(FLinearColor color, float width)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		FoliageClusteredEffectManager.Instance.BeginDebugDraw(color, width);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EndDebugDrawFoliageDetect()
	{
		FoliageClusteredEffectManager.Instance.EndDebugDraw();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RefreshFoliageDetectConfig()
	{
		FoliageClusteredEffectManager.Instance.CacheFromConfig();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEffectInPoolEnabled(bool enable)
	{
		EffectGlobal.Instance.AllowEffectInPool = enable;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEffectOutPoolEnabled(bool enable)
	{
		EffectGlobal.Instance.AllowEffectOutPool = enable;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EnableSceneObjectWaterEffectShowDebugTrace(bool enable)
	{
		EffectGlobal.Instance.SceneObjectWaterEffectShowDebugTrace = enable;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetTsWriteTimeToCollectionEnabled(bool enable)
	{
		if (Info.Instance.IsGameRunning())
		{
			RenderDataManager.Instance.SetWriteTime(enable);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EffectCgMode(bool enable)
	{
		EffectGlobal.Instance.CgMode = enable;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static BP_ScreenEffectSystem_C GetScreenEffectSystem()
	{
		return ScreenEffectSystem.GetInstance();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ChangeMaterialTextures(AActor? actor, string assetPath)
	{
		if (actor == null)
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UKuroChangeMaterialsTextures>(assetPath, (Action<UKuroChangeMaterialsTextures, string>)((UKuroChangeMaterialsTextures? asset, string _) =>
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			if (asset == null || !((UnrealObject)asset).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Path", assetPath);
				buffer[1] = ("actor", actor);
				instance.Error((ELogModule)75, (ELogAuthor)26, "ChangeMaterialTextures失败，因为asset无效", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroChangeSkeletalMaterialsComponent.StaticClass()));
				UKuroChangeSkeletalMaterialsComponent val = (UKuroChangeSkeletalMaterialsComponent)(object)((componentByClass is UKuroChangeSkeletalMaterialsComponent) ? componentByClass : null);
				if (val == null)
				{
					AActor? val2 = actor;
					TSubclassOf<UActorComponent> val3 = TSubclassOf<UActorComponent>.op_Implicit(UKuroChangeSkeletalMaterialsComponent.StaticClass());
					FTransform val4 = new FTransform();
					UActorComponent val5 = val2.AddComponentByClass(val3, false, ref val4, false, default(FName));
					val = (UKuroChangeSkeletalMaterialsComponent)(object)((val5 is UKuroChangeSkeletalMaterialsComponent) ? val5 : null);
				}
				val.ChangeMaterialsWithDataAsset(asset);
			}
		}), 100, "js_undefined");
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Effect/EffectBlueprintFunctionLibrary.EffectBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public EffectBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public EffectBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected EffectBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_SetMaterialControllerDataSync_Implementation(__SetMaterialControllerDataSync_FunctionParams* __Params)
	{
		string materialDataPath = FString.ToString((void*)(&__Params->materialDataPath));
		SetMaterialControllerDataSync(__Params->entityId, materialDataPath, __Params->isGroup);
	}

	protected unsafe static void __CPPCALL_RecycleEffect_Implementation(__RecycleEffect_FunctionParams* __Params)
	{
		RecycleEffect(BuiltinUtils.GetOrCreateUObjectByNativePointer<EffectViewComponent>(__Params->view));
	}

	protected unsafe static void __CPPCALL_AddDebugLineFromPlayer_Implementation(__AddDebugLineFromPlayer_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__Params->__Result = AddDebugLineFromPlayer(__Params->location, __Params->color, __Params->width);
	}

	protected unsafe static void __CPPCALL_ClearDebugDraw_Implementation(__ClearDebugDraw_FunctionParams* __Params)
	{
		ClearDebugDraw();
	}

	protected unsafe static void __CPPCALL_ValidateKuroAnimNotify_Implementation(__ValidateKuroAnimNotify_FunctionParams* __Params)
	{
		UKuroAnimNotify orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroAnimNotify>(__Params->asset);
		__Params->__Result = ValidateKuroAnimNotify(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_ValidateKuroAnimNotifyState_Implementation(__ValidateKuroAnimNotifyState_FunctionParams* __Params)
	{
		UKuroAnimNotifyState orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroAnimNotifyState>(__Params->asset);
		__Params->__Result = ValidateKuroAnimNotifyState(orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_SetVisualizeCharacterWaterEffectTrace_Implementation(__SetVisualizeCharacterWaterEffectTrace_FunctionParams* __Params)
	{
		SetVisualizeCharacterWaterEffectTrace(__Params->enable);
	}

	protected unsafe static void __CPPCALL_SetEffectSpawnLogEnabled_Implementation(__SetEffectSpawnLogEnabled_FunctionParams* __Params)
	{
		SetEffectSpawnLogEnabled(__Params->enabled);
	}

	protected unsafe static void __CPPCALL_BeginDebugDrawFoliageDetect_Implementation(__BeginDebugDrawFoliageDetect_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		BeginDebugDrawFoliageDetect(__Params->color, __Params->width);
	}

	protected unsafe static void __CPPCALL_EndDebugDrawFoliageDetect_Implementation(__EndDebugDrawFoliageDetect_FunctionParams* __Params)
	{
		EndDebugDrawFoliageDetect();
	}

	protected unsafe static void __CPPCALL_RefreshFoliageDetectConfig_Implementation(__RefreshFoliageDetectConfig_FunctionParams* __Params)
	{
		RefreshFoliageDetectConfig();
	}

	protected unsafe static void __CPPCALL_SetEffectInPoolEnabled_Implementation(__SetEffectInPoolEnabled_FunctionParams* __Params)
	{
		SetEffectInPoolEnabled(__Params->enable);
	}

	protected unsafe static void __CPPCALL_SetEffectOutPoolEnabled_Implementation(__SetEffectOutPoolEnabled_FunctionParams* __Params)
	{
		SetEffectOutPoolEnabled(__Params->enable);
	}

	protected unsafe static void __CPPCALL_EnableSceneObjectWaterEffectShowDebugTrace_Implementation(__EnableSceneObjectWaterEffectShowDebugTrace_FunctionParams* __Params)
	{
		EnableSceneObjectWaterEffectShowDebugTrace(__Params->enable);
	}

	protected unsafe static void __CPPCALL_SetTsWriteTimeToCollectionEnabled_Implementation(__SetTsWriteTimeToCollectionEnabled_FunctionParams* __Params)
	{
		SetTsWriteTimeToCollectionEnabled(__Params->enable);
	}

	protected unsafe static void __CPPCALL_EffectCgMode_Implementation(__EffectCgMode_FunctionParams* __Params)
	{
		EffectCgMode(__Params->enable);
	}

	protected unsafe static void __CPPCALL_GetScreenEffectSystem_Implementation(__GetScreenEffectSystem_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		BP_ScreenEffectSystem_C screenEffectSystem = GetScreenEffectSystem();
		*num = ((screenEffectSystem != null) ? ((UnrealObject)screenEffectSystem).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_ChangeMaterialTextures_Implementation(__ChangeMaterialTextures_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		string assetPath = FString.ToString((void*)(&__Params->assetPath));
		ChangeMaterialTextures(orCreateUObjectByNativePointer, assetPath);
	}
}
