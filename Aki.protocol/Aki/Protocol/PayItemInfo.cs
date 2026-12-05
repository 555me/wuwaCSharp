using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PayItemInfo : IMessage<PayItemInfo>, IMessage, IEquatable<PayItemInfo>, IDeepCloneable<PayItemInfo>, IBufferMessage
{
	private static readonly MessageParser<PayItemInfo> _parser = new MessageParser<PayItemInfo>((Func<PayItemInfo>)(() => new PayItemInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int PayIdFieldNumber = 2;

	private int payId_;

	public const int ItemIdFieldNumber = 3;

	private int itemId_;

	public const int ItemCountFieldNumber = 4;

	private int itemCount_;

	public const int BonusItemCountFieldNumber = 5;

	private int bonusItemCount_;

	public const int SpecialBonusItemCountFieldNumber = 6;

	private int specialBonusItemCount_;

	public const int CanSpecialBonusFieldNumber = 7;

	private bool canSpecialBonus_;

	public const int StageImageFieldNumber = 8;

	private string stageImage_ = "";

	public const int ProductIdFieldNumber = 9;

	private string productId_ = "";

	public const int AmountFieldNumber = 10;

	private string amount_ = "";

	public const int ComplianceDetailFieldNumber = 11;

	private string complianceDetail_ = "";

	public const int QualityFieldNumber = 12;

	private int quality_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PayItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PayId
	{
		get
		{
			return payId_;
		}
		set
		{
			payId_ = value;
		}
	}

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
	public int ItemCount
	{
		get
		{
			return itemCount_;
		}
		set
		{
			itemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BonusItemCount
	{
		get
		{
			return bonusItemCount_;
		}
		set
		{
			bonusItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpecialBonusItemCount
	{
		get
		{
			return specialBonusItemCount_;
		}
		set
		{
			specialBonusItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanSpecialBonus
	{
		get
		{
			return canSpecialBonus_;
		}
		set
		{
			canSpecialBonus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string StageImage
	{
		get
		{
			return stageImage_;
		}
		set
		{
			stageImage_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ProductId
	{
		get
		{
			return productId_;
		}
		set
		{
			productId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Amount
	{
		get
		{
			return amount_;
		}
		set
		{
			amount_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ComplianceDetail
	{
		get
		{
			return complianceDetail_;
		}
		set
		{
			complianceDetail_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Quality
	{
		get
		{
			return quality_;
		}
		set
		{
			quality_ = value;
		}
	}

	public static PayItemInfo Create()
	{
		return new PayItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayItemInfo(PayItemInfo other)
		: this()
	{
		id_ = other.id_;
		payId_ = other.payId_;
		itemId_ = other.itemId_;
		itemCount_ = other.itemCount_;
		bonusItemCount_ = other.bonusItemCount_;
		specialBonusItemCount_ = other.specialBonusItemCount_;
		canSpecialBonus_ = other.canSpecialBonus_;
		stageImage_ = other.stageImage_;
		productId_ = other.productId_;
		amount_ = other.amount_;
		complianceDetail_ = other.complianceDetail_;
		quality_ = other.quality_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayItemInfo Clone()
	{
		return new PayItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (PayId != other.PayId)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (ItemCount != other.ItemCount)
		{
			return false;
		}
		if (BonusItemCount != other.BonusItemCount)
		{
			return false;
		}
		if (SpecialBonusItemCount != other.SpecialBonusItemCount)
		{
			return false;
		}
		if (CanSpecialBonus != other.CanSpecialBonus)
		{
			return false;
		}
		if (StageImage != other.StageImage)
		{
			return false;
		}
		if (ProductId != other.ProductId)
		{
			return false;
		}
		if (Amount != other.Amount)
		{
			return false;
		}
		if (ComplianceDetail != other.ComplianceDetail)
		{
			return false;
		}
		if (Quality != other.Quality)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (PayId != 0)
		{
			num ^= PayId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemCount != 0)
		{
			num ^= ItemCount.GetHashCode();
		}
		if (BonusItemCount != 0)
		{
			num ^= BonusItemCount.GetHashCode();
		}
		if (SpecialBonusItemCount != 0)
		{
			num ^= SpecialBonusItemCount.GetHashCode();
		}
		if (CanSpecialBonus)
		{
			num ^= CanSpecialBonus.GetHashCode();
		}
		if (StageImage.Length != 0)
		{
			num ^= StageImage.GetHashCode();
		}
		if (ProductId.Length != 0)
		{
			num ^= ProductId.GetHashCode();
		}
		if (Amount.Length != 0)
		{
			num ^= Amount.GetHashCode();
		}
		if (ComplianceDetail.Length != 0)
		{
			num ^= ComplianceDetail.GetHashCode();
		}
		if (Quality != 0)
		{
			num ^= Quality.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (PayId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PayId);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ItemId);
		}
		if (ItemCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ItemCount);
		}
		if (BonusItemCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(BonusItemCount);
		}
		if (SpecialBonusItemCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(SpecialBonusItemCount);
		}
		if (CanSpecialBonus)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(CanSpecialBonus);
		}
		if (StageImage.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(StageImage);
		}
		if (ProductId.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(ProductId);
		}
		if (Amount.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(Amount);
		}
		if (ComplianceDetail.Length != 0)
		{
			output.WriteRawTag((byte)90);
			output.WriteString(ComplianceDetail);
		}
		if (Quality != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Quality);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (PayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PayId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCount);
		}
		if (BonusItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BonusItemCount);
		}
		if (SpecialBonusItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecialBonusItemCount);
		}
		if (CanSpecialBonus)
		{
			num += 2;
		}
		if (StageImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StageImage);
		}
		if (ProductId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProductId);
		}
		if (Amount.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Amount);
		}
		if (ComplianceDetail.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ComplianceDetail);
		}
		if (Quality != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Quality);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayItemInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.PayId != 0)
			{
				PayId = other.PayId;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.ItemCount != 0)
			{
				ItemCount = other.ItemCount;
			}
			if (other.BonusItemCount != 0)
			{
				BonusItemCount = other.BonusItemCount;
			}
			if (other.SpecialBonusItemCount != 0)
			{
				SpecialBonusItemCount = other.SpecialBonusItemCount;
			}
			if (other.CanSpecialBonus)
			{
				CanSpecialBonus = other.CanSpecialBonus;
			}
			if (other.StageImage.Length != 0)
			{
				StageImage = other.StageImage;
			}
			if (other.ProductId.Length != 0)
			{
				ProductId = other.ProductId;
			}
			if (other.Amount.Length != 0)
			{
				Amount = other.Amount;
			}
			if (other.ComplianceDetail.Length != 0)
			{
				ComplianceDetail = other.ComplianceDetail;
			}
			if (other.Quality != 0)
			{
				Quality = other.Quality;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				PayId = input.ReadInt32();
				break;
			case 24u:
				ItemId = input.ReadInt32();
				break;
			case 32u:
				ItemCount = input.ReadInt32();
				break;
			case 40u:
				BonusItemCount = input.ReadInt32();
				break;
			case 48u:
				SpecialBonusItemCount = input.ReadInt32();
				break;
			case 56u:
				CanSpecialBonus = input.ReadBool();
				break;
			case 66u:
				StageImage = input.ReadString();
				break;
			case 74u:
				ProductId = input.ReadString();
				break;
			case 82u:
				Amount = input.ReadString();
				break;
			case 90u:
				ComplianceDetail = input.ReadString();
				break;
			case 96u:
				Quality = input.ReadInt32();
				break;
			}
		}
	}
}
