using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlShopSlotInfo : IMessage<DangoBrawlShopSlotInfo>, IMessage, IEquatable<DangoBrawlShopSlotInfo>, IDeepCloneable<DangoBrawlShopSlotInfo>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlShopSlotInfo> _parser = new MessageParser<DangoBrawlShopSlotInfo>((Func<DangoBrawlShopSlotInfo>)(() => new DangoBrawlShopSlotInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ItemFieldNumber = 1;

	private DangoBrawlBaseItemInfo item_;

	public const int LockedFieldNumber = 2;

	private bool locked_;

	public const int PriceFieldNumber = 3;

	private int price_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlShopSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBaseItemInfo Item
	{
		get
		{
			return item_;
		}
		set
		{
			item_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Locked
	{
		get
		{
			return locked_;
		}
		set
		{
			locked_ = value;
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

	public static DangoBrawlShopSlotInfo Create()
	{
		return new DangoBrawlShopSlotInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopSlotInfo(DangoBrawlShopSlotInfo other)
		: this()
	{
		item_ = ((other.item_ != null) ? other.item_.Clone() : null);
		locked_ = other.locked_;
		price_ = other.price_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopSlotInfo Clone()
	{
		return new DangoBrawlShopSlotInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlShopSlotInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlShopSlotInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Item, other.Item))
		{
			return false;
		}
		if (Locked != other.Locked)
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
		if (item_ != null)
		{
			num ^= Item.GetHashCode();
		}
		if (Locked)
		{
			num ^= Locked.GetHashCode();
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
		if (item_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Item);
		}
		if (Locked)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Locked);
		}
		if (Price != 0)
		{
			output.WriteRawTag((byte)24);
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
		if (item_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Item);
		}
		if (Locked)
		{
			num += 2;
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
	public void MergeFrom(DangoBrawlShopSlotInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.item_ != null)
		{
			if (item_ == null)
			{
				Item = new DangoBrawlBaseItemInfo();
			}
			Item.MergeFrom(other.Item);
		}
		if (other.Locked)
		{
			Locked = other.Locked;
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
			case 10u:
				if (item_ == null)
				{
					Item = new DangoBrawlBaseItemInfo();
				}
				input.ReadMessage((IMessage)(object)Item);
				break;
			case 16u:
				Locked = input.ReadBool();
				break;
			case 24u:
				Price = input.ReadInt32();
				break;
			}
		}
	}
}
