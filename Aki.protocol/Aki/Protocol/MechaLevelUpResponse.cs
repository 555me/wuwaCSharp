using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaLevelUpResponse)]
public sealed class MechaLevelUpResponse : IMessage<MechaLevelUpResponse>, IMessage, IEquatable<MechaLevelUpResponse>, IDeepCloneable<MechaLevelUpResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 5;

	private ErrorCode errorCode_;

	public const int LevelFieldNumber = 14;

	private int level_;

	public const int ExpItemCostFieldNumber = 9;

	private int expItemCost_;

	public const int ItemMapFieldNumber = 8;

	private static readonly Codec<int, int> _map_itemMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 66u);

	private readonly MapField<int, int> itemMap_ = new MapField<int, int>();

	public const int LevelPropFieldNumber = 13;

	private MechaLevelPropPb levelProp_;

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
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExpItemCost
	{
		get
		{
			return expItemCost_;
		}
		set
		{
			expItemCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaLevelPropPb LevelProp
	{
		get
		{
			return levelProp_;
		}
		set
		{
			levelProp_ = value;
		}
	}

	public static MechaLevelUpResponse Create()
	{
		return new MechaLevelUpResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaLevelUpResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaLevelUpResponse(MechaLevelUpResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		level_ = other.level_;
		expItemCost_ = other.expItemCost_;
		itemMap_ = other.itemMap_.Clone();
		levelProp_ = ((other.levelProp_ != null) ? other.levelProp_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaLevelUpResponse Clone()
	{
		return new MechaLevelUpResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaLevelUpResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaLevelUpResponse other)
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
		if (Level != other.Level)
		{
			return false;
		}
		if (ExpItemCost != other.ExpItemCost)
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
		{
			return false;
		}
		if (!object.Equals(LevelProp, other.LevelProp))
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (ExpItemCost != 0)
		{
			num ^= ExpItemCost.GetHashCode();
		}
		num ^= ((object)ItemMap).GetHashCode();
		if (levelProp_ != null)
		{
			num ^= LevelProp.GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)ErrorCode);
		}
		itemMap_.WriteTo(ref output, _map_itemMap_codec);
		if (ExpItemCost != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ExpItemCost);
		}
		if (levelProp_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)LevelProp);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Level);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (ExpItemCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpItemCost);
		}
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (levelProp_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelProp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaLevelUpResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		if (other.ExpItemCost != 0)
		{
			ExpItemCost = other.ExpItemCost;
		}
		itemMap_.MergeFrom((IDictionary<int, int>)other.itemMap_);
		if (other.levelProp_ != null)
		{
			if (levelProp_ == null)
			{
				LevelProp = new MechaLevelPropPb();
			}
			LevelProp.MergeFrom(other.LevelProp);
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
			case 40u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 66u:
				itemMap_.AddEntriesFrom(ref input, _map_itemMap_codec);
				break;
			case 72u:
				ExpItemCost = input.ReadInt32();
				break;
			case 106u:
				if (levelProp_ == null)
				{
					LevelProp = new MechaLevelPropPb();
				}
				input.ReadMessage((IMessage)(object)LevelProp);
				break;
			case 112u:
				Level = input.ReadInt32();
				break;
			}
		}
	}
}
