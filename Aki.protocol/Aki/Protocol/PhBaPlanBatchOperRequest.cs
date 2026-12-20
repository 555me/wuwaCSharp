using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhBaPlanBatchOperRequest)]
public sealed class PhBaPlanBatchOperRequest : IMessage<PhBaPlanBatchOperRequest>, IMessage, IEquatable<PhBaPlanBatchOperRequest>, IDeepCloneable<PhBaPlanBatchOperRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BatchOperFieldNumber = 11;

	private static readonly FieldCodec<PhBaPlanBatchOper> _repeated_batchOper_codec = FieldCodec.ForMessage<PhBaPlanBatchOper>(90u, PhBaPlanBatchOper.Parser);

	private readonly RepeatedField<PhBaPlanBatchOper> batchOper_ = new RepeatedField<PhBaPlanBatchOper>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhBaPlanBatchOper> BatchOper => batchOper_;

	public static PhBaPlanBatchOperRequest Create()
	{
		return new PhBaPlanBatchOperRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanBatchOperRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanBatchOperRequest(PhBaPlanBatchOperRequest other)
		: this()
	{
		batchOper_ = other.batchOper_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanBatchOperRequest Clone()
	{
		return new PhBaPlanBatchOperRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaPlanBatchOperRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaPlanBatchOperRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!batchOper_.Equals(other.batchOper_))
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
		num ^= ((object)batchOper_).GetHashCode();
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
		batchOper_.WriteTo(ref output, _repeated_batchOper_codec);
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
		num += batchOper_.CalculateSize(_repeated_batchOper_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhBaPlanBatchOperRequest other)
	{
		if (other != null)
		{
			batchOper_.Add((IEnumerable<PhBaPlanBatchOper>)other.batchOper_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				batchOper_.AddEntriesFrom(ref input, _repeated_batchOper_codec);
			}
		}
	}
}
