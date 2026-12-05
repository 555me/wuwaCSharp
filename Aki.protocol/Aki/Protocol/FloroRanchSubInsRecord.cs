using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchSubInsRecord : IMessage<FloroRanchSubInsRecord>, IMessage, IEquatable<FloroRanchSubInsRecord>, IDeepCloneable<FloroRanchSubInsRecord>, IBufferMessage
{
	private static readonly MessageParser<FloroRanchSubInsRecord> _parser = new MessageParser<FloroRanchSubInsRecord>((Func<FloroRanchSubInsRecord>)(() => new FloroRanchSubInsRecord()));

	private UnknownFieldSet _unknownFields;

	public const int SubInsIdFieldNumber = 1;

	private int subInsId_;

	public const int MaxDayFieldNumber = 2;

	private int maxDay_;

	public const int MaxCoinFieldNumber = 3;

	private long maxCoin_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FloroRanchSubInsRecord> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubInsId
	{
		get
		{
			return subInsId_;
		}
		set
		{
			subInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxDay
	{
		get
		{
			return maxDay_;
		}
		set
		{
			maxDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MaxCoin
	{
		get
		{
			return maxCoin_;
		}
		set
		{
			maxCoin_ = value;
		}
	}

	public static FloroRanchSubInsRecord Create()
	{
		return new FloroRanchSubInsRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchSubInsRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchSubInsRecord(FloroRanchSubInsRecord other)
		: this()
	{
		subInsId_ = other.subInsId_;
		maxDay_ = other.maxDay_;
		maxCoin_ = other.maxCoin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchSubInsRecord Clone()
	{
		return new FloroRanchSubInsRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchSubInsRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchSubInsRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubInsId != other.SubInsId)
		{
			return false;
		}
		if (MaxDay != other.MaxDay)
		{
			return false;
		}
		if (MaxCoin != other.MaxCoin)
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
		if (SubInsId != 0)
		{
			num ^= SubInsId.GetHashCode();
		}
		if (MaxDay != 0)
		{
			num ^= MaxDay.GetHashCode();
		}
		if (MaxCoin != 0L)
		{
			num ^= MaxCoin.GetHashCode();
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
		if (SubInsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SubInsId);
		}
		if (MaxDay != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MaxDay);
		}
		if (MaxCoin != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(MaxCoin);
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
		if (SubInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubInsId);
		}
		if (MaxDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxDay);
		}
		if (MaxCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxCoin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchSubInsRecord other)
	{
		if (other != null)
		{
			if (other.SubInsId != 0)
			{
				SubInsId = other.SubInsId;
			}
			if (other.MaxDay != 0)
			{
				MaxDay = other.MaxDay;
			}
			if (other.MaxCoin != 0L)
			{
				MaxCoin = other.MaxCoin;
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
				SubInsId = input.ReadInt32();
				break;
			case 16u:
				MaxDay = input.ReadInt32();
				break;
			case 24u:
				MaxCoin = input.ReadInt64();
				break;
			}
		}
	}
}
