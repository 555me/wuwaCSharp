using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoChestRewardNotify)]
public sealed class KurotatoChestRewardNotify : IMessage<KurotatoChestRewardNotify>, IMessage, IEquatable<KurotatoChestRewardNotify>, IDeepCloneable<KurotatoChestRewardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 5;

	private int itemId_;

	public const int SoldPriceFieldNumber = 11;

	private int soldPrice_;

	public const int RewardIndexFieldNumber = 8;

	private int rewardIndex_;

	public const int TotalRewardCountFieldNumber = 14;

	private int totalRewardCount_;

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
	public int SoldPrice
	{
		get
		{
			return soldPrice_;
		}
		set
		{
			soldPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardIndex
	{
		get
		{
			return rewardIndex_;
		}
		set
		{
			rewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalRewardCount
	{
		get
		{
			return totalRewardCount_;
		}
		set
		{
			totalRewardCount_ = value;
		}
	}

	public static KurotatoChestRewardNotify Create()
	{
		return new KurotatoChestRewardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoChestRewardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoChestRewardNotify(KurotatoChestRewardNotify other)
		: this()
	{
		itemId_ = other.itemId_;
		soldPrice_ = other.soldPrice_;
		rewardIndex_ = other.rewardIndex_;
		totalRewardCount_ = other.totalRewardCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoChestRewardNotify Clone()
	{
		return new KurotatoChestRewardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoChestRewardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoChestRewardNotify other)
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
		if (SoldPrice != other.SoldPrice)
		{
			return false;
		}
		if (RewardIndex != other.RewardIndex)
		{
			return false;
		}
		if (TotalRewardCount != other.TotalRewardCount)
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
		if (SoldPrice != 0)
		{
			num ^= SoldPrice.GetHashCode();
		}
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
		}
		if (TotalRewardCount != 0)
		{
			num ^= TotalRewardCount.GetHashCode();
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
			output.WriteRawTag((byte)40);
			output.WriteInt32(ItemId);
		}
		if (RewardIndex != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RewardIndex);
		}
		if (SoldPrice != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SoldPrice);
		}
		if (TotalRewardCount != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TotalRewardCount);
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
		if (SoldPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoldPrice);
		}
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		if (TotalRewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalRewardCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoChestRewardNotify other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.SoldPrice != 0)
			{
				SoldPrice = other.SoldPrice;
			}
			if (other.RewardIndex != 0)
			{
				RewardIndex = other.RewardIndex;
			}
			if (other.TotalRewardCount != 0)
			{
				TotalRewardCount = other.TotalRewardCount;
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
			case 40u:
				ItemId = input.ReadInt32();
				break;
			case 64u:
				RewardIndex = input.ReadInt32();
				break;
			case 88u:
				SoldPrice = input.ReadInt32();
				break;
			case 112u:
				TotalRewardCount = input.ReadInt32();
				break;
			}
		}
	}
}
