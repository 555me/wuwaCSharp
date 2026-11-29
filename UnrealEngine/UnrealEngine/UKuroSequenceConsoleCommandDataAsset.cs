#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LevelSequence.KuroSequenceConsoleCommandDataAsset")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UKuroSequenceConsoleCommandDataAsset : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LevelSequence.KuroSequenceConsoleCommandDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ConsoleCommands;

	private TArray<string>? _ConsoleCommands;

	internal static int __PropertyOffset_GlobalConsoleCommands;

	private TArray<string>? _GlobalConsoleCommands;

	internal static int __PropertyOffset_MobileConsoleCommands;

	private TArray<string>? _MobileConsoleCommands;

	internal static int __PropertyOffset_GlobalMobileConsoleCommands;

	private TArray<string>? _GlobalMobileConsoleCommands;

	internal static int __PropertyOffset_bMobileLowStreaming;

	internal static int __PropertyOffset_MobileLowStreamingScale;

	public TArray<string> ConsoleCommands
	{
		get
		{
			FastCheckIsValid();
			return _ConsoleCommands ?? (_ConsoleCommands = new TArray<string>(NativePtr + __PropertyOffset_ConsoleCommands, this));
		}
		set
		{
			ConsoleCommands.CopyAssign(value);
		}
	}

	public TArray<string> GlobalConsoleCommands
	{
		get
		{
			FastCheckIsValid();
			return _GlobalConsoleCommands ?? (_GlobalConsoleCommands = new TArray<string>(NativePtr + __PropertyOffset_GlobalConsoleCommands, this));
		}
		set
		{
			GlobalConsoleCommands.CopyAssign(value);
		}
	}

	public TArray<string> MobileConsoleCommands
	{
		get
		{
			FastCheckIsValid();
			return _MobileConsoleCommands ?? (_MobileConsoleCommands = new TArray<string>(NativePtr + __PropertyOffset_MobileConsoleCommands, this));
		}
		set
		{
			MobileConsoleCommands.CopyAssign(value);
		}
	}

	public TArray<string> GlobalMobileConsoleCommands
	{
		get
		{
			FastCheckIsValid();
			return _GlobalMobileConsoleCommands ?? (_GlobalMobileConsoleCommands = new TArray<string>(NativePtr + __PropertyOffset_GlobalMobileConsoleCommands, this));
		}
		set
		{
			GlobalMobileConsoleCommands.CopyAssign(value);
		}
	}

	public unsafe bool bMobileLowStreaming
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMobileLowStreaming);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMobileLowStreaming) = value;
		}
	}

	public unsafe float MobileLowStreamingScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MobileLowStreamingScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MobileLowStreamingScale) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSequenceConsoleCommandDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSequenceConsoleCommandDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroSequenceConsoleCommandDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LevelSequence.KuroSequenceConsoleCommandDataAsset");
	}

	protected UKuroSequenceConsoleCommandDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
