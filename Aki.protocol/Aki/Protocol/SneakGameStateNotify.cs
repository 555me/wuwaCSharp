using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SneakGameStateNotify)]
public sealed class SneakGameStateNotify : IMessage<SneakGameStateNotify>, IMessage, IEquatable<SneakGameStateNotify>, IDeepCloneable<SneakGameStateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SneakIdFieldNumber = 1;

	private int sneakId_;

	public const int StateFieldNumber = 13;

	private SneakState state_;

	public const int EntityIdsFieldNumber = 9;

	private static readonly FieldCodec<long> _repeated_entityIds_codec = FieldCodec.ForInt64(74u);

	private readonly RepeatedField<long> entityIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SneakId
	{
		get
		{
			return sneakId_;
		}
		set
		{
			sneakId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SneakState State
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EntityIds => entityIds_;

	public static SneakGameStateNotify Create()
	{
		return new SneakGameStateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SneakGameStateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SneakGameStateNotify(SneakGameStateNotify other)
		: this()
	{
		sneakId_ = other.sneakId_;
		state_ = other.state_;
		entityIds_ = other.entityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SneakGameStateNotify Clone()
	{
		return new SneakGameStateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SneakGameStateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SneakGameStateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SneakId != other.SneakId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (!entityIds_.Equals(other.entityIds_))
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
		if (SneakId != 0)
		{
			num ^= SneakId.GetHashCode();
		}
		if (State != SneakState.Open)
		{
			num ^= State.GetHashCode();
		}
		num ^= ((object)entityIds_).GetHashCode();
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
		if (SneakId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SneakId);
		}
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
		if (State != SneakState.Open)
		{
			output.WriteRawTag((byte)104);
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
		if (SneakId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SneakId);
		}
		if (State != SneakState.Open)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		num += entityIds_.CalculateSize(_repeated_entityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SneakGameStateNotify other)
	{
		if (other != null)
		{
			if (other.SneakId != 0)
			{
				SneakId = other.SneakId;
			}
			if (other.State != SneakState.Open)
			{
				State = other.State;
			}
			entityIds_.Add((IEnumerable<long>)other.entityIds_);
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
				SneakId = input.ReadInt32();
				break;
			case 72u:
			case 74u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			case 104u:
				State = (SneakState)input.ReadEnum();
				break;
			}
		}
	}
}
