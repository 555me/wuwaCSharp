using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InitRangeRequest)]
public sealed class InitRangeRequest : IMessage<InitRangeRequest>, IMessage, IEquatable<InitRangeRequest>, IDeepCloneable<InitRangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RangeEntityIdFieldNumber = 7;

	private long rangeEntityId_;

	public const int InRangeEntityIdsFieldNumber = 6;

	private static readonly FieldCodec<long> _repeated_inRangeEntityIds_codec = FieldCodec.ForInt64(50u);

	private readonly RepeatedField<long> inRangeEntityIds_ = new RepeatedField<long>();

	public const int IsPlayerInRangeFieldNumber = 10;

	private bool isPlayerInRange_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RangeEntityId
	{
		get
		{
			return rangeEntityId_;
		}
		set
		{
			rangeEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> InRangeEntityIds => inRangeEntityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPlayerInRange
	{
		get
		{
			return isPlayerInRange_;
		}
		set
		{
			isPlayerInRange_ = value;
		}
	}

	public static InitRangeRequest Create()
	{
		return new InitRangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InitRangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InitRangeRequest(InitRangeRequest other)
		: this()
	{
		rangeEntityId_ = other.rangeEntityId_;
		inRangeEntityIds_ = other.inRangeEntityIds_.Clone();
		isPlayerInRange_ = other.isPlayerInRange_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InitRangeRequest Clone()
	{
		return new InitRangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InitRangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InitRangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RangeEntityId != other.RangeEntityId)
		{
			return false;
		}
		if (!inRangeEntityIds_.Equals(other.inRangeEntityIds_))
		{
			return false;
		}
		if (IsPlayerInRange != other.IsPlayerInRange)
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
		if (RangeEntityId != 0L)
		{
			num ^= RangeEntityId.GetHashCode();
		}
		num ^= ((object)inRangeEntityIds_).GetHashCode();
		if (IsPlayerInRange)
		{
			num ^= IsPlayerInRange.GetHashCode();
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
		inRangeEntityIds_.WriteTo(ref output, _repeated_inRangeEntityIds_codec);
		if (RangeEntityId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(RangeEntityId);
		}
		if (IsPlayerInRange)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsPlayerInRange);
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
		if (RangeEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RangeEntityId);
		}
		num += inRangeEntityIds_.CalculateSize(_repeated_inRangeEntityIds_codec);
		if (IsPlayerInRange)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InitRangeRequest other)
	{
		if (other != null)
		{
			if (other.RangeEntityId != 0L)
			{
				RangeEntityId = other.RangeEntityId;
			}
			inRangeEntityIds_.Add((IEnumerable<long>)other.inRangeEntityIds_);
			if (other.IsPlayerInRange)
			{
				IsPlayerInRange = other.IsPlayerInRange;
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
			case 48u:
			case 50u:
				inRangeEntityIds_.AddEntriesFrom(ref input, _repeated_inRangeEntityIds_codec);
				break;
			case 56u:
				RangeEntityId = input.ReadInt64();
				break;
			case 80u:
				IsPlayerInRange = input.ReadBool();
				break;
			}
		}
	}
}
