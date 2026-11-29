using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkMIDIEventCallbackInfo")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAkMIDIEventCallbackInfo : UAkEventCallbackInfo, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkMIDIEventCallbackInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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

	public new EAkMidiEventType GetType()
	{
		return __GetType_Internal(NativePtr);
	}

	public bool GetNoteOn(ref FAkMidiNoteOnOff? AsNoteOn)
	{
		return __GetNoteOn_Internal(NativePtr, (AsNoteOn ?? new FAkMidiNoteOnOff()).NativePtr);
	}

	public bool GetNoteOff(ref FAkMidiNoteOnOff? AsNoteOff)
	{
		return __GetNoteOff_Internal(NativePtr, (AsNoteOff ?? new FAkMidiNoteOnOff()).NativePtr);
	}

	public byte GetChannel()
	{
		return __GetChannel_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EAkMidiEventType __GetType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetNoteOn_Internal(nint @this, nint AsNoteOn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetNoteOff_Internal(nint @this, nint AsNoteOff);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern byte __GetChannel_Internal(nint @this);

	static UAkMIDIEventCallbackInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkMIDIEventCallbackInfo");
	}

	protected UAkMIDIEventCallbackInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
