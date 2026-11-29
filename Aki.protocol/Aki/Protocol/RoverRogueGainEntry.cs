using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueGainEntry : IMessage<RoverRogueGainEntry>, IMessage, IEquatable<RoverRogueGainEntry>, IDeepCloneable<RoverRogueGainEntry>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueGainEntry> _parser = new MessageParser<RoverRogueGainEntry>((Func<RoverRogueGainEntry>)(() => new RoverRogueGainEntry()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 2;

	private RoverRogueGainDataType type_;

	public const int ConfigIdFieldNumber = 3;

	private int configId_;

	public const int IncIdFieldNumber = 4;

	private int incId_;

	public const int ItemRemainingRoomsFieldNumber = 5;

	private int itemRemainingRooms_;

	public const int LootInfoFieldNumber = 6;

	private RoverRogueLootInfo lootInfo_;

	public const int ExpireFieldNumber = 7;

	private bool expire_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueGainEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainDataType Type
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
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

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
	public int ItemRemainingRooms
	{
		get
		{
			return itemRemainingRooms_;
		}
		set
		{
			itemRemainingRooms_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootInfo LootInfo
	{
		get
		{
			return lootInfo_;
		}
		set
		{
			lootInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Expire
	{
		get
		{
			return expire_;
		}
		set
		{
			expire_ = value;
		}
	}

	public static RoverRogueGainEntry Create()
	{
		return new RoverRogueGainEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainEntry(RoverRogueGainEntry other)
		: this()
	{
		type_ = other.type_;
		configId_ = other.configId_;
		incId_ = other.incId_;
		itemRemainingRooms_ = other.itemRemainingRooms_;
		lootInfo_ = ((other.lootInfo_ != null) ? other.lootInfo_.Clone() : null);
		expire_ = other.expire_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainEntry Clone()
	{
		return new RoverRogueGainEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueGainEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueGainEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (ItemRemainingRooms != other.ItemRemainingRooms)
		{
			return false;
		}
		if (!object.Equals(LootInfo, other.LootInfo))
		{
			return false;
		}
		if (Expire != other.Expire)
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
		if (Type != RoverRogueGainDataType.RoverRogueGainUnknown)
		{
			num ^= Type.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (ItemRemainingRooms != 0)
		{
			num ^= ItemRemainingRooms.GetHashCode();
		}
		if (lootInfo_ != null)
		{
			num ^= LootInfo.GetHashCode();
		}
		if (Expire)
		{
			num ^= Expire.GetHashCode();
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
		if (Type != RoverRogueGainDataType.RoverRogueGainUnknown)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ConfigId);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(IncId);
		}
		if (ItemRemainingRooms != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ItemRemainingRooms);
		}
		if (lootInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)LootInfo);
		}
		if (Expire)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(Expire);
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
		if (Type != RoverRogueGainDataType.RoverRogueGainUnknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (ItemRemainingRooms != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemRemainingRooms);
		}
		if (lootInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LootInfo);
		}
		if (Expire)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueGainEntry other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != RoverRogueGainDataType.RoverRogueGainUnknown)
		{
			Type = other.Type;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.ItemRemainingRooms != 0)
		{
			ItemRemainingRooms = other.ItemRemainingRooms;
		}
		if (other.lootInfo_ != null)
		{
			if (lootInfo_ == null)
			{
				LootInfo = new RoverRogueLootInfo();
			}
			LootInfo.MergeFrom(other.LootInfo);
		}
		if (other.Expire)
		{
			Expire = other.Expire;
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
			case 16u:
				Type = (RoverRogueGainDataType)input.ReadEnum();
				break;
			case 24u:
				ConfigId = input.ReadInt32();
				break;
			case 32u:
				IncId = input.ReadInt32();
				break;
			case 40u:
				ItemRemainingRooms = input.ReadInt32();
				break;
			case 50u:
				if (lootInfo_ == null)
				{
					LootInfo = new RoverRogueLootInfo();
				}
				input.ReadMessage((IMessage)(object)LootInfo);
				break;
			case 56u:
				Expire = input.ReadBool();
				break;
			}
		}
	}
}
