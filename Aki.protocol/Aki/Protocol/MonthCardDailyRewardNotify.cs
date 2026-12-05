using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MonthCardDailyRewardNotify)]
public sealed class MonthCardDailyRewardNotify : IMessage<MonthCardDailyRewardNotify>, IMessage, IEquatable<MonthCardDailyRewardNotify>, IDeepCloneable<MonthCardDailyRewardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 14;

	private int itemId_;

	public const int CountFieldNumber = 15;

	private int count_;

	public const int DaysFieldNumber = 1;

	private int days_;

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

	public static MonthCardDailyRewardNotify Create()
	{
		return new MonthCardDailyRewardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonthCardDailyRewardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonthCardDailyRewardNotify(MonthCardDailyRewardNotify other)
		: this()
	{
		itemId_ = other.itemId_;
		count_ = other.count_;
		days_ = other.days_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonthCardDailyRewardNotify Clone()
	{
		return new MonthCardDailyRewardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonthCardDailyRewardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonthCardDailyRewardNotify other)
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
		if (Days != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Days);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ItemId);
		}
		if (Count != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Count);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonthCardDailyRewardNotify other)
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
				Days = input.ReadInt32();
				break;
			case 112u:
				ItemId = input.ReadInt32();
				break;
			case 120u:
				Count = input.ReadInt32();
				break;
			}
		}
	}
}
