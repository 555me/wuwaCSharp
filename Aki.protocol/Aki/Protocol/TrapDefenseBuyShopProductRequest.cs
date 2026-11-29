using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseBuyShopProductRequest)]
public sealed class TrapDefenseBuyShopProductRequest : IMessage<TrapDefenseBuyShopProductRequest>, IMessage, IEquatable<TrapDefenseBuyShopProductRequest>, IDeepCloneable<TrapDefenseBuyShopProductRequest>, IBufferMessage
{
	public enum ProductOneofCase
	{
		None = 0,
		BdGroupConfigId = 10,
		ItemConfigId = 14
	}

	private UnknownFieldSet _unknownFields;

	public const int BuyCountFieldNumber = 8;

	private int buyCount_;

	public const int BdGroupConfigIdFieldNumber = 10;

	public const int ItemConfigIdFieldNumber = 14;

	private object product_;

	private ProductOneofCase productCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuyCount
	{
		get
		{
			return buyCount_;
		}
		set
		{
			buyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BdGroupConfigId
	{
		get
		{
			if (!HasBdGroupConfigId)
			{
				return 0;
			}
			return (int)product_;
		}
		set
		{
			product_ = value;
			productCase_ = ProductOneofCase.BdGroupConfigId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBdGroupConfigId => productCase_ == ProductOneofCase.BdGroupConfigId;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemConfigId
	{
		get
		{
			if (!HasItemConfigId)
			{
				return 0;
			}
			return (int)product_;
		}
		set
		{
			product_ = value;
			productCase_ = ProductOneofCase.ItemConfigId;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasItemConfigId => productCase_ == ProductOneofCase.ItemConfigId;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProductOneofCase ProductCase => productCase_;

	public static TrapDefenseBuyShopProductRequest Create()
	{
		return new TrapDefenseBuyShopProductRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuyShopProductRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuyShopProductRequest(TrapDefenseBuyShopProductRequest other)
		: this()
	{
		buyCount_ = other.buyCount_;
		switch (other.ProductCase)
		{
		case ProductOneofCase.BdGroupConfigId:
			BdGroupConfigId = other.BdGroupConfigId;
			break;
		case ProductOneofCase.ItemConfigId:
			ItemConfigId = other.ItemConfigId;
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuyShopProductRequest Clone()
	{
		return new TrapDefenseBuyShopProductRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBdGroupConfigId()
	{
		if (HasBdGroupConfigId)
		{
			ClearProduct();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearItemConfigId()
	{
		if (HasItemConfigId)
		{
			ClearProduct();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProduct()
	{
		productCase_ = ProductOneofCase.None;
		product_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseBuyShopProductRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseBuyShopProductRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuyCount != other.BuyCount)
		{
			return false;
		}
		if (BdGroupConfigId != other.BdGroupConfigId)
		{
			return false;
		}
		if (ItemConfigId != other.ItemConfigId)
		{
			return false;
		}
		if (ProductCase != other.ProductCase)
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
		if (BuyCount != 0)
		{
			num ^= BuyCount.GetHashCode();
		}
		if (HasBdGroupConfigId)
		{
			num ^= BdGroupConfigId.GetHashCode();
		}
		if (HasItemConfigId)
		{
			num ^= ItemConfigId.GetHashCode();
		}
		num ^= (int)productCase_;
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
		if (BuyCount != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(BuyCount);
		}
		if (HasBdGroupConfigId)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(BdGroupConfigId);
		}
		if (HasItemConfigId)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ItemConfigId);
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
		if (BuyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuyCount);
		}
		if (HasBdGroupConfigId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BdGroupConfigId);
		}
		if (HasItemConfigId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseBuyShopProductRequest other)
	{
		if (other != null)
		{
			if (other.BuyCount != 0)
			{
				BuyCount = other.BuyCount;
			}
			switch (other.ProductCase)
			{
			case ProductOneofCase.BdGroupConfigId:
				BdGroupConfigId = other.BdGroupConfigId;
				break;
			case ProductOneofCase.ItemConfigId:
				ItemConfigId = other.ItemConfigId;
				break;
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
			case 64u:
				BuyCount = input.ReadInt32();
				break;
			case 80u:
				BdGroupConfigId = input.ReadInt32();
				break;
			case 112u:
				ItemConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
