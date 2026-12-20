using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.WorldEntityBulletParam")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FWorldEntityBulletParam : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBullet.WorldEntityBulletParam";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MessageId;

	internal static int __PropertyOffset_SkillId;

	internal static int __PropertyOffset_SkillMessageId;

	public unsafe long MessageId
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_MessageId);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_MessageId) = value;
		}
	}

	public unsafe int SkillId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SkillId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SkillId) = value;
		}
	}

	public unsafe long SkillMessageId
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_SkillMessageId);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_SkillMessageId) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBullet.WorldEntityBulletParam", ref _ScriptStructPtr);
	}

	public FWorldEntityBulletParam()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FWorldEntityBulletParam(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FWorldEntityBulletParam(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FWorldEntityBulletParam(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FWorldEntityBulletParam(Pointer, MemoryOwner);
	}
}
