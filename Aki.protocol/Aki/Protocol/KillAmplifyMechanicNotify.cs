using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KillAmplifyMechanicNotify)]
public sealed class KillAmplifyMechanicNotify : IMessage<KillAmplifyMechanicNotify>, IMessage, IEquatable<KillAmplifyMechanicNotify>, IDeepCloneable<KillAmplifyMechanicNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 8;

	private long entityId_;

	public const int KillLinesFieldNumber = 4;

	private static readonly FieldCodec<KillLineParamMsg> _repeated_killLines_codec = FieldCodec.ForMessage<KillLineParamMsg>(34u, KillLineParamMsg.Parser);

	private readonly RepeatedField<KillLineParamMsg> killLines_ = new RepeatedField<KillLineParamMsg>();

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
	public RepeatedField<KillLineParamMsg> KillLines => killLines_;

	public static KillAmplifyMechanicNotify Create()
	{
		return new KillAmplifyMechanicNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillAmplifyMechanicNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillAmplifyMechanicNotify(KillAmplifyMechanicNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		killLines_ = other.killLines_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KillAmplifyMechanicNotify Clone()
	{
		return new KillAmplifyMechanicNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KillAmplifyMechanicNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KillAmplifyMechanicNotify other)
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
		if (!killLines_.Equals(other.killLines_))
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
		num ^= ((object)killLines_).GetHashCode();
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
		killLines_.WriteTo(ref output, _repeated_killLines_codec);
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)64);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		num += killLines_.CalculateSize(_repeated_killLines_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KillAmplifyMechanicNotify other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			killLines_.Add((IEnumerable<KillLineParamMsg>)other.killLines_);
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
			case 34u:
				killLines_.AddEntriesFrom(ref input, _repeated_killLines_codec);
				break;
			case 64u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
