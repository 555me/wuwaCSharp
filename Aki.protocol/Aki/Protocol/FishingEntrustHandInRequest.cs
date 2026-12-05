using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingEntrustHandInRequest)]
public sealed class FishingEntrustHandInRequest : IMessage<FishingEntrustHandInRequest>, IMessage, IEquatable<FishingEntrustHandInRequest>, IDeepCloneable<FishingEntrustHandInRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntrustIdFieldNumber = 10;

	private int entrustId_;

	public const int HandInItemFieldNumber = 7;

	private static readonly FieldCodec<FishingHandInItem> _repeated_handInItem_codec = FieldCodec.ForMessage<FishingHandInItem>(58u, FishingHandInItem.Parser);

	private readonly RepeatedField<FishingHandInItem> handInItem_ = new RepeatedField<FishingHandInItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntrustId
	{
		get
		{
			return entrustId_;
		}
		set
		{
			entrustId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingHandInItem> HandInItem => handInItem_;

	public static FishingEntrustHandInRequest Create()
	{
		return new FishingEntrustHandInRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustHandInRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustHandInRequest(FishingEntrustHandInRequest other)
		: this()
	{
		entrustId_ = other.entrustId_;
		handInItem_ = other.handInItem_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustHandInRequest Clone()
	{
		return new FishingEntrustHandInRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingEntrustHandInRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingEntrustHandInRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntrustId != other.EntrustId)
		{
			return false;
		}
		if (!handInItem_.Equals(other.handInItem_))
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
		if (EntrustId != 0)
		{
			num ^= EntrustId.GetHashCode();
		}
		num ^= ((object)handInItem_).GetHashCode();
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
		handInItem_.WriteTo(ref output, _repeated_handInItem_codec);
		if (EntrustId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(EntrustId);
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
		if (EntrustId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntrustId);
		}
		num += handInItem_.CalculateSize(_repeated_handInItem_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingEntrustHandInRequest other)
	{
		if (other != null)
		{
			if (other.EntrustId != 0)
			{
				EntrustId = other.EntrustId;
			}
			handInItem_.Add((IEnumerable<FishingHandInItem>)other.handInItem_);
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
			case 58u:
				handInItem_.AddEntriesFrom(ref input, _repeated_handInItem_codec);
				break;
			case 80u:
				EntrustId = input.ReadInt32();
				break;
			}
		}
	}
}
