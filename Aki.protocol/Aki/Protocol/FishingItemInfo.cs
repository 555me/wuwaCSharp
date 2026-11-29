using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FishingItemInfo : IMessage<FishingItemInfo>, IMessage, IEquatable<FishingItemInfo>, IDeepCloneable<FishingItemInfo>, IBufferMessage
{
	private static readonly MessageParser<FishingItemInfo> _parser = new MessageParser<FishingItemInfo>((Func<FishingItemInfo>)(() => new FishingItemInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int IncrIdFieldNumber = 2;

	private int incrId_;

	public const int RotateFieldNumber = 4;

	private FishingItemRotate rotate_;

	public const int PosFieldNumber = 5;

	private IntVector2D pos_;

	public const int SizeFieldNumber = 6;

	private int size_;

	public const int CupFieldNumber = 7;

	private FishCup cup_;

	public const int QualityFieldNumber = 8;

	private int quality_;

	public const int PriceFieldNumber = 9;

	private int price_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FishingItemInfo> Parser => _parser;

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
	public int IncrId
	{
		get
		{
			return incrId_;
		}
		set
		{
			incrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingItemRotate Rotate
	{
		get
		{
			return rotate_;
		}
		set
		{
			rotate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IntVector2D Pos
	{
		get
		{
			return pos_;
		}
		set
		{
			pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Size
	{
		get
		{
			return size_;
		}
		set
		{
			size_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishCup Cup
	{
		get
		{
			return cup_;
		}
		set
		{
			cup_ = value;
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

	public static FishingItemInfo Create()
	{
		return new FishingItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingItemInfo(FishingItemInfo other)
		: this()
	{
		itemId_ = other.itemId_;
		incrId_ = other.incrId_;
		rotate_ = other.rotate_;
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		size_ = other.size_;
		cup_ = other.cup_;
		quality_ = other.quality_;
		price_ = other.price_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingItemInfo Clone()
	{
		return new FishingItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingItemInfo other)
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
		if (IncrId != other.IncrId)
		{
			return false;
		}
		if (Rotate != other.Rotate)
		{
			return false;
		}
		if (!object.Equals(Pos, other.Pos))
		{
			return false;
		}
		if (Size != other.Size)
		{
			return false;
		}
		if (Cup != other.Cup)
		{
			return false;
		}
		if (Quality != other.Quality)
		{
			return false;
		}
		if (Price != other.Price)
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
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
		}
		if (Rotate != FishingItemRotate.No)
		{
			num ^= Rotate.GetHashCode();
		}
		if (pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (Size != 0)
		{
			num ^= Size.GetHashCode();
		}
		if (Cup != FishCup.SilverCup)
		{
			num ^= Cup.GetHashCode();
		}
		if (Quality != 0)
		{
			num ^= Quality.GetHashCode();
		}
		if (Price != 0)
		{
			num ^= Price.GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteInt32(ItemId);
		}
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(IncrId);
		}
		if (Rotate != FishingItemRotate.No)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Rotate);
		}
		if (pos_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Pos);
		}
		if (Size != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Size);
		}
		if (Cup != FishCup.SilverCup)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)Cup);
		}
		if (Quality != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Quality);
		}
		if (Price != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Price);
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
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (Rotate != FishingItemRotate.No)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rotate);
		}
		if (pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Pos);
		}
		if (Size != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Size);
		}
		if (Cup != FishCup.SilverCup)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Cup);
		}
		if (Quality != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Quality);
		}
		if (Price != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Price);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingItemInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ItemId != 0)
		{
			ItemId = other.ItemId;
		}
		if (other.IncrId != 0)
		{
			IncrId = other.IncrId;
		}
		if (other.Rotate != FishingItemRotate.No)
		{
			Rotate = other.Rotate;
		}
		if (other.pos_ != null)
		{
			if (pos_ == null)
			{
				Pos = new IntVector2D();
			}
			Pos.MergeFrom(other.Pos);
		}
		if (other.Size != 0)
		{
			Size = other.Size;
		}
		if (other.Cup != FishCup.SilverCup)
		{
			Cup = other.Cup;
		}
		if (other.Quality != 0)
		{
			Quality = other.Quality;
		}
		if (other.Price != 0)
		{
			Price = other.Price;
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
				ItemId = input.ReadInt32();
				break;
			case 16u:
				IncrId = input.ReadInt32();
				break;
			case 32u:
				Rotate = (FishingItemRotate)input.ReadEnum();
				break;
			case 42u:
				if (pos_ == null)
				{
					Pos = new IntVector2D();
				}
				input.ReadMessage((IMessage)(object)Pos);
				break;
			case 48u:
				Size = input.ReadInt32();
				break;
			case 56u:
				Cup = (FishCup)input.ReadEnum();
				break;
			case 64u:
				Quality = input.ReadInt32();
				break;
			case 72u:
				Price = input.ReadInt32();
				break;
			}
		}
	}
}
