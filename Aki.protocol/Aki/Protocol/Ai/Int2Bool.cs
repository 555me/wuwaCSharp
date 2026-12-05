using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Ai;

public sealed class Int2Bool : IMessage<Int2Bool>, IMessage, IEquatable<Int2Bool>, IDeepCloneable<Int2Bool>, IBufferMessage
{
	private static readonly MessageParser<Int2Bool> _parser = new MessageParser<Int2Bool>((Func<Int2Bool>)(() => new Int2Bool()));

	private UnknownFieldSet _unknownFields;

	public const int FirstFieldNumber = 1;

	private int first_;

	public const int SecondFieldNumber = 2;

	private bool second_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Int2Bool> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int First
	{
		get
		{
			return first_;
		}
		set
		{
			first_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Second
	{
		get
		{
			return second_;
		}
		set
		{
			second_ = value;
		}
	}

	public static Int2Bool Create()
	{
		return new Int2Bool();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Int2Bool()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Int2Bool(Int2Bool other)
		: this()
	{
		first_ = other.first_;
		second_ = other.second_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Int2Bool Clone()
	{
		return new Int2Bool(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Int2Bool);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Int2Bool other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (First != other.First)
		{
			return false;
		}
		if (Second != other.Second)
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
		if (First != 0)
		{
			num ^= First.GetHashCode();
		}
		if (Second)
		{
			num ^= Second.GetHashCode();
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
		if (First != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(First);
		}
		if (Second)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Second);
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
		if (First != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(First);
		}
		if (Second)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Int2Bool other)
	{
		if (other != null)
		{
			if (other.First != 0)
			{
				First = other.First;
			}
			if (other.Second)
			{
				Second = other.Second;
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
				First = input.ReadInt32();
				break;
			case 16u:
				Second = input.ReadBool();
				break;
			}
		}
	}
}
