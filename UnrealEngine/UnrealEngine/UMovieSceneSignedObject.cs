using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSignedObject")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UMovieSceneSignedObject : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneSignedObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Signature;

	public unsafe FGuid Signature
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_Signature);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_Signature) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneSignedObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneSignedObject(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneSignedObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneSignedObject");
	}

	protected UMovieSceneSignedObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
