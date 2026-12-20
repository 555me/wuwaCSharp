using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeekCardInfoRequest)]
public sealed class WeekCardInfoRequest : IMessage<WeekCardInfoRequest>, IMessage, IEquatable<WeekCardInfoRequest>, IDeepCloneable<WeekCardInfoRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeekCardIdFieldNumber = 8;

	private int weekCardId_;

	public const int WeekCardIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_weekCardIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> weekCardIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeekCardId
	{
		get
		{
			return weekCardId_;
		}
		set
		{
			weekCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> WeekCardIds => weekCardIds_;

	public static WeekCardInfoRequest Create()
	{
		return new WeekCardInfoRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardInfoRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardInfoRequest(WeekCardInfoRequest other)
		: this()
	{
		weekCardId_ = other.weekCardId_;
		weekCardIds_ = other.weekCardIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardInfoRequest Clone()
	{
		return new WeekCardInfoRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeekCardInfoRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeekCardInfoRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeekCardId != other.WeekCardId)
		{
			return false;
		}
		if (!weekCardIds_.Equals(other.weekCardIds_))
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
		if (WeekCardId != 0)
		{
			num ^= WeekCardId.GetHashCode();
		}
		num ^= ((object)weekCardIds_).GetHashCode();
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
		if (WeekCardId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(WeekCardId);
		}
		weekCardIds_.WriteTo(ref output, _repeated_weekCardIds_codec);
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
		if (WeekCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekCardId);
		}
		num += weekCardIds_.CalculateSize(_repeated_weekCardIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeekCardInfoRequest other)
	{
		if (other != null)
		{
			if (other.WeekCardId != 0)
			{
				WeekCardId = other.WeekCardId;
			}
			weekCardIds_.Add((IEnumerable<int>)other.weekCardIds_);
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
			case 64u:
				WeekCardId = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				weekCardIds_.AddEntriesFrom(ref input, _repeated_weekCardIds_codec);
				break;
			}
		}
	}
}
