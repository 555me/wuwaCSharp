#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroEditorRuntime.CommandService")]
[UnrealStructLayout(112, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 112)]
public class UCommandService : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Start_FunctionParams
	{
		[FieldOffset(0)]
		public int Port;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __EnableRecvLog_FunctionParams
	{
		[FieldOffset(0)]
		public bool isEnable;
	}

	public new const string __ObjectPath = "/Script/KuroEditorRuntime.CommandService";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnReceiveCommandEvent__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_OnReceivedCommand;

	private FOnReceiveCommandEvent? _OnReceivedCommand;

	private static nint __Stop_NativeFunctionPtr;

	private static nint __Start_NativeFunctionPtr;

	private static nint __EnableRecvLog_NativeFunctionPtr;

	public FOnReceiveCommandEvent OnReceivedCommand
	{
		get
		{
			FastCheckIsValid();
			return _OnReceivedCommand ?? (_OnReceivedCommand = new FOnReceiveCommandEvent(NativePtr + __PropertyOffset_OnReceivedCommand, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnReceivedCommand, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCommandService()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCommandService(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void Stop()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Stop_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void Start(int Port)
	{
		__Start_FunctionParams* ptr = (__Start_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Start_NativeFunctionPtr, ptr);
		ptr->Port = Port;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Start_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void EnableRecvLog(bool isEnable)
	{
		__EnableRecvLog_FunctionParams* ptr = (__EnableRecvLog_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EnableRecvLog_NativeFunctionPtr, ptr);
		ptr->isEnable = isEnable;
		UnrealReflectionUtils.CallUFunction(NativePtr, __EnableRecvLog_NativeFunctionPtr, ptr);
	}

	static UCommandService()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroEditorRuntime.CommandService");
	}

	protected UCommandService(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
