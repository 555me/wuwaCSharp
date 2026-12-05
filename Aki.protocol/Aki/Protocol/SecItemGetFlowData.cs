using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SecItemGetFlowData : IMessage<SecItemGetFlowData>, IMessage, IEquatable<SecItemGetFlowData>, IDeepCloneable<SecItemGetFlowData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ClientTimeFieldNumber = 1;

	private string clientTime_ = "";

	public const int ItemIDFieldNumber = 2;

	private int itemID_;

	public const int ItemTypeFieldNumber = 3;

	private int itemType_;

	public const int ItemCountFieldNumber = 4;

	private int itemCount_;

	public const int ItemGetTypeFieldNumber = 5;

	private int itemGetType_;

	public const int ItemFromTypeFieldNumber = 6;

	private int itemFromType_;

	public const int ItemToTypeFieldNumber = 7;

	private int itemToType_;

	public const int ItemPositionX1FieldNumber = 8;

	private int itemPositionX1_;

	public const int ItemPositionY1FieldNumber = 9;

	private int itemPositionY1_;

	public const int ItemPositionZ1FieldNumber = 10;

	private int itemPositionZ1_;

	public const int ItemPositionX2FieldNumber = 11;

	private int itemPositionX2_;

	public const int ItemPositionY2FieldNumber = 12;

	private int itemPositionY2_;

	public const int ItemPositionZ2FieldNumber = 13;

	private int itemPositionZ2_;

	public const int ItemBornTimeFieldNumber = 14;

	private long itemBornTime_;

	public const int NearBornItemcountFieldNumber = 15;

	private long nearBornItemcount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ClientTime
	{
		get
		{
			return clientTime_;
		}
		set
		{
			clientTime_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemID
	{
		get
		{
			return itemID_;
		}
		set
		{
			itemID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemType
	{
		get
		{
			return itemType_;
		}
		set
		{
			itemType_ = value;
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
	public int ItemGetType
	{
		get
		{
			return itemGetType_;
		}
		set
		{
			itemGetType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemFromType
	{
		get
		{
			return itemFromType_;
		}
		set
		{
			itemFromType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemToType
	{
		get
		{
			return itemToType_;
		}
		set
		{
			itemToType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemPositionX1
	{
		get
		{
			return itemPositionX1_;
		}
		set
		{
			itemPositionX1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemPositionY1
	{
		get
		{
			return itemPositionY1_;
		}
		set
		{
			itemPositionY1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemPositionZ1
	{
		get
		{
			return itemPositionZ1_;
		}
		set
		{
			itemPositionZ1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemPositionX2
	{
		get
		{
			return itemPositionX2_;
		}
		set
		{
			itemPositionX2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemPositionY2
	{
		get
		{
			return itemPositionY2_;
		}
		set
		{
			itemPositionY2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemPositionZ2
	{
		get
		{
			return itemPositionZ2_;
		}
		set
		{
			itemPositionZ2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ItemBornTime
	{
		get
		{
			return itemBornTime_;
		}
		set
		{
			itemBornTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NearBornItemcount
	{
		get
		{
			return nearBornItemcount_;
		}
		set
		{
			nearBornItemcount_ = value;
		}
	}

	public static SecItemGetFlowData Create()
	{
		return new SecItemGetFlowData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecItemGetFlowData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecItemGetFlowData(SecItemGetFlowData other)
		: this()
	{
		clientTime_ = other.clientTime_;
		itemID_ = other.itemID_;
		itemType_ = other.itemType_;
		itemCount_ = other.itemCount_;
		itemGetType_ = other.itemGetType_;
		itemFromType_ = other.itemFromType_;
		itemToType_ = other.itemToType_;
		itemPositionX1_ = other.itemPositionX1_;
		itemPositionY1_ = other.itemPositionY1_;
		itemPositionZ1_ = other.itemPositionZ1_;
		itemPositionX2_ = other.itemPositionX2_;
		itemPositionY2_ = other.itemPositionY2_;
		itemPositionZ2_ = other.itemPositionZ2_;
		itemBornTime_ = other.itemBornTime_;
		nearBornItemcount_ = other.nearBornItemcount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecItemGetFlowData Clone()
	{
		return new SecItemGetFlowData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SecItemGetFlowData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SecItemGetFlowData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ClientTime != other.ClientTime)
		{
			return false;
		}
		if (ItemID != other.ItemID)
		{
			return false;
		}
		if (ItemType != other.ItemType)
		{
			return false;
		}
		if (ItemCount != other.ItemCount)
		{
			return false;
		}
		if (ItemGetType != other.ItemGetType)
		{
			return false;
		}
		if (ItemFromType != other.ItemFromType)
		{
			return false;
		}
		if (ItemToType != other.ItemToType)
		{
			return false;
		}
		if (ItemPositionX1 != other.ItemPositionX1)
		{
			return false;
		}
		if (ItemPositionY1 != other.ItemPositionY1)
		{
			return false;
		}
		if (ItemPositionZ1 != other.ItemPositionZ1)
		{
			return false;
		}
		if (ItemPositionX2 != other.ItemPositionX2)
		{
			return false;
		}
		if (ItemPositionY2 != other.ItemPositionY2)
		{
			return false;
		}
		if (ItemPositionZ2 != other.ItemPositionZ2)
		{
			return false;
		}
		if (ItemBornTime != other.ItemBornTime)
		{
			return false;
		}
		if (NearBornItemcount != other.NearBornItemcount)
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
		if (ClientTime.Length != 0)
		{
			num ^= ClientTime.GetHashCode();
		}
		if (ItemID != 0)
		{
			num ^= ItemID.GetHashCode();
		}
		if (ItemType != 0)
		{
			num ^= ItemType.GetHashCode();
		}
		if (ItemCount != 0)
		{
			num ^= ItemCount.GetHashCode();
		}
		if (ItemGetType != 0)
		{
			num ^= ItemGetType.GetHashCode();
		}
		if (ItemFromType != 0)
		{
			num ^= ItemFromType.GetHashCode();
		}
		if (ItemToType != 0)
		{
			num ^= ItemToType.GetHashCode();
		}
		if (ItemPositionX1 != 0)
		{
			num ^= ItemPositionX1.GetHashCode();
		}
		if (ItemPositionY1 != 0)
		{
			num ^= ItemPositionY1.GetHashCode();
		}
		if (ItemPositionZ1 != 0)
		{
			num ^= ItemPositionZ1.GetHashCode();
		}
		if (ItemPositionX2 != 0)
		{
			num ^= ItemPositionX2.GetHashCode();
		}
		if (ItemPositionY2 != 0)
		{
			num ^= ItemPositionY2.GetHashCode();
		}
		if (ItemPositionZ2 != 0)
		{
			num ^= ItemPositionZ2.GetHashCode();
		}
		if (ItemBornTime != 0L)
		{
			num ^= ItemBornTime.GetHashCode();
		}
		if (NearBornItemcount != 0L)
		{
			num ^= NearBornItemcount.GetHashCode();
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
		if (ClientTime.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(ClientTime);
		}
		if (ItemID != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ItemID);
		}
		if (ItemType != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ItemType);
		}
		if (ItemCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ItemCount);
		}
		if (ItemGetType != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ItemGetType);
		}
		if (ItemFromType != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ItemFromType);
		}
		if (ItemToType != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ItemToType);
		}
		if (ItemPositionX1 != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ItemPositionX1);
		}
		if (ItemPositionY1 != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ItemPositionY1);
		}
		if (ItemPositionZ1 != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ItemPositionZ1);
		}
		if (ItemPositionX2 != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ItemPositionX2);
		}
		if (ItemPositionY2 != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ItemPositionY2);
		}
		if (ItemPositionZ2 != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ItemPositionZ2);
		}
		if (ItemBornTime != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(ItemBornTime);
		}
		if (NearBornItemcount != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(NearBornItemcount);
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
		if (ClientTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientTime);
		}
		if (ItemID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemID);
		}
		if (ItemType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemType);
		}
		if (ItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCount);
		}
		if (ItemGetType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemGetType);
		}
		if (ItemFromType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemFromType);
		}
		if (ItemToType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemToType);
		}
		if (ItemPositionX1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemPositionX1);
		}
		if (ItemPositionY1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemPositionY1);
		}
		if (ItemPositionZ1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemPositionZ1);
		}
		if (ItemPositionX2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemPositionX2);
		}
		if (ItemPositionY2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemPositionY2);
		}
		if (ItemPositionZ2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemPositionZ2);
		}
		if (ItemBornTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ItemBornTime);
		}
		if (NearBornItemcount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NearBornItemcount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SecItemGetFlowData other)
	{
		if (other != null)
		{
			if (other.ClientTime.Length != 0)
			{
				ClientTime = other.ClientTime;
			}
			if (other.ItemID != 0)
			{
				ItemID = other.ItemID;
			}
			if (other.ItemType != 0)
			{
				ItemType = other.ItemType;
			}
			if (other.ItemCount != 0)
			{
				ItemCount = other.ItemCount;
			}
			if (other.ItemGetType != 0)
			{
				ItemGetType = other.ItemGetType;
			}
			if (other.ItemFromType != 0)
			{
				ItemFromType = other.ItemFromType;
			}
			if (other.ItemToType != 0)
			{
				ItemToType = other.ItemToType;
			}
			if (other.ItemPositionX1 != 0)
			{
				ItemPositionX1 = other.ItemPositionX1;
			}
			if (other.ItemPositionY1 != 0)
			{
				ItemPositionY1 = other.ItemPositionY1;
			}
			if (other.ItemPositionZ1 != 0)
			{
				ItemPositionZ1 = other.ItemPositionZ1;
			}
			if (other.ItemPositionX2 != 0)
			{
				ItemPositionX2 = other.ItemPositionX2;
			}
			if (other.ItemPositionY2 != 0)
			{
				ItemPositionY2 = other.ItemPositionY2;
			}
			if (other.ItemPositionZ2 != 0)
			{
				ItemPositionZ2 = other.ItemPositionZ2;
			}
			if (other.ItemBornTime != 0L)
			{
				ItemBornTime = other.ItemBornTime;
			}
			if (other.NearBornItemcount != 0L)
			{
				NearBornItemcount = other.NearBornItemcount;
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
			case 10u:
				ClientTime = input.ReadString();
				break;
			case 16u:
				ItemID = input.ReadInt32();
				break;
			case 24u:
				ItemType = input.ReadInt32();
				break;
			case 32u:
				ItemCount = input.ReadInt32();
				break;
			case 40u:
				ItemGetType = input.ReadInt32();
				break;
			case 48u:
				ItemFromType = input.ReadInt32();
				break;
			case 56u:
				ItemToType = input.ReadInt32();
				break;
			case 64u:
				ItemPositionX1 = input.ReadInt32();
				break;
			case 72u:
				ItemPositionY1 = input.ReadInt32();
				break;
			case 80u:
				ItemPositionZ1 = input.ReadInt32();
				break;
			case 88u:
				ItemPositionX2 = input.ReadInt32();
				break;
			case 96u:
				ItemPositionY2 = input.ReadInt32();
				break;
			case 104u:
				ItemPositionZ2 = input.ReadInt32();
				break;
			case 112u:
				ItemBornTime = input.ReadInt64();
				break;
			case 120u:
				NearBornItemcount = input.ReadInt64();
				break;
			}
		}
	}
}
