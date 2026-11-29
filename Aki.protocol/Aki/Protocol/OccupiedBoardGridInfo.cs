using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OccupiedBoardGridInfo : IMessage<OccupiedBoardGridInfo>, IMessage, IEquatable<OccupiedBoardGridInfo>, IDeepCloneable<OccupiedBoardGridInfo>, IBufferMessage
{
	private static readonly MessageParser<OccupiedBoardGridInfo> _parser = new MessageParser<OccupiedBoardGridInfo>((Func<OccupiedBoardGridInfo>)(() => new OccupiedBoardGridInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PosFieldNumber = 1;

	private BoardGridPositionInfo pos_;

	public const int OccupyingEntityConfigIdFieldNumber = 2;

	private int occupyingEntityConfigId_;

	public const int EntityConfigTypeFieldNumber = 3;

	private int entityConfigType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OccupiedBoardGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridPositionInfo Pos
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
	public int OccupyingEntityConfigId
	{
		get
		{
			return occupyingEntityConfigId_;
		}
		set
		{
			occupyingEntityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigType
	{
		get
		{
			return entityConfigType_;
		}
		set
		{
			entityConfigType_ = value;
		}
	}

	public static OccupiedBoardGridInfo Create()
	{
		return new OccupiedBoardGridInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OccupiedBoardGridInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OccupiedBoardGridInfo(OccupiedBoardGridInfo other)
		: this()
	{
		pos_ = ((other.pos_ != null) ? other.pos_.Clone() : null);
		occupyingEntityConfigId_ = other.occupyingEntityConfigId_;
		entityConfigType_ = other.entityConfigType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OccupiedBoardGridInfo Clone()
	{
		return new OccupiedBoardGridInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OccupiedBoardGridInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OccupiedBoardGridInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Pos, other.Pos))
		{
			return false;
		}
		if (OccupyingEntityConfigId != other.OccupyingEntityConfigId)
		{
			return false;
		}
		if (EntityConfigType != other.EntityConfigType)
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
		if (pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (OccupyingEntityConfigId != 0)
		{
			num ^= OccupyingEntityConfigId.GetHashCode();
		}
		if (EntityConfigType != 0)
		{
			num ^= EntityConfigType.GetHashCode();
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
		if (pos_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Pos);
		}
		if (OccupyingEntityConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(OccupyingEntityConfigId);
		}
		if (EntityConfigType != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(EntityConfigType);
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
		if (pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Pos);
		}
		if (OccupyingEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OccupyingEntityConfigId);
		}
		if (EntityConfigType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OccupiedBoardGridInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.pos_ != null)
		{
			if (pos_ == null)
			{
				Pos = new BoardGridPositionInfo();
			}
			Pos.MergeFrom(other.Pos);
		}
		if (other.OccupyingEntityConfigId != 0)
		{
			OccupyingEntityConfigId = other.OccupyingEntityConfigId;
		}
		if (other.EntityConfigType != 0)
		{
			EntityConfigType = other.EntityConfigType;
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
				if (pos_ == null)
				{
					Pos = new BoardGridPositionInfo();
				}
				input.ReadMessage((IMessage)(object)Pos);
				break;
			case 16u:
				OccupyingEntityConfigId = input.ReadInt32();
				break;
			case 24u:
				EntityConfigType = input.ReadInt32();
				break;
			}
		}
	}
}
