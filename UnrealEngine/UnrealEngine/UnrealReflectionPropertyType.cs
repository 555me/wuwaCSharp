using System;
using System.Reflection;
using UnrealEngine.Service;

namespace UnrealEngine;

public static class UnrealReflectionPropertyType
{
	public static UnrealReflectionPropertyTypeCode GetTypeCode(Type InType)
	{
		switch (Type.GetTypeCode(InType))
		{
		case TypeCode.Empty:
			return UnrealReflectionPropertyTypeCode.Unusable;
		case TypeCode.Object:
			if (InType.IsSubclassOf(typeof(UnrealUObject)))
			{
				return UnrealReflectionPropertyTypeCode.UnrealObject;
			}
			if (InType.GetCustomAttribute(typeof(UnrealStructLayoutAttribute)) is UnrealStructLayoutAttribute { UnrealTypeCode: var unrealTypeCode } unrealStructLayoutAttribute)
			{
				switch (unrealTypeCode)
				{
				case UnrealReflectionPropertyTypeCode.Name:
				case UnrealReflectionPropertyTypeCode.Text:
				case UnrealReflectionPropertyTypeCode.SoftClass:
				case UnrealReflectionPropertyTypeCode.WeakObject:
				case UnrealReflectionPropertyTypeCode.SoftObject:
				case UnrealReflectionPropertyTypeCode.LazyObject:
				case UnrealReflectionPropertyTypeCode.FieldPath:
				case UnrealReflectionPropertyTypeCode.Interface:
				case UnrealReflectionPropertyTypeCode.UnrealBlittableStruct:
				case UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy:
				case UnrealReflectionPropertyTypeCode.EnumAsByte:
				case UnrealReflectionPropertyTypeCode.Subclass:
					return unrealStructLayoutAttribute.UnrealTypeCode;
				}
				if (InType.IsSubclassOf(typeof(FScriptDelegate)))
				{
					return UnrealReflectionPropertyTypeCode.Delegate;
				}
				if (InType.IsSubclassOf(typeof(FMulticastScriptDelegate)))
				{
					return UnrealReflectionPropertyTypeCode.MulticastDelegate;
				}
				if (InType.IsSubclassOf(typeof(FSparseDelegate)))
				{
					return UnrealReflectionPropertyTypeCode.MulticastSparseDelegate;
				}
			}
			if (InType.IsInterface && InType.GetInterface("IUnrealInterface") != null)
			{
				return UnrealReflectionPropertyTypeCode.Interface;
			}
			throw new Exception("Unknown Unreal type: " + InType.FullName);
		case TypeCode.DBNull:
			return UnrealReflectionPropertyTypeCode.Unusable;
		case TypeCode.Boolean:
			return UnrealReflectionPropertyTypeCode.Bool;
		case TypeCode.Char:
			return UnrealReflectionPropertyTypeCode.UShort;
		case TypeCode.SByte:
			return UnrealReflectionPropertyTypeCode.Sbyte;
		case TypeCode.Byte:
			return UnrealReflectionPropertyTypeCode.Byte;
		case TypeCode.Int16:
			return UnrealReflectionPropertyTypeCode.Short;
		case TypeCode.UInt16:
			return UnrealReflectionPropertyTypeCode.UShort;
		case TypeCode.Int32:
			return UnrealReflectionPropertyTypeCode.Int;
		case TypeCode.UInt32:
			return UnrealReflectionPropertyTypeCode.UInt;
		case TypeCode.Int64:
			return UnrealReflectionPropertyTypeCode.Long;
		case TypeCode.UInt64:
			return UnrealReflectionPropertyTypeCode.ULong;
		case TypeCode.Single:
			return UnrealReflectionPropertyTypeCode.Float;
		case TypeCode.Double:
			return UnrealReflectionPropertyTypeCode.Double;
		case TypeCode.Decimal:
			return UnrealReflectionPropertyTypeCode.Unusable;
		case TypeCode.DateTime:
			return UnrealReflectionPropertyTypeCode.Unusable;
		case TypeCode.String:
			return UnrealReflectionPropertyTypeCode.String;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
