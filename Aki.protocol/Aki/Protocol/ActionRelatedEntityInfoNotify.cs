using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ActionRelatedEntityInfoNotify)]
public sealed class ActionRelatedEntityInfoNotify : IMessage<ActionRelatedEntityInfoNotify>, IMessage, IEquatable<ActionRelatedEntityInfoNotify>, IDeepCloneable<ActionRelatedEntityInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityStateChangeResultFieldNumber = 1;

	private static readonly FieldCodec<EntityStateChangeResult> _repeated_entityStateChangeResult_codec = FieldCodec.ForMessage<EntityStateChangeResult>(10u, Aki.Protocol.EntityStateChangeResult.Parser);

	private readonly RepeatedField<EntityStateChangeResult> entityStateChangeResult_ = new RepeatedField<EntityStateChangeResult>();

	public const int EntityDestroyResultFieldNumber = 3;

	private static readonly FieldCodec<EntityDestroyResult> _repeated_entityDestroyResult_codec = FieldCodec.ForMessage<EntityDestroyResult>(26u, Aki.Protocol.EntityDestroyResult.Parser);

	private readonly RepeatedField<EntityDestroyResult> entityDestroyResult_ = new RepeatedField<EntityDestroyResult>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityStateChangeResult> EntityStateChangeResult => entityStateChangeResult_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityDestroyResult> EntityDestroyResult => entityDestroyResult_;

	public static ActionRelatedEntityInfoNotify Create()
	{
		return new ActionRelatedEntityInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionRelatedEntityInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionRelatedEntityInfoNotify(ActionRelatedEntityInfoNotify other)
		: this()
	{
		entityStateChangeResult_ = other.entityStateChangeResult_.Clone();
		entityDestroyResult_ = other.entityDestroyResult_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActionRelatedEntityInfoNotify Clone()
	{
		return new ActionRelatedEntityInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActionRelatedEntityInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActionRelatedEntityInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!entityStateChangeResult_.Equals(other.entityStateChangeResult_))
		{
			return false;
		}
		if (!entityDestroyResult_.Equals(other.entityDestroyResult_))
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
		num ^= ((object)entityStateChangeResult_).GetHashCode();
		num ^= ((object)entityDestroyResult_).GetHashCode();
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
		entityStateChangeResult_.WriteTo(ref output, _repeated_entityStateChangeResult_codec);
		entityDestroyResult_.WriteTo(ref output, _repeated_entityDestroyResult_codec);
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
		num += entityStateChangeResult_.CalculateSize(_repeated_entityStateChangeResult_codec);
		num += entityDestroyResult_.CalculateSize(_repeated_entityDestroyResult_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActionRelatedEntityInfoNotify other)
	{
		if (other != null)
		{
			entityStateChangeResult_.Add((IEnumerable<EntityStateChangeResult>)other.entityStateChangeResult_);
			entityDestroyResult_.Add((IEnumerable<EntityDestroyResult>)other.entityDestroyResult_);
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
				entityStateChangeResult_.AddEntriesFrom(ref input, _repeated_entityStateChangeResult_codec);
				break;
			case 26u:
				entityDestroyResult_.AddEntriesFrom(ref input, _repeated_entityDestroyResult_codec);
				break;
			}
		}
	}
}
