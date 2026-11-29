#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkMusicSyncCallbackInfo")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UAkMusicSyncCallbackInfo : UAkCallbackInfo, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkMusicSyncCallbackInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PlayingID;

	internal static int __PropertyOffset_SegmentInfo;

	private FAkSegmentInfo? _SegmentInfo;

	internal static int __PropertyOffset_MusicSyncType;

	internal static int __PropertyOffset_UserCueName;

	public unsafe int PlayingID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PlayingID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PlayingID) = value;
		}
	}

	public FAkSegmentInfo SegmentInfo
	{
		get
		{
			FastCheckIsValid();
			return _SegmentInfo ?? (_SegmentInfo = new FAkSegmentInfo(NativePtr + __PropertyOffset_SegmentInfo, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FAkSegmentInfo.StaticStruct(), NativePtr + __PropertyOffset_SegmentInfo, value.NativePtr);
		}
	}

	public unsafe EAkCallbackType MusicSyncType
	{
		get
		{
			return *(EAkCallbackType*)(NativePtr + __PropertyOffset_MusicSyncType);
		}
		set
		{
			*(EAkCallbackType*)(NativePtr + __PropertyOffset_MusicSyncType) = value;
		}
	}

	public unsafe string UserCueName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_UserCueName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_UserCueName), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkMusicSyncCallbackInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkMusicSyncCallbackInfo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAkMusicSyncCallbackInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkMusicSyncCallbackInfo");
	}

	protected UAkMusicSyncCallbackInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
