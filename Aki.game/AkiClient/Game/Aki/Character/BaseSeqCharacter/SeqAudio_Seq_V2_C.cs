using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseSeqCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseSeqCharacter/SeqAudio_Seq_V2.SeqAudio_Seq_V2_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SeqAudio_Seq_V2_C : UActorComponent, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseSeqCharacter/SeqAudio_Seq_V2.SeqAudio_Seq_V2_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UseAudioSeq;

	public unsafe bool UseAudioSeq
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseAudioSeq);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseAudioSeq) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseSeqCharacter/SeqAudio_Seq_V2.SeqAudio_Seq_V2_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public SeqAudio_Seq_V2_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public SeqAudio_Seq_V2_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected SeqAudio_Seq_V2_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
