using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhBaPlanSetStatusInfo : IMessage<PhBaPlanSetStatusInfo>, IMessage, IEquatable<PhBaPlanSetStatusInfo>, IDeepCloneable<PhBaPlanSetStatusInfo>, IBufferMessage
{
	private static readonly MessageParser<PhBaPlanSetStatusInfo> _parser = new MessageParser<PhBaPlanSetStatusInfo>((Func<PhBaPlanSetStatusInfo>)(() => new PhBaPlanSetStatusInfo()));

	private UnknownFieldSet _unknownFields;

	public const int OpenFieldNumber = 1;

	private bool open_;

	public const int SuitFieldNumber = 2;

	private int suit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhBaPlanSetStatusInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Open
	{
		get
		{
			return open_;
		}
		set
		{
			open_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Suit
	{
		get
		{
			return suit_;
		}
		set
		{
			suit_ = value;
		}
	}

	public static PhBaPlanSetStatusInfo Create()
	{
		return new PhBaPlanSetStatusInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSetStatusInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSetStatusInfo(PhBaPlanSetStatusInfo other)
		: this()
	{
		open_ = other.open_;
		suit_ = other.suit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSetStatusInfo Clone()
	{
		return new PhBaPlanSetStatusInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaPlanSetStatusInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaPlanSetStatusInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Open != other.Open)
		{
			return false;
		}
		if (Suit != other.Suit)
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
		if (Open)
		{
			num ^= Open.GetHashCode();
		}
		if (Suit != 0)
		{
			num ^= Suit.GetHashCode();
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
		if (Open)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(Open);
		}
		if (Suit != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Suit);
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
		if (Open)
		{
			num += 2;
		}
		if (Suit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Suit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhBaPlanSetStatusInfo other)
	{
		if (other != null)
		{
			if (other.Open)
			{
				Open = other.Open;
			}
			if (other.Suit != 0)
			{
				Suit = other.Suit;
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
				Open = input.ReadBool();
				break;
			case 16u:
				Suit = input.ReadInt32();
				break;
			}
		}
	}
}
