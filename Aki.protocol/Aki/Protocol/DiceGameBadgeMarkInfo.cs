using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameBadgeMarkInfo : IMessage<DiceGameBadgeMarkInfo>, IMessage, IEquatable<DiceGameBadgeMarkInfo>, IDeepCloneable<DiceGameBadgeMarkInfo>, IBufferMessage
{
	private static readonly MessageParser<DiceGameBadgeMarkInfo> _parser = new MessageParser<DiceGameBadgeMarkInfo>((Func<DiceGameBadgeMarkInfo>)(() => new DiceGameBadgeMarkInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private DiceGameBadgeMarkType type_;

	public const int CountFieldNumber = 2;

	private int count_;

	public const int MaxCountFieldNumber = 3;

	private int maxCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameBadgeMarkInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeMarkType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxCount
	{
		get
		{
			return maxCount_;
		}
		set
		{
			maxCount_ = value;
		}
	}

	public static DiceGameBadgeMarkInfo Create()
	{
		return new DiceGameBadgeMarkInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeMarkInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeMarkInfo(DiceGameBadgeMarkInfo other)
		: this()
	{
		type_ = other.type_;
		count_ = other.count_;
		maxCount_ = other.maxCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeMarkInfo Clone()
	{
		return new DiceGameBadgeMarkInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameBadgeMarkInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameBadgeMarkInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (MaxCount != other.MaxCount)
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
		if (Type != DiceGameBadgeMarkType.DiceGameBadgeMarkAnger)
		{
			num ^= Type.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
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
		if (Type != DiceGameBadgeMarkType.DiceGameBadgeMarkAnger)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (Count != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Count);
		}
		if (MaxCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxCount);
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
		if (Type != DiceGameBadgeMarkType.DiceGameBadgeMarkAnger)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameBadgeMarkInfo other)
	{
		if (other != null)
		{
			if (other.Type != DiceGameBadgeMarkType.DiceGameBadgeMarkAnger)
			{
				Type = other.Type;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.MaxCount != 0)
			{
				MaxCount = other.MaxCount;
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
				Type = (DiceGameBadgeMarkType)input.ReadEnum();
				break;
			case 16u:
				Count = input.ReadInt32();
				break;
			case 24u:
				MaxCount = input.ReadInt32();
				break;
			}
		}
	}
}
