using System;

namespace UnrealEngine;

public static class NativeSetProcessorFactory
{
	private static readonly UnmanagedSetProcessor<bool> s_BoolProcessor = new UnmanagedSetProcessor<bool>();

	private static readonly UnmanagedSetProcessor<char> s_CharProcessor = new UnmanagedSetProcessor<char>();

	private static readonly UnmanagedSetProcessor<byte> s_ByteProcessor = new UnmanagedSetProcessor<byte>();

	private static readonly UnmanagedSetProcessor<sbyte> s_SByteProcessor = new UnmanagedSetProcessor<sbyte>();

	private static readonly UnmanagedSetProcessor<short> s_Int16Processor = new UnmanagedSetProcessor<short>();

	private static readonly UnmanagedSetProcessor<ushort> s_UInt16Processor = new UnmanagedSetProcessor<ushort>();

	private static readonly UnmanagedSetProcessor<int> s_Int32Processor = new UnmanagedSetProcessor<int>();

	private static readonly UnmanagedSetProcessor<uint> s_UInt32Processor = new UnmanagedSetProcessor<uint>();

	private static readonly UnmanagedSetProcessor<long> s_Int64Processor = new UnmanagedSetProcessor<long>();

	private static readonly UnmanagedSetProcessor<ulong> s_UInt64Processor = new UnmanagedSetProcessor<ulong>();

	private static readonly UnmanagedSetProcessor<float> s_FloatProcessor = new UnmanagedSetProcessor<float>();

	private static readonly UnmanagedSetProcessor<double> s_DoubleProcessor = new UnmanagedSetProcessor<double>();

	private static readonly UnmanagedSetProcessor<decimal> s_DecimalProcessor = new UnmanagedSetProcessor<decimal>();

	private static UnrealObjectSetProcessor<UnrealUObject> s_ObjectProcessor = new UnrealObjectSetProcessor<UnrealUObject>();

	public static INativeSetProcessor<T> GetProcessor<T>()
	{
		switch (Type.GetTypeCode(typeof(T)))
		{
		case TypeCode.Object:
			return (INativeSetProcessor<T>)s_ObjectProcessor;
		case TypeCode.Boolean:
			return (INativeSetProcessor<T>)s_BoolProcessor;
		case TypeCode.Char:
			return (INativeSetProcessor<T>)s_CharProcessor;
		case TypeCode.SByte:
			return (INativeSetProcessor<T>)s_SByteProcessor;
		case TypeCode.Byte:
			return (INativeSetProcessor<T>)s_ByteProcessor;
		case TypeCode.Int16:
			return (INativeSetProcessor<T>)s_Int16Processor;
		case TypeCode.UInt16:
			return (INativeSetProcessor<T>)s_UInt16Processor;
		case TypeCode.Int32:
			return (INativeSetProcessor<T>)s_Int32Processor;
		case TypeCode.UInt32:
			return (INativeSetProcessor<T>)s_UInt32Processor;
		case TypeCode.Int64:
			return (INativeSetProcessor<T>)s_Int64Processor;
		case TypeCode.UInt64:
			return (INativeSetProcessor<T>)s_UInt64Processor;
		case TypeCode.Single:
			return (INativeSetProcessor<T>)s_FloatProcessor;
		case TypeCode.Double:
			return (INativeSetProcessor<T>)s_DoubleProcessor;
		case TypeCode.Decimal:
			return (INativeSetProcessor<T>)s_DecimalProcessor;
		default:
			throw new ArgumentOutOfRangeException();
		case TypeCode.Empty:
		case TypeCode.DBNull:
		case TypeCode.DateTime:
		case TypeCode.String:
			throw new ArgumentOutOfRangeException();
		}
	}
}
