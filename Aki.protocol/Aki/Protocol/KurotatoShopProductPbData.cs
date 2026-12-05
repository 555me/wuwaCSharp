using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoShopProductPbData : IMessage<KurotatoShopProductPbData>, IMessage, IEquatable<KurotatoShopProductPbData>, IDeepCloneable<KurotatoShopProductPbData>, IBufferMessage
{
	public enum ProductDataOneofCase
	{
		None = 0,
		ItemData = 6,
		WeaponData = 7
	}

	private static readonly MessageParser<KurotatoShopProductPbData> _parser = new MessageParser<KurotatoShopProductPbData>((Func<KurotatoShopProductPbData>)(() => new KurotatoShopProductPbData()));

	private UnknownFieldSet _unknownFields;

	public const int SelectionIdFieldNumber = 1;

	private int selectionId_;

	public const int CostFieldNumber = 2;

	private int cost_;

	public const int OriginalCostFieldNumber = 3;

	private int originalCost_;

	public const int IsLockedFieldNumber = 4;

	private bool isLocked_;

	public const int IsBoughtFieldNumber = 5;

	private bool isBought_;

	public const int ItemDataFieldNumber = 6;

	public const int WeaponDataFieldNumber = 7;

	private object productData_;

	private ProductDataOneofCase productDataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KurotatoShopProductPbData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SelectionId
	{
		get
		{
			return selectionId_;
		}
		set
		{
			selectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Cost
	{
		get
		{
			return cost_;
		}
		set
		{
			cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OriginalCost
	{
		get
		{
			return originalCost_;
		}
		set
		{
			originalCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLocked
	{
		get
		{
			return isLocked_;
		}
		set
		{
			isLocked_ = value;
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
	public KurotatoShopItemProductPbData ItemData
	{
		get
		{
			if (productDataCase_ != ProductDataOneofCase.ItemData)
			{
				return null;
			}
			return (KurotatoShopItemProductPbData)productData_;
		}
		set
		{
			productData_ = value;
			productDataCase_ = ((value != null) ? ProductDataOneofCase.ItemData : ProductDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopWeaponProductPbData WeaponData
	{
		get
		{
			if (productDataCase_ != ProductDataOneofCase.WeaponData)
			{
				return null;
			}
			return (KurotatoShopWeaponProductPbData)productData_;
		}
		set
		{
			productData_ = value;
			productDataCase_ = ((value != null) ? ProductDataOneofCase.WeaponData : ProductDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProductDataOneofCase ProductDataCase => productDataCase_;

	public static KurotatoShopProductPbData Create()
	{
		return new KurotatoShopProductPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopProductPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopProductPbData(KurotatoShopProductPbData other)
		: this()
	{
		selectionId_ = other.selectionId_;
		cost_ = other.cost_;
		originalCost_ = other.originalCost_;
		isLocked_ = other.isLocked_;
		isBought_ = other.isBought_;
		switch (other.ProductDataCase)
		{
		case ProductDataOneofCase.ItemData:
			ItemData = other.ItemData.Clone();
			break;
		case ProductDataOneofCase.WeaponData:
			WeaponData = other.WeaponData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopProductPbData Clone()
	{
		return new KurotatoShopProductPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProductData()
	{
		productDataCase_ = ProductDataOneofCase.None;
		productData_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoShopProductPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoShopProductPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SelectionId != other.SelectionId)
		{
			return false;
		}
		if (Cost != other.Cost)
		{
			return false;
		}
		if (OriginalCost != other.OriginalCost)
		{
			return false;
		}
		if (IsLocked != other.IsLocked)
		{
			return false;
		}
		if (IsBought != other.IsBought)
		{
			return false;
		}
		if (!object.Equals(ItemData, other.ItemData))
		{
			return false;
		}
		if (!object.Equals(WeaponData, other.WeaponData))
		{
			return false;
		}
		if (ProductDataCase != other.ProductDataCase)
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
		if (SelectionId != 0)
		{
			num ^= SelectionId.GetHashCode();
		}
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
		}
		if (OriginalCost != 0)
		{
			num ^= OriginalCost.GetHashCode();
		}
		if (IsLocked)
		{
			num ^= IsLocked.GetHashCode();
		}
		if (IsBought)
		{
			num ^= IsBought.GetHashCode();
		}
		if (productDataCase_ == ProductDataOneofCase.ItemData)
		{
			num ^= ItemData.GetHashCode();
		}
		if (productDataCase_ == ProductDataOneofCase.WeaponData)
		{
			num ^= WeaponData.GetHashCode();
		}
		num ^= (int)productDataCase_;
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
		if (SelectionId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SelectionId);
		}
		if (Cost != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Cost);
		}
		if (OriginalCost != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(OriginalCost);
		}
		if (IsLocked)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsLocked);
		}
		if (IsBought)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsBought);
		}
		if (productDataCase_ == ProductDataOneofCase.ItemData)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)ItemData);
		}
		if (productDataCase_ == ProductDataOneofCase.WeaponData)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)WeaponData);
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
		if (SelectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectionId);
		}
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		if (OriginalCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginalCost);
		}
		if (IsLocked)
		{
			num += 2;
		}
		if (IsBought)
		{
			num += 2;
		}
		if (productDataCase_ == ProductDataOneofCase.ItemData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ItemData);
		}
		if (productDataCase_ == ProductDataOneofCase.WeaponData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WeaponData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoShopProductPbData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SelectionId != 0)
		{
			SelectionId = other.SelectionId;
		}
		if (other.Cost != 0)
		{
			Cost = other.Cost;
		}
		if (other.OriginalCost != 0)
		{
			OriginalCost = other.OriginalCost;
		}
		if (other.IsLocked)
		{
			IsLocked = other.IsLocked;
		}
		if (other.IsBought)
		{
			IsBought = other.IsBought;
		}
		switch (other.ProductDataCase)
		{
		case ProductDataOneofCase.ItemData:
			if (ItemData == null)
			{
				ItemData = new KurotatoShopItemProductPbData();
			}
			ItemData.MergeFrom(other.ItemData);
			break;
		case ProductDataOneofCase.WeaponData:
			if (WeaponData == null)
			{
				WeaponData = new KurotatoShopWeaponProductPbData();
			}
			WeaponData.MergeFrom(other.WeaponData);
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
				SelectionId = input.ReadInt32();
				break;
			case 16u:
				Cost = input.ReadInt32();
				break;
			case 24u:
				OriginalCost = input.ReadInt32();
				break;
			case 32u:
				IsLocked = input.ReadBool();
				break;
			case 40u:
				IsBought = input.ReadBool();
				break;
			case 50u:
			{
				KurotatoShopItemProductPbData kurotatoShopItemProductPbData = new KurotatoShopItemProductPbData();
				if (productDataCase_ == ProductDataOneofCase.ItemData)
				{
					kurotatoShopItemProductPbData.MergeFrom(ItemData);
				}
				input.ReadMessage((IMessage)(object)kurotatoShopItemProductPbData);
				ItemData = kurotatoShopItemProductPbData;
				break;
			}
			case 58u:
			{
				KurotatoShopWeaponProductPbData kurotatoShopWeaponProductPbData = new KurotatoShopWeaponProductPbData();
				if (productDataCase_ == ProductDataOneofCase.WeaponData)
				{
					kurotatoShopWeaponProductPbData.MergeFrom(WeaponData);
				}
				input.ReadMessage((IMessage)(object)kurotatoShopWeaponProductPbData);
				WeaponData = kurotatoShopWeaponProductPbData;
				break;
			}
			}
		}
	}
}
