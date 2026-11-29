using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MovingEntityData : IMessage<MovingEntityData>, IMessage, IEquatable<MovingEntityData>, IDeepCloneable<MovingEntityData>, IBufferMessage
{
	private static readonly MessageParser<MovingEntityData> _parser = new MessageParser<MovingEntityData>((Func<MovingEntityData>)(() => new MovingEntityData()));

	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private long entityId_;

	public const int OriginatorFieldNumber = 2;

	private long originator_;

	public const int MoveInfosFieldNumber = 3;

	private static readonly FieldCodec<MoveReplaySample> _repeated_moveInfos_codec = FieldCodec.ForMessage<MoveReplaySample>(26u, MoveReplaySample.Parser);

	private readonly RepeatedField<MoveReplaySample> moveInfos_ = new RepeatedField<MoveReplaySample>();

	public const int ForcePushFieldNumber = 4;

	private bool forcePush_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MovingEntityData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long Originator
	{
		get
		{
			return originator_;
		}
		set
		{
			originator_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MoveReplaySample> MoveInfos => moveInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ForcePush
	{
		get
		{
			return forcePush_;
		}
		set
		{
			forcePush_ = value;
		}
	}

	public static MovingEntityData Create()
	{
		return new MovingEntityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MovingEntityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MovingEntityData(MovingEntityData other)
		: this()
	{
		entityId_ = other.entityId_;
		originator_ = other.originator_;
		moveInfos_ = other.moveInfos_.Clone();
		forcePush_ = other.forcePush_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MovingEntityData Clone()
	{
		return new MovingEntityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MovingEntityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MovingEntityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (Originator != other.Originator)
		{
			return false;
		}
		if (!moveInfos_.Equals(other.moveInfos_))
		{
			return false;
		}
		if (ForcePush != other.ForcePush)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (Originator != 0L)
		{
			num ^= Originator.GetHashCode();
		}
		num ^= ((object)moveInfos_).GetHashCode();
		if (ForcePush)
		{
			num ^= ForcePush.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(EntityId);
		}
		if (Originator != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(Originator);
		}
		moveInfos_.WriteTo(ref output, _repeated_moveInfos_codec);
		if (ForcePush)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(ForcePush);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (Originator != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Originator);
		}
		num += moveInfos_.CalculateSize(_repeated_moveInfos_codec);
		if (ForcePush)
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
	public void MergeFrom(MovingEntityData other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.Originator != 0L)
			{
				Originator = other.Originator;
			}
			moveInfos_.Add((IEnumerable<MoveReplaySample>)other.moveInfos_);
			if (other.ForcePush)
			{
				ForcePush = other.ForcePush;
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
			case 8u:
				EntityId = input.ReadInt64();
				break;
			case 16u:
				Originator = input.ReadInt64();
				break;
			case 26u:
				moveInfos_.AddEntriesFrom(ref input, _repeated_moveInfos_codec);
				break;
			case 32u:
				ForcePush = input.ReadBool();
				break;
			}
		}
	}
}
