using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchPlaySelectCardGroupRequest)]
public sealed class FloroRanchPlaySelectCardGroupRequest : IMessage<FloroRanchPlaySelectCardGroupRequest>, IMessage, IEquatable<FloroRanchPlaySelectCardGroupRequest>, IDeepCloneable<FloroRanchPlaySelectCardGroupRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 5;

	private int activityId_;

	public const int SubInsIdFieldNumber = 14;

	private int subInsId_;

	public const int CardIdFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_cardId_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> cardId_ = new RepeatedField<int>();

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
	public int SubInsId
	{
		get
		{
			return subInsId_;
		}
		set
		{
			subInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CardId => cardId_;

	public static FloroRanchPlaySelectCardGroupRequest Create()
	{
		return new FloroRanchPlaySelectCardGroupRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlaySelectCardGroupRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlaySelectCardGroupRequest(FloroRanchPlaySelectCardGroupRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		subInsId_ = other.subInsId_;
		cardId_ = other.cardId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlaySelectCardGroupRequest Clone()
	{
		return new FloroRanchPlaySelectCardGroupRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlaySelectCardGroupRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlaySelectCardGroupRequest other)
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
		if (SubInsId != other.SubInsId)
		{
			return false;
		}
		if (!cardId_.Equals(other.cardId_))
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
		if (SubInsId != 0)
		{
			num ^= SubInsId.GetHashCode();
		}
		num ^= ((object)cardId_).GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ActivityId);
		}
		cardId_.WriteTo(ref output, _repeated_cardId_codec);
		if (SubInsId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(SubInsId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (SubInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubInsId);
		}
		num += cardId_.CalculateSize(_repeated_cardId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlaySelectCardGroupRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.SubInsId != 0)
			{
				SubInsId = other.SubInsId;
			}
			cardId_.Add((IEnumerable<int>)other.cardId_);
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
				ActivityId = input.ReadInt32();
				break;
			case 88u:
			case 90u:
				cardId_.AddEntriesFrom(ref input, _repeated_cardId_codec);
				break;
			case 112u:
				SubInsId = input.ReadInt32();
				break;
			}
		}
	}
}
