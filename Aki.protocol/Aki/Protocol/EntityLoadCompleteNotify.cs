using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityLoadCompleteNotify)]
public sealed class EntityLoadCompleteNotify : IMessage<EntityLoadCompleteNotify>, IMessage, IEquatable<EntityLoadCompleteNotify>, IDeepCloneable<EntityLoadCompleteNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 6;

	private int playerId_;

	public const int EntityIdsFieldNumber = 7;

	private static readonly FieldCodec<long> _repeated_entityIds_codec = FieldCodec.ForInt64(58u);

	private readonly RepeatedField<long> entityIds_ = new RepeatedField<long>();

	public const int EntityIdsUnloadFieldNumber = 13;

	private static readonly FieldCodec<long> _repeated_entityIdsUnload_codec = FieldCodec.ForInt64(106u);

	private readonly RepeatedField<long> entityIdsUnload_ = new RepeatedField<long>();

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
	public RepeatedField<long> EntityIds => entityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EntityIdsUnload => entityIdsUnload_;

	public static EntityLoadCompleteNotify Create()
	{
		return new EntityLoadCompleteNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLoadCompleteNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLoadCompleteNotify(EntityLoadCompleteNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		entityIds_ = other.entityIds_.Clone();
		entityIdsUnload_ = other.entityIdsUnload_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityLoadCompleteNotify Clone()
	{
		return new EntityLoadCompleteNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityLoadCompleteNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityLoadCompleteNotify other)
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
		if (!entityIds_.Equals(other.entityIds_))
		{
			return false;
		}
		if (!entityIdsUnload_.Equals(other.entityIdsUnload_))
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
		num ^= ((object)entityIds_).GetHashCode();
		num ^= ((object)entityIdsUnload_).GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(PlayerId);
		}
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
		entityIdsUnload_.WriteTo(ref output, _repeated_entityIdsUnload_codec);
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
		num += entityIds_.CalculateSize(_repeated_entityIds_codec);
		num += entityIdsUnload_.CalculateSize(_repeated_entityIdsUnload_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityLoadCompleteNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			entityIds_.Add((IEnumerable<long>)other.entityIds_);
			entityIdsUnload_.Add((IEnumerable<long>)other.entityIdsUnload_);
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
			case 48u:
				PlayerId = input.ReadInt32();
				break;
			case 56u:
			case 58u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			case 104u:
			case 106u:
				entityIdsUnload_.AddEntriesFrom(ref input, _repeated_entityIdsUnload_codec);
				break;
			}
		}
	}
}
