using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Core.World;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsExploreComponentBlueprintFunctionLibrary.TsExploreComponentBlueprintFunctionLibrary_C")]
public class TsExploreComponentBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CharacterGetHookLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int characterEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __MotorcycleGetHookLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CharacterGetInteractingHookEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int characterEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __MotorcycleGetInteractingHookEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CharacterGetInteractingHookType_FunctionParams
	{
		[FieldOffset(0)]
		public int characterEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __MotorcycleGetInteractingHookType_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __MotorcyclePullCollection_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __IsMotorcyclePullingCollectionWithProgress_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __MotorcycleCheckPullCollectionFinished_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __MotorcycleForceLockTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(4)]
		public int targetEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CharacterForceLockTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int characterEntityId;

		[FieldOffset(4)]
		public int targetEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CharacterCancelLockTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int characterEntityId;

		[FieldOffset(4)]
		public bool resetFocusTarget;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __MotorcycleGetFixHookParams_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(4)]
		public float speed;

		[FieldOffset(8)]
		public nint speedCurve;

		[FieldOffset(16)]
		public bool needQuat;

		[FieldOffset(32)]
		public FQuat targetQuat;

		[FieldOffset(48)]
		public nint quatCurve;

		[FieldOffset(56)]
		public nint __WorldContext;

		[FieldOffset(64)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetExploreComponentSyncEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public int entityId;

		[FieldOffset(4)]
		public bool enabled;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetCharacterFixHookBuffIdByTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int characterEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CharacterGetInteractingFixHookExitDistance_FunctionParams
	{
		[FieldOffset(0)]
		public int characterEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetMotorcyclePullCollectionBuffIdByTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __TransferRoleInteractingTargetToVehicle_FunctionParams
	{
		[FieldOffset(0)]
		public int roleEntityId;

		[FieldOffset(4)]
		public int vehicleEntityId;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetIsHookEndByInterrupt_FunctionParams
	{
		[FieldOffset(0)]
		public int motorcycleEntityId;

		[FieldOffset(4)]
		public bool isInterrupt;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsExploreComponentBlueprintFunctionLibrary.TsExploreComponentBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble CharacterGetHookLocation(int characterEntityId)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		CharacterExploreComponent component = EntitySystem.Instance.GetComponent<CharacterExploreComponent>(characterEntityId);
		GrapplingHookPointComponent grapplingHookPointComponent = component?.InteractingTarget;
		if (component == null || !((EntityComponent)component).Valid || grapplingHookPointComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CharacterEntityId", characterEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer[2] = ("EntityConfigId", grapplingHookPointComponent?.EntityConfigId);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 角色获取当前交互钩锁点坐标失败", (ReadOnlySpan<(string, object)>)buffer);
			return FVectorDouble.ZeroVector;
		}
		return grapplingHookPointComponent.HookLocation.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static FVectorDouble MotorcycleGetHookLocation(int motorcycleEntityId)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		GrapplingHookPointComponent grapplingHookPointComponent = component?.InteractingTarget;
		if (component == null || !((EntityComponent)component).Valid || grapplingHookPointComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MotorcycleEntityId", motorcycleEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer[2] = ("EntityConfigId", grapplingHookPointComponent?.EntityConfigId);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 摩托车获取当前交互钩锁点坐标失败", (ReadOnlySpan<(string, object)>)buffer);
			return FVectorDouble.ZeroVector;
		}
		return grapplingHookPointComponent.HookLocation.ToUeVector(false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int CharacterGetInteractingHookEntityId(int characterEntityId)
	{
		CharacterExploreComponent component = EntitySystem.Instance.GetComponent<CharacterExploreComponent>(characterEntityId);
		GrapplingHookPointComponent grapplingHookPointComponent = component?.InteractingTarget;
		if (component == null || !((EntityComponent)component).Valid || grapplingHookPointComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CharacterEntityId", characterEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer[2] = ("EntityConfigId", grapplingHookPointComponent?.EntityConfigId);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 摩托车获取当前交互钩锁点实体Id失败", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		return ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int MotorcycleGetInteractingHookEntityId(int motorcycleEntityId)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		GrapplingHookPointComponent grapplingHookPointComponent = component?.InteractingTarget;
		if (component == null || !((EntityComponent)component).Valid || grapplingHookPointComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MotorcycleEntityId", motorcycleEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer[2] = ("EntityConfigId", grapplingHookPointComponent?.EntityConfigId);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 摩托车获取当前交互钩锁点实体Id失败", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		return ((ObjectBase)((EntityComponent)grapplingHookPointComponent).Entity).Id;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static EHookInteractTypeBp CharacterGetInteractingHookType(int characterEntityId)
	{
		CharacterExploreComponent component = EntitySystem.Instance.GetComponent<CharacterExploreComponent>(characterEntityId);
		GrapplingHookPointComponent grapplingHookPointComponent = component?.InteractingTarget;
		if (component == null || !((EntityComponent)component).Valid || grapplingHookPointComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CharacterEntityId", characterEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer[2] = ("EntityConfigId", grapplingHookPointComponent?.EntityConfigId);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 角色获取当前交互物类型失败", (ReadOnlySpan<(string, object)>)buffer);
			return EHookInteractTypeBp.FixedPointHook;
		}
		return grapplingHookPointComponent.GetHookInteractTypeBp();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static EHookInteractTypeBp MotorcycleGetInteractingHookType(int motorcycleEntityId)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		GrapplingHookPointComponent grapplingHookPointComponent = component?.InteractingTarget;
		if (component == null || !((EntityComponent)component).Valid || grapplingHookPointComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MotorcycleEntityId", motorcycleEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer[2] = ("EntityConfigId", grapplingHookPointComponent?.EntityConfigId);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 摩托车获取当前交互物类型失败", (ReadOnlySpan<(string, object)>)buffer);
			return EHookInteractTypeBp.FixedPointHook;
		}
		return grapplingHookPointComponent.GetHookInteractTypeBp();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool MotorcyclePullCollection(int motorcycleEntityId)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.TryPullCollection();
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool IsMotorcyclePullingCollectionWithProgress(int motorcycleEntityId)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.PullingTarget?.PullCollectionWithProgress ?? false;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool MotorcycleCheckPullCollectionFinished(int motorcycleEntityId)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MotorcycleEntityId", motorcycleEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer[2] = ("EntityConfigId", component?.PullingTarget?.EntityConfigId);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 检查摩托车拉取采集物是否完成失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return component.PullingTarget?.MoveFinish ?? true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool MotorcycleForceLockTarget(int motorcycleEntityId, int targetEntityId)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		GrapplingHookPointComponent component2 = EntitySystem.Instance.GetComponent<GrapplingHookPointComponent>(targetEntityId);
		if (component == null || !((EntityComponent)component).Valid || component2 == null || !((EntityComponent)component2).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MotorcycleEntityId", motorcycleEntityId);
			buffer[1] = ("TargetEntityId", targetEntityId);
			buffer[2] = ("TargetEntityConfigId", component2?.EntityConfigId);
			instance.Error((ELogModule)109, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 摩托车强制锁定目标失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return component.ForceLockTarget(component2, "MotorcycleForceLockTarget");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool CharacterForceLockTarget(int characterEntityId, int targetEntityId)
	{
		CharacterExploreComponent component = EntitySystem.Instance.GetComponent<CharacterExploreComponent>(characterEntityId);
		GrapplingHookPointComponent component2 = EntitySystem.Instance.GetComponent<GrapplingHookPointComponent>(targetEntityId);
		if (component == null || !((EntityComponent)component).Valid || component2 == null || !((EntityComponent)component2).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CharacterEntityId", characterEntityId);
			buffer[1] = ("TargetEntityId", targetEntityId);
			buffer[2] = ("TargetEntityConfigId", component2?.EntityConfigId);
			instance.Error((ELogModule)109, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 角色强制锁定目标失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return component.ForceLockTarget(component2, "CharacterForceLockTarget");
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool CharacterCancelLockTarget(int characterEntityId, bool resetFocusTarget)
	{
		CharacterExploreComponent component = EntitySystem.Instance.GetComponent<CharacterExploreComponent>(characterEntityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 角色取消锁定目标失败", new ReadOnlySpan<(string, object)>(("CharacterEntityId", (object)characterEntityId)));
			return false;
		}
		component.CancelLockTarget("CharacterCancelLockTarget", resetFocusTarget);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool MotorcycleGetFixHookParams(int motorcycleEntityId, ref float speed, ref UCurveFloat? speedCurve, ref bool needQuat, ref FQuat targetQuat, ref UCurveFloat? quatCurve)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		GrapplingHookPointComponent grapplingHookPointComponent = component?.InteractingTarget;
		if (component == null || !((EntityComponent)component).Valid || grapplingHookPointComponent == null || !((EntityComponent)grapplingHookPointComponent).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MotorcycleEntityId", motorcycleEntityId);
			buffer[1] = ("TargetEntityConfigId", grapplingHookPointComponent?.EntityConfigId);
			instance.Error((ELogModule)109, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 摩托车获取钩锁配置失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		grapplingHookPointComponent.GetMotorcycleFixHookParams(ref speed, ref speedCurve, ref needQuat, ref targetQuat, ref quatCurve);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetExploreComponentSyncEnabled(int entityId, bool enabled)
	{
		BaseExploreComponent component = EntitySystem.Instance.GetComponent<BaseExploreComponent>(entityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 探索组件同步开关设置失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", entityId);
			buffer2[1] = ("SyncEnabled(Before)", component.SyncEnabled);
			buffer2[2] = ("SyncEnabled(After))", enabled);
			instance2.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 探索组件同步开关", (ReadOnlySpan<(string, object)>)buffer2);
			component.SyncEnabled = enabled;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long GetCharacterFixHookBuffIdByTarget(int characterEntityId)
	{
		CharacterExploreComponent component = EntitySystem.Instance.GetComponent<CharacterExploreComponent>(characterEntityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CharacterEntityId", characterEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 角色获取定点钩锁BuffId失败", (ReadOnlySpan<(string, object)>)buffer);
			return 0L;
		}
		return component.GetFixHookBuffIdByTarget();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static float CharacterGetInteractingFixHookExitDistance(int characterEntityId)
	{
		CharacterExploreComponent component = EntitySystem.Instance.GetComponent<CharacterExploreComponent>(characterEntityId);
		GrapplingHookPointComponent grapplingHookPointComponent = component?.InteractingTarget;
		if (component == null || !((EntityComponent)component).Valid || grapplingHookPointComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CharacterEntityId", characterEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			buffer[2] = ("EntityConfigId", grapplingHookPointComponent?.EntityConfigId);
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 角色获取当前交互定点钩锁退出距离失败", (ReadOnlySpan<(string, object)>)buffer);
			return 0f;
		}
		IHookInteractType? hookInteractConfig = grapplingHookPointComponent.GetHookInteractConfig();
		IHookInteractType? obj = ((hookInteractConfig is IFixedPointHook) ? hookInteractConfig : null);
		return ((obj != null) ? ((IFixedPointHook)obj).ExitDistance : ((float?)null)).GetValueOrDefault();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static long GetMotorcyclePullCollectionBuffIdByTarget(int motorcycleEntityId)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MotorcycleEntityId", motorcycleEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 摩托车获取拉取采集物BuffId失败", (ReadOnlySpan<(string, object)>)buffer);
			return 0L;
		}
		return component.GetPullCollectionBuffIdByTarget();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool TransferRoleInteractingTargetToVehicle(int roleEntityId, int vehicleEntityId)
	{
		CharacterExploreComponent component = EntitySystem.Instance.GetComponent<CharacterExploreComponent>(roleEntityId);
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		GrapplingHookPointComponent grapplingHookPointComponent = component.InteractingTarget;
		if (grapplingHookPointComponent == null)
		{
			grapplingHookPointComponent = component.FocusTarget;
		}
		if (grapplingHookPointComponent == null)
		{
			return false;
		}
		MotorcycleExploreComponent component2 = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(vehicleEntityId);
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		component2.SetFocusTarget(grapplingHookPointComponent);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected static void SetIsHookEndByInterrupt(int motorcycleEntityId, bool isInterrupt)
	{
		MotorcycleExploreComponent component = EntitySystem.Instance.GetComponent<MotorcycleExploreComponent>(motorcycleEntityId);
		if (component != null && ((EntityComponent)component).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MotorcycleEntityId", motorcycleEntityId);
			buffer[1] = ("ExploreComponent", (component != null) ? new bool?(((EntityComponent)component).Valid) : ((bool?)null));
			instance.Info((ELogModule)29, (ELogAuthor)80, "[TsExploreComponentBlueprintFunctionLibrary] 摩托车设置钩锁打断标志", (ReadOnlySpan<(string, object)>)buffer);
			component.SetIsHookEndByInterruptProxy(isInterrupt);
		}
	}

	protected static FVectorDouble GetManipulateInteractTargetLocation(int entityId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		SceneItemExploreInteractComponent? sceneItemExploreInteractComponent = EntitySystem.Instance.GetComponent<CharacterManipulateInteractComponent>(entityId)?.GetCurrentTarget;
		return ((sceneItemExploreInteractComponent != null) ? ((EntityComponent)sceneItemExploreInteractComponent).Entity.GetComponent<BaseActorComponent>() : null)?.ActorLocation ?? FVectorDouble.ZeroVector;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Utils/TsExploreComponentBlueprintFunctionLibrary.TsExploreComponentBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsExploreComponentBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsExploreComponentBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsExploreComponentBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_CharacterGetHookLocation_Implementation(__CharacterGetHookLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, CharacterGetHookLocation(__Params->characterEntityId));
	}

	protected unsafe static void __CPPCALL_MotorcycleGetHookLocation_Implementation(__MotorcycleGetHookLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, MotorcycleGetHookLocation(__Params->motorcycleEntityId));
	}

	protected unsafe static void __CPPCALL_CharacterGetInteractingHookEntityId_Implementation(__CharacterGetInteractingHookEntityId_FunctionParams* __Params)
	{
		__Params->__Result = CharacterGetInteractingHookEntityId(__Params->characterEntityId);
	}

	protected unsafe static void __CPPCALL_MotorcycleGetInteractingHookEntityId_Implementation(__MotorcycleGetInteractingHookEntityId_FunctionParams* __Params)
	{
		__Params->__Result = MotorcycleGetInteractingHookEntityId(__Params->motorcycleEntityId);
	}

	protected unsafe static void __CPPCALL_CharacterGetInteractingHookType_Implementation(__CharacterGetInteractingHookType_FunctionParams* __Params)
	{
		__Params->__Result = (byte)CharacterGetInteractingHookType(__Params->characterEntityId);
	}

	protected unsafe static void __CPPCALL_MotorcycleGetInteractingHookType_Implementation(__MotorcycleGetInteractingHookType_FunctionParams* __Params)
	{
		__Params->__Result = (byte)MotorcycleGetInteractingHookType(__Params->motorcycleEntityId);
	}

	protected unsafe static void __CPPCALL_MotorcyclePullCollection_Implementation(__MotorcyclePullCollection_FunctionParams* __Params)
	{
		__Params->__Result = MotorcyclePullCollection(__Params->motorcycleEntityId);
	}

	protected unsafe static void __CPPCALL_IsMotorcyclePullingCollectionWithProgress_Implementation(__IsMotorcyclePullingCollectionWithProgress_FunctionParams* __Params)
	{
		__Params->__Result = IsMotorcyclePullingCollectionWithProgress(__Params->motorcycleEntityId);
	}

	protected unsafe static void __CPPCALL_MotorcycleCheckPullCollectionFinished_Implementation(__MotorcycleCheckPullCollectionFinished_FunctionParams* __Params)
	{
		__Params->__Result = MotorcycleCheckPullCollectionFinished(__Params->motorcycleEntityId);
	}

	protected unsafe static void __CPPCALL_MotorcycleForceLockTarget_Implementation(__MotorcycleForceLockTarget_FunctionParams* __Params)
	{
		__Params->__Result = MotorcycleForceLockTarget(__Params->motorcycleEntityId, __Params->targetEntityId);
	}

	protected unsafe static void __CPPCALL_CharacterForceLockTarget_Implementation(__CharacterForceLockTarget_FunctionParams* __Params)
	{
		__Params->__Result = CharacterForceLockTarget(__Params->characterEntityId, __Params->targetEntityId);
	}

	protected unsafe static void __CPPCALL_CharacterCancelLockTarget_Implementation(__CharacterCancelLockTarget_FunctionParams* __Params)
	{
		__Params->__Result = CharacterCancelLockTarget(__Params->characterEntityId, __Params->resetFocusTarget);
	}

	protected unsafe static void __CPPCALL_MotorcycleGetFixHookParams_Implementation(__MotorcycleGetFixHookParams_FunctionParams* __Params)
	{
		UCurveFloat speedCurve = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(__Params->speedCurve);
		UCurveFloat quatCurve = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCurveFloat>(__Params->quatCurve);
		__Params->__Result = MotorcycleGetFixHookParams(__Params->motorcycleEntityId, ref __Params->speed, ref speedCurve, ref __Params->needQuat, ref __Params->targetQuat, ref quatCurve);
		__Params->speedCurve = ((speedCurve != null) ? ((UnrealObject)speedCurve).NativePtr : 0);
		__Params->quatCurve = ((quatCurve != null) ? ((UnrealObject)quatCurve).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_SetExploreComponentSyncEnabled_Implementation(__SetExploreComponentSyncEnabled_FunctionParams* __Params)
	{
		SetExploreComponentSyncEnabled(__Params->entityId, __Params->enabled);
	}

	protected unsafe static void __CPPCALL_GetCharacterFixHookBuffIdByTarget_Implementation(__GetCharacterFixHookBuffIdByTarget_FunctionParams* __Params)
	{
		__Params->__Result = GetCharacterFixHookBuffIdByTarget(__Params->characterEntityId);
	}

	protected unsafe static void __CPPCALL_CharacterGetInteractingFixHookExitDistance_Implementation(__CharacterGetInteractingFixHookExitDistance_FunctionParams* __Params)
	{
		__Params->__Result = CharacterGetInteractingFixHookExitDistance(__Params->characterEntityId);
	}

	protected unsafe static void __CPPCALL_GetMotorcyclePullCollectionBuffIdByTarget_Implementation(__GetMotorcyclePullCollectionBuffIdByTarget_FunctionParams* __Params)
	{
		__Params->__Result = GetMotorcyclePullCollectionBuffIdByTarget(__Params->motorcycleEntityId);
	}

	protected unsafe static void __CPPCALL_TransferRoleInteractingTargetToVehicle_Implementation(__TransferRoleInteractingTargetToVehicle_FunctionParams* __Params)
	{
		__Params->__Result = TransferRoleInteractingTargetToVehicle(__Params->roleEntityId, __Params->vehicleEntityId);
	}

	protected unsafe static void __CPPCALL_SetIsHookEndByInterrupt_Implementation(__SetIsHookEndByInterrupt_FunctionParams* __Params)
	{
		SetIsHookEndByInterrupt(__Params->motorcycleEntityId, __Params->isInterrupt);
	}
}
