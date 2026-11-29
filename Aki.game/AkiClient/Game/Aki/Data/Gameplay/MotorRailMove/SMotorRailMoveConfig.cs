using AkiClient.Game.Aki.Data.Gameplay.MotorRailMove.Struct;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.MotorRailMove;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Gameplay/MotorRailMove/SMotorRailMoveConfig.SMotorRailMoveConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMotorRailMoveConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/MotorRailMove/SMotorRailMoveConfig.SMotorRailMoveConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Remarks;

	internal static int __PropertyOffset_EnableBasicConfig;

	internal static int __PropertyOffset_BasicConfig;

	private SMotorRailMoveConfig_Basic? _BasicConfig;

	internal static int __PropertyOffset_EnableDirectlyEnterRailConfig;

	internal static int __PropertyOffset_DirectlyEnterRailConfig;

	private SMotorRailMoveConfig_DirectlyEnterRail? _DirectlyEnterRailConfig;

	internal static int __PropertyOffset_EnableAccelerateAlongRailConfig;

	internal static int __PropertyOffset_AccelerateAlongRailConfig;

	private SMotorRailMoveConfig_AccelerateAlongRail? _AccelerateAlongRailConfig;

	internal static int __PropertyOffset_EnableJumpToRailConfig;

	internal static int __PropertyOffset_JumpToRailConfig;

	private SMotorRailMoveConfig_JumpToRail? _JumpToRailConfig;

	internal static int __PropertyOffset_EnableSwitchRailConfig;

	internal static int __PropertyOffset_SwitchRailConfig;

	private SMotorRailMoveConfig_SwitchRail? _SwitchRailConfig;

	internal static int __PropertyOffset_EnableJumpOffRailConfig;

	internal static int __PropertyOffset_JumpOffRailConfig;

	private SMotorRailMoveConfig_JumpOffRail? _JumpOffRailConfig;

	internal static int __PropertyOffset_EnableJumpAlongRailConfig;

	internal static int __PropertyOffset_JumpAlongRailConfig;

	private SMotorRailMoveConfig_JumpAlongRail? _JumpAlongRailConfig;

	public unsafe string Remarks
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Remarks));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Remarks), value);
		}
	}

	public unsafe bool EnableBasicConfig
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBasicConfig);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableBasicConfig) = value;
		}
	}

	public SMotorRailMoveConfig_Basic BasicConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BasicConfig ?? (_BasicConfig = new SMotorRailMoveConfig_Basic(((UnrealObject)this).NativePtr + __PropertyOffset_BasicConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMotorRailMoveConfig_Basic.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BasicConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EnableDirectlyEnterRailConfig
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDirectlyEnterRailConfig);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDirectlyEnterRailConfig) = value;
		}
	}

	public SMotorRailMoveConfig_DirectlyEnterRail DirectlyEnterRailConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DirectlyEnterRailConfig ?? (_DirectlyEnterRailConfig = new SMotorRailMoveConfig_DirectlyEnterRail(((UnrealObject)this).NativePtr + __PropertyOffset_DirectlyEnterRailConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMotorRailMoveConfig_DirectlyEnterRail.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_DirectlyEnterRailConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EnableAccelerateAlongRailConfig
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableAccelerateAlongRailConfig);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableAccelerateAlongRailConfig) = value;
		}
	}

	public SMotorRailMoveConfig_AccelerateAlongRail AccelerateAlongRailConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AccelerateAlongRailConfig ?? (_AccelerateAlongRailConfig = new SMotorRailMoveConfig_AccelerateAlongRail(((UnrealObject)this).NativePtr + __PropertyOffset_AccelerateAlongRailConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMotorRailMoveConfig_AccelerateAlongRail.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AccelerateAlongRailConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EnableJumpToRailConfig
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableJumpToRailConfig);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableJumpToRailConfig) = value;
		}
	}

	public SMotorRailMoveConfig_JumpToRail JumpToRailConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _JumpToRailConfig ?? (_JumpToRailConfig = new SMotorRailMoveConfig_JumpToRail(((UnrealObject)this).NativePtr + __PropertyOffset_JumpToRailConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMotorRailMoveConfig_JumpToRail.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_JumpToRailConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EnableSwitchRailConfig
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSwitchRailConfig);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableSwitchRailConfig) = value;
		}
	}

	public SMotorRailMoveConfig_SwitchRail SwitchRailConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SwitchRailConfig ?? (_SwitchRailConfig = new SMotorRailMoveConfig_SwitchRail(((UnrealObject)this).NativePtr + __PropertyOffset_SwitchRailConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMotorRailMoveConfig_SwitchRail.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_SwitchRailConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EnableJumpOffRailConfig
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableJumpOffRailConfig);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableJumpOffRailConfig) = value;
		}
	}

	public SMotorRailMoveConfig_JumpOffRail JumpOffRailConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _JumpOffRailConfig ?? (_JumpOffRailConfig = new SMotorRailMoveConfig_JumpOffRail(((UnrealObject)this).NativePtr + __PropertyOffset_JumpOffRailConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMotorRailMoveConfig_JumpOffRail.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_JumpOffRailConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool EnableJumpAlongRailConfig
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableJumpAlongRailConfig);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableJumpAlongRailConfig) = value;
		}
	}

	public SMotorRailMoveConfig_JumpAlongRail JumpAlongRailConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _JumpAlongRailConfig ?? (_JumpAlongRailConfig = new SMotorRailMoveConfig_JumpAlongRail(((UnrealObject)this).NativePtr + __PropertyOffset_JumpAlongRailConfig, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMotorRailMoveConfig_JumpAlongRail.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_JumpAlongRailConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/MotorRailMove/SMotorRailMoveConfig.SMotorRailMoveConfig", ref _ScriptStructPtr));
	}

	public SMotorRailMoveConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMotorRailMoveConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMotorRailMoveConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorRailMoveConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMotorRailMoveConfig(Pointer, MemoryOwner);
	}
}
