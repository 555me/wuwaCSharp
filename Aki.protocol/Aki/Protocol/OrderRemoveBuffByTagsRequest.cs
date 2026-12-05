using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.OrderRemoveBuffByTagsRequest)]
public sealed class OrderRemoveBuffByTagsRequest : IMessage<OrderRemoveBuffByTagsRequest>, IMessage, IEquatable<OrderRemoveBuffByTagsRequest>, IDeepCloneable<OrderRemoveBuffByTagsRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TagIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_tagIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> tagIds_ = new RepeatedField<int>();

	public const int InstigatorIdFieldNumber = 12;

	private long instigatorId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TagIds => tagIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InstigatorId
	{
		get
		{
			return instigatorId_;
		}
		set
		{
			instigatorId_ = value;
		}
	}

	public static OrderRemoveBuffByTagsRequest Create()
	{
		return new OrderRemoveBuffByTagsRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffByTagsRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffByTagsRequest(OrderRemoveBuffByTagsRequest other)
		: this()
	{
		tagIds_ = other.tagIds_.Clone();
		instigatorId_ = other.instigatorId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrderRemoveBuffByTagsRequest Clone()
	{
		return new OrderRemoveBuffByTagsRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OrderRemoveBuffByTagsRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OrderRemoveBuffByTagsRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!tagIds_.Equals(other.tagIds_))
		{
			return false;
		}
		if (InstigatorId != other.InstigatorId)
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
		num ^= ((object)tagIds_).GetHashCode();
		if (InstigatorId != 0L)
		{
			num ^= InstigatorId.GetHashCode();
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
		if (InstigatorId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(InstigatorId);
		}
		tagIds_.WriteTo(ref output, _repeated_tagIds_codec);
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
		num += tagIds_.CalculateSize(_repeated_tagIds_codec);
		if (InstigatorId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstigatorId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OrderRemoveBuffByTagsRequest other)
	{
		if (other != null)
		{
			tagIds_.Add((IEnumerable<int>)other.tagIds_);
			if (other.InstigatorId != 0L)
			{
				InstigatorId = other.InstigatorId;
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
			case 96u:
				InstigatorId = input.ReadInt64();
				break;
			case 120u:
			case 122u:
				tagIds_.AddEntriesFrom(ref input, _repeated_tagIds_codec);
				break;
			}
		}
	}
}
