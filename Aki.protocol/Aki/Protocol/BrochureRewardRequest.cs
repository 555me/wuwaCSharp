using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BrochureRewardRequest)]
public sealed class BrochureRewardRequest : IMessage<BrochureRewardRequest>, IMessage, IEquatable<BrochureRewardRequest>, IDeepCloneable<BrochureRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 11;

	private int activityId_;

	public const int BrochureIdFieldNumber = 3;

	private int brochureId_;

	public const int BookItemsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_bookItems_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> bookItems_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BrochureId
	{
		get
		{
			return brochureId_;
		}
		set
		{
			brochureId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BookItems => bookItems_;

	public static BrochureRewardRequest Create()
	{
		return new BrochureRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BrochureRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BrochureRewardRequest(BrochureRewardRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		brochureId_ = other.brochureId_;
		bookItems_ = other.bookItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BrochureRewardRequest Clone()
	{
		return new BrochureRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BrochureRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BrochureRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (BrochureId != other.BrochureId)
		{
			return false;
		}
		if (!bookItems_.Equals(other.bookItems_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (BrochureId != 0)
		{
			num ^= BrochureId.GetHashCode();
		}
		num ^= ((object)bookItems_).GetHashCode();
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
		if (BrochureId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BrochureId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ActivityId);
		}
		bookItems_.WriteTo(ref output, _repeated_bookItems_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (BrochureId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BrochureId);
		}
		num += bookItems_.CalculateSize(_repeated_bookItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BrochureRewardRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.BrochureId != 0)
			{
				BrochureId = other.BrochureId;
			}
			bookItems_.Add((IEnumerable<int>)other.bookItems_);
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
			case 24u:
				BrochureId = input.ReadInt32();
				break;
			case 88u:
				ActivityId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				bookItems_.AddEntriesFrom(ref input, _repeated_bookItems_codec);
				break;
			}
		}
	}
}
