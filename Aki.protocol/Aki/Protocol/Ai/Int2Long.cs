using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Ai;

public sealed class Int2Long : IMessage<Int2Long>, IMessage, IEquatable<Int2Long>, IDeepCloneable<Int2Long>, IBufferMessage
{
	private static readonly MessageParser<Int2Long> _parser = new MessageParser<Int2Long>((Func<Int2Long>)(() => new Int2Long()));

	private UnknownFieldSet _unknownFields;

	public const int FirstFieldNumber = 1;

	private int first_;

	public const int SecondFieldNumber = 2;

	private long second_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Int2Long> Parser => _parser;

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
	public long Second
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

	public static Int2Long Create()
	{
		return new Int2Long();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Int2Long()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Int2Long(Int2Long other)
		: this()
	{
		first_ = other.first_;
		second_ = other.second_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Int2Long Clone()
	{
		return new Int2Long(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Int2Long);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Int2Long other)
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
		if (Second != 0L)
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
		if (Second != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(Second);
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
		if (Second != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Second);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Int2Long other)
	{
		if (other != null)
		{
			if (other.First != 0)
			{
				First = other.First;
			}
			if (other.Second != 0L)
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
				Second = input.ReadInt64();
				break;
			}
		}
	}
}
