using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Google.Protobuf;

internal abstract class JsonTokenizer
{
	private class JsonReplayTokenizer : JsonTokenizer
	{
		private readonly IList<JsonToken> tokens;

		private readonly JsonTokenizer nextTokenizer;

		private int nextTokenIndex;

		internal JsonReplayTokenizer(IList<JsonToken> tokens, JsonTokenizer nextTokenizer)
		{
			this.tokens = tokens;
			this.nextTokenizer = nextTokenizer;
		}

		protected override JsonToken NextImpl()
		{
			if (nextTokenIndex >= tokens.Count)
			{
				return nextTokenizer.Next();
			}
			return tokens[nextTokenIndex++];
		}
	}

	private sealed class JsonTextTokenizer : JsonTokenizer
	{
		private enum ContainerType
		{
			Document,
			Object,
			Array
		}

		[Flags]
		private enum State
		{
			StartOfDocument = 1,
			ExpectedEndOfDocument = 2,
			ReaderExhausted = 4,
			ObjectStart = 8,
			ObjectBeforeColon = 0x10,
			ObjectAfterColon = 0x20,
			ObjectAfterProperty = 0x40,
			ObjectAfterComma = 0x80,
			ArrayStart = 0x100,
			ArrayAfterValue = 0x200,
			ArrayAfterComma = 0x400
		}

		private class PushBackReader
		{
			private readonly TextReader reader;

			private int nextChar = -1;

			internal PushBackReader(TextReader reader)
			{
				this.reader = reader;
			}

			internal int Read()
			{
				if (nextChar != -1)
				{
					int result = nextChar;
					nextChar = -1;
					return result;
				}
				return reader.Read();
			}

			internal char ReadOrFail(string messageOnFailure)
			{
				int num = Read();
				if (num == -1)
				{
					throw CreateException(messageOnFailure);
				}
				return (char)num;
			}

			internal void PushBack(char c)
			{
				if (nextChar != -1)
				{
					throw new InvalidOperationException("Cannot push back when already buffering a character");
				}
				nextChar = c;
			}

			internal InvalidJsonException CreateException(string message)
			{
				return new InvalidJsonException(message);
			}
		}

		private static class StringBuilderCache
		{
			private const int MaxCachedStringBuilderSize = 360;

			private const int DefaultStringBuilderCapacity = 16;

			[ThreadStatic]
			private static StringBuilder cachedInstance;

			public static StringBuilder Acquire(int capacity = 16)
			{
				if (capacity <= 360)
				{
					StringBuilder stringBuilder = cachedInstance;
					if (stringBuilder != null && capacity <= stringBuilder.Capacity)
					{
						cachedInstance = null;
						stringBuilder.Clear();
						return stringBuilder;
					}
				}
				return new StringBuilder(capacity);
			}

			private static void Release(StringBuilder sb)
			{
				if (sb.Capacity <= 360)
				{
					cachedInstance = ((cachedInstance?.Capacity >= sb.Capacity) ? cachedInstance : sb);
				}
			}

			public static string GetStringAndRelease(StringBuilder sb)
			{
				string result = sb.ToString();
				Release(sb);
				return result;
			}
		}

		private static readonly State ValueStates = State.StartOfDocument | State.ObjectAfterColon | State.ArrayStart | State.ArrayAfterComma;

		private readonly Stack<ContainerType> containerStack = new Stack<ContainerType>();

		private readonly PushBackReader reader;

		private State state;

		internal JsonTextTokenizer(TextReader reader)
		{
			this.reader = new PushBackReader(reader);
			state = State.StartOfDocument;
			containerStack.Push(ContainerType.Document);
		}

		protected override JsonToken NextImpl()
		{
			if (state == State.ReaderExhausted)
			{
				throw new InvalidOperationException("Next() called after end of document");
			}
			while (true)
			{
				int num = reader.Read();
				switch (num)
				{
				case 9:
				case 10:
				case 13:
				case 32:
					break;
				case -1:
					ValidateState(State.ExpectedEndOfDocument, "Unexpected end of document in state: ");
					state = State.ReaderExhausted;
					return JsonToken.EndDocument;
				case 58:
					ValidateState(State.ObjectBeforeColon, "Invalid state to read a colon: ");
					state = State.ObjectAfterColon;
					break;
				case 44:
					ValidateState(State.ObjectAfterProperty | State.ArrayAfterValue, "Invalid state to read a comma: ");
					state = ((state == State.ObjectAfterProperty) ? State.ObjectAfterComma : State.ArrayAfterComma);
					break;
				case 34:
				{
					string text = ReadString();
					if ((state & (State.ObjectStart | State.ObjectAfterComma)) != 0)
					{
						state = State.ObjectBeforeColon;
						return JsonToken.Name(text);
					}
					ValidateAndModifyStateForValue("Invalid state to read a double quote: ");
					return JsonToken.Value(text);
				}
				case 123:
					ValidateState(ValueStates, "Invalid state to read an open brace: ");
					state = State.ObjectStart;
					containerStack.Push(ContainerType.Object);
					return JsonToken.StartObject;
				case 125:
					ValidateState(State.ObjectStart | State.ObjectAfterProperty, "Invalid state to read a close brace: ");
					PopContainer();
					return JsonToken.EndObject;
				case 91:
					ValidateState(ValueStates, "Invalid state to read an open square bracket: ");
					state = State.ArrayStart;
					containerStack.Push(ContainerType.Array);
					return JsonToken.StartArray;
				case 93:
					ValidateState(State.ArrayStart | State.ArrayAfterValue, "Invalid state to read a close square bracket: ");
					PopContainer();
					return JsonToken.EndArray;
				case 110:
					ConsumeLiteral("null");
					ValidateAndModifyStateForValue("Invalid state to read a null literal: ");
					return JsonToken.Null;
				case 116:
					ConsumeLiteral("true");
					ValidateAndModifyStateForValue("Invalid state to read a true literal: ");
					return JsonToken.True;
				case 102:
					ConsumeLiteral("false");
					ValidateAndModifyStateForValue("Invalid state to read a false literal: ");
					return JsonToken.False;
				case 45:
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
				case 55:
				case 56:
				case 57:
				{
					double value = ReadNumber((char)num);
					ValidateAndModifyStateForValue("Invalid state to read a number token: ");
					return JsonToken.Value(value);
				}
				default:
					throw new InvalidJsonException($"Invalid first character of token: {(char)num}");
				}
			}
		}

		private void ValidateState(State validStates, string errorPrefix)
		{
			if ((validStates & state) == 0)
			{
				throw reader.CreateException(errorPrefix + state);
			}
		}

		private string ReadString()
		{
			StringBuilder stringBuilder = StringBuilderCache.Acquire();
			bool flag = false;
			while (true)
			{
				char c = reader.ReadOrFail("Unexpected end of text while reading string");
				if (c < ' ')
				{
					throw reader.CreateException(string.Format(CultureInfo.InvariantCulture, "Invalid character in string literal: U+{0:x4}", (int)c));
				}
				switch (c)
				{
				case '"':
					if (flag)
					{
						throw reader.CreateException("Invalid use of surrogate pair code units");
					}
					return StringBuilderCache.GetStringAndRelease(stringBuilder);
				case '\\':
					c = ReadEscapedCharacter();
					break;
				}
				if (flag != char.IsLowSurrogate(c))
				{
					break;
				}
				flag = char.IsHighSurrogate(c);
				stringBuilder.Append(c);
			}
			throw reader.CreateException("Invalid use of surrogate pair code units");
		}

		private char ReadEscapedCharacter()
		{
			char c = reader.ReadOrFail("Unexpected end of text while reading character escape sequence");
			return c switch
			{
				'n' => '\n', 
				'\\' => '\\', 
				'b' => '\b', 
				'f' => '\f', 
				'r' => '\r', 
				't' => '\t', 
				'"' => '"', 
				'/' => '/', 
				'u' => ReadUnicodeEscape(), 
				_ => throw reader.CreateException(string.Format(CultureInfo.InvariantCulture, "Invalid character in character escape sequence: U+{0:x4}", (int)c)), 
			};
		}

		private char ReadUnicodeEscape()
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				char c = reader.ReadOrFail("Unexpected end of text while reading Unicode escape sequence");
				int num2;
				if (c >= '0' && c <= '9')
				{
					num2 = c - 48;
				}
				else if (c >= 'a' && c <= 'f')
				{
					num2 = c - 97 + 10;
				}
				else
				{
					if (c < 'A' || c > 'F')
					{
						throw reader.CreateException(string.Format(CultureInfo.InvariantCulture, "Invalid character in character escape sequence: U+{0:x4}", (int)c));
					}
					num2 = c - 65 + 10;
				}
				num = (num << 4) + num2;
			}
			return (char)num;
		}

		private void ConsumeLiteral(string text)
		{
			for (int i = 1; i < text.Length; i++)
			{
				int num = reader.Read();
				if (num != text[i])
				{
					string message = ((num == -1) ? ("Unexpected end of text while reading literal token " + text) : ("Unexpected character while reading literal token " + text));
					throw reader.CreateException(message);
				}
			}
		}

		private double ReadNumber(char initialCharacter)
		{
			StringBuilder stringBuilder = StringBuilderCache.Acquire();
			if (initialCharacter == '-')
			{
				stringBuilder.Append('-');
			}
			else
			{
				reader.PushBack(initialCharacter);
			}
			int num = ReadInt(stringBuilder);
			if (num == 46)
			{
				num = ReadFrac(stringBuilder);
			}
			if (num == 101 || num == 69)
			{
				num = ReadExp(stringBuilder);
			}
			if (num != -1)
			{
				reader.PushBack((char)num);
			}
			string stringAndRelease = StringBuilderCache.GetStringAndRelease(stringBuilder);
			try
			{
				double num2 = double.Parse(stringAndRelease, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture);
				if (double.IsInfinity(num2))
				{
					throw reader.CreateException("Numeric value out of range: " + stringAndRelease);
				}
				return num2;
			}
			catch (OverflowException)
			{
				throw reader.CreateException("Numeric value out of range: " + stringAndRelease);
			}
		}

		private int ReadInt(StringBuilder builder)
		{
			char c = reader.ReadOrFail("Invalid numeric literal");
			if (c < '0' || c > '9')
			{
				throw reader.CreateException("Invalid numeric literal");
			}
			builder.Append(c);
			int result = ConsumeDigits(builder, out var count);
			if (c == '0' && count != 0)
			{
				throw reader.CreateException("Invalid numeric literal: leading 0 for non-zero value.");
			}
			return result;
		}

		private int ReadFrac(StringBuilder builder)
		{
			builder.Append('.');
			int result = ConsumeDigits(builder, out var count);
			if (count == 0)
			{
				throw reader.CreateException("Invalid numeric literal: fraction with no trailing digits");
			}
			return result;
		}

		private int ReadExp(StringBuilder builder)
		{
			builder.Append('E');
			int num = reader.Read();
			switch (num)
			{
			case -1:
				throw reader.CreateException("Invalid numeric literal: exponent with no trailing digits");
			case 43:
			case 45:
				builder.Append((char)num);
				break;
			default:
				reader.PushBack((char)num);
				break;
			}
			num = ConsumeDigits(builder, out var count);
			if (count == 0)
			{
				throw reader.CreateException("Invalid numeric literal: exponent without value");
			}
			return num;
		}

		private int ConsumeDigits(StringBuilder builder, out int count)
		{
			count = 0;
			int num;
			while (true)
			{
				num = reader.Read();
				if (num == -1 || num < 48 || num > 57)
				{
					break;
				}
				count++;
				builder.Append((char)num);
			}
			return num;
		}

		private void ValidateAndModifyStateForValue(string errorPrefix)
		{
			ValidateState(ValueStates, errorPrefix);
			switch (state)
			{
			case State.StartOfDocument:
				state = State.ExpectedEndOfDocument;
				break;
			case State.ObjectAfterColon:
				state = State.ObjectAfterProperty;
				break;
			case State.ArrayStart:
			case State.ArrayAfterComma:
				state = State.ArrayAfterValue;
				break;
			default:
				throw new InvalidOperationException("ValidateAndModifyStateForValue does not handle all value states (and should)");
			}
		}

		private void PopContainer()
		{
			containerStack.Pop();
			ContainerType containerType = containerStack.Peek();
			state = containerType switch
			{
				ContainerType.Object => State.ObjectAfterProperty, 
				ContainerType.Array => State.ArrayAfterValue, 
				ContainerType.Document => State.ExpectedEndOfDocument, 
				_ => throw new InvalidOperationException("Unexpected container type: " + containerType), 
			};
		}
	}

	private JsonToken bufferedToken;

	internal int ObjectDepth { get; private set; }

	internal static JsonTokenizer FromTextReader(TextReader reader)
	{
		return new JsonTextTokenizer(reader);
	}

	internal static JsonTokenizer FromReplayedTokens(IList<JsonToken> tokens, JsonTokenizer continuation)
	{
		return new JsonReplayTokenizer(tokens, continuation);
	}

	internal void PushBack(JsonToken token)
	{
		if (bufferedToken != null)
		{
			throw new InvalidOperationException("Can't push back twice");
		}
		bufferedToken = token;
		if (token.Type == JsonToken.TokenType.StartObject)
		{
			ObjectDepth--;
		}
		else if (token.Type == JsonToken.TokenType.EndObject)
		{
			ObjectDepth++;
		}
	}

	internal JsonToken Next()
	{
		JsonToken jsonToken;
		if (bufferedToken != null)
		{
			jsonToken = bufferedToken;
			bufferedToken = null;
		}
		else
		{
			jsonToken = NextImpl();
		}
		if (jsonToken.Type == JsonToken.TokenType.StartObject)
		{
			ObjectDepth++;
		}
		else if (jsonToken.Type == JsonToken.TokenType.EndObject)
		{
			ObjectDepth--;
		}
		return jsonToken;
	}

	protected abstract JsonToken NextImpl();

	internal void SkipValue()
	{
		int num = 0;
		do
		{
			switch (Next().Type)
			{
			case JsonToken.TokenType.EndObject:
			case JsonToken.TokenType.EndArray:
				num--;
				break;
			case JsonToken.TokenType.StartObject:
			case JsonToken.TokenType.StartArray:
				num++;
				break;
			}
		}
		while (num != 0);
	}
}
