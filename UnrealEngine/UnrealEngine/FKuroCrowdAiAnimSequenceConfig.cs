using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCrowdAi.KuroCrowdAiAnimSequenceConfig")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FKuroCrowdAiAnimSequenceConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroCrowdAi.KuroCrowdAiAnimSequenceConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AnimIndex;

	internal static int __PropertyOffset_BlendInTime;

	public unsafe int AnimIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AnimIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AnimIndex) = value;
		}
	}

	public unsafe float BlendInTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendInTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendInTime) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroCrowdAi.KuroCrowdAiAnimSequenceConfig", ref _ScriptStructPtr);
	}

	public FKuroCrowdAiAnimSequenceConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroCrowdAiAnimSequenceConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroCrowdAiAnimSequenceConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroCrowdAiAnimSequenceConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroCrowdAiAnimSequenceConfig(Pointer, MemoryOwner);
	}
}
