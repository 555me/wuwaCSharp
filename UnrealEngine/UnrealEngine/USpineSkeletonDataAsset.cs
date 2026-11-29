#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SpinePlugin.SpineSkeletonDataAsset")]
[UnrealStructLayout(272, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 272)]
public class USpineSkeletonDataAsset : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SpinePlugin.SpineSkeletonDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultMix;

	internal static int __PropertyOffset_Bones;

	private TArray<string>? _Bones;

	internal static int __PropertyOffset_Slots;

	private TArray<string>? _Slots;

	internal static int __PropertyOffset_Skins;

	private TArray<string>? _Skins;

	internal static int __PropertyOffset_Animations;

	private TArray<string>? _Animations;

	internal static int __PropertyOffset_Events;

	private TArray<string>? _Events;

	internal static int __PropertyOffset_rawData;

	private TArray<byte>? _rawData;

	internal static int __PropertyOffset_skeletonDataFileName;

	public unsafe float DefaultMix
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultMix);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultMix) = value;
		}
	}

	public TArray<string> Bones
	{
		get
		{
			FastCheckIsValid();
			return _Bones ?? (_Bones = new TArray<string>(NativePtr + __PropertyOffset_Bones, this));
		}
		set
		{
			Bones.CopyAssign(value);
		}
	}

	public TArray<string> Slots
	{
		get
		{
			FastCheckIsValid();
			return _Slots ?? (_Slots = new TArray<string>(NativePtr + __PropertyOffset_Slots, this));
		}
		set
		{
			Slots.CopyAssign(value);
		}
	}

	public TArray<string> Skins
	{
		get
		{
			FastCheckIsValid();
			return _Skins ?? (_Skins = new TArray<string>(NativePtr + __PropertyOffset_Skins, this));
		}
		set
		{
			Skins.CopyAssign(value);
		}
	}

	public TArray<string> Animations
	{
		get
		{
			FastCheckIsValid();
			return _Animations ?? (_Animations = new TArray<string>(NativePtr + __PropertyOffset_Animations, this));
		}
		set
		{
			Animations.CopyAssign(value);
		}
	}

	public TArray<string> Events
	{
		get
		{
			FastCheckIsValid();
			return _Events ?? (_Events = new TArray<string>(NativePtr + __PropertyOffset_Events, this));
		}
		set
		{
			Events.CopyAssign(value);
		}
	}

	public TArray<byte> rawData
	{
		get
		{
			FastCheckIsValid();
			return _rawData ?? (_rawData = new TArray<byte>(NativePtr + __PropertyOffset_rawData, this));
		}
		set
		{
			rawData.CopyAssign(value);
		}
	}

	public unsafe FName skeletonDataFileName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_skeletonDataFileName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_skeletonDataFileName) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USpineSkeletonDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USpineSkeletonDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USpineSkeletonDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SpinePlugin.SpineSkeletonDataAsset");
	}

	protected USpineSkeletonDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
