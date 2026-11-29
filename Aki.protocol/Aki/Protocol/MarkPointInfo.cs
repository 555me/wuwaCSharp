using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MarkPointInfo : IMessage<MarkPointInfo>, IMessage, IEquatable<MarkPointInfo>, IDeepCloneable<MarkPointInfo>, IBufferMessage
{
	private static readonly MessageParser<MarkPointInfo> _parser = new MessageParser<MarkPointInfo>((Func<MarkPointInfo>)(() => new MarkPointInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PosXFieldNumber = 1;

	private float posX_;

	public const int PosYFieldNumber = 2;

	private float posY_;

	public const int PosZFieldNumber = 3;

	private float posZ_;

	public const int ConfigIdFieldNumber = 4;

	private int configId_;

	public const int MarkIdFieldNumber = 5;

	private int markId_;

	public const int MapIdFieldNumber = 6;

	private int mapId_;

	public const int MarkTypeFieldNumber = 7;

	private int markType_;

	public const int EntityConfigIdFieldNumber = 8;

	private int entityConfigId_;

	public const int IsDisableFieldNumber = 9;

	private bool isDisable_;

	public const int StateFieldNumber = 10;

	private MarkState state_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MarkPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PosX
	{
		get
		{
			return posX_;
		}
		set
		{
			posX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PosY
	{
		get
		{
			return posY_;
		}
		set
		{
			posY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PosZ
	{
		get
		{
			return posZ_;
		}
		set
		{
			posZ_ = value;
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
	public int MarkId
	{
		get
		{
			return markId_;
		}
		set
		{
			markId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MarkType
	{
		get
		{
			return markType_;
		}
		set
		{
			markType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDisable
	{
		get
		{
			return isDisable_;
		}
		set
		{
			isDisable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MarkState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	public static MarkPointInfo Create()
	{
		return new MarkPointInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MarkPointInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MarkPointInfo(MarkPointInfo other)
		: this()
	{
		posX_ = other.posX_;
		posY_ = other.posY_;
		posZ_ = other.posZ_;
		configId_ = other.configId_;
		markId_ = other.markId_;
		mapId_ = other.mapId_;
		markType_ = other.markType_;
		entityConfigId_ = other.entityConfigId_;
		isDisable_ = other.isDisable_;
		state_ = other.state_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MarkPointInfo Clone()
	{
		return new MarkPointInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MarkPointInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MarkPointInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosX, other.PosX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosY, other.PosY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosZ, other.PosZ))
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (MarkId != other.MarkId)
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (MarkType != other.MarkType)
		{
			return false;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (IsDisable != other.IsDisable)
		{
			return false;
		}
		if (State != other.State)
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
		if (PosX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosX);
		}
		if (PosY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosY);
		}
		if (PosZ != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosZ);
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (MarkId != 0)
		{
			num ^= MarkId.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (MarkType != 0)
		{
			num ^= MarkType.GetHashCode();
		}
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		if (IsDisable)
		{
			num ^= IsDisable.GetHashCode();
		}
		if (State != MarkState.MarkNormal)
		{
			num ^= State.GetHashCode();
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
		if (PosX != 0f)
		{
			output.WriteRawTag((byte)13);
			output.WriteFloat(PosX);
		}
		if (PosY != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(PosY);
		}
		if (PosZ != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(PosZ);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ConfigId);
		}
		if (MarkId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MarkId);
		}
		if (MapId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MapId);
		}
		if (MarkType != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(MarkType);
		}
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(EntityConfigId);
		}
		if (IsDisable)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsDisable);
		}
		if (State != MarkState.MarkNormal)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)State);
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
		if (PosX != 0f)
		{
			num += 5;
		}
		if (PosY != 0f)
		{
			num += 5;
		}
		if (PosZ != 0f)
		{
			num += 5;
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (MarkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarkId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (MarkType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarkType);
		}
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		if (IsDisable)
		{
			num += 2;
		}
		if (State != MarkState.MarkNormal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MarkPointInfo other)
	{
		if (other != null)
		{
			if (other.PosX != 0f)
			{
				PosX = other.PosX;
			}
			if (other.PosY != 0f)
			{
				PosY = other.PosY;
			}
			if (other.PosZ != 0f)
			{
				PosZ = other.PosZ;
			}
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.MarkId != 0)
			{
				MarkId = other.MarkId;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.MarkType != 0)
			{
				MarkType = other.MarkType;
			}
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			if (other.IsDisable)
			{
				IsDisable = other.IsDisable;
			}
			if (other.State != MarkState.MarkNormal)
			{
				State = other.State;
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
			case 13u:
				PosX = input.ReadFloat();
				break;
			case 21u:
				PosY = input.ReadFloat();
				break;
			case 29u:
				PosZ = input.ReadFloat();
				break;
			case 32u:
				ConfigId = input.ReadInt32();
				break;
			case 40u:
				MarkId = input.ReadInt32();
				break;
			case 48u:
				MapId = input.ReadInt32();
				break;
			case 56u:
				MarkType = input.ReadInt32();
				break;
			case 64u:
				EntityConfigId = input.ReadInt32();
				break;
			case 72u:
				IsDisable = input.ReadBool();
				break;
			case 80u:
				State = (MarkState)input.ReadEnum();
				break;
			}
		}
	}
}
