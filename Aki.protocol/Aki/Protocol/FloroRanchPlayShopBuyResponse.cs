using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchPlayShopBuyResponse)]
public sealed class FloroRanchPlayShopBuyResponse : IMessage<FloroRanchPlayShopBuyResponse>, IMessage, IEquatable<FloroRanchPlayShopBuyResponse>, IDeepCloneable<FloroRanchPlayShopBuyResponse>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		Card = 13,
		CardGroup = 6,
		Toy = 1
	}

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 5;

	private ErrorCode errorCode_;

	public const int TypeFieldNumber = 12;

	private FloroRanchPlayShopBuyType type_;

	public const int CurCoinFieldNumber = 8;

	private long curCoin_;

	public const int CurDiamondFieldNumber = 2;

	private long curDiamond_;

	public const int ShopFieldNumber = 14;

	private FloroRanchShop shop_;

	public const int CardFieldNumber = 13;

	public const int CardGroupFieldNumber = 6;

	public const int ToyFieldNumber = 1;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyType Type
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
	public long CurCoin
	{
		get
		{
			return curCoin_;
		}
		set
		{
			curCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurDiamond
	{
		get
		{
			return curDiamond_;
		}
		set
		{
			curDiamond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchShop Shop
	{
		get
		{
			return shop_;
		}
		set
		{
			shop_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyCard Card
	{
		get
		{
			if (dataCase_ != DataOneofCase.Card)
			{
				return null;
			}
			return (FloroRanchPlayShopBuyCard)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Card : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyCardGroup CardGroup
	{
		get
		{
			if (dataCase_ != DataOneofCase.CardGroup)
			{
				return null;
			}
			return (FloroRanchPlayShopBuyCardGroup)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CardGroup : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyToy Toy
	{
		get
		{
			if (dataCase_ != DataOneofCase.Toy)
			{
				return null;
			}
			return (FloroRanchPlayShopBuyToy)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Toy : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static FloroRanchPlayShopBuyResponse Create()
	{
		return new FloroRanchPlayShopBuyResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyResponse(FloroRanchPlayShopBuyResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		type_ = other.type_;
		curCoin_ = other.curCoin_;
		curDiamond_ = other.curDiamond_;
		shop_ = ((other.shop_ != null) ? other.shop_.Clone() : null);
		switch (other.DataCase)
		{
		case DataOneofCase.Card:
			Card = other.Card.Clone();
			break;
		case DataOneofCase.CardGroup:
			CardGroup = other.CardGroup.Clone();
			break;
		case DataOneofCase.Toy:
			Toy = other.Toy.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyResponse Clone()
	{
		return new FloroRanchPlayShopBuyResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayShopBuyResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayShopBuyResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (CurCoin != other.CurCoin)
		{
			return false;
		}
		if (CurDiamond != other.CurDiamond)
		{
			return false;
		}
		if (!object.Equals(Shop, other.Shop))
		{
			return false;
		}
		if (!object.Equals(Card, other.Card))
		{
			return false;
		}
		if (!object.Equals(CardGroup, other.CardGroup))
		{
			return false;
		}
		if (!object.Equals(Toy, other.Toy))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (Type != FloroRanchPlayShopBuyType.BuyCard)
		{
			num ^= Type.GetHashCode();
		}
		if (CurCoin != 0L)
		{
			num ^= CurCoin.GetHashCode();
		}
		if (CurDiamond != 0L)
		{
			num ^= CurDiamond.GetHashCode();
		}
		if (shop_ != null)
		{
			num ^= Shop.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Card)
		{
			num ^= Card.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CardGroup)
		{
			num ^= CardGroup.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Toy)
		{
			num ^= Toy.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (dataCase_ == DataOneofCase.Toy)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Toy);
		}
		if (CurDiamond != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(CurDiamond);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)ErrorCode);
		}
		if (dataCase_ == DataOneofCase.CardGroup)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)CardGroup);
		}
		if (CurCoin != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(CurCoin);
		}
		if (Type != FloroRanchPlayShopBuyType.BuyCard)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)Type);
		}
		if (dataCase_ == DataOneofCase.Card)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)Card);
		}
		if (shop_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)Shop);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (Type != FloroRanchPlayShopBuyType.BuyCard)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (CurCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurCoin);
		}
		if (CurDiamond != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurDiamond);
		}
		if (shop_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Shop);
		}
		if (dataCase_ == DataOneofCase.Card)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Card);
		}
		if (dataCase_ == DataOneofCase.CardGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CardGroup);
		}
		if (dataCase_ == DataOneofCase.Toy)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Toy);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayShopBuyResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.Type != FloroRanchPlayShopBuyType.BuyCard)
		{
			Type = other.Type;
		}
		if (other.CurCoin != 0L)
		{
			CurCoin = other.CurCoin;
		}
		if (other.CurDiamond != 0L)
		{
			CurDiamond = other.CurDiamond;
		}
		if (other.shop_ != null)
		{
			if (shop_ == null)
			{
				Shop = new FloroRanchShop();
			}
			Shop.MergeFrom(other.Shop);
		}
		switch (other.DataCase)
		{
		case DataOneofCase.Card:
			if (Card == null)
			{
				Card = new FloroRanchPlayShopBuyCard();
			}
			Card.MergeFrom(other.Card);
			break;
		case DataOneofCase.CardGroup:
			if (CardGroup == null)
			{
				CardGroup = new FloroRanchPlayShopBuyCardGroup();
			}
			CardGroup.MergeFrom(other.CardGroup);
			break;
		case DataOneofCase.Toy:
			if (Toy == null)
			{
				Toy = new FloroRanchPlayShopBuyToy();
			}
			Toy.MergeFrom(other.Toy);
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
			case 10u:
			{
				FloroRanchPlayShopBuyToy floroRanchPlayShopBuyToy = new FloroRanchPlayShopBuyToy();
				if (dataCase_ == DataOneofCase.Toy)
				{
					floroRanchPlayShopBuyToy.MergeFrom(Toy);
				}
				input.ReadMessage((IMessage)(object)floroRanchPlayShopBuyToy);
				Toy = floroRanchPlayShopBuyToy;
				break;
			}
			case 16u:
				CurDiamond = input.ReadInt64();
				break;
			case 40u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 50u:
			{
				FloroRanchPlayShopBuyCardGroup floroRanchPlayShopBuyCardGroup = new FloroRanchPlayShopBuyCardGroup();
				if (dataCase_ == DataOneofCase.CardGroup)
				{
					floroRanchPlayShopBuyCardGroup.MergeFrom(CardGroup);
				}
				input.ReadMessage((IMessage)(object)floroRanchPlayShopBuyCardGroup);
				CardGroup = floroRanchPlayShopBuyCardGroup;
				break;
			}
			case 64u:
				CurCoin = input.ReadInt64();
				break;
			case 96u:
				Type = (FloroRanchPlayShopBuyType)input.ReadEnum();
				break;
			case 106u:
			{
				FloroRanchPlayShopBuyCard floroRanchPlayShopBuyCard = new FloroRanchPlayShopBuyCard();
				if (dataCase_ == DataOneofCase.Card)
				{
					floroRanchPlayShopBuyCard.MergeFrom(Card);
				}
				input.ReadMessage((IMessage)(object)floroRanchPlayShopBuyCard);
				Card = floroRanchPlayShopBuyCard;
				break;
			}
			case 114u:
				if (shop_ == null)
				{
					Shop = new FloroRanchShop();
				}
				input.ReadMessage((IMessage)(object)Shop);
				break;
			}
		}
	}
}
