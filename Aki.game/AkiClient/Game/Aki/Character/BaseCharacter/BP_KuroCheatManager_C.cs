using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/BP_KuroCheatManager.BP_KuroCheatManager_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KuroCheatManager_C : UCheatManager, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __强化或还原角色_FunctionParams
	{
		[FieldOffset(0)]
		public bool 是否需要强化;
	}

	[StructLayout(LayoutKind.Explicit, Size = 272)]
	protected ref struct __作弊指令_FunctionParams
	{
		[FieldOffset(0)]
		public byte 输入按键;

		[FieldOffset(32)]
		public bool 按下;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/BP_KuroCheatManager.BP_KuroCheatManager_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CharacterController;

	internal static int __PropertyOffset_输入按键;

	private FKey? _输入按键;

	internal static int __PropertyOffset_按下;

	internal static int __PropertyOffset_LeftAlt;

	internal static int __PropertyOffset_LeftCtrl;

	internal static int __PropertyOffset_全局TimeDilation倍数;

	internal static int __PropertyOffset_LastDebugPressTime;

	internal static int __PropertyOffset_DebugSpeed;

	internal static int __PropertyOffset_GhostMode;

	internal static int __PropertyOffset_被销毁怪物缓存;

	private TSet<TsBaseCharacter>? _被销毁怪物缓存;

	internal static int __PropertyOffset_TouchDebugSize;

	internal static int __PropertyOffset_角色是否已强化;

	internal static int __PropertyOffset_RightCtrl;

	private static nint __强化或还原角色_NativeFunctionPtr;

	private static nint __TouchDebug_NativeFunctionPtr;

	private static nint __PrintTimeScale_NativeFunctionPtr;

	private static nint __UpdateFunctionKey_NativeFunctionPtr;

	private static nint __作弊指令_NativeFunctionPtr;

	private static nint __ReceiveInitCheatManager_NativeFunctionPtr;

	public unsafe BP_CharacterController_C? CharacterController
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_CharacterController_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterController));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterController), (IUnrealUObject)(object)value);
		}
	}

	public FKey 输入按键
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKey obj = _输入按键;
			if (obj == null)
			{
				FKey val = new FKey(((UnrealObject)this).NativePtr + __PropertyOffset_输入按键, (UnrealObject)(object)this);
				FKey val2 = val;
				_输入按键 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_输入按键, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool 按下
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_按下);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_按下) = value;
		}
	}

	public unsafe bool LeftAlt
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftAlt);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftAlt) = value;
		}
	}

	public unsafe bool LeftCtrl
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftCtrl);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LeftCtrl) = value;
		}
	}

	public unsafe float 全局TimeDilation倍数
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_全局TimeDilation倍数);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_全局TimeDilation倍数) = value;
		}
	}

	public unsafe float LastDebugPressTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastDebugPressTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastDebugPressTime) = value;
		}
	}

	public unsafe bool DebugSpeed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugSpeed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugSpeed) = value;
		}
	}

	public unsafe bool GhostMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_GhostMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_GhostMode) = value;
		}
	}

	public TSet<TsBaseCharacter> 被销毁怪物缓存
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _被销毁怪物缓存 ?? (_被销毁怪物缓存 = new TSet<TsBaseCharacter>(((UnrealObject)this).NativePtr + __PropertyOffset_被销毁怪物缓存, (UnrealObject)(object)this));
		}
		set
		{
			TSetExtensions.CopyAssign<TsBaseCharacter>(被销毁怪物缓存, value);
		}
	}

	public unsafe float TouchDebugSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TouchDebugSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TouchDebugSize) = value;
		}
	}

	public unsafe bool 角色是否已强化
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色是否已强化);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_角色是否已强化) = value;
		}
	}

	public unsafe bool RightCtrl
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightCtrl);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightCtrl) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/BP_KuroCheatManager.BP_KuroCheatManager_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KuroCheatManager_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KuroCheatManager_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 强化或还原角色(bool 是否需要强化)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__强化或还原角色_FunctionParams* ptr = (__强化或还原角色_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__强化或还原角色_NativeFunctionPtr), (void*)ptr, 1);
		ptr->是否需要强化 = 是否需要强化;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __强化或还原角色_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TouchDebug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TouchDebug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PrintTimeScale()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PrintTimeScale_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateFunctionKey()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateFunctionKey_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 作弊指令(FKey? 输入按键, bool 按下)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		__作弊指令_FunctionParams* ptr = (__作弊指令_FunctionParams*)(((long)stackalloc byte[287] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__作弊指令_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)输入按键 != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->输入按键), ((UnrealObject)输入按键).NativePtr, 1, false);
		}
		ptr->按下 = 按下;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __作弊指令_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__作弊指令_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveInitCheatManager()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveInitCheatManager_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveInitCheatManager_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveInitCheatManager_NativeFunctionPtr, (void*)null);
	}

	protected BP_KuroCheatManager_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
