using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BatchMaterialReplaceRequest)]
public sealed class BatchMaterialReplaceRequest : IMessage<BatchMaterialReplaceRequest>, IMessage, IEquatable<BatchMaterialReplaceRequest>, IDeepCloneable<BatchMaterialReplaceRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReplaceItemsFieldNumber = 11;

	private static readonly FieldCodec<BatchReplaceItem> _repeated_replaceItems_codec = FieldCodec.ForMessage<BatchReplaceItem>(90u, BatchReplaceItem.Parser);

	private readonly RepeatedField<BatchReplaceItem> replaceItems_ = new RepeatedField<BatchReplaceItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BatchReplaceItem> ReplaceItems => replaceItems_;

	public static BatchMaterialReplaceRequest Create()
	{
		return new BatchMaterialReplaceRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BatchMaterialReplaceRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BatchMaterialReplaceRequest(BatchMaterialReplaceRequest other)
		: this()
	{
		replaceItems_ = other.replaceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BatchMaterialReplaceRequest Clone()
	{
		return new BatchMaterialReplaceRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BatchMaterialReplaceRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BatchMaterialReplaceRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!replaceItems_.Equals(other.replaceItems_))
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
		num ^= ((object)replaceItems_).GetHashCode();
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
		replaceItems_.WriteTo(ref output, _repeated_replaceItems_codec);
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
		num += replaceItems_.CalculateSize(_repeated_replaceItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BatchMaterialReplaceRequest other)
	{
		if (other != null)
		{
			replaceItems_.Add((IEnumerable<BatchReplaceItem>)other.replaceItems_);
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
				replaceItems_.AddEntriesFrom(ref input, _repeated_replaceItems_codec);
			}
		}
	}
}
