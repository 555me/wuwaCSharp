using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkMIDIEventCallbackInfo")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAkMIDIEventCallbackInfo : UAkEventCallbackInfo, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetType_FunctionParams
	{
		[FieldOffset(0)]
		public EAkMidiEventType __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 5)]
	protected ref struct __GetNoteOn_FunctionParams
	{
		[FieldOffset(0)]
		public byte AsNoteOn;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 5)]
	protected ref struct __GetNoteOff_FunctionParams
	{
		[FieldOffset(0)]
		public byte AsNoteOff;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetChannel_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	public new const string __ObjectPath = "/Script/AkAudio.AkMIDIEventCallbackInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __GetType_NativeFunctionPtr;

	private static nint __GetNoteOn_NativeFunctionPtr;

	private static nint __GetNoteOff_NativeFunctionPtr;

	private static nint __GetChannel_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkMIDIEventCallbackInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkMIDIEventCallbackInfo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public new unsafe EAkMidiEventType GetType()
	{
		__GetType_FunctionParams* ptr = (__GetType_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetType_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetType_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetNoteOn(ref FAkMidiNoteOnOff? AsNoteOn)
	{
		__GetNoteOn_FunctionParams* ptr = (__GetNoteOn_FunctionParams*)(((long)stackalloc byte[20] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNoteOn_NativeFunctionPtr, ptr);
		if (AsNoteOn != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAkMidiNoteOnOff.StaticStruct(), (nint)(&ptr->AsNoteOn), AsNoteOn.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNoteOn_NativeFunctionPtr, ptr);
		if (AsNoteOn != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAkMidiNoteOnOff.StaticStruct(), AsNoteOn.NativePtr, (nint)(&ptr->AsNoteOn));
		}
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetNoteOff(ref FAkMidiNoteOnOff? AsNoteOff)
	{
		__GetNoteOff_FunctionParams* ptr = (__GetNoteOff_FunctionParams*)(((long)stackalloc byte[20] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNoteOff_NativeFunctionPtr, ptr);
		if (AsNoteOff != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAkMidiNoteOnOff.StaticStruct(), (nint)(&ptr->AsNoteOff), AsNoteOff.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNoteOff_NativeFunctionPtr, ptr);
		if (AsNoteOff != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAkMidiNoteOnOff.StaticStruct(), AsNoteOff.NativePtr, (nint)(&ptr->AsNoteOff));
		}
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe byte GetChannel()
	{
		__GetChannel_FunctionParams* ptr = (__GetChannel_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetChannel_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetChannel_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UAkMIDIEventCallbackInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkMIDIEventCallbackInfo");
	}

	protected UAkMIDIEventCallbackInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
