using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryInstSettleNotify)]
public sealed class HonamiStoryInstSettleNotify : IMessage<HonamiStoryInstSettleNotify>, IMessage, IEquatable<HonamiStoryInstSettleNotify>, IDeepCloneable<HonamiStoryInstSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsSuccessFieldNumber = 10;

	private bool isSuccess_;

	public const int UseTimeFieldNumber = 6;

	private int useTime_;

	public const int TalentAddFieldNumber = 1;

	private int talentAdd_;

	public const int TotalValueFieldNumber = 11;

	private int totalValue_;

	public const int IsUpdateTotalValueFieldNumber = 14;

	private bool isUpdateTotalValue_;

	public const int ItemTotalValueFieldNumber = 9;

	private int itemTotalValue_;

	public const int FailAddProportionFieldNumber = 7;

	private int failAddProportion_;

	public const int IsDeadSettleFieldNumber = 8;

	private bool isDeadSettle_;

	public const int InnerCoinFieldNumber = 15;

	private int innerCoin_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSuccess
	{
		get
		{
			return isSuccess_;
		}
		set
		{
			isSuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseTime
	{
		get
		{
			return useTime_;
		}
		set
		{
			useTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TalentAdd
	{
		get
		{
			return talentAdd_;
		}
		set
		{
			talentAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalValue
	{
		get
		{
			return totalValue_;
		}
		set
		{
			totalValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUpdateTotalValue
	{
		get
		{
			return isUpdateTotalValue_;
		}
		set
		{
			isUpdateTotalValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemTotalValue
	{
		get
		{
			return itemTotalValue_;
		}
		set
		{
			itemTotalValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FailAddProportion
	{
		get
		{
			return failAddProportion_;
		}
		set
		{
			failAddProportion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDeadSettle
	{
		get
		{
			return isDeadSettle_;
		}
		set
		{
			isDeadSettle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InnerCoin
	{
		get
		{
			return innerCoin_;
		}
		set
		{
			innerCoin_ = value;
		}
	}

	public static HonamiStoryInstSettleNotify Create()
	{
		return new HonamiStoryInstSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstSettleNotify(HonamiStoryInstSettleNotify other)
		: this()
	{
		isSuccess_ = other.isSuccess_;
		useTime_ = other.useTime_;
		talentAdd_ = other.talentAdd_;
		totalValue_ = other.totalValue_;
		isUpdateTotalValue_ = other.isUpdateTotalValue_;
		itemTotalValue_ = other.itemTotalValue_;
		failAddProportion_ = other.failAddProportion_;
		isDeadSettle_ = other.isDeadSettle_;
		innerCoin_ = other.innerCoin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstSettleNotify Clone()
	{
		return new HonamiStoryInstSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryInstSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryInstSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsSuccess != other.IsSuccess)
		{
			return false;
		}
		if (UseTime != other.UseTime)
		{
			return false;
		}
		if (TalentAdd != other.TalentAdd)
		{
			return false;
		}
		if (TotalValue != other.TotalValue)
		{
			return false;
		}
		if (IsUpdateTotalValue != other.IsUpdateTotalValue)
		{
			return false;
		}
		if (ItemTotalValue != other.ItemTotalValue)
		{
			return false;
		}
		if (FailAddProportion != other.FailAddProportion)
		{
			return false;
		}
		if (IsDeadSettle != other.IsDeadSettle)
		{
			return false;
		}
		if (InnerCoin != other.InnerCoin)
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
		if (IsSuccess)
		{
			num ^= IsSuccess.GetHashCode();
		}
		if (UseTime != 0)
		{
			num ^= UseTime.GetHashCode();
		}
		if (TalentAdd != 0)
		{
			num ^= TalentAdd.GetHashCode();
		}
		if (TotalValue != 0)
		{
			num ^= TotalValue.GetHashCode();
		}
		if (IsUpdateTotalValue)
		{
			num ^= IsUpdateTotalValue.GetHashCode();
		}
		if (ItemTotalValue != 0)
		{
			num ^= ItemTotalValue.GetHashCode();
		}
		if (FailAddProportion != 0)
		{
			num ^= FailAddProportion.GetHashCode();
		}
		if (IsDeadSettle)
		{
			num ^= IsDeadSettle.GetHashCode();
		}
		if (InnerCoin != 0)
		{
			num ^= InnerCoin.GetHashCode();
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
		if (TalentAdd != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TalentAdd);
		}
		if (UseTime != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(UseTime);
		}
		if (FailAddProportion != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(FailAddProportion);
		}
		if (IsDeadSettle)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsDeadSettle);
		}
		if (ItemTotalValue != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ItemTotalValue);
		}
		if (IsSuccess)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsSuccess);
		}
		if (TotalValue != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TotalValue);
		}
		if (IsUpdateTotalValue)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsUpdateTotalValue);
		}
		if (InnerCoin != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(InnerCoin);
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
		if (IsSuccess)
		{
			num += 2;
		}
		if (UseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseTime);
		}
		if (TalentAdd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentAdd);
		}
		if (TotalValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalValue);
		}
		if (IsUpdateTotalValue)
		{
			num += 2;
		}
		if (ItemTotalValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemTotalValue);
		}
		if (FailAddProportion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailAddProportion);
		}
		if (IsDeadSettle)
		{
			num += 2;
		}
		if (InnerCoin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerCoin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryInstSettleNotify other)
	{
		if (other != null)
		{
			if (other.IsSuccess)
			{
				IsSuccess = other.IsSuccess;
			}
			if (other.UseTime != 0)
			{
				UseTime = other.UseTime;
			}
			if (other.TalentAdd != 0)
			{
				TalentAdd = other.TalentAdd;
			}
			if (other.TotalValue != 0)
			{
				TotalValue = other.TotalValue;
			}
			if (other.IsUpdateTotalValue)
			{
				IsUpdateTotalValue = other.IsUpdateTotalValue;
			}
			if (other.ItemTotalValue != 0)
			{
				ItemTotalValue = other.ItemTotalValue;
			}
			if (other.FailAddProportion != 0)
			{
				FailAddProportion = other.FailAddProportion;
			}
			if (other.IsDeadSettle)
			{
				IsDeadSettle = other.IsDeadSettle;
			}
			if (other.InnerCoin != 0)
			{
				InnerCoin = other.InnerCoin;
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
				TalentAdd = input.ReadInt32();
				break;
			case 48u:
				UseTime = input.ReadInt32();
				break;
			case 56u:
				FailAddProportion = input.ReadInt32();
				break;
			case 64u:
				IsDeadSettle = input.ReadBool();
				break;
			case 72u:
				ItemTotalValue = input.ReadInt32();
				break;
			case 80u:
				IsSuccess = input.ReadBool();
				break;
			case 88u:
				TotalValue = input.ReadInt32();
				break;
			case 112u:
				IsUpdateTotalValue = input.ReadBool();
				break;
			case 120u:
				InnerCoin = input.ReadInt32();
				break;
			}
		}
	}
}
