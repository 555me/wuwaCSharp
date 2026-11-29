using System;

namespace Google.Protobuf;

internal sealed class JsonToken : IEquatable<JsonToken>
{
	internal enum TokenType
	{
		Null,
		False,
		True,
		StringValue,
		Number,
		Name,
		StartObject,
		EndObject,
		StartArray,
		EndArray,
		EndDocument
	}

	private readonly TokenType type;

	private readonly string stringValue;

	private readonly double numberValue;

	internal static JsonToken Null { get; } = new JsonToken(TokenType.Null);

	internal static JsonToken False { get; } = new JsonToken(TokenType.False);

	internal static JsonToken True { get; } = new JsonToken(TokenType.True);

	internal static JsonToken StartObject { get; } = new JsonToken(TokenType.StartObject);

	internal static JsonToken EndObject { get; } = new JsonToken(TokenType.EndObject);

	internal static JsonToken StartArray { get; } = new JsonToken(TokenType.StartArray);

	internal static JsonToken EndArray { get; } = new JsonToken(TokenType.EndArray);

	internal static JsonToken EndDocument { get; } = new JsonToken(TokenType.EndDocument);

	internal TokenType Type => type;

	internal string StringValue => stringValue;

	internal double NumberValue => numberValue;

	internal static JsonToken Name(string name)
	{
		return new JsonToken(TokenType.Name, name);
	}

	internal static JsonToken Value(string value)
	{
		return new JsonToken(TokenType.StringValue, value);
	}

	internal static JsonToken Value(double value)
	{
		return new JsonToken(TokenType.Number, null, value);
	}

	private JsonToken(TokenType type, string stringValue = null, double numberValue = 0.0)
	{
		this.type = type;
		this.stringValue = stringValue;
		this.numberValue = numberValue;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as JsonToken);
	}

	public override int GetHashCode()
	{
		int num = (((int)(17 * 31 + type) * 31 + stringValue != null) ? stringValue.GetHashCode() : 0) * 31;
		double num2 = numberValue;
		return num + num2.GetHashCode();
	}

	public override string ToString()
	{
		return type switch
		{
			TokenType.Null => "null", 
			TokenType.True => "true", 
			TokenType.False => "false", 
			TokenType.Name => "name (" + stringValue + ")", 
			TokenType.StringValue => "value (" + stringValue + ")", 
			TokenType.Number => $"number ({numberValue})", 
			TokenType.StartObject => "start-object", 
			TokenType.EndObject => "end-object", 
			TokenType.StartArray => "start-array", 
			TokenType.EndArray => "end-array", 
			TokenType.EndDocument => "end-document", 
			_ => throw new InvalidOperationException($"Token is of unknown type {type}"), 
		};
	}

	public bool Equals(JsonToken other)
	{
		if (other == null)
		{
			return false;
		}
		if (other.type == type && other.stringValue == stringValue)
		{
			double num = other.numberValue;
			return num.Equals(numberValue);
		}
		return false;
	}
}
