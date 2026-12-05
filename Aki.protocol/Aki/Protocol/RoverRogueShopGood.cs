using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueShopGood : IMessage<RoverRogueShopGood>, IMessage, IEquatable<RoverRogueShopGood>, IDeepCloneable<RoverRogueShopGood>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueShopGood> _parser = new MessageParser<RoverRogueShopGood>((Func<RoverRogueShopGood>)(() => new RoverRogueShopGood()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1;

	private int incId_;

	public const int ShopItemIdFieldNumber = 2;

	private int shopItemId_;

	public const int RuntimeParamFieldNumber = 3;

	private int runtimeParam_;

	public const int FinalPriceFieldNumber = 4;

	private int finalPrice_;

	public const int PriceFieldNumber = 5;

	private int price_;

	public const int IsBoughtFieldNumber = 6;

	private bool isBought_;

	public const int ShowItemIdFieldNumber = 7;

	private int showItemId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueShopGood> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShopItemId
	{
		get
		{
			return shopItemId_;
		}
		set
		{
			shopItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RuntimeParam
	{
		get
		{
			return runtimeParam_;
		}
		set
		{
			runtimeParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FinalPrice
	{
		get
		{
			return finalPrice_;
		}
		set
		{
			finalPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Price
	{
		get
		{
			return price_;
		}
		set
		{
			price_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBought
	{
		get
		{
			return isBought_;
		}
		set
		{
			isBought_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShowItemId
	{
		get
		{
			return showItemId_;
		}
		set
		{
			showItemId_ = value;
		}
	}

	public static RoverRogueShopGood Create()
	{
		return new RoverRogueShopGood();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueShopGood()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueShopGood(RoverRogueShopGood other)
		: this()
	{
		incId_ = other.incId_;
		shopItemId_ = other.shopItemId_;
		runtimeParam_ = other.runtimeParam_;
		finalPrice_ = other.finalPrice_;
		price_ = other.price_;
		isBought_ = other.isBought_;
		showItemId_ = other.showItemId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueShopGood Clone()
	{
		return new RoverRogueShopGood(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueShopGood);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueShopGood other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (ShopItemId != other.ShopItemId)
		{
			return false;
		}
		if (RuntimeParam != other.RuntimeParam)
		{
			return false;
		}
		if (FinalPrice != other.FinalPrice)
		{
			return false;
		}
		if (Price != other.Price)
		{
			return false;
		}
		if (IsBought != other.IsBought)
		{
			return false;
		}
		if (ShowItemId != other.ShowItemId)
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (ShopItemId != 0)
		{
			num ^= ShopItemId.GetHashCode();
		}
		if (RuntimeParam != 0)
		{
			num ^= RuntimeParam.GetHashCode();
		}
		if (FinalPrice != 0)
		{
			num ^= FinalPrice.GetHashCode();
		}
		if (Price != 0)
		{
			num ^= Price.GetHashCode();
		}
		if (IsBought)
		{
			num ^= IsBought.GetHashCode();
		}
		if (ShowItemId != 0)
		{
			num ^= ShowItemId.GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(IncId);
		}
		if (ShopItemId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ShopItemId);
		}
		if (RuntimeParam != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RuntimeParam);
		}
		if (FinalPrice != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FinalPrice);
		}
		if (Price != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Price);
		}
		if (IsBought)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsBought);
		}
		if (ShowItemId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ShowItemId);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (ShopItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopItemId);
		}
		if (RuntimeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RuntimeParam);
		}
		if (FinalPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinalPrice);
		}
		if (Price != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Price);
		}
		if (IsBought)
		{
			num += 2;
		}
		if (ShowItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueShopGood other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.ShopItemId != 0)
			{
				ShopItemId = other.ShopItemId;
			}
			if (other.RuntimeParam != 0)
			{
				RuntimeParam = other.RuntimeParam;
			}
			if (other.FinalPrice != 0)
			{
				FinalPrice = other.FinalPrice;
			}
			if (other.Price != 0)
			{
				Price = other.Price;
			}
			if (other.IsBought)
			{
				IsBought = other.IsBought;
			}
			if (other.ShowItemId != 0)
			{
				ShowItemId = other.ShowItemId;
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
				IncId = input.ReadInt32();
				break;
			case 16u:
				ShopItemId = input.ReadInt32();
				break;
			case 24u:
				RuntimeParam = input.ReadInt32();
				break;
			case 32u:
				FinalPrice = input.ReadInt32();
				break;
			case 40u:
				Price = input.ReadInt32();
				break;
			case 48u:
				IsBought = input.ReadBool();
				break;
			case 56u:
				ShowItemId = input.ReadInt32();
				break;
			}
		}
	}
}
