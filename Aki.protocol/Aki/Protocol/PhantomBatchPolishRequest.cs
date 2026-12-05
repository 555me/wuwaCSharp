using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBatchPolishRequest)]
public sealed class PhantomBatchPolishRequest : IMessage<PhantomBatchPolishRequest>, IMessage, IEquatable<PhantomBatchPolishRequest>, IDeepCloneable<PhantomBatchPolishRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomMainPropItemIdFieldNumber = 6;

	private int phantomMainPropItemId_;

	public const int StackEntriesFieldNumber = 14;

	private static readonly FieldCodec<PhantomStackConsumeEntry> _repeated_stackEntries_codec = FieldCodec.ForMessage<PhantomStackConsumeEntry>(114u, PhantomStackConsumeEntry.Parser);

	private readonly RepeatedField<PhantomStackConsumeEntry> stackEntries_ = new RepeatedField<PhantomStackConsumeEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomMainPropItemId
	{
		get
		{
			return phantomMainPropItemId_;
		}
		set
		{
			phantomMainPropItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomStackConsumeEntry> StackEntries => stackEntries_;

	public static PhantomBatchPolishRequest Create()
	{
		return new PhantomBatchPolishRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchPolishRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchPolishRequest(PhantomBatchPolishRequest other)
		: this()
	{
		phantomMainPropItemId_ = other.phantomMainPropItemId_;
		stackEntries_ = other.stackEntries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchPolishRequest Clone()
	{
		return new PhantomBatchPolishRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBatchPolishRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBatchPolishRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomMainPropItemId != other.PhantomMainPropItemId)
		{
			return false;
		}
		if (!stackEntries_.Equals(other.stackEntries_))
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
		if (PhantomMainPropItemId != 0)
		{
			num ^= PhantomMainPropItemId.GetHashCode();
		}
		num ^= ((object)stackEntries_).GetHashCode();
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
		if (PhantomMainPropItemId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(PhantomMainPropItemId);
		}
		stackEntries_.WriteTo(ref output, _repeated_stackEntries_codec);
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
		if (PhantomMainPropItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomMainPropItemId);
		}
		num += stackEntries_.CalculateSize(_repeated_stackEntries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBatchPolishRequest other)
	{
		if (other != null)
		{
			if (other.PhantomMainPropItemId != 0)
			{
				PhantomMainPropItemId = other.PhantomMainPropItemId;
			}
			stackEntries_.Add((IEnumerable<PhantomStackConsumeEntry>)other.stackEntries_);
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
				PhantomMainPropItemId = input.ReadInt32();
				break;
			case 114u:
				stackEntries_.AddEntriesFrom(ref input, _repeated_stackEntries_codec);
				break;
			}
		}
	}
}
