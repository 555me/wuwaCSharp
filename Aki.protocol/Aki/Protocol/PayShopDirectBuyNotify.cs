using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PayShopDirectBuyNotify)]
public sealed class PayShopDirectBuyNotify : IMessage<PayShopDirectBuyNotify>, IMessage, IEquatable<PayShopDirectBuyNotify>, IDeepCloneable<PayShopDirectBuyNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReceiptIdFieldNumber = 6;

	private string receiptId_ = "";

	public const int ShopItemIdFieldNumber = 12;

	private int shopItemId_;

	public const int ItemIdFieldNumber = 2;

	private int itemId_;

	public const int ItemCountFieldNumber = 13;

	private int itemCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ReceiptId
	{
		get
		{
			return receiptId_;
		}
		set
		{
			receiptId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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

	public static PayShopDirectBuyNotify Create()
	{
		return new PayShopDirectBuyNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopDirectBuyNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopDirectBuyNotify(PayShopDirectBuyNotify other)
		: this()
	{
		receiptId_ = other.receiptId_;
		shopItemId_ = other.shopItemId_;
		itemId_ = other.itemId_;
		itemCount_ = other.itemCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopDirectBuyNotify Clone()
	{
		return new PayShopDirectBuyNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayShopDirectBuyNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayShopDirectBuyNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ReceiptId != other.ReceiptId)
		{
			return false;
		}
		if (ShopItemId != other.ShopItemId)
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ReceiptId.Length != 0)
		{
			num ^= ReceiptId.GetHashCode();
		}
		if (ShopItemId != 0)
		{
			num ^= ShopItemId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemCount != 0)
		{
			num ^= ItemCount.GetHashCode();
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
			output.WriteRawTag((byte)16);
			output.WriteInt32(ItemId);
		}
		if (ReceiptId.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(ReceiptId);
		}
		if (ShopItemId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ShopItemId);
		}
		if (ItemCount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ItemCount);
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
		if (ReceiptId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReceiptId);
		}
		if (ShopItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopItemId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayShopDirectBuyNotify other)
	{
		if (other != null)
		{
			if (other.ReceiptId.Length != 0)
			{
				ReceiptId = other.ReceiptId;
			}
			if (other.ShopItemId != 0)
			{
				ShopItemId = other.ShopItemId;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.ItemCount != 0)
			{
				ItemCount = other.ItemCount;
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
				ItemId = input.ReadInt32();
				break;
			case 50u:
				ReceiptId = input.ReadString();
				break;
			case 96u:
				ShopItemId = input.ReadInt32();
				break;
			case 104u:
				ItemCount = input.ReadInt32();
				break;
			}
		}
	}
}
