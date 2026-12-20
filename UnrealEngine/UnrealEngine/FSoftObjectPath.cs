using System.Runtime.CompilerServices;
using System.Text;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/CoreUObject.SoftObjectPath")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FSoftObjectPath : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.SoftObjectPath";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AssetPathName;

	internal static int __PropertyOffset_SubPathString;

	public unsafe FName AssetPathName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AssetPathName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AssetPathName) = value;
		}
	}

	public unsafe string SubPathString
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_SubPathString));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_SubPathString), value);
		}
	}

	public FSoftObjectPath(string Path)
	{
		if (!string.IsNullOrEmpty(Path))
		{
			SetPath(Path);
		}
	}

	public FSoftObjectPath(UObject? Object)
	{
		if (Object != null)
		{
			AssetPathName = Object.GetPathName();
		}
	}

	public FSoftObjectPath(UObject? Object, string SubPath)
	{
		if (Object != null)
		{
			AssetPathName = Object.GetPathName();
		}
		SubPathString = SubPath;
	}

	public FSoftObjectPath(FName InAssetPathName, string SubPath)
	{
		AssetPathName = InAssetPathName;
		SubPathString = SubPath;
	}

	public unsafe void SetPath(string? Path)
	{
		if (string.IsNullOrEmpty(Path))
		{
			Internal_SetPath(NativePtr, default(FCSharpStringView));
			return;
		}
		fixed (char* ptr = Path)
		{
			Internal_SetPath(NativePtr, new FCSharpStringView(ptr, Path.Length));
		}
	}

	public void Reset()
	{
		Internal_Reset(NativePtr);
	}

	public UObject? ResolveObject()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(Internal_ResolveObject(NativePtr)) as UObject;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetPath(nint This, in FCSharpStringView Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Reset(nint This);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint Internal_ResolveObject(nint This);

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(128);
		FName assetPathName = AssetPathName;
		if (!assetPathName.IsNone())
		{
			stringBuilder.Append(assetPathName.ToString());
		}
		string subPathString = SubPathString;
		if (subPathString.Length > 0)
		{
			stringBuilder.Append(':');
			stringBuilder.Append(subPathString);
		}
		return stringBuilder.ToString();
	}

	public string GetAssetPathString()
	{
		FName assetPathName = AssetPathName;
		if (!assetPathName.IsNone())
		{
			return assetPathName.ToString();
		}
		return string.Empty;
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.SoftObjectPath", ref _ScriptStructPtr);
	}

	public FSoftObjectPath()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSoftObjectPath(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSoftObjectPath(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSoftObjectPath(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSoftObjectPath(Pointer, MemoryOwner);
	}
}
