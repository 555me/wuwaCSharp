using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ItemExchangeInfo : IMessage<ItemExchangeInfo>, IMessage, IEquatable<ItemExchangeInfo>, IDeepCloneable<ItemExchangeInfo>, IBufferMessage
{
	private static readonly MessageParser<ItemExchangeInfo> _parser = new MessageParser<ItemExchangeInfo>((Func<ItemExchangeInfo>)(() => new ItemExchangeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int TodayTimesFieldNumber = 2;

	private int todayTimes_;

	public const int TotalTimesFieldNumber = 3;

	private int totalTimes_;

	public const int DailyLimitFieldNumber = 4;

	private int dailyLimit_;

	public const int TotalLimitFieldNumber = 5;

	private int totalLimit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ItemExchangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TodayTimes
	{
		get
		{
			return todayTimes_;
		}
		set
		{
			todayTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalTimes
	{
		get
		{
			return totalTimes_;
		}
		set
		{
			totalTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DailyLimit
	{
		get
		{
			return dailyLimit_;
		}
		set
		{
			dailyLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalLimit
	{
		get
		{
			return totalLimit_;
		}
		set
		{
			totalLimit_ = value;
		}
	}

	public static ItemExchangeInfo Create()
	{
		return new ItemExchangeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemExchangeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemExchangeInfo(ItemExchangeInfo other)
		: this()
	{
		itemId_ = other.itemId_;
		todayTimes_ = other.todayTimes_;
		totalTimes_ = other.totalTimes_;
		dailyLimit_ = other.dailyLimit_;
		totalLimit_ = other.totalLimit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemExchangeInfo Clone()
	{
		return new ItemExchangeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ItemExchangeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ItemExchangeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (TodayTimes != other.TodayTimes)
		{
			return false;
		}
		if (TotalTimes != other.TotalTimes)
		{
			return false;
		}
		if (DailyLimit != other.DailyLimit)
		{
			return false;
		}
		if (TotalLimit != other.TotalLimit)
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
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (TodayTimes != 0)
		{
			num ^= TodayTimes.GetHashCode();
		}
		if (TotalTimes != 0)
		{
			num ^= TotalTimes.GetHashCode();
		}
		if (DailyLimit != 0)
		{
			num ^= DailyLimit.GetHashCode();
		}
		if (TotalLimit != 0)
		{
			num ^= TotalLimit.GetHashCode();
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
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ItemId);
		}
		if (TodayTimes != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TodayTimes);
		}
		if (TotalTimes != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TotalTimes);
		}
		if (DailyLimit != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(DailyLimit);
		}
		if (TotalLimit != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(TotalLimit);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (TodayTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TodayTimes);
		}
		if (TotalTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTimes);
		}
		if (DailyLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyLimit);
		}
		if (TotalLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalLimit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ItemExchangeInfo other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.TodayTimes != 0)
			{
				TodayTimes = other.TodayTimes;
			}
			if (other.TotalTimes != 0)
			{
				TotalTimes = other.TotalTimes;
			}
			if (other.DailyLimit != 0)
			{
				DailyLimit = other.DailyLimit;
			}
			if (other.TotalLimit != 0)
			{
				TotalLimit = other.TotalLimit;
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
				ItemId = input.ReadInt32();
				break;
			case 16u:
				TodayTimes = input.ReadInt32();
				break;
			case 24u:
				TotalTimes = input.ReadInt32();
				break;
			case 32u:
				DailyLimit = input.ReadInt32();
				break;
			case 40u:
				TotalLimit = input.ReadInt32();
				break;
			}
		}
	}
}
