using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaDiscountInfo : IMessage<GachaDiscountInfo>, IMessage, IEquatable<GachaDiscountInfo>, IDeepCloneable<GachaDiscountInfo>, IBufferMessage
{
	private static readonly MessageParser<GachaDiscountInfo> _parser = new MessageParser<GachaDiscountInfo>((Func<GachaDiscountInfo>)(() => new GachaDiscountInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TimesFieldNumber = 1;

	private int times_;

	public const int LimitTimesFieldNumber = 2;

	private int limitTimes_;

	public const int DiscountConsumeFieldNumber = 3;

	private int discountConsume_;

	public const int UsedTimesFieldNumber = 4;

	private int usedTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GachaDiscountInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Times
	{
		get
		{
			return times_;
		}
		set
		{
			times_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LimitTimes
	{
		get
		{
			return limitTimes_;
		}
		set
		{
			limitTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiscountConsume
	{
		get
		{
			return discountConsume_;
		}
		set
		{
			discountConsume_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UsedTimes
	{
		get
		{
			return usedTimes_;
		}
		set
		{
			usedTimes_ = value;
		}
	}

	public static GachaDiscountInfo Create()
	{
		return new GachaDiscountInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaDiscountInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaDiscountInfo(GachaDiscountInfo other)
		: this()
	{
		times_ = other.times_;
		limitTimes_ = other.limitTimes_;
		discountConsume_ = other.discountConsume_;
		usedTimes_ = other.usedTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaDiscountInfo Clone()
	{
		return new GachaDiscountInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaDiscountInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaDiscountInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Times != other.Times)
		{
			return false;
		}
		if (LimitTimes != other.LimitTimes)
		{
			return false;
		}
		if (DiscountConsume != other.DiscountConsume)
		{
			return false;
		}
		if (UsedTimes != other.UsedTimes)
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
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
		}
		if (LimitTimes != 0)
		{
			num ^= LimitTimes.GetHashCode();
		}
		if (DiscountConsume != 0)
		{
			num ^= DiscountConsume.GetHashCode();
		}
		if (UsedTimes != 0)
		{
			num ^= UsedTimes.GetHashCode();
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
		if (Times != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Times);
		}
		if (LimitTimes != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LimitTimes);
		}
		if (DiscountConsume != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(DiscountConsume);
		}
		if (UsedTimes != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(UsedTimes);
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
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Times);
		}
		if (LimitTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitTimes);
		}
		if (DiscountConsume != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiscountConsume);
		}
		if (UsedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaDiscountInfo other)
	{
		if (other != null)
		{
			if (other.Times != 0)
			{
				Times = other.Times;
			}
			if (other.LimitTimes != 0)
			{
				LimitTimes = other.LimitTimes;
			}
			if (other.DiscountConsume != 0)
			{
				DiscountConsume = other.DiscountConsume;
			}
			if (other.UsedTimes != 0)
			{
				UsedTimes = other.UsedTimes;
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
				Times = input.ReadInt32();
				break;
			case 16u:
				LimitTimes = input.ReadInt32();
				break;
			case 24u:
				DiscountConsume = input.ReadInt32();
				break;
			case 32u:
				UsedTimes = input.ReadInt32();
				break;
			}
		}
	}
}
