using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBatchDirectRefiningRequest)]
public sealed class PhantomBatchDirectRefiningRequest : IMessage<PhantomBatchDirectRefiningRequest>, IMessage, IEquatable<PhantomBatchDirectRefiningRequest>, IDeepCloneable<PhantomBatchDirectRefiningRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetFetterGroupIdFieldNumber = 2;

	private int targetFetterGroupId_;

	public const int StackEntriesFieldNumber = 4;

	private static readonly FieldCodec<PhantomStackConsumeEntry> _repeated_stackEntries_codec = FieldCodec.ForMessage<PhantomStackConsumeEntry>(34u, PhantomStackConsumeEntry.Parser);

	private readonly RepeatedField<PhantomStackConsumeEntry> stackEntries_ = new RepeatedField<PhantomStackConsumeEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetFetterGroupId
	{
		get
		{
			return targetFetterGroupId_;
		}
		set
		{
			targetFetterGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomStackConsumeEntry> StackEntries => stackEntries_;

	public static PhantomBatchDirectRefiningRequest Create()
	{
		return new PhantomBatchDirectRefiningRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchDirectRefiningRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchDirectRefiningRequest(PhantomBatchDirectRefiningRequest other)
		: this()
	{
		targetFetterGroupId_ = other.targetFetterGroupId_;
		stackEntries_ = other.stackEntries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchDirectRefiningRequest Clone()
	{
		return new PhantomBatchDirectRefiningRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBatchDirectRefiningRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBatchDirectRefiningRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetFetterGroupId != other.TargetFetterGroupId)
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
		if (TargetFetterGroupId != 0)
		{
			num ^= TargetFetterGroupId.GetHashCode();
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
		if (TargetFetterGroupId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetFetterGroupId);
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
		if (TargetFetterGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetFetterGroupId);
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
	public void MergeFrom(PhantomBatchDirectRefiningRequest other)
	{
		if (other != null)
		{
			if (other.TargetFetterGroupId != 0)
			{
				TargetFetterGroupId = other.TargetFetterGroupId;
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
			case 16u:
				TargetFetterGroupId = input.ReadInt32();
				break;
			case 34u:
				stackEntries_.AddEntriesFrom(ref input, _repeated_stackEntries_codec);
				break;
			}
		}
	}
}
