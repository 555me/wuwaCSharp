using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MonthCardUseNotify)]
public sealed class MonthCardUseNotify : IMessage<MonthCardUseNotify>, IMessage, IEquatable<MonthCardUseNotify>, IDeepCloneable<MonthCardUseNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 3;

	private int itemId_;

	public const int CountFieldNumber = 7;

	private int count_;

	public const int DaysFieldNumber = 9;

	private int days_;

	public const int DailyRewardItemIdFieldNumber = 2;

	private int dailyRewardItemId_;

	public const int DailyRewardItemCountFieldNumber = 13;

	private int dailyRewardItemCount_;

	public const int ExtendedDaysFieldNumber = 8;

	private int extendedDays_;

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
	public int Days
	{
		get
		{
			return days_;
		}
		set
		{
			days_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DailyRewardItemId
	{
		get
		{
			return dailyRewardItemId_;
		}
		set
		{
			dailyRewardItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DailyRewardItemCount
	{
		get
		{
			return dailyRewardItemCount_;
		}
		set
		{
			dailyRewardItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExtendedDays
	{
		get
		{
			return extendedDays_;
		}
		set
		{
			extendedDays_ = value;
		}
	}

	public static MonthCardUseNotify Create()
	{
		return new MonthCardUseNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonthCardUseNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonthCardUseNotify(MonthCardUseNotify other)
		: this()
	{
		itemId_ = other.itemId_;
		count_ = other.count_;
		days_ = other.days_;
		dailyRewardItemId_ = other.dailyRewardItemId_;
		dailyRewardItemCount_ = other.dailyRewardItemCount_;
		extendedDays_ = other.extendedDays_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonthCardUseNotify Clone()
	{
		return new MonthCardUseNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonthCardUseNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonthCardUseNotify other)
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
		if (Count != other.Count)
		{
			return false;
		}
		if (Days != other.Days)
		{
			return false;
		}
		if (DailyRewardItemId != other.DailyRewardItemId)
		{
			return false;
		}
		if (DailyRewardItemCount != other.DailyRewardItemCount)
		{
			return false;
		}
		if (ExtendedDays != other.ExtendedDays)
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
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Days != 0)
		{
			num ^= Days.GetHashCode();
		}
		if (DailyRewardItemId != 0)
		{
			num ^= DailyRewardItemId.GetHashCode();
		}
		if (DailyRewardItemCount != 0)
		{
			num ^= DailyRewardItemCount.GetHashCode();
		}
		if (ExtendedDays != 0)
		{
			num ^= ExtendedDays.GetHashCode();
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
		if (DailyRewardItemId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DailyRewardItemId);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Count);
		}
		if (ExtendedDays != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ExtendedDays);
		}
		if (Days != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Days);
		}
		if (DailyRewardItemCount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(DailyRewardItemCount);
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
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Days != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Days);
		}
		if (DailyRewardItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyRewardItemId);
		}
		if (DailyRewardItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyRewardItemCount);
		}
		if (ExtendedDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtendedDays);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonthCardUseNotify other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.Days != 0)
			{
				Days = other.Days;
			}
			if (other.DailyRewardItemId != 0)
			{
				DailyRewardItemId = other.DailyRewardItemId;
			}
			if (other.DailyRewardItemCount != 0)
			{
				DailyRewardItemCount = other.DailyRewardItemCount;
			}
			if (other.ExtendedDays != 0)
			{
				ExtendedDays = other.ExtendedDays;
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
			case 16u:
				DailyRewardItemId = input.ReadInt32();
				break;
			case 24u:
				ItemId = input.ReadInt32();
				break;
			case 56u:
				Count = input.ReadInt32();
				break;
			case 64u:
				ExtendedDays = input.ReadInt32();
				break;
			case 72u:
				Days = input.ReadInt32();
				break;
			case 104u:
				DailyRewardItemCount = input.ReadInt32();
				break;
			}
		}
	}
}
