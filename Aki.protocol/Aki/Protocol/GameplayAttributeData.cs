using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GameplayAttributeData : IMessage<GameplayAttributeData>, IMessage, IEquatable<GameplayAttributeData>, IDeepCloneable<GameplayAttributeData>, IBufferMessage
{
	private static readonly MessageParser<GameplayAttributeData> _parser = new MessageParser<GameplayAttributeData>((Func<GameplayAttributeData>)(() => new GameplayAttributeData()));

	private UnknownFieldSet _unknownFields;

	public const int BaseValueFieldNumber = 1;

	private int baseValue_;

	public const int CurrentValueFieldNumber = 2;

	private int currentValue_;

	public const int AttributeTypeFieldNumber = 3;

	private int attributeType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GameplayAttributeData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BaseValue
	{
		get
		{
			return baseValue_;
		}
		set
		{
			baseValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentValue
	{
		get
		{
			return currentValue_;
		}
		set
		{
			currentValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttributeType
	{
		get
		{
			return attributeType_;
		}
		set
		{
			attributeType_ = value;
		}
	}

	public static GameplayAttributeData Create()
	{
		return new GameplayAttributeData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayAttributeData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayAttributeData(GameplayAttributeData other)
		: this()
	{
		baseValue_ = other.baseValue_;
		currentValue_ = other.currentValue_;
		attributeType_ = other.attributeType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayAttributeData Clone()
	{
		return new GameplayAttributeData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GameplayAttributeData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GameplayAttributeData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BaseValue != other.BaseValue)
		{
			return false;
		}
		if (CurrentValue != other.CurrentValue)
		{
			return false;
		}
		if (AttributeType != other.AttributeType)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BaseValue != 0)
		{
			num ^= BaseValue.GetHashCode();
		}
		if (CurrentValue != 0)
		{
			num ^= CurrentValue.GetHashCode();
		}
		if (AttributeType != 0)
		{
			num ^= AttributeType.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (BaseValue != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BaseValue);
		}
		if (CurrentValue != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurrentValue);
		}
		if (AttributeType != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AttributeType);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BaseValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseValue);
		}
		if (CurrentValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentValue);
		}
		if (AttributeType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttributeType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GameplayAttributeData other)
	{
		if (other != null)
		{
			if (other.BaseValue != 0)
			{
				BaseValue = other.BaseValue;
			}
			if (other.CurrentValue != 0)
			{
				CurrentValue = other.CurrentValue;
			}
			if (other.AttributeType != 0)
			{
				AttributeType = other.AttributeType;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				BaseValue = input.ReadInt32();
				break;
			case 16u:
				CurrentValue = input.ReadInt32();
				break;
			case 24u:
				AttributeType = input.ReadInt32();
				break;
			}
		}
	}
}
