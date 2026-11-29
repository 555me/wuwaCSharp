using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

[NetMessage(EMessageId.TestDamageRecordNotify)]
public sealed class TestDamageRecordNotify : IMessage<TestDamageRecordNotify>, IMessage, IEquatable<TestDamageRecordNotify>, IDeepCloneable<TestDamageRecordNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TimestampMsFieldNumber = 5;

	private long timestampMs_;

	public const int EntitiesFieldNumber = 14;

	private static readonly FieldCodec<TestDamageRecordEntity> _repeated_entities_codec = FieldCodec.ForMessage<TestDamageRecordEntity>(114u, TestDamageRecordEntity.Parser);

	private readonly RepeatedField<TestDamageRecordEntity> entities_ = new RepeatedField<TestDamageRecordEntity>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimestampMs
	{
		get
		{
			return timestampMs_;
		}
		set
		{
			timestampMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TestDamageRecordEntity> Entities => entities_;

	public static TestDamageRecordNotify Create()
	{
		return new TestDamageRecordNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestDamageRecordNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestDamageRecordNotify(TestDamageRecordNotify other)
		: this()
	{
		timestampMs_ = other.timestampMs_;
		entities_ = other.entities_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TestDamageRecordNotify Clone()
	{
		return new TestDamageRecordNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TestDamageRecordNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TestDamageRecordNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TimestampMs != other.TimestampMs)
		{
			return false;
		}
		if (!entities_.Equals(other.entities_))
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
		if (TimestampMs != 0L)
		{
			num ^= TimestampMs.GetHashCode();
		}
		num ^= ((object)entities_).GetHashCode();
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
		if (TimestampMs != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(TimestampMs);
		}
		entities_.WriteTo(ref output, _repeated_entities_codec);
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
		if (TimestampMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimestampMs);
		}
		num += entities_.CalculateSize(_repeated_entities_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TestDamageRecordNotify other)
	{
		if (other != null)
		{
			if (other.TimestampMs != 0L)
			{
				TimestampMs = other.TimestampMs;
			}
			entities_.Add((IEnumerable<TestDamageRecordEntity>)other.entities_);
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
			case 40u:
				TimestampMs = input.ReadInt64();
				break;
			case 114u:
				entities_.AddEntriesFrom(ref input, _repeated_entities_codec);
				break;
			}
		}
	}
}
