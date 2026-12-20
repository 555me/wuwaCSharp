using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SunSpiritActionOperationNotify)]
public sealed class SunSpiritActionOperationNotify : IMessage<SunSpiritActionOperationNotify>, IMessage, IEquatable<SunSpiritActionOperationNotify>, IDeepCloneable<SunSpiritActionOperationNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 8;

	private int playerId_;

	public const int IncIdFieldNumber = 4;

	private int incId_;

	public const int IndexFieldNumber = 7;

	private int index_;

	public const int OperationTypeFieldNumber = 5;

	private SunSpiritOperationType operationType_;

	public const int EntityIdFieldNumber = 13;

	private long entityId_;

	public const int TakeUpInfoFieldNumber = 3;

	private static readonly FieldCodec<SunSpiritPb> _repeated_takeUpInfo_codec = FieldCodec.ForMessage<SunSpiritPb>(26u, SunSpiritPb.Parser);

	private readonly RepeatedField<SunSpiritPb> takeUpInfo_ = new RepeatedField<SunSpiritPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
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
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritOperationType OperationType
	{
		get
		{
			return operationType_;
		}
		set
		{
			operationType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SunSpiritPb> TakeUpInfo => takeUpInfo_;

	public static SunSpiritActionOperationNotify Create()
	{
		return new SunSpiritActionOperationNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritActionOperationNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritActionOperationNotify(SunSpiritActionOperationNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		incId_ = other.incId_;
		index_ = other.index_;
		operationType_ = other.operationType_;
		entityId_ = other.entityId_;
		takeUpInfo_ = other.takeUpInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SunSpiritActionOperationNotify Clone()
	{
		return new SunSpiritActionOperationNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SunSpiritActionOperationNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SunSpiritActionOperationNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (OperationType != other.OperationType)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (!takeUpInfo_.Equals(other.takeUpInfo_))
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (OperationType != SunSpiritOperationType.Fly)
		{
			num ^= OperationType.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		num ^= ((object)takeUpInfo_).GetHashCode();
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
		takeUpInfo_.WriteTo(ref output, _repeated_takeUpInfo_codec);
		if (IncId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(IncId);
		}
		if (OperationType != SunSpiritOperationType.Fly)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)OperationType);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Index);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PlayerId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(EntityId);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (OperationType != SunSpiritOperationType.Fly)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OperationType);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		num += takeUpInfo_.CalculateSize(_repeated_takeUpInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SunSpiritActionOperationNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.OperationType != SunSpiritOperationType.Fly)
			{
				OperationType = other.OperationType;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			takeUpInfo_.Add((IEnumerable<SunSpiritPb>)other.takeUpInfo_);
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
			case 26u:
				takeUpInfo_.AddEntriesFrom(ref input, _repeated_takeUpInfo_codec);
				break;
			case 32u:
				IncId = input.ReadInt32();
				break;
			case 40u:
				OperationType = (SunSpiritOperationType)input.ReadEnum();
				break;
			case 56u:
				Index = input.ReadInt32();
				break;
			case 64u:
				PlayerId = input.ReadInt32();
				break;
			case 104u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
