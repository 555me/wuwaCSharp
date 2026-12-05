using System.Buffers;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO.Pipelines;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json;

internal static class ThrowHelper
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	[DoesNotReturn]
	public static void ThrowOutOfMemoryException_BufferMaximumSizeExceeded(uint capacity)
	{
		throw new OutOfMemoryException(SR.Format(SR.BufferMaximumSizeExceeded, capacity));
	}

	[DoesNotReturn]
	public static void ThrowArgumentNullException(string parameterName)
	{
		throw new ArgumentNullException(parameterName);
	}

	[DoesNotReturn]
	public static void ThrowArgumentOutOfRangeException_NewLine(string parameterName)
	{
		throw GetArgumentOutOfRangeException(parameterName, SR.InvalidNewLine);
	}

	[DoesNotReturn]
	public static void ThrowArgumentOutOfRangeException_IndentCharacter(string parameterName)
	{
		throw GetArgumentOutOfRangeException(parameterName, SR.InvalidIndentCharacter);
	}

	[DoesNotReturn]
	public static void ThrowArgumentOutOfRangeException_IndentSize(string parameterName, int minimumSize, int maximumSize)
	{
		throw GetArgumentOutOfRangeException(parameterName, SR.Format(SR.InvalidIndentSize, minimumSize, maximumSize));
	}

	[DoesNotReturn]
	public static void ThrowArgumentOutOfRangeException_MaxDepthMustBePositive(string parameterName)
	{
		throw GetArgumentOutOfRangeException(parameterName, SR.MaxDepthMustBePositive);
	}

	[DoesNotReturn]
	public static void ThrowArgumentOutOfRangeException_JsonNumberExponentTooLarge(string parameterName)
	{
		throw GetArgumentOutOfRangeException(parameterName, SR.JsonNumberExponentTooLarge);
	}

	private static ArgumentOutOfRangeException GetArgumentOutOfRangeException(string parameterName, string message)
	{
		return new ArgumentOutOfRangeException(parameterName, message);
	}

	[DoesNotReturn]
	public static void ThrowArgumentOutOfRangeException_CommentEnumMustBeInRange(string parameterName)
	{
		throw GetArgumentOutOfRangeException(parameterName, SR.CommentHandlingMustBeValid);
	}

	[DoesNotReturn]
	public static void ThrowArgumentOutOfRangeException_JsonConverterFactory_TypeNotSupported(Type typeToConvert)
	{
		throw new ArgumentOutOfRangeException("typeToConvert", SR.Format(SR.SerializerConverterFactoryInvalidArgument, typeToConvert.FullName));
	}

	private static ArgumentException GetArgumentException(string message)
	{
		return new ArgumentException(message);
	}

	[DoesNotReturn]
	public static void ThrowArgumentException(string message)
	{
		throw GetArgumentException(message);
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_DestinationTooShort()
	{
		throw GetArgumentException(SR.DestinationTooShort);
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_PropertyNameTooLarge(int tokenLength)
	{
		throw GetArgumentException(SR.Format(SR.PropertyNameTooLarge, tokenLength));
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_ValueTooLarge(long tokenLength)
	{
		throw GetArgumentException(SR.Format(SR.ValueTooLarge, tokenLength));
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_ValueNotSupported()
	{
		throw GetArgumentException(SR.SpecialNumberValuesNotSupported);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NeedLargerSpan()
	{
		throw GetInvalidOperationException(SR.FailedToGetLargerSpan);
	}

	[DoesNotReturn]
	public static void ThrowPropertyNameTooLargeArgumentException(int length)
	{
		throw GetArgumentException(SR.Format(SR.PropertyNameTooLarge, length));
	}

	[DoesNotReturn]
	public static void ThrowArgumentException(ReadOnlySpan<byte> propertyName, ReadOnlySpan<byte> value)
	{
		if (propertyName.Length > 166666666)
		{
			ThrowArgumentException(SR.Format(SR.PropertyNameTooLarge, propertyName.Length));
		}
		else
		{
			ThrowArgumentException(SR.Format(SR.ValueTooLarge, value.Length));
		}
	}

	[DoesNotReturn]
	public static void ThrowArgumentException(ReadOnlySpan<byte> propertyName, ReadOnlySpan<char> value)
	{
		if (propertyName.Length > 166666666)
		{
			ThrowArgumentException(SR.Format(SR.PropertyNameTooLarge, propertyName.Length));
		}
		else
		{
			ThrowArgumentException(SR.Format(SR.ValueTooLarge, value.Length));
		}
	}

	[DoesNotReturn]
	public static void ThrowArgumentException(ReadOnlySpan<char> propertyName, ReadOnlySpan<byte> value)
	{
		if (propertyName.Length > 166666666)
		{
			ThrowArgumentException(SR.Format(SR.PropertyNameTooLarge, propertyName.Length));
		}
		else
		{
			ThrowArgumentException(SR.Format(SR.ValueTooLarge, value.Length));
		}
	}

	[DoesNotReturn]
	public static void ThrowArgumentException(ReadOnlySpan<char> propertyName, ReadOnlySpan<char> value)
	{
		if (propertyName.Length > 166666666)
		{
			ThrowArgumentException(SR.Format(SR.PropertyNameTooLarge, propertyName.Length));
		}
		else
		{
			ThrowArgumentException(SR.Format(SR.ValueTooLarge, value.Length));
		}
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationOrArgumentException(ReadOnlySpan<byte> propertyName, int currentDepth, int maxDepth)
	{
		currentDepth &= 0x7FFFFFFF;
		if (currentDepth >= maxDepth)
		{
			ThrowInvalidOperationException(SR.Format(SR.DepthTooLarge, currentDepth, maxDepth));
		}
		else
		{
			ThrowArgumentException(SR.Format(SR.PropertyNameTooLarge, propertyName.Length));
		}
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException(int currentDepth, int maxDepth)
	{
		currentDepth &= 0x7FFFFFFF;
		ThrowInvalidOperationException(SR.Format(SR.DepthTooLarge, currentDepth, maxDepth));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException(string message)
	{
		throw GetInvalidOperationException(message);
	}

	private static InvalidOperationException GetInvalidOperationException(string message)
	{
		return new InvalidOperationException(message)
		{
			Source = "System.Text.Json.Rethrowable"
		};
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationOrArgumentException(ReadOnlySpan<char> propertyName, int currentDepth, int maxDepth)
	{
		currentDepth &= 0x7FFFFFFF;
		if (currentDepth >= maxDepth)
		{
			ThrowInvalidOperationException(SR.Format(SR.DepthTooLarge, currentDepth, maxDepth));
		}
		else
		{
			ThrowArgumentException(SR.Format(SR.PropertyNameTooLarge, propertyName.Length));
		}
	}

	public static InvalidOperationException GetInvalidOperationException_ExpectedArray(JsonTokenType tokenType)
	{
		return GetInvalidOperationException("array", tokenType);
	}

	public static InvalidOperationException GetInvalidOperationException_ExpectedObject(JsonTokenType tokenType)
	{
		return GetInvalidOperationException("object", tokenType);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExpectedNumber(JsonTokenType tokenType)
	{
		throw GetInvalidOperationException("number", tokenType);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExpectedBoolean(JsonTokenType tokenType)
	{
		throw GetInvalidOperationException("boolean", tokenType);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExpectedString(JsonTokenType tokenType)
	{
		throw GetInvalidOperationException("string", tokenType);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExpectedPropertyName(JsonTokenType tokenType)
	{
		throw GetInvalidOperationException("propertyName", tokenType);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExpectedStringComparison(JsonTokenType tokenType)
	{
		throw GetInvalidOperationException(tokenType);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExpectedComment(JsonTokenType tokenType)
	{
		throw GetInvalidOperationException("comment", tokenType);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_CannotSkipOnPartial()
	{
		throw GetInvalidOperationException(SR.CannotSkip);
	}

	private static InvalidOperationException GetInvalidOperationException(string message, JsonTokenType tokenType)
	{
		return GetInvalidOperationException(SR.Format(SR.InvalidCast, tokenType, message));
	}

	private static InvalidOperationException GetInvalidOperationException(JsonTokenType tokenType)
	{
		return GetInvalidOperationException(SR.Format(SR.InvalidComparison, tokenType));
	}

	[DoesNotReturn]
	internal static void ThrowJsonElementWrongTypeException(JsonTokenType expectedType, JsonTokenType actualType)
	{
		throw GetJsonElementWrongTypeException(expectedType.ToValueKind(), actualType.ToValueKind());
	}

	internal static InvalidOperationException GetJsonElementWrongTypeException(JsonValueKind expectedType, JsonValueKind actualType)
	{
		return GetInvalidOperationException(SR.Format(SR.JsonElementHasWrongType, expectedType, actualType));
	}

	internal static InvalidOperationException GetJsonElementWrongTypeException(string expectedTypeName, JsonValueKind actualType)
	{
		return GetInvalidOperationException(SR.Format(SR.JsonElementHasWrongType, expectedTypeName, actualType));
	}

	[DoesNotReturn]
	public static void ThrowJsonReaderException(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte = 0, ReadOnlySpan<byte> bytes = default(ReadOnlySpan<byte>))
	{
		throw GetJsonReaderException(ref json, resource, nextByte, bytes);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static JsonException GetJsonReaderException(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte, ReadOnlySpan<byte> bytes)
	{
		string resourceString = GetResourceString(ref json, resource, nextByte, JsonHelpers.Utf8GetString(bytes));
		long lineNumber = json.CurrentState._lineNumber;
		long bytePositionInLine = json.CurrentState._bytePositionInLine;
		return new JsonReaderException(resourceString + $" LineNumber: {lineNumber} | BytePositionInLine: {bytePositionInLine}.", lineNumber, bytePositionInLine);
	}

	private static bool IsPrintable(byte value)
	{
		if (value >= 32)
		{
			return value < 127;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static string GetPrintableString(byte value)
	{
		if (!IsPrintable(value))
		{
			return $"0x{value:X2}";
		}
		char c = (char)value;
		return c.ToString();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetResourceString(ref Utf8JsonReader json, ExceptionResource resource, byte nextByte, string characters)
	{
		string printableString = GetPrintableString(nextByte);
		string result = "";
		switch (resource)
		{
		case ExceptionResource.ArrayDepthTooLarge:
			result = SR.Format(SR.ArrayDepthTooLarge, json.CurrentState.Options.MaxDepth);
			break;
		case ExceptionResource.MismatchedObjectArray:
			result = SR.Format(SR.MismatchedObjectArray, printableString);
			break;
		case ExceptionResource.TrailingCommaNotAllowedBeforeArrayEnd:
			result = SR.TrailingCommaNotAllowedBeforeArrayEnd;
			break;
		case ExceptionResource.TrailingCommaNotAllowedBeforeObjectEnd:
			result = SR.TrailingCommaNotAllowedBeforeObjectEnd;
			break;
		case ExceptionResource.EndOfStringNotFound:
			result = SR.EndOfStringNotFound;
			break;
		case ExceptionResource.RequiredDigitNotFoundAfterSign:
			result = SR.Format(SR.RequiredDigitNotFoundAfterSign, printableString);
			break;
		case ExceptionResource.RequiredDigitNotFoundAfterDecimal:
			result = SR.Format(SR.RequiredDigitNotFoundAfterDecimal, printableString);
			break;
		case ExceptionResource.RequiredDigitNotFoundEndOfData:
			result = SR.RequiredDigitNotFoundEndOfData;
			break;
		case ExceptionResource.ExpectedEndAfterSingleJson:
			result = SR.Format(SR.ExpectedEndAfterSingleJson, printableString);
			break;
		case ExceptionResource.ExpectedEndOfDigitNotFound:
			result = SR.Format(SR.ExpectedEndOfDigitNotFound, printableString);
			break;
		case ExceptionResource.ExpectedNextDigitEValueNotFound:
			result = SR.Format(SR.ExpectedNextDigitEValueNotFound, printableString);
			break;
		case ExceptionResource.ExpectedSeparatorAfterPropertyNameNotFound:
			result = SR.Format(SR.ExpectedSeparatorAfterPropertyNameNotFound, printableString);
			break;
		case ExceptionResource.ExpectedStartOfPropertyNotFound:
			result = SR.Format(SR.ExpectedStartOfPropertyNotFound, printableString);
			break;
		case ExceptionResource.ExpectedStartOfPropertyOrValueNotFound:
			result = SR.ExpectedStartOfPropertyOrValueNotFound;
			break;
		case ExceptionResource.ExpectedStartOfPropertyOrValueAfterComment:
			result = SR.Format(SR.ExpectedStartOfPropertyOrValueAfterComment, printableString);
			break;
		case ExceptionResource.ExpectedStartOfValueNotFound:
			result = SR.Format(SR.ExpectedStartOfValueNotFound, printableString);
			break;
		case ExceptionResource.ExpectedValueAfterPropertyNameNotFound:
			result = SR.ExpectedValueAfterPropertyNameNotFound;
			break;
		case ExceptionResource.FoundInvalidCharacter:
			result = SR.Format(SR.FoundInvalidCharacter, printableString);
			break;
		case ExceptionResource.InvalidEndOfJsonNonPrimitive:
			result = SR.Format(SR.InvalidEndOfJsonNonPrimitive, json.TokenType);
			break;
		case ExceptionResource.ObjectDepthTooLarge:
			result = SR.Format(SR.ObjectDepthTooLarge, json.CurrentState.Options.MaxDepth);
			break;
		case ExceptionResource.ExpectedFalse:
			result = SR.Format(SR.ExpectedFalse, characters);
			break;
		case ExceptionResource.ExpectedNull:
			result = SR.Format(SR.ExpectedNull, characters);
			break;
		case ExceptionResource.ExpectedTrue:
			result = SR.Format(SR.ExpectedTrue, characters);
			break;
		case ExceptionResource.InvalidCharacterWithinString:
			result = SR.Format(SR.InvalidCharacterWithinString, printableString);
			break;
		case ExceptionResource.InvalidCharacterAfterEscapeWithinString:
			result = SR.Format(SR.InvalidCharacterAfterEscapeWithinString, printableString);
			break;
		case ExceptionResource.InvalidHexCharacterWithinString:
			result = SR.Format(SR.InvalidHexCharacterWithinString, printableString);
			break;
		case ExceptionResource.EndOfCommentNotFound:
			result = SR.EndOfCommentNotFound;
			break;
		case ExceptionResource.ZeroDepthAtEnd:
			result = SR.Format(SR.ZeroDepthAtEnd);
			break;
		case ExceptionResource.ExpectedJsonTokens:
			result = SR.ExpectedJsonTokens;
			break;
		case ExceptionResource.NotEnoughData:
			result = SR.NotEnoughData;
			break;
		case ExceptionResource.ExpectedOneCompleteToken:
			result = SR.ExpectedOneCompleteToken;
			break;
		case ExceptionResource.InvalidCharacterAtStartOfComment:
			result = SR.Format(SR.InvalidCharacterAtStartOfComment, printableString);
			break;
		case ExceptionResource.UnexpectedEndOfDataWhileReadingComment:
			result = SR.Format(SR.UnexpectedEndOfDataWhileReadingComment);
			break;
		case ExceptionResource.UnexpectedEndOfLineSeparator:
			result = SR.Format(SR.UnexpectedEndOfLineSeparator);
			break;
		case ExceptionResource.InvalidLeadingZeroInNumber:
			result = SR.Format(SR.InvalidLeadingZeroInNumber, printableString);
			break;
		}
		return result;
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException(ExceptionResource resource, int currentDepth, int maxDepth, byte token, JsonTokenType tokenType)
	{
		throw GetInvalidOperationException(resource, currentDepth, maxDepth, token, tokenType);
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_InvalidCommentValue()
	{
		throw new ArgumentException(SR.CannotWriteCommentWithEmbeddedDelimiter);
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_InvalidUTF8(ReadOnlySpan<byte> value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = Math.Min(value.Length, 10);
		for (int i = 0; i < num; i++)
		{
			byte value2 = value[i];
			if (IsPrintable(value2))
			{
				stringBuilder.Append((char)value2);
				continue;
			}
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
			handler.AppendLiteral("0x");
			handler.AppendFormatted(value2, "X2");
			stringBuilder2.Append(ref handler);
		}
		if (num < value.Length)
		{
			stringBuilder.Append("...");
		}
		throw new ArgumentException(SR.Format(SR.CannotEncodeInvalidUTF8, stringBuilder));
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_InvalidUTF16(int charAsInt)
	{
		throw new ArgumentException(SR.Format(SR.CannotEncodeInvalidUTF16, $"0x{charAsInt:X2}"));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ReadInvalidUTF16(int charAsInt)
	{
		throw GetInvalidOperationException(SR.Format(SR.CannotReadInvalidUTF16, $"0x{charAsInt:X2}"));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ReadIncompleteUTF16()
	{
		throw GetInvalidOperationException(SR.CannotReadIncompleteUTF16);
	}

	public static InvalidOperationException GetInvalidOperationException_ReadInvalidUTF8(DecoderFallbackException innerException = null)
	{
		return GetInvalidOperationException(SR.CannotTranscodeInvalidUtf8, innerException);
	}

	public static ArgumentException GetArgumentException_ReadInvalidUTF16(EncoderFallbackException innerException)
	{
		return new ArgumentException(SR.CannotTranscodeInvalidUtf16, innerException);
	}

	public static InvalidOperationException GetInvalidOperationException(string message, Exception innerException)
	{
		return new InvalidOperationException(message, innerException)
		{
			Source = "System.Text.Json.Rethrowable"
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static InvalidOperationException GetInvalidOperationException(ExceptionResource resource, int currentDepth, int maxDepth, byte token, JsonTokenType tokenType)
	{
		InvalidOperationException invalidOperationException = GetInvalidOperationException(GetResourceString(resource, currentDepth, maxDepth, token, tokenType));
		invalidOperationException.Source = "System.Text.Json.Rethrowable";
		return invalidOperationException;
	}

	[DoesNotReturn]
	public static void ThrowOutOfMemoryException(uint capacity)
	{
		throw new OutOfMemoryException(SR.Format(SR.BufferMaximumSizeExceeded, capacity));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string GetResourceString(ExceptionResource resource, int currentDepth, int maxDepth, byte token, JsonTokenType tokenType)
	{
		string result = "";
		switch (resource)
		{
		case ExceptionResource.MismatchedObjectArray:
			result = ((tokenType == JsonTokenType.PropertyName) ? SR.Format(SR.CannotWriteEndAfterProperty, (char)token) : SR.Format(SR.MismatchedObjectArray, (char)token));
			break;
		case ExceptionResource.DepthTooLarge:
			result = SR.Format(SR.DepthTooLarge, currentDepth & 0x7FFFFFFF, maxDepth);
			break;
		case ExceptionResource.CannotStartObjectArrayWithoutProperty:
			result = SR.Format(SR.CannotStartObjectArrayWithoutProperty, tokenType);
			break;
		case ExceptionResource.CannotStartObjectArrayAfterPrimitiveOrClose:
			result = SR.Format(SR.CannotStartObjectArrayAfterPrimitiveOrClose, tokenType);
			break;
		case ExceptionResource.CannotWriteValueWithinObject:
			result = SR.Format(SR.CannotWriteValueWithinObject, tokenType);
			break;
		case ExceptionResource.CannotWritePropertyWithinArray:
			result = ((tokenType == JsonTokenType.PropertyName) ? SR.Format(SR.CannotWritePropertyAfterProperty) : SR.Format(SR.CannotWritePropertyWithinArray, tokenType));
			break;
		case ExceptionResource.CannotWriteValueAfterPrimitiveOrClose:
			result = SR.Format(SR.CannotWriteValueAfterPrimitiveOrClose, tokenType);
			break;
		}
		return result;
	}

	[DoesNotReturn]
	public static void ThrowFormatException()
	{
		throw new FormatException
		{
			Source = "System.Text.Json.Rethrowable"
		};
	}

	public static void ThrowFormatException(NumericType numericType)
	{
		string message = "";
		switch (numericType)
		{
		case NumericType.Byte:
			message = SR.FormatByte;
			break;
		case NumericType.SByte:
			message = SR.FormatSByte;
			break;
		case NumericType.Int16:
			message = SR.FormatInt16;
			break;
		case NumericType.Int32:
			message = SR.FormatInt32;
			break;
		case NumericType.Int64:
			message = SR.FormatInt64;
			break;
		case NumericType.Int128:
			message = SR.FormatInt128;
			break;
		case NumericType.UInt16:
			message = SR.FormatUInt16;
			break;
		case NumericType.UInt32:
			message = SR.FormatUInt32;
			break;
		case NumericType.UInt64:
			message = SR.FormatUInt64;
			break;
		case NumericType.UInt128:
			message = SR.FormatUInt128;
			break;
		case NumericType.Half:
			message = SR.FormatHalf;
			break;
		case NumericType.Single:
			message = SR.FormatSingle;
			break;
		case NumericType.Double:
			message = SR.FormatDouble;
			break;
		case NumericType.Decimal:
			message = SR.FormatDecimal;
			break;
		}
		throw new FormatException(message)
		{
			Source = "System.Text.Json.Rethrowable"
		};
	}

	[DoesNotReturn]
	public static void ThrowFormatException(DataType dataType)
	{
		string message = "";
		switch (dataType)
		{
		case DataType.Boolean:
		case DataType.DateOnly:
		case DataType.DateTime:
		case DataType.DateTimeOffset:
		case DataType.TimeOnly:
		case DataType.TimeSpan:
		case DataType.Guid:
		case DataType.Version:
			message = SR.Format(SR.UnsupportedFormat, dataType);
			break;
		case DataType.Base64String:
			message = SR.CannotDecodeInvalidBase64;
			break;
		}
		throw new FormatException(message)
		{
			Source = "System.Text.Json.Rethrowable"
		};
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExpectedChar(JsonTokenType tokenType)
	{
		throw GetInvalidOperationException("char", tokenType);
	}

	[DoesNotReturn]
	public static void ThrowObjectDisposedException_Utf8JsonWriter()
	{
		throw new ObjectDisposedException("Utf8JsonWriter");
	}

	[DoesNotReturn]
	public static void ThrowObjectDisposedException_JsonDocument()
	{
		throw new ObjectDisposedException("JsonDocument");
	}

	[DoesNotReturn]
	public static void ThrowInsufficientExecutionStackException_JsonElementDeepEqualsInsufficientExecutionStack()
	{
		throw new InsufficientExecutionStackException(SR.JsonElementDeepEqualsInsufficientExecutionStack);
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_NodeValueNotAllowed(string paramName)
	{
		throw new ArgumentException(SR.NodeValueNotAllowed, paramName);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeAlreadyHasParent()
	{
		throw new InvalidOperationException(SR.NodeAlreadyHasParent);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeCycleDetected()
	{
		throw new InvalidOperationException(SR.NodeCycleDetected);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeElementCannotBeObjectOrArray()
	{
		throw new InvalidOperationException(SR.NodeElementCannotBeObjectOrArray);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeWrongType(params ReadOnlySpan<string> supportedTypeNames)
	{
		string p = ((supportedTypeNames.Length == 1) ? supportedTypeNames[0] : string.Join(", ", supportedTypeNames.ToArray()));
		throw new InvalidOperationException(SR.Format(SR.NodeWrongType, p));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeParentWrongType(string typeName)
	{
		throw new InvalidOperationException(SR.Format(SR.NodeParentWrongType, typeName));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeUnableToConvert(Type sourceType, Type destinationType)
	{
		throw new InvalidOperationException(SR.Format(SR.NodeUnableToConvert, sourceType, destinationType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeUnableToConvertElement(JsonValueKind valueKind, Type destinationType)
	{
		throw new InvalidOperationException(SR.Format(SR.NodeUnableToConvertElement, valueKind, destinationType));
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_DeserializeWrongType(Type type, object value)
	{
		throw new ArgumentException(SR.Format(SR.DeserializeWrongType, type, value.GetType()));
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_SerializerDoesNotSupportComments(string paramName)
	{
		throw new ArgumentException(SR.JsonSerializerDoesNotSupportComments, paramName);
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_SerializationNotSupported(Type propertyType)
	{
		throw new NotSupportedException(SR.Format(SR.SerializationNotSupportedType, propertyType));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_TypeRequiresAsyncSerialization(Type propertyType)
	{
		throw new NotSupportedException(SR.Format(SR.TypeRequiresAsyncSerialization, propertyType));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_DictionaryKeyTypeNotSupported(Type keyType, JsonConverter converter)
	{
		throw new NotSupportedException(SR.Format(SR.DictionaryKeyTypeNotSupported, keyType, converter.GetType()));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_DeserializeUnableToConvertValue(Type propertyType)
	{
		throw new JsonException(SR.Format(SR.DeserializeUnableToConvertValue, propertyType))
		{
			AppendPathInformation = true
		};
	}

	[DoesNotReturn]
	public static void ThrowInvalidCastException_DeserializeUnableToAssignValue(Type typeOfValue, Type declaredType)
	{
		throw new InvalidCastException(SR.Format(SR.DeserializeUnableToAssignValue, typeOfValue, declaredType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_DeserializeUnableToAssignNull(Type declaredType)
	{
		throw new InvalidOperationException(SR.Format(SR.DeserializeUnableToAssignNull, declaredType));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_PropertyGetterDisallowNull(string propertyName, Type declaringType)
	{
		throw new JsonException(SR.Format(SR.PropertyGetterDisallowNull, propertyName, declaringType))
		{
			AppendPathInformation = true
		};
	}

	[DoesNotReturn]
	public static void ThrowJsonException_PropertySetterDisallowNull(string propertyName, Type declaringType)
	{
		throw new JsonException(SR.Format(SR.PropertySetterDisallowNull, propertyName, declaringType))
		{
			AppendPathInformation = true
		};
	}

	[DoesNotReturn]
	public static void ThrowJsonException_ConstructorParameterDisallowNull(string parameterName, Type declaringType)
	{
		throw new JsonException(SR.Format(SR.ConstructorParameterDisallowNull, parameterName, declaringType))
		{
			AppendPathInformation = true
		};
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ObjectCreationHandlingPopulateNotSupportedByConverter(JsonPropertyInfo propertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.ObjectCreationHandlingPopulateNotSupportedByConverter, propertyInfo.Name, propertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyMustHaveAGetter(JsonPropertyInfo propertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.ObjectCreationHandlingPropertyMustHaveAGetter, propertyInfo.Name, propertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyValueTypeMustHaveASetter(JsonPropertyInfo propertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.ObjectCreationHandlingPropertyValueTypeMustHaveASetter, propertyInfo.Name, propertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyCannotAllowPolymorphicDeserialization(JsonPropertyInfo propertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.ObjectCreationHandlingPropertyCannotAllowPolymorphicDeserialization, propertyInfo.Name, propertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyCannotAllowReadOnlyMember(JsonPropertyInfo propertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.ObjectCreationHandlingPropertyCannotAllowReadOnlyMember, propertyInfo.Name, propertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ObjectCreationHandlingPropertyCannotAllowReferenceHandling()
	{
		throw new InvalidOperationException(SR.ObjectCreationHandlingPropertyCannotAllowReferenceHandling);
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_ObjectCreationHandlingPropertyDoesNotSupportParameterizedConstructors()
	{
		throw new NotSupportedException(SR.ObjectCreationHandlingPropertyDoesNotSupportParameterizedConstructors);
	}

	[DoesNotReturn]
	public static void ThrowJsonException_SerializationConverterRead(JsonConverter converter)
	{
		throw new JsonException(SR.Format(SR.SerializationConverterRead, converter))
		{
			AppendPathInformation = true
		};
	}

	[DoesNotReturn]
	public static void ThrowJsonException_SerializationConverterWrite(JsonConverter converter)
	{
		throw new JsonException(SR.Format(SR.SerializationConverterWrite, converter))
		{
			AppendPathInformation = true
		};
	}

	[DoesNotReturn]
	public static void ThrowJsonException_SerializerCycleDetected(int maxDepth)
	{
		throw new JsonException(SR.Format(SR.SerializerCycleDetected, maxDepth))
		{
			AppendPathInformation = true
		};
	}

	[DoesNotReturn]
	public static void ThrowJsonException(string message = null)
	{
		throw new JsonException(message)
		{
			AppendPathInformation = true
		};
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_CannotSerializeInvalidType(string paramName, Type typeToConvert, Type declaringType, string propertyName)
	{
		if (declaringType == null)
		{
			throw new ArgumentException(SR.Format(SR.CannotSerializeInvalidType, typeToConvert), paramName);
		}
		throw new ArgumentException(SR.Format(SR.CannotSerializeInvalidMember, typeToConvert, propertyName, declaringType), paramName);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_CannotSerializeInvalidType(Type typeToConvert, Type declaringType, MemberInfo memberInfo)
	{
		if (declaringType == null)
		{
			throw new InvalidOperationException(SR.Format(SR.CannotSerializeInvalidType, typeToConvert));
		}
		throw new InvalidOperationException(SR.Format(SR.CannotSerializeInvalidMember, typeToConvert, memberInfo.Name, declaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationConverterNotCompatible(Type converterType, Type type)
	{
		throw new InvalidOperationException(SR.Format(SR.SerializationConverterNotCompatible, converterType, type));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ResolverTypeNotCompatible(Type requestedType, Type actualType)
	{
		throw new InvalidOperationException(SR.Format(SR.ResolverTypeNotCompatible, actualType, requestedType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ResolverTypeInfoOptionsNotCompatible()
	{
		throw new InvalidOperationException(SR.ResolverTypeInfoOptionsNotCompatible);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonSerializerOptionsNoTypeInfoResolverSpecified()
	{
		throw new InvalidOperationException(SR.JsonSerializerOptionsNoTypeInfoResolverSpecified);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonSerializerIsReflectionDisabled()
	{
		throw new InvalidOperationException(SR.JsonSerializerIsReflectionDisabled);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationConverterOnAttributeInvalid(Type classType, MemberInfo memberInfo)
	{
		string text = classType.ToString();
		if (memberInfo != null)
		{
			text = text + "." + memberInfo.Name;
		}
		throw new InvalidOperationException(SR.Format(SR.SerializationConverterOnAttributeInvalid, text));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationConverterOnAttributeNotCompatible(Type classTypeAttributeIsOn, MemberInfo memberInfo, Type typeToConvert)
	{
		string text = classTypeAttributeIsOn.ToString();
		if (memberInfo != null)
		{
			text = text + "." + memberInfo.Name;
		}
		throw new InvalidOperationException(SR.Format(SR.SerializationConverterOnAttributeNotCompatible, text, typeToConvert));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerOptionsReadOnly(JsonSerializerContext context)
	{
		throw new InvalidOperationException((context == null) ? SR.SerializerOptionsReadOnly : SR.SerializerContextOptionsReadOnly);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_DefaultTypeInfoResolverImmutable()
	{
		throw new InvalidOperationException(SR.DefaultTypeInfoResolverImmutable);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_TypeInfoResolverChainImmutable()
	{
		throw new InvalidOperationException(SR.TypeInfoResolverChainImmutable);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_TypeInfoImmutable()
	{
		throw new InvalidOperationException(SR.TypeInfoImmutable);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_InvalidChainedResolver()
	{
		throw new InvalidOperationException(SR.SerializerOptions_InvalidChainedResolver);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerPropertyNameConflict(Type type, string propertyName)
	{
		throw new InvalidOperationException(SR.Format(SR.SerializerPropertyNameConflict, type, propertyName));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerPropertyNameNull(JsonPropertyInfo jsonPropertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.SerializerPropertyNameNull, jsonPropertyInfo.DeclaringType, jsonPropertyInfo.MemberName));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonPropertyRequiredAndNotDeserializable(JsonPropertyInfo jsonPropertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.JsonPropertyRequiredAndNotDeserializable, jsonPropertyInfo.Name, jsonPropertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonPropertyRequiredAndExtensionData(JsonPropertyInfo jsonPropertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.JsonPropertyRequiredAndExtensionData, jsonPropertyInfo.Name, jsonPropertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_JsonRequiredPropertyMissing(JsonTypeInfo parent, BitArray requiredPropertiesSet)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		ReadOnlySpan<JsonPropertyInfo> propertyCache = parent.PropertyCache;
		for (int i = 0; i < propertyCache.Length; i++)
		{
			JsonPropertyInfo jsonPropertyInfo = propertyCache[i];
			if (jsonPropertyInfo.IsRequired && !requiredPropertiesSet[jsonPropertyInfo.RequiredPropertyIndex])
			{
				if (!flag)
				{
					stringBuilder.Append(CultureInfo.CurrentUICulture.TextInfo.ListSeparator);
					stringBuilder.Append(' ');
				}
				stringBuilder.Append('\'');
				stringBuilder.Append(jsonPropertyInfo.Name);
				stringBuilder.Append('\'');
				flag = false;
				if (stringBuilder.Length >= 60)
				{
					break;
				}
			}
		}
		throw new JsonException(SR.Format(SR.JsonRequiredPropertiesMissing, parent.Type, stringBuilder.ToString()));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NamingPolicyReturnNull(JsonNamingPolicy namingPolicy)
	{
		throw new InvalidOperationException(SR.Format(SR.NamingPolicyReturnNull, namingPolicy));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerConverterFactoryReturnsNull(Type converterType)
	{
		throw new InvalidOperationException(SR.Format(SR.SerializerConverterFactoryReturnsNull, converterType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializerConverterFactoryReturnsJsonConverterFactorty(Type converterType)
	{
		throw new InvalidOperationException(SR.Format(SR.SerializerConverterFactoryReturnsJsonConverterFactory, converterType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_MultiplePropertiesBindToConstructorParameters(Type parentType, string parameterName, string firstMatchName, string secondMatchName)
	{
		throw new InvalidOperationException(SR.Format(SR.MultipleMembersBindWithConstructorParameter, firstMatchName, secondMatchName, parentType, parameterName));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ConstructorParameterIncompleteBinding(Type parentType)
	{
		throw new InvalidOperationException(SR.Format(SR.ConstructorParamIncompleteBinding, parentType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExtensionDataCannotBindToCtorParam(string propertyName, JsonPropertyInfo jsonPropertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.ExtensionDataCannotBindToCtorParam, propertyName, jsonPropertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonIncludeOnInaccessibleProperty(string memberName, Type declaringType)
	{
		throw new InvalidOperationException(SR.Format(SR.JsonIncludeOnInaccessibleProperty, memberName, declaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_IgnoreConditionOnValueTypeInvalid(string clrPropertyName, Type propertyDeclaringType)
	{
		throw new InvalidOperationException(SR.Format(SR.IgnoreConditionOnValueTypeInvalid, clrPropertyName, propertyDeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NumberHandlingOnPropertyInvalid(JsonPropertyInfo jsonPropertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.NumberHandlingOnPropertyInvalid, jsonPropertyInfo.MemberName, jsonPropertyInfo.DeclaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ConverterCanConvertMultipleTypes(Type runtimePropertyType, JsonConverter jsonConverter)
	{
		throw new InvalidOperationException(SR.Format(SR.ConverterCanConvertMultipleTypes, jsonConverter.GetType(), jsonConverter.Type, runtimePropertyType));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_ObjectWithParameterizedCtorRefMetadataNotSupported(ReadOnlySpan<byte> propertyName, ref Utf8JsonReader reader, scoped ref ReadStack state)
	{
		JsonTypeInfo topJsonTypeInfoWithParameterizedConstructor = state.GetTopJsonTypeInfoWithParameterizedConstructor();
		state.Current.JsonPropertyName = propertyName.ToArray();
		NotSupportedException innerException = new NotSupportedException(SR.Format(SR.ObjectWithParameterizedCtorRefMetadataNotSupported, topJsonTypeInfoWithParameterizedConstructor.Type));
		ThrowNotSupportedException(ref state, in reader, innerException);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonTypeInfoOperationNotPossibleForKind(JsonTypeInfoKind kind)
	{
		throw new InvalidOperationException(SR.Format(SR.InvalidJsonTypeInfoOperationForKind, kind));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonTypeInfoOnDeserializingCallbacksNotSupported(Type type)
	{
		throw new InvalidOperationException(SR.Format(SR.OnDeserializingCallbacksNotSupported, type));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_CreateObjectConverterNotCompatible(Type type)
	{
		throw new InvalidOperationException(SR.Format(SR.CreateObjectConverterNotCompatible, type));
	}

	[DoesNotReturn]
	public static void ReThrowWithPath(scoped ref ReadStack state, JsonReaderException ex)
	{
		string text = state.JsonPath();
		string message = ex.Message;
		int num = message.LastIndexOf<char>(" LineNumber: ");
		message = ((num < 0) ? (message + " Path: " + text + ".") : $"{message.Substring(0, num)} Path: {text} |{message.Substring(num)}");
		throw new JsonException(message, text, ex.LineNumber, ex.BytePositionInLine, ex);
	}

	[DoesNotReturn]
	public static void ReThrowWithPath(scoped ref ReadStack state, in Utf8JsonReader reader, Exception ex)
	{
		JsonException ex2 = new JsonException(null, ex);
		AddJsonExceptionInformation(ref state, in reader, ex2);
		throw ex2;
	}

	public static void AddJsonExceptionInformation(scoped ref ReadStack state, in Utf8JsonReader reader, JsonException ex)
	{
		long lineNumber = reader.CurrentState._lineNumber;
		ex.LineNumber = lineNumber;
		long bytePositionInLine = reader.CurrentState._bytePositionInLine;
		ex.BytePositionInLine = bytePositionInLine;
		string value = (ex.Path = state.JsonPath());
		string text2 = ex._message;
		if (string.IsNullOrEmpty(text2))
		{
			Type p = state.Current.JsonPropertyInfo?.PropertyType ?? state.Current.JsonTypeInfo.Type;
			text2 = SR.Format(SR.DeserializeUnableToConvertValue, p);
			ex.AppendPathInformation = true;
		}
		if (ex.AppendPathInformation)
		{
			text2 += $" Path: {value} | LineNumber: {lineNumber} | BytePositionInLine: {bytePositionInLine}.";
			ex.SetMessage(text2);
		}
	}

	[DoesNotReturn]
	public static void ReThrowWithPath(ref WriteStack state, Exception ex)
	{
		JsonException ex2 = new JsonException(null, ex);
		AddJsonExceptionInformation(ref state, ex2);
		throw ex2;
	}

	public static void AddJsonExceptionInformation(ref WriteStack state, JsonException ex)
	{
		string text = (ex.Path = state.PropertyPath());
		string text3 = ex._message;
		if (string.IsNullOrEmpty(text3))
		{
			text3 = SR.Format(SR.SerializeUnableToSerialize);
			ex.AppendPathInformation = true;
		}
		if (ex.AppendPathInformation)
		{
			text3 = text3 + " Path: " + text + ".";
			ex.SetMessage(text3);
		}
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationDuplicateAttribute(Type attribute, MemberInfo memberInfo)
	{
		string p = ((memberInfo is Type type) ? type.ToString() : $"{memberInfo.DeclaringType}.{memberInfo.Name}");
		throw new InvalidOperationException(SR.Format(SR.SerializationDuplicateAttribute, attribute, p));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationDuplicateTypeAttribute(Type classType, Type attribute)
	{
		throw new InvalidOperationException(SR.Format(SR.SerializationDuplicateTypeAttribute, classType, attribute));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationDuplicateTypeAttribute<TAttribute>(Type classType)
	{
		throw new InvalidOperationException(SR.Format(SR.SerializationDuplicateTypeAttribute, classType, typeof(TAttribute)));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_ExtensionDataConflictsWithUnmappedMemberHandling(Type classType, JsonPropertyInfo jsonPropertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.ExtensionDataConflictsWithUnmappedMemberHandling, classType, jsonPropertyInfo.MemberName));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_SerializationDataExtensionPropertyInvalid(JsonPropertyInfo jsonPropertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.SerializationDataExtensionPropertyInvalid, jsonPropertyInfo.PropertyType, jsonPropertyInfo.MemberName));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_PropertyTypeNotNullable(JsonPropertyInfo jsonPropertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.PropertyTypeNotNullable, jsonPropertyInfo.PropertyType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NodeJsonObjectCustomConverterNotAllowedOnExtensionProperty()
	{
		throw new InvalidOperationException(SR.NodeJsonObjectCustomConverterNotAllowedOnExtensionProperty);
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException(scoped ref ReadStack state, in Utf8JsonReader reader, Exception innerException)
	{
		string text = innerException.Message;
		Type type = state.Current.JsonPropertyInfo?.PropertyType ?? state.Current.JsonTypeInfo.Type;
		if (!text.Contains(type.ToString()))
		{
			if (text.Length > 0)
			{
				text += " ";
			}
			text += SR.Format(SR.SerializationNotSupportedParentType, type);
		}
		long lineNumber = reader.CurrentState._lineNumber;
		long bytePositionInLine = reader.CurrentState._bytePositionInLine;
		text += $" Path: {state.JsonPath()} | LineNumber: {lineNumber} | BytePositionInLine: {bytePositionInLine}.";
		throw new NotSupportedException(text, innerException);
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException(ref WriteStack state, Exception innerException)
	{
		string text = innerException.Message;
		Type type = state.Current.JsonPropertyInfo?.PropertyType ?? state.Current.JsonTypeInfo.Type;
		if (!text.Contains(type.ToString()))
		{
			if (text.Length > 0)
			{
				text += " ";
			}
			text += SR.Format(SR.SerializationNotSupportedParentType, type);
		}
		text = text + " Path: " + state.PropertyPath() + ".";
		throw new NotSupportedException(text, innerException);
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_DeserializeNoConstructor(JsonTypeInfo typeInfo, ref Utf8JsonReader reader, scoped ref ReadStack state)
	{
		Type type = typeInfo.Type;
		string message;
		if (type.IsInterface || type.IsAbstract)
		{
			if (typeInfo.PolymorphicTypeResolver?.UsesTypeDiscriminators ?? false)
			{
				message = SR.Format(SR.DeserializationMustSpecifyTypeDiscriminator, type);
			}
			else
			{
				JsonTypeInfoKind kind = typeInfo.Kind;
				bool flag = (uint)(kind - 2) <= 1u;
				message = ((!flag) ? SR.Format(SR.DeserializeInterfaceOrAbstractType, type) : SR.Format(SR.CannotPopulateCollection, type));
			}
		}
		else
		{
			message = SR.Format(SR.DeserializeNoConstructor, "JsonConstructorAttribute", type);
		}
		ThrowNotSupportedException(ref state, in reader, new NotSupportedException(message));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_CannotPopulateCollection(Type type, ref Utf8JsonReader reader, scoped ref ReadStack state)
	{
		ThrowNotSupportedException(ref state, in reader, new NotSupportedException(SR.Format(SR.CannotPopulateCollection, type)));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataValuesInvalidToken(JsonTokenType tokenType)
	{
		ThrowJsonException(SR.Format(SR.MetadataInvalidTokenAfterValues, tokenType));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataReferenceNotFound(string id)
	{
		ThrowJsonException(SR.Format(SR.MetadataReferenceNotFound, id));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataValueWasNotString(JsonTokenType tokenType)
	{
		ThrowJsonException(SR.Format(SR.MetadataValueWasNotString, tokenType));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataValueWasNotString(JsonValueKind valueKind)
	{
		ThrowJsonException(SR.Format(SR.MetadataValueWasNotString, valueKind));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataReferenceObjectCannotContainOtherProperties(ReadOnlySpan<byte> propertyName, scoped ref ReadStack state)
	{
		state.Current.JsonPropertyName = propertyName.ToArray();
		ThrowJsonException_MetadataReferenceObjectCannotContainOtherProperties();
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataUnexpectedProperty(ReadOnlySpan<byte> propertyName, scoped ref ReadStack state)
	{
		state.Current.JsonPropertyName = propertyName.ToArray();
		ThrowJsonException(SR.Format(SR.MetadataUnexpectedProperty));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_UnmappedJsonProperty(Type type, string unmappedPropertyName)
	{
		throw new JsonException(SR.Format(SR.UnmappedJsonProperty, unmappedPropertyName, type));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataReferenceObjectCannotContainOtherProperties()
	{
		ThrowJsonException(SR.MetadataReferenceCannotContainOtherProperties);
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataIdCannotBeCombinedWithRef(ReadOnlySpan<byte> propertyName, scoped ref ReadStack state)
	{
		state.Current.JsonPropertyName = propertyName.ToArray();
		ThrowJsonException(SR.MetadataIdCannotBeCombinedWithRef);
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataStandaloneValuesProperty(scoped ref ReadStack state, ReadOnlySpan<byte> propertyName)
	{
		state.Current.JsonPropertyName = propertyName.ToArray();
		ThrowJsonException(SR.MetadataStandaloneValuesProperty);
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataInvalidPropertyWithLeadingDollarSign(ReadOnlySpan<byte> propertyName, scoped ref ReadStack state, in Utf8JsonReader reader)
	{
		if (state.Current.IsProcessingDictionary())
		{
			state.Current.JsonPropertyNameAsString = reader.GetString();
		}
		else
		{
			state.Current.JsonPropertyName = propertyName.ToArray();
		}
		ThrowJsonException(SR.MetadataInvalidPropertyWithLeadingDollarSign);
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataDuplicateIdFound(string id)
	{
		ThrowJsonException(SR.Format(SR.MetadataDuplicateIdFound, id));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_DuplicateMetadataProperty(ReadOnlySpan<byte> utf8PropertyName)
	{
		ThrowJsonException(SR.Format(SR.DuplicateMetadataProperty, JsonHelpers.Utf8GetString(utf8PropertyName)));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataInvalidReferenceToValueType(Type propertyType)
	{
		ThrowJsonException(SR.Format(SR.MetadataInvalidReferenceToValueType, propertyType));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataInvalidPropertyInArrayMetadata(scoped ref ReadStack state, Type propertyType, in Utf8JsonReader reader)
	{
		state.Current.JsonPropertyName = (reader.HasValueSequence ? reader.ValueSequence.ToArray<byte>() : reader.ValueSpan.ToArray());
		string p = reader.GetString();
		ThrowJsonException(SR.Format(SR.MetadataPreservedArrayFailed, SR.Format(SR.MetadataInvalidPropertyInArrayMetadata, p), SR.Format(SR.DeserializeUnableToConvertValue, propertyType)));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataPreservedArrayValuesNotFound(scoped ref ReadStack state, Type propertyType)
	{
		state.Current.JsonPropertyName = null;
		ThrowJsonException(SR.Format(SR.MetadataPreservedArrayFailed, SR.MetadataStandaloneValuesProperty, SR.Format(SR.DeserializeUnableToConvertValue, propertyType)));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_MetadataCannotParsePreservedObjectIntoImmutable(Type propertyType)
	{
		ThrowJsonException(SR.Format(SR.MetadataCannotParsePreservedObjectToImmutable, propertyType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_MetadataReferenceOfTypeCannotBeAssignedToType(string referenceId, Type currentType, Type typeToConvert)
	{
		throw new InvalidOperationException(SR.Format(SR.MetadataReferenceOfTypeCannotBeAssignedToType, referenceId, currentType, typeToConvert));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonPropertyInfoIsBoundToDifferentJsonTypeInfo(JsonPropertyInfo propertyInfo)
	{
		throw new InvalidOperationException(SR.Format(SR.JsonPropertyInfoBoundToDifferentParent, propertyInfo.Name, propertyInfo.DeclaringTypeInfo.Type.FullName));
	}

	[DoesNotReturn]
	internal static void ThrowUnexpectedMetadataException(ReadOnlySpan<byte> propertyName, ref Utf8JsonReader reader, scoped ref ReadStack state)
	{
		if (JsonSerializer.GetMetadataPropertyName(propertyName, state.Current.BaseJsonTypeInfo.PolymorphicTypeResolver) != MetadataPropertyName.None)
		{
			ThrowJsonException_MetadataUnexpectedProperty(propertyName, ref state);
		}
		else
		{
			ThrowJsonException_MetadataInvalidPropertyWithLeadingDollarSign(propertyName, ref state, in reader);
		}
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_NoMetadataForType(Type type, IJsonTypeInfoResolver resolver)
	{
		throw new NotSupportedException(SR.Format(SR.NoMetadataForType, type, resolver?.ToString() ?? "<null>"));
	}

	public static NotSupportedException GetNotSupportedException_AmbiguousMetadataForType(Type type, Type match1, Type match2)
	{
		return new NotSupportedException(SR.Format(SR.AmbiguousMetadataForType, type, match1, match2));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_ConstructorContainsNullParameterNames(Type declaringType)
	{
		throw new NotSupportedException(SR.Format(SR.ConstructorContainsNullParameterNames, declaringType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NoMetadataForType(Type type, IJsonTypeInfoResolver resolver)
	{
		throw new InvalidOperationException(SR.Format(SR.NoMetadataForType, type, resolver?.ToString() ?? "<null>"));
	}

	public static Exception GetInvalidOperationException_NoMetadataForTypeProperties(IJsonTypeInfoResolver resolver, Type type)
	{
		return new InvalidOperationException(SR.Format(SR.NoMetadataForTypeProperties, resolver?.ToString() ?? "<null>", type));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_NoMetadataForTypeProperties(IJsonTypeInfoResolver resolver, Type type)
	{
		throw GetInvalidOperationException_NoMetadataForTypeProperties(resolver, type);
	}

	[DoesNotReturn]
	public static void ThrowMissingMemberException_MissingFSharpCoreMember(string missingFsharpCoreMember)
	{
		throw new MissingMemberException(SR.Format(SR.MissingFSharpCoreMember, missingFsharpCoreMember));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_BaseConverterDoesNotSupportMetadata(Type derivedType)
	{
		throw new NotSupportedException(SR.Format(SR.Polymorphism_DerivedConverterDoesNotSupportMetadata, derivedType));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_DerivedConverterDoesNotSupportMetadata(Type derivedType)
	{
		throw new NotSupportedException(SR.Format(SR.Polymorphism_DerivedConverterDoesNotSupportMetadata, derivedType));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_RuntimeTypeNotSupported(Type baseType, Type runtimeType)
	{
		throw new NotSupportedException(SR.Format(SR.Polymorphism_RuntimeTypeNotSupported, runtimeType, baseType));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_RuntimeTypeDiamondAmbiguity(Type baseType, Type runtimeType, Type derivedType1, Type derivedType2)
	{
		throw new NotSupportedException(SR.Format(SR.Polymorphism_RuntimeTypeDiamondAmbiguity, runtimeType, derivedType1, derivedType2, baseType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_TypeDoesNotSupportPolymorphism(Type baseType)
	{
		throw new InvalidOperationException(SR.Format(SR.Polymorphism_TypeDoesNotSupportPolymorphism, baseType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_DerivedTypeNotSupported(Type baseType, Type derivedType)
	{
		throw new InvalidOperationException(SR.Format(SR.Polymorphism_DerivedTypeIsNotSupported, derivedType, baseType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_DerivedTypeIsAlreadySpecified(Type baseType, Type derivedType)
	{
		throw new InvalidOperationException(SR.Format(SR.Polymorphism_DerivedTypeIsAlreadySpecified, baseType, derivedType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_TypeDicriminatorIdIsAlreadySpecified(Type baseType, object typeDiscriminator)
	{
		throw new InvalidOperationException(SR.Format(SR.Polymorphism_TypeDicriminatorIdIsAlreadySpecified, baseType, typeDiscriminator));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_InvalidCustomTypeDiscriminatorPropertyName()
	{
		throw new InvalidOperationException(SR.Polymorphism_InvalidCustomTypeDiscriminatorPropertyName);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_PolymorphicTypeConfigurationDoesNotSpecifyDerivedTypes(Type baseType)
	{
		throw new InvalidOperationException(SR.Format(SR.Polymorphism_ConfigurationDoesNotSpecifyDerivedTypes, baseType));
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_UnsupportedEnumIdentifier(Type enumType, string enumName)
	{
		throw new InvalidOperationException(SR.Format(SR.UnsupportedEnumIdentifier, enumType.Name, enumName));
	}

	[DoesNotReturn]
	public static void ThrowJsonException_UnrecognizedTypeDiscriminator(object typeDiscriminator)
	{
		ThrowJsonException(SR.Format(SR.Polymorphism_UnrecognizedTypeDiscriminator, typeDiscriminator));
	}

	[DoesNotReturn]
	public static void ThrowArgumentException_JsonPolymorphismOptionsAssociatedWithDifferentJsonTypeInfo(string parameterName)
	{
		throw new ArgumentException(SR.JsonPolymorphismOptionsAssociatedWithDifferentJsonTypeInfo, parameterName);
	}

	[DoesNotReturn]
	public static void ThrowOperationCanceledException_PipeWriteCanceled()
	{
		throw new OperationCanceledException(SR.PipeWriterCanceled);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_PipeWriterDoesNotImplementUnflushedBytes(PipeWriter pipeWriter)
	{
		throw new InvalidOperationException(SR.Format(SR.PipeWriter_DoesNotImplementUnflushedBytes, pipeWriter.GetType().Name));
	}

	[DoesNotReturn]
	public static void ThrowNotSupportedException_JsonSchemaExporterDoesNotSupportReferenceHandlerPreserve()
	{
		throw new NotSupportedException(SR.JsonSchemaExporter_ReferenceHandlerPreserve_NotSupported);
	}

	[DoesNotReturn]
	public static void ThrowInvalidOperationException_JsonSchemaExporterDepthTooLarge()
	{
		throw new InvalidOperationException(SR.JsonSchemaExporter_DepthTooLarge);
	}
}
