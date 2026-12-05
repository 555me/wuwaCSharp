using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Effect.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Data;
using CSharpScript.Game.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Effect/TsEffectFunctionLibrary.TsEffectFunctionLibrary_C")]
public class TsEffectFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __SpawnEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint worldContext;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public FString path;

		[FieldOffset(32)]
		public FTransformDouble transform;

		[FieldOffset(96)]
		public FString reason;

		[FieldOffset(112)]
		public byte playType;

		[FieldOffset(113)]
		public bool disablePostProcess;

		[FieldOffset(120)]
		public nint __WorldContext;

		[FieldOffset(128)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __SpawnEffectAttachToBone_FunctionParams
	{
		[FieldOffset(0)]
		public nint worldContext;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public nint skeletalMeshComponent;

		[FieldOffset(24)]
		public FName socketName;

		[FieldOffset(40)]
		public FString path;

		[FieldOffset(64)]
		public FTransformDouble transform;

		[FieldOffset(128)]
		public FString reason;

		[FieldOffset(144)]
		public byte playType;

		[FieldOffset(145)]
		public bool disablePostProcess;

		[FieldOffset(152)]
		public nint __WorldContext;

		[FieldOffset(160)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __SpawnEffectUI_FunctionParams
	{
		[FieldOffset(0)]
		public nint worldContext;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public FString path;

		[FieldOffset(32)]
		public FTransformDouble transform;

		[FieldOffset(96)]
		public FString reason;

		[FieldOffset(112)]
		public nint __WorldContext;

		[FieldOffset(120)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SpawnEffectWithActor_FunctionParams
	{
		[FieldOffset(0)]
		public nint worldContext;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public nint effectActor;

		[FieldOffset(24)]
		public FString path;

		[FieldOffset(40)]
		public FString reason;

		[FieldOffset(56)]
		public byte playType;

		[FieldOffset(57)]
		public byte effectType;

		[FieldOffset(58)]
		public bool disablePostProcess;

		[FieldOffset(64)]
		public nint __WorldContext;

		[FieldOffset(72)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InitializeWithPreview_FunctionParams
	{
		[FieldOffset(0)]
		public bool refresh;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EffectHandleIsValid_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __StopEffect_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public FString reason;

		[FieldOffset(32)]
		public bool immediately;

		[FieldOffset(33)]
		public bool destroyActor;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __StopAndDestroyEffect_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public FString reason;

		[FieldOffset(32)]
		public bool immediately;

		[FieldOffset(40)]
		public nint __WorldContext;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __PlayEffect_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint callObject;

		[FieldOffset(16)]
		public FString reason;

		[FieldOffset(32)]
		public nint __WorldContext;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __SetEffectParameterNiagara_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public byte userParameterFloat;

		[FieldOffset(24)]
		public byte userParameterColor;

		[FieldOffset(40)]
		public byte userParameterVector;

		[FieldOffset(56)]
		public byte materialParameterFloat;

		[FieldOffset(72)]
		public byte materialParameterColor;

		[FieldOffset(88)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EditorTickHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(4)]
		public float delta;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetEffectActor_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint __WorldContext;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AttachEffectActorToActor_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint parent;

		[FieldOffset(16)]
		public FName socketName;

		[FieldOffset(28)]
		public byte locationRule;

		[FieldOffset(29)]
		public byte rotationRule;

		[FieldOffset(30)]
		public byte scaleRule;

		[FieldOffset(31)]
		public bool bWeldSimulatedBodies;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AttachEffectActorToComponent_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint parent;

		[FieldOffset(16)]
		public FName socketName;

		[FieldOffset(28)]
		public byte locationRule;

		[FieldOffset(29)]
		public byte rotationRule;

		[FieldOffset(30)]
		public byte scaleRule;

		[FieldOffset(31)]
		public bool bWeldSimulatedBodies;

		[FieldOffset(32)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetEffectActorRelativeLocation_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public FVectorDouble newRelativeLocation;

		[FieldOffset(32)]
		public bool bSweep;

		[FieldOffset(33)]
		public bool bTeleport;

		[FieldOffset(40)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEffectHiddenInGame_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(4)]
		public bool value;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEffectIgnoreVisibilityOptimize_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(4)]
		public bool ignore;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetEffectStoppingTime_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(4)]
		public bool stoppingTime;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetGlobalStoppingTime_FunctionParams
	{
		[FieldOffset(0)]
		public bool stoppingTime;

		[FieldOffset(4)]
		public float playTime;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetPublicToSequence_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint actor;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetSimulateFromSequence_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public nint actor;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Effect/TsEffectFunctionLibrary.TsEffectFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int SpawnEffect(UObject worldContext, UObject callObject, string path, FTransformDouble transform, string reason, EEffectPlay playType, bool disablePostProcess = false)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Path", path);
			buffer[1] = ("Reason", reason);
			instance.Error((ELogModule)77, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffect失败，因为CallObject无效", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		if (string.IsNullOrEmpty(reason))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer2[1] = ("Reason", reason);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffectWithActor的Reason不能使用undefined", (ReadOnlySpan<(string, object)>)buffer2);
			return 0;
		}
		if (reason.Length < 4)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer3[1] = ("Reason", reason);
			buffer3[2] = ("限制的字符数量", 4);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffectWithActor的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer3);
			return 0;
		}
		string reason2 = "[蓝图:" + ((UnrealUObject)callObject).GetName() + "] " + reason;
		int? num = EffectSystem.Instance.SpawnEffect(worldContext, new Nullable(transform), path, reason2, new EffectContext(null, callObject, disablePostProcess));
		return num.GetValueOrDefault();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int SpawnEffectAttachToBone(UObject worldContext, UObject callObject, USkeletalMeshComponent skeletalMeshComponent, FName socketName, string path, FTransformDouble transform, string reason, EEffectPlay playType, bool disablePostProcess = false)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		if (skeletalMeshComponent == null || !((UnrealObject)skeletalMeshComponent).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Path", path);
			buffer[1] = ("Reason", reason);
			instance.Error((ELogModule)77, (ELogAuthor)104, "TsEffectFunctionLibrary.SpawnEffectAttachToBone失败，因为SkeletalMeshComponent无效", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		if (!((USceneComponent)skeletalMeshComponent).DoesSocketExist(socketName) && ((USkinnedMeshComponent)skeletalMeshComponent).GetBoneIndex(socketName) < 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Path", path);
			buffer2[1] = ("SocketName", socketName);
			buffer2[2] = ("Reason", reason);
			instance2.Error((ELogModule)77, (ELogAuthor)104, "TsEffectFunctionLibrary.SpawnEffectAttachToBone失败，因为SocketName无效", (ReadOnlySpan<(string, object)>)buffer2);
			return 0;
		}
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("Path", path);
			buffer3[1] = ("Reason", reason);
			instance3.Error((ELogModule)77, (ELogAuthor)104, "TsEffectFunctionLibrary.SpawnEffectAttachToBone失败，因为CallObject无效", (ReadOnlySpan<(string, object)>)buffer3);
			return 0;
		}
		if (string.IsNullOrEmpty(reason))
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer4[1] = ("Reason", reason);
			instance4.Error((ELogModule)9, (ELogAuthor)104, "TsEffectFunctionLibrary.SpawnEffectAttachToBone的Reason不能使用undefined", (ReadOnlySpan<(string, object)>)buffer4);
			return 0;
		}
		if (reason.Length < 4)
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer5 = default;
			buffer5[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer5[1] = ("Reason", reason);
			buffer5[2] = ("限制的字符数量", 4);
			instance5.Error((ELogModule)9, (ELogAuthor)104, "TsEffectFunctionLibrary.SpawnEffectAttachToBone的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer5);
			return 0;
		}
		string reason2 = "[蓝图:" + ((UnrealUObject)callObject).GetName() + "] " + reason;
		int num = EffectSystem.Instance.SpawnEffect(worldContext, new Nullable(transform), path, reason2, new EffectContext(null, callObject, disablePostProcess));
		if (!EffectSystem.Instance.IsValid(num))
		{
			return 0;
		}
		EffectSystem.Instance.GetEffectActor(num).K2_AttachToComponent((USceneComponent?)(object)skeletalMeshComponent, socketName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
		return num;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int SpawnEffectUI(UObject worldContext, UObject callObject, string path, FTransformDouble transform, string reason)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Path", path);
			buffer[1] = ("Reason", reason);
			instance.Error((ELogModule)77, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffectUI失败，因为CallObject无效", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		if (string.IsNullOrEmpty(reason))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer2[1] = ("Reason", reason);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffectUI的Reason不能使用undefined", (ReadOnlySpan<(string, object)>)buffer2);
			return 0;
		}
		if (reason.Length < 4)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer3[1] = ("Reason", reason);
			buffer3[2] = ("限制的字符数量", 4);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffectUI的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer3);
			return 0;
		}
		string reason2 = "[蓝图:" + ((UnrealUObject)callObject).GetName() + "] " + reason;
		int? num = EffectSystem.Instance.SpawnEffect(worldContext, new Nullable(transform), path, reason2, new EffectContext(null, callObject), EEffectType.UiScene3D);
		return num.GetValueOrDefault();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static int SpawnEffectWithActor(UObject worldContext, UObject callObject, AActor effectActor, string path, string reason, EEffectPlay playType, AkiClient.Game.Aki.Data.Effect.Struct.EEffectType effectType, bool disablePostProcess = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType(worldContext);
		if ((int)worldType != 2 && (int)worldType != 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Path", path);
			buffer[1] = ("Reason", reason);
			instance.Error((ELogModule)77, (ELogAuthor)30, "TsEffectFunctionLibrary.SpawnEffectWithActor仅能于编辑时调用", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		if (effectActor == null || !((UnrealObject)effectActor).IsValid())
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffectWithActor失败，因为effectActor参数无效", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
			return 0;
		}
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", ((UnrealUObject)effectActor).GetName());
			buffer2[1] = ("Reason", reason);
			instance2.Error((ELogModule)77, (ELogAuthor)3, "SpawnEffectWithActor失败，因为CallObject无效", (ReadOnlySpan<(string, object)>)buffer2);
			return 0;
		}
		if (string.IsNullOrEmpty(reason))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer3[1] = ("Reason", reason);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffectWithActor的Reason不能使用undefined", (ReadOnlySpan<(string, object)>)buffer3);
			return 0;
		}
		if (reason.Length < 4)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer4[1] = ("Reason", reason);
			buffer4[2] = ("限制的字符数量", 4);
			instance4.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.SpawnEffectWithActor的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer4);
			return 0;
		}
		string reason2 = "[蓝图:" + ((UnrealUObject)callObject).GetName() + "] " + reason;
		return EffectSystem.Instance.SpawnEffectWithActor(worldContext, effectActor, path, reason2, autoPlay: true, new EffectContext(null, callObject, disablePostProcess), isExternalActor: false, (EEffectType)effectType);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void InitializeWithPreview(bool refresh)
	{
		EffectSystem.Instance.InitializeWithPreview(refresh);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool EffectHandleIsValid(int handle)
	{
		return EffectSystem.Instance.IsValid(handle);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool StopEffect(int handle, UObject callObject, string reason, bool immediately, bool destroyActor)
	{
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("Handle", handle);
			instance.Error((ELogModule)77, (ELogAuthor)3, "CallObject无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (string.IsNullOrEmpty(reason))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer2[1] = ("Reason", reason);
			buffer2[2] = ("Handle", handle);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.StopEffect的Reason不能使用undefined", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (reason.Length < 4)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer3[1] = ("Reason", reason);
			buffer3[2] = ("限制的字符数量", 4);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.StopEffect的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		if (handle == 0)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("CallObject", ((UnrealUObject)callObject).GetName());
			buffer4[1] = ("Reason", reason);
			buffer4[2] = ("Handle", handle);
			instance4.Error((ELogModule)77, (ELogAuthor)3, "特效句柄无效", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		string reason2 = "[蓝图:" + ((UnrealUObject)callObject).GetName() + "] " + reason;
		return EffectSystem.Instance.StopEffectById(handle, reason2, immediately);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool StopAndDestroyEffect(int handle, UObject callObject, string reason, bool immediately)
	{
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("Handle", handle);
			instance.Error((ELogModule)77, (ELogAuthor)3, "CallObject无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (string.IsNullOrEmpty(reason))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer2[1] = ("Reason", reason);
			buffer2[2] = ("Handle", handle);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.StopAndDestroyEffect的Reason不能使用undefined", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (reason.Length < 4)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer3[1] = ("Reason", reason);
			buffer3[2] = ("限制的字符数量", 4);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.StopAndDestroyEffect的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		if (handle == 0)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("CallObject", ((UnrealUObject)callObject).GetName());
			buffer4[1] = ("Reason", reason);
			buffer4[2] = ("Handle", handle);
			instance4.Error((ELogModule)77, (ELogAuthor)81, "特效句柄无效", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		string reason2 = "[蓝图:" + ((UnrealUObject)callObject).GetName() + "] " + reason;
		return EffectSystem.Instance.StopEffectById(handle, reason2, immediately, true);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static bool PlayEffect(int handle, UObject callObject, string reason)
	{
		if (callObject == null || !((UnrealObject)callObject).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("Handle", handle);
			instance.Error((ELogModule)77, (ELogAuthor)3, "CallObject无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (string.IsNullOrEmpty(reason))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer2[1] = ("Reason", reason);
			buffer2[2] = ("Handle", handle);
			instance2.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.PlayEffect的Reason不能使用undefined", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (reason.Length < 4)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("蓝图对象", ((UnrealUObject)callObject).GetName());
			buffer3[1] = ("Reason", reason);
			buffer3[2] = ("限制的字符数量", 4);
			instance3.Error((ELogModule)9, (ELogAuthor)3, "TsEffectFunctionLibrary.PlayEffect的Reason字符串长度必须大于等于限制字符数量", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		if (handle == 0)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("CallObject", ((UnrealUObject)callObject).GetName());
			buffer4[1] = ("Reason", reason);
			buffer4[2] = ("Handle", handle);
			instance4.Error((ELogModule)77, (ELogAuthor)3, "特效句柄无效", (ReadOnlySpan<(string, object)>)buffer4);
			return false;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEffectParameterNiagara(int handle, ref TArray<SEffectFloatParameter>? userParameterFloat, ref TArray<SEffectColorParameter>? userParameterColor, ref TArray<SEffectVectorParameter>? userParameterVector, ref TArray<SEffectFloatParameter>? materialParameterFloat, ref TArray<SEffectColorParameter>? materialParameterColor)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		if (handle == 0)
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)26, "特效句柄无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		if (userParameterFloat != null)
		{
			TArray<SEffectFloatParameter> val = userParameterFloat;
			int num = val.Num();
			if (num > 0)
			{
				effectParameterNiagara.UserParameterFloat = new List<(FName, float)>();
				for (int i = 0; i < num; i++)
				{
					SEffectFloatParameter sEffectFloatParameter = val.Get(i);
					effectParameterNiagara.UserParameterFloat.Add((sEffectFloatParameter.Name, sEffectFloatParameter.Value));
				}
			}
		}
		if (userParameterColor != null)
		{
			TArray<SEffectColorParameter> val2 = userParameterColor;
			int num2 = val2.Num();
			if (num2 > 0)
			{
				effectParameterNiagara.UserParameterColor = new List<(FName, FLinearColor)>();
				for (int j = 0; j < num2; j++)
				{
					SEffectColorParameter sEffectColorParameter = val2.Get(j);
					effectParameterNiagara.UserParameterColor.Add((sEffectColorParameter.Name, sEffectColorParameter.Value));
				}
			}
		}
		if (userParameterVector != null)
		{
			TArray<SEffectVectorParameter> val3 = userParameterVector;
			int num3 = val3.Num();
			if (num3 > 0)
			{
				effectParameterNiagara.UserParameterVector = new List<(FName, FVector)>();
				for (int k = 0; k < num3; k++)
				{
					SEffectVectorParameter sEffectVectorParameter = val3.Get(k);
					effectParameterNiagara.UserParameterVector.Add((sEffectVectorParameter.Name, sEffectVectorParameter.Value));
				}
			}
		}
		if (materialParameterFloat != null)
		{
			TArray<SEffectFloatParameter> val4 = materialParameterFloat;
			int num4 = val4.Num();
			if (num4 > 0)
			{
				effectParameterNiagara.MaterialParameterFloat = new List<(FName, float)>();
				for (int l = 0; l < num4; l++)
				{
					SEffectFloatParameter sEffectFloatParameter2 = val4.Get(l);
					effectParameterNiagara.MaterialParameterFloat.Add((sEffectFloatParameter2.Name, sEffectFloatParameter2.Value));
				}
			}
		}
		if (materialParameterColor != null)
		{
			TArray<SEffectColorParameter> val5 = materialParameterColor;
			int num5 = val5.Num();
			if (num5 > 0)
			{
				effectParameterNiagara.MaterialParameterColor = new List<(FName, FLinearColor)>();
				for (int m = 0; m < num5; m++)
				{
					SEffectColorParameter sEffectColorParameter2 = val5.Get(m);
					effectParameterNiagara.MaterialParameterColor.Add((sEffectColorParameter2.Name, sEffectColorParameter2.Value));
				}
			}
		}
		EffectSystem.Instance.SetEffectParameterNiagara(handle, effectParameterNiagara);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void EditorTickHandle(int handle, float delta)
	{
		EffectSystem.Instance.TickHandleInEditor(handle, delta);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static AActor? GetEffectActor(int handle)
	{
		return EffectSystem.Instance.GetSureEffectActor(handle);
	}

	public static bool? GetPlayType(EEffectPlay playType)
	{
		return playType switch
		{
			EEffectPlay.Play => (bool?)true, 
			EEffectPlay.DoNotPlay => false, 
			_ => null, 
		};
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AttachEffectActorToActor(int handle, AActor parent, FName socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (EffectSystem.Instance.IsValid(handle) && parent != null)
		{
			EffectSystem.Instance.GetEffectActor(handle).K2_AttachToActor(parent, new Nullable(socketName), locationRule, rotationRule, scaleRule, bWeldSimulatedBodies);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void AttachEffectActorToComponent(int handle, USceneComponent parent, FName socketName, EAttachmentRule locationRule, EAttachmentRule rotationRule, EAttachmentRule scaleRule, bool bWeldSimulatedBodies)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (EffectSystem.Instance.IsValid(handle) && parent != null)
		{
			EffectSystem.Instance.GetEffectActor(handle).K2_AttachToComponent(parent, socketName, locationRule, rotationRule, scaleRule, bWeldSimulatedBodies);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEffectActorRelativeLocation(int handle, FVectorDouble newRelativeLocation, bool bSweep, bool bTeleport)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (EffectSystem.Instance.IsValid(handle))
		{
			EffectSystem.Instance.GetEffectActor(handle).D_K2_SetActorRelativeLocation(in newRelativeLocation, bSweep, ref WorldGlobal.SweepHitResult, bTeleport);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEffectHiddenInGame(int handle, bool value)
	{
		if (EffectSystem.Instance.IsValid(handle))
		{
			EffectSystem.Instance.SetEffectHidden(handle, value, "TsEffectFunctionLibrary.SetEffectHiddenInGame");
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEffectIgnoreVisibilityOptimize(int handle, bool ignore)
	{
		if (!EffectSystem.Instance.IsValid(handle))
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)37, "设置EffectIgnoreVisibilityOptimize，句柄失效", new ReadOnlySpan<(string, object)>(("handle", (object)handle)));
		}
		else
		{
			EffectSystem.Instance.SetEffectIgnoreVisibilityOptimize(handle, ignore);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetEffectStoppingTime(int handle, bool stoppingTime)
	{
		if (!EffectSystem.Instance.IsValid(handle))
		{
			Log.Instance.Warn((ELogModule)77, (ELogAuthor)37, "设置EffectStoppingTime，句柄失效", new ReadOnlySpan<(string, object)>(("handle", (object)handle)));
		}
		else
		{
			EffectSystem.Instance.SetEffectStoppingTime(handle, stoppingTime);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetGlobalStoppingTime(bool stoppingTime, float playTime)
	{
		EffectSystem.Instance.SetGlobalStoppingTime(stoppingTime, playTime);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetPublicToSequence(int handle, BP_EffectActor_C actor)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetSimulateFromSequence(int handle, BP_EffectActor_C actor)
	{
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Effect/TsEffectFunctionLibrary.TsEffectFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsEffectFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsEffectFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsEffectFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_SpawnEffect_Implementation(__SpawnEffect_FunctionParams* __Params)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->worldContext);
		UObject orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		string path = FString.ToString((void*)(&__Params->path));
		string reason = FString.ToString((void*)(&__Params->reason));
		EEffectPlay playType = (EEffectPlay)__Params->playType;
		__Params->__Result = SpawnEffect(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, path, __Params->transform, reason, playType, __Params->disablePostProcess);
	}

	protected unsafe static void __CPPCALL_SpawnEffectAttachToBone_Implementation(__SpawnEffectAttachToBone_FunctionParams* __Params)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->worldContext);
		UObject orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		USkeletalMeshComponent orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->skeletalMeshComponent);
		string path = FString.ToString((void*)(&__Params->path));
		string reason = FString.ToString((void*)(&__Params->reason));
		EEffectPlay playType = (EEffectPlay)__Params->playType;
		__Params->__Result = SpawnEffectAttachToBone(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, orCreateUObjectByNativePointer3, __Params->socketName, path, __Params->transform, reason, playType, __Params->disablePostProcess);
	}

	protected unsafe static void __CPPCALL_SpawnEffectUI_Implementation(__SpawnEffectUI_FunctionParams* __Params)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->worldContext);
		UObject orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		string path = FString.ToString((void*)(&__Params->path));
		string reason = FString.ToString((void*)(&__Params->reason));
		__Params->__Result = SpawnEffectUI(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, path, __Params->transform, reason);
	}

	protected unsafe static void __CPPCALL_SpawnEffectWithActor_Implementation(__SpawnEffectWithActor_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->worldContext);
		UObject orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		AActor orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->effectActor);
		string path = FString.ToString((void*)(&__Params->path));
		string reason = FString.ToString((void*)(&__Params->reason));
		EEffectPlay playType = (EEffectPlay)__Params->playType;
		AkiClient.Game.Aki.Data.Effect.Struct.EEffectType effectType = (AkiClient.Game.Aki.Data.Effect.Struct.EEffectType)__Params->effectType;
		__Params->__Result = SpawnEffectWithActor(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, orCreateUObjectByNativePointer3, path, reason, playType, effectType, __Params->disablePostProcess);
	}

	protected unsafe static void __CPPCALL_InitializeWithPreview_Implementation(__InitializeWithPreview_FunctionParams* __Params)
	{
		InitializeWithPreview(__Params->refresh);
	}

	protected unsafe static void __CPPCALL_EffectHandleIsValid_Implementation(__EffectHandleIsValid_FunctionParams* __Params)
	{
		__Params->__Result = EffectHandleIsValid(__Params->handle);
	}

	protected unsafe static void __CPPCALL_StopEffect_Implementation(__StopEffect_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		string reason = FString.ToString((void*)(&__Params->reason));
		__Params->__Result = StopEffect(__Params->handle, orCreateUObjectByNativePointer, reason, __Params->immediately, __Params->destroyActor);
	}

	protected unsafe static void __CPPCALL_StopAndDestroyEffect_Implementation(__StopAndDestroyEffect_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		string reason = FString.ToString((void*)(&__Params->reason));
		__Params->__Result = StopAndDestroyEffect(__Params->handle, orCreateUObjectByNativePointer, reason, __Params->immediately);
	}

	protected unsafe static void __CPPCALL_PlayEffect_Implementation(__PlayEffect_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->callObject);
		string reason = FString.ToString((void*)(&__Params->reason));
		__Params->__Result = PlayEffect(__Params->handle, orCreateUObjectByNativePointer, reason);
	}

	protected unsafe static void __CPPCALL_SetEffectParameterNiagara_Implementation(__SetEffectParameterNiagara_FunctionParams* __Params)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		TArray<SEffectFloatParameter> userParameterFloat = new TArray<SEffectFloatParameter>((nint)(&__Params->userParameterFloat), true, true);
		TArray<SEffectColorParameter> userParameterColor = new TArray<SEffectColorParameter>((nint)(&__Params->userParameterColor), true, true);
		TArray<SEffectVectorParameter> userParameterVector = new TArray<SEffectVectorParameter>((nint)(&__Params->userParameterVector), true, true);
		TArray<SEffectFloatParameter> materialParameterFloat = new TArray<SEffectFloatParameter>((nint)(&__Params->materialParameterFloat), true, true);
		TArray<SEffectColorParameter> materialParameterColor = new TArray<SEffectColorParameter>((nint)(&__Params->materialParameterColor), true, true);
		SetEffectParameterNiagara(__Params->handle, ref userParameterFloat, ref userParameterColor, ref userParameterVector, ref materialParameterFloat, ref materialParameterColor);
		if (userParameterFloat != null)
		{
			((UnrealProxyObject)userParameterFloat).CopyTo((nint)(&__Params->userParameterFloat), default(UScriptStructStackOnlyPtr));
		}
		if (userParameterColor != null)
		{
			((UnrealProxyObject)userParameterColor).CopyTo((nint)(&__Params->userParameterColor), default(UScriptStructStackOnlyPtr));
		}
		if (userParameterVector != null)
		{
			((UnrealProxyObject)userParameterVector).CopyTo((nint)(&__Params->userParameterVector), default(UScriptStructStackOnlyPtr));
		}
		if (materialParameterFloat != null)
		{
			((UnrealProxyObject)materialParameterFloat).CopyTo((nint)(&__Params->materialParameterFloat), default(UScriptStructStackOnlyPtr));
		}
		if (materialParameterColor != null)
		{
			((UnrealProxyObject)materialParameterColor).CopyTo((nint)(&__Params->materialParameterColor), default(UScriptStructStackOnlyPtr));
		}
	}

	protected unsafe static void __CPPCALL_EditorTickHandle_Implementation(__EditorTickHandle_FunctionParams* __Params)
	{
		EditorTickHandle(__Params->handle, __Params->delta);
	}

	protected unsafe static void __CPPCALL_GetEffectActor_Implementation(__GetEffectActor_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		AActor? effectActor = GetEffectActor(__Params->handle);
		*num = ((effectActor != null) ? ((UnrealObject)effectActor).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_AttachEffectActorToActor_Implementation(__AttachEffectActorToActor_FunctionParams* __Params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->parent);
		EAttachmentRule locationRule = (EAttachmentRule)__Params->locationRule;
		EAttachmentRule rotationRule = (EAttachmentRule)__Params->rotationRule;
		EAttachmentRule scaleRule = (EAttachmentRule)__Params->scaleRule;
		AttachEffectActorToActor(__Params->handle, orCreateUObjectByNativePointer, __Params->socketName, locationRule, rotationRule, scaleRule, __Params->bWeldSimulatedBodies);
	}

	protected unsafe static void __CPPCALL_AttachEffectActorToComponent_Implementation(__AttachEffectActorToComponent_FunctionParams* __Params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		USceneComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__Params->parent);
		EAttachmentRule locationRule = (EAttachmentRule)__Params->locationRule;
		EAttachmentRule rotationRule = (EAttachmentRule)__Params->rotationRule;
		EAttachmentRule scaleRule = (EAttachmentRule)__Params->scaleRule;
		AttachEffectActorToComponent(__Params->handle, orCreateUObjectByNativePointer, __Params->socketName, locationRule, rotationRule, scaleRule, __Params->bWeldSimulatedBodies);
	}

	protected unsafe static void __CPPCALL_SetEffectActorRelativeLocation_Implementation(__SetEffectActorRelativeLocation_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetEffectActorRelativeLocation(__Params->handle, __Params->newRelativeLocation, __Params->bSweep, __Params->bTeleport);
	}

	protected unsafe static void __CPPCALL_SetEffectHiddenInGame_Implementation(__SetEffectHiddenInGame_FunctionParams* __Params)
	{
		SetEffectHiddenInGame(__Params->handle, __Params->value);
	}

	protected unsafe static void __CPPCALL_SetEffectIgnoreVisibilityOptimize_Implementation(__SetEffectIgnoreVisibilityOptimize_FunctionParams* __Params)
	{
		SetEffectIgnoreVisibilityOptimize(__Params->handle, __Params->ignore);
	}

	protected unsafe static void __CPPCALL_SetEffectStoppingTime_Implementation(__SetEffectStoppingTime_FunctionParams* __Params)
	{
		SetEffectStoppingTime(__Params->handle, __Params->stoppingTime);
	}

	protected unsafe static void __CPPCALL_SetGlobalStoppingTime_Implementation(__SetGlobalStoppingTime_FunctionParams* __Params)
	{
		SetGlobalStoppingTime(__Params->stoppingTime, __Params->playTime);
	}

	protected unsafe static void __CPPCALL_SetPublicToSequence_Implementation(__SetPublicToSequence_FunctionParams* __Params)
	{
		BP_EffectActor_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_EffectActor_C>(__Params->actor);
		SetPublicToSequence(__Params->handle, orCreateUObjectByNativePointer);
	}

	protected unsafe static void __CPPCALL_SetSimulateFromSequence_Implementation(__SetSimulateFromSequence_FunctionParams* __Params)
	{
		BP_EffectActor_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_EffectActor_C>(__Params->actor);
		SetSimulateFromSequence(__Params->handle, orCreateUObjectByNativePointer);
	}
}
