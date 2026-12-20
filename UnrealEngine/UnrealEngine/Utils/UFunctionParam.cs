using System;
using UnrealEngine.Interface;

namespace UnrealEngine.Utils;

public struct UFunctionParam
{
	public ESharpherealReflectionTypeCode TypeCode;

	public Exception? Exception;

	public bool Bool;

	public sbyte I8;

	public byte U8;

	public short I16;

	public ushort U16;

	public int I32;

	public uint U32;

	public long I64;

	public ulong U64;

	public float Float;

	public double Double;

	public string? String;

	public FName Name;

	public FText? Text;

	public IUnrealScriptStruct? Struct;

	public UnrealUObject? Object;

	public nint ClassPtr;

	public FWeakObjectPtr WeakObject;

	public FScriptInterface Interface;

	public UnrealProxyObject? ProxyObject;

	public readonly byte Enum => U8;

	public readonly UClassStackOnlyPtr Class => new UClassStackOnlyPtr(ClassPtr);

	public readonly FSoftObjectPtr? SoftObject => ProxyObject as FSoftObjectPtr;

	public readonly TArrayBase? Array => ProxyObject as TArrayBase;

	public readonly TSetBase? Set => ProxyObject as TSetBase;

	public readonly TMapBase? Map => ProxyObject as TMapBase;

	public readonly FScriptDelegate? Delegate => ProxyObject as FScriptDelegate;

	public readonly FMulticastScriptDelegate? MulticastDelegate => ProxyObject as FMulticastScriptDelegate;

	public static implicit operator UFunctionParam(bool V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Bool,
			Bool = V
		};
	}

	public static implicit operator UFunctionParam(sbyte V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Sbyte,
			I8 = V
		};
	}

	public static implicit operator UFunctionParam(byte V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Byte,
			U8 = V
		};
	}

	public static implicit operator UFunctionParam(short V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Short,
			I16 = V
		};
	}

	public static implicit operator UFunctionParam(ushort V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_UShort,
			U16 = V
		};
	}

	public static implicit operator UFunctionParam(int V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Int,
			I32 = V
		};
	}

	public static implicit operator UFunctionParam(uint V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_UInt,
			U32 = V
		};
	}

	public static implicit operator UFunctionParam(long V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Long,
			I64 = V
		};
	}

	public static implicit operator UFunctionParam(ulong V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_ULong,
			U64 = V
		};
	}

	public static implicit operator UFunctionParam(float V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Float,
			Float = V
		};
	}

	public static implicit operator UFunctionParam(double V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Double,
			Double = V
		};
	}

	public static implicit operator UFunctionParam(Enum V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_EnumAsByte,
			U8 = Convert.ToByte(V)
		};
	}

	public static implicit operator UFunctionParam(string? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_String,
			String = V
		};
	}

	public static implicit operator UFunctionParam(FName V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Name,
			Name = V
		};
	}

	public static implicit operator UFunctionParam(FText V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Text,
			Text = V
		};
	}

	public static implicit operator UFunctionParam(UnrealScriptStructProxy V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Struct,
			Struct = V
		};
	}

	public static UFunctionParam From(IUnrealScriptStruct? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Struct,
			Struct = V
		};
	}

	public static implicit operator UFunctionParam(UnrealUObject? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_UObject,
			Object = V
		};
	}

	public static implicit operator UFunctionParam(UClass? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Class,
			ClassPtr = (V?.NativePtr ?? 0)
		};
	}

	public static implicit operator UFunctionParam(UClassStackOnlyPtr V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Class,
			ClassPtr = V.NativePtr
		};
	}

	public static implicit operator UFunctionParam(FWeakObjectPtr V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_WeakObject,
			WeakObject = V
		};
	}

	public static implicit operator UFunctionParam(FSoftObjectPtr? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_SoftObject,
			ProxyObject = V
		};
	}

	public static implicit operator UFunctionParam(FScriptInterface V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Interface,
			Interface = V
		};
	}

	public static implicit operator UFunctionParam(TArrayBase? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Array,
			ProxyObject = V
		};
	}

	public static implicit operator UFunctionParam(TSetBase? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Set,
			ProxyObject = V
		};
	}

	public static implicit operator UFunctionParam(TMapBase? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Map,
			ProxyObject = V
		};
	}

	public static implicit operator UFunctionParam(FScriptDelegate? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_Delegate,
			ProxyObject = V
		};
	}

	public static implicit operator UFunctionParam(FMulticastScriptDelegate? V)
	{
		return new UFunctionParam
		{
			TypeCode = ESharpherealReflectionTypeCode.T_MulticastInlineDelegate,
			ProxyObject = V
		};
	}
}
