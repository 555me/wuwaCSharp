using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LevelSequence.LevelSequenceDirector")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class ULevelSequenceDirector : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LevelSequence.LevelSequenceDirector";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Player;

	public unsafe ULevelSequencePlayer? Player
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevelSequencePlayer>((void**)(NativePtr + __PropertyOffset_Player));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Player), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULevelSequenceDirector()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULevelSequenceDirector(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void OnCreated()
	{
		__OnCreated_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnCreated_Internal(nint @this);

	static ULevelSequenceDirector()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LevelSequence.LevelSequenceDirector");
	}

	protected ULevelSequenceDirector(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
