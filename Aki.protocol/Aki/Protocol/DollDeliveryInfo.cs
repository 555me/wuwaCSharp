using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DollDeliveryInfo : IMessage<DollDeliveryInfo>, IMessage, IEquatable<DollDeliveryInfo>, IDeepCloneable<DollDeliveryInfo>, IBufferMessage
{
	private static readonly MessageParser<DollDeliveryInfo> _parser = new MessageParser<DollDeliveryInfo>((Func<DollDeliveryInfo>)(() => new DollDeliveryInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ShowcaseEntityIdFieldNumber = 1;

	private int showcaseEntityId_;

	public const int DeliveredDollsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_deliveredDolls_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> deliveredDolls_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DollDeliveryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShowcaseEntityId
	{
		get
		{
			return showcaseEntityId_;
		}
		set
		{
			showcaseEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DeliveredDolls => deliveredDolls_;

	public static DollDeliveryInfo Create()
	{
		return new DollDeliveryInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollDeliveryInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollDeliveryInfo(DollDeliveryInfo other)
		: this()
	{
		showcaseEntityId_ = other.showcaseEntityId_;
		deliveredDolls_ = other.deliveredDolls_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollDeliveryInfo Clone()
	{
		return new DollDeliveryInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DollDeliveryInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DollDeliveryInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ShowcaseEntityId != other.ShowcaseEntityId)
		{
			return false;
		}
		if (!deliveredDolls_.Equals(other.deliveredDolls_))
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
		if (ShowcaseEntityId != 0)
		{
			num ^= ShowcaseEntityId.GetHashCode();
		}
		num ^= ((object)deliveredDolls_).GetHashCode();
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
		if (ShowcaseEntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ShowcaseEntityId);
		}
		deliveredDolls_.WriteTo(ref output, _repeated_deliveredDolls_codec);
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
		if (ShowcaseEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowcaseEntityId);
		}
		num += deliveredDolls_.CalculateSize(_repeated_deliveredDolls_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DollDeliveryInfo other)
	{
		if (other != null)
		{
			if (other.ShowcaseEntityId != 0)
			{
				ShowcaseEntityId = other.ShowcaseEntityId;
			}
			deliveredDolls_.Add((IEnumerable<int>)other.deliveredDolls_);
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
			case 8u:
				ShowcaseEntityId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				deliveredDolls_.AddEntriesFrom(ref input, _repeated_deliveredDolls_codec);
				break;
			}
		}
	}
}
