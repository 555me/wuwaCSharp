using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseShopProductPbInfo : IMessage<TrapDefenseShopProductPbInfo>, IMessage, IEquatable<TrapDefenseShopProductPbInfo>, IDeepCloneable<TrapDefenseShopProductPbInfo>, IBufferMessage
{
	public enum ProductInfoOneofCase
	{
		None = 0,
		ItemPbInfo = 3,
		BdGroupPbInfo = 4
	}

	private static readonly MessageParser<TrapDefenseShopProductPbInfo> _parser = new MessageParser<TrapDefenseShopProductPbInfo>((Func<TrapDefenseShopProductPbInfo>)(() => new TrapDefenseShopProductPbInfo()));

	private UnknownFieldSet _unknownFields;

	public const int OriginalPriceFieldNumber = 1;

	private int originalPrice_;

	public const int DiscountPriceFieldNumber = 2;

	private int discountPrice_;

	public const int ItemPbInfoFieldNumber = 3;

	public const int BdGroupPbInfoFieldNumber = 4;

	private object productInfo_;

	private ProductInfoOneofCase productInfoCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrapDefenseShopProductPbInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OriginalPrice
	{
		get
		{
			return originalPrice_;
		}
		set
		{
			originalPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiscountPrice
	{
		get
		{
			return discountPrice_;
		}
		set
		{
			discountPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopItemPbInfo ItemPbInfo
	{
		get
		{
			if (productInfoCase_ != ProductInfoOneofCase.ItemPbInfo)
			{
				return null;
			}
			return (TrapDefenseShopItemPbInfo)productInfo_;
		}
		set
		{
			productInfo_ = value;
			productInfoCase_ = ((value != null) ? ProductInfoOneofCase.ItemPbInfo : ProductInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopBdGroupPbInfo BdGroupPbInfo
	{
		get
		{
			if (productInfoCase_ != ProductInfoOneofCase.BdGroupPbInfo)
			{
				return null;
			}
			return (TrapDefenseShopBdGroupPbInfo)productInfo_;
		}
		set
		{
			productInfo_ = value;
			productInfoCase_ = ((value != null) ? ProductInfoOneofCase.BdGroupPbInfo : ProductInfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProductInfoOneofCase ProductInfoCase => productInfoCase_;

	public static TrapDefenseShopProductPbInfo Create()
	{
		return new TrapDefenseShopProductPbInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopProductPbInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopProductPbInfo(TrapDefenseShopProductPbInfo other)
		: this()
	{
		originalPrice_ = other.originalPrice_;
		discountPrice_ = other.discountPrice_;
		switch (other.ProductInfoCase)
		{
		case ProductInfoOneofCase.ItemPbInfo:
			ItemPbInfo = other.ItemPbInfo.Clone();
			break;
		case ProductInfoOneofCase.BdGroupPbInfo:
			BdGroupPbInfo = other.BdGroupPbInfo.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopProductPbInfo Clone()
	{
		return new TrapDefenseShopProductPbInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProductInfo()
	{
		productInfoCase_ = ProductInfoOneofCase.None;
		productInfo_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseShopProductPbInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseShopProductPbInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OriginalPrice != other.OriginalPrice)
		{
			return false;
		}
		if (DiscountPrice != other.DiscountPrice)
		{
			return false;
		}
		if (!object.Equals(ItemPbInfo, other.ItemPbInfo))
		{
			return false;
		}
		if (!object.Equals(BdGroupPbInfo, other.BdGroupPbInfo))
		{
			return false;
		}
		if (ProductInfoCase != other.ProductInfoCase)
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
		if (OriginalPrice != 0)
		{
			num ^= OriginalPrice.GetHashCode();
		}
		if (DiscountPrice != 0)
		{
			num ^= DiscountPrice.GetHashCode();
		}
		if (productInfoCase_ == ProductInfoOneofCase.ItemPbInfo)
		{
			num ^= ItemPbInfo.GetHashCode();
		}
		if (productInfoCase_ == ProductInfoOneofCase.BdGroupPbInfo)
		{
			num ^= BdGroupPbInfo.GetHashCode();
		}
		num ^= (int)productInfoCase_;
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
		if (OriginalPrice != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(OriginalPrice);
		}
		if (DiscountPrice != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DiscountPrice);
		}
		if (productInfoCase_ == ProductInfoOneofCase.ItemPbInfo)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)ItemPbInfo);
		}
		if (productInfoCase_ == ProductInfoOneofCase.BdGroupPbInfo)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)BdGroupPbInfo);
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
		if (OriginalPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginalPrice);
		}
		if (DiscountPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiscountPrice);
		}
		if (productInfoCase_ == ProductInfoOneofCase.ItemPbInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ItemPbInfo);
		}
		if (productInfoCase_ == ProductInfoOneofCase.BdGroupPbInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BdGroupPbInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseShopProductPbInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.OriginalPrice != 0)
		{
			OriginalPrice = other.OriginalPrice;
		}
		if (other.DiscountPrice != 0)
		{
			DiscountPrice = other.DiscountPrice;
		}
		switch (other.ProductInfoCase)
		{
		case ProductInfoOneofCase.ItemPbInfo:
			if (ItemPbInfo == null)
			{
				ItemPbInfo = new TrapDefenseShopItemPbInfo();
			}
			ItemPbInfo.MergeFrom(other.ItemPbInfo);
			break;
		case ProductInfoOneofCase.BdGroupPbInfo:
			if (BdGroupPbInfo == null)
			{
				BdGroupPbInfo = new TrapDefenseShopBdGroupPbInfo();
			}
			BdGroupPbInfo.MergeFrom(other.BdGroupPbInfo);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				OriginalPrice = input.ReadInt32();
				break;
			case 16u:
				DiscountPrice = input.ReadInt32();
				break;
			case 26u:
			{
				TrapDefenseShopItemPbInfo trapDefenseShopItemPbInfo = new TrapDefenseShopItemPbInfo();
				if (productInfoCase_ == ProductInfoOneofCase.ItemPbInfo)
				{
					trapDefenseShopItemPbInfo.MergeFrom(ItemPbInfo);
				}
				input.ReadMessage((IMessage)(object)trapDefenseShopItemPbInfo);
				ItemPbInfo = trapDefenseShopItemPbInfo;
				break;
			}
			case 34u:
			{
				TrapDefenseShopBdGroupPbInfo trapDefenseShopBdGroupPbInfo = new TrapDefenseShopBdGroupPbInfo();
				if (productInfoCase_ == ProductInfoOneofCase.BdGroupPbInfo)
				{
					trapDefenseShopBdGroupPbInfo.MergeFrom(BdGroupPbInfo);
				}
				input.ReadMessage((IMessage)(object)trapDefenseShopBdGroupPbInfo);
				BdGroupPbInfo = trapDefenseShopBdGroupPbInfo;
				break;
			}
			}
		}
	}
}
