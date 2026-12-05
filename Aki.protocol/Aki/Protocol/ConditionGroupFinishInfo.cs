using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConditionGroupFinishInfo : IMessage<ConditionGroupFinishInfo>, IMessage, IEquatable<ConditionGroupFinishInfo>, IDeepCloneable<ConditionGroupFinishInfo>, IBufferMessage
{
	private static readonly MessageParser<ConditionGroupFinishInfo> _parser = new MessageParser<ConditionGroupFinishInfo>((Func<ConditionGroupFinishInfo>)(() => new ConditionGroupFinishInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ConditionGroupIdFieldNumber = 1;

	private int conditionGroupId_;

	public const int FinishConditionsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_finishConditions_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> finishConditions_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConditionGroupFinishInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionGroupId
	{
		get
		{
			return conditionGroupId_;
		}
		set
		{
			conditionGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FinishConditions => finishConditions_;

	public static ConditionGroupFinishInfo Create()
	{
		return new ConditionGroupFinishInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionGroupFinishInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionGroupFinishInfo(ConditionGroupFinishInfo other)
		: this()
	{
		conditionGroupId_ = other.conditionGroupId_;
		finishConditions_ = other.finishConditions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionGroupFinishInfo Clone()
	{
		return new ConditionGroupFinishInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConditionGroupFinishInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConditionGroupFinishInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConditionGroupId != other.ConditionGroupId)
		{
			return false;
		}
		if (!finishConditions_.Equals(other.finishConditions_))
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
		if (ConditionGroupId != 0)
		{
			num ^= ConditionGroupId.GetHashCode();
		}
		num ^= ((object)finishConditions_).GetHashCode();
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
		if (ConditionGroupId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConditionGroupId);
		}
		finishConditions_.WriteTo(ref output, _repeated_finishConditions_codec);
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
		if (ConditionGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionGroupId);
		}
		num += finishConditions_.CalculateSize(_repeated_finishConditions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConditionGroupFinishInfo other)
	{
		if (other != null)
		{
			if (other.ConditionGroupId != 0)
			{
				ConditionGroupId = other.ConditionGroupId;
			}
			finishConditions_.Add((IEnumerable<int>)other.finishConditions_);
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
				ConditionGroupId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				finishConditions_.AddEntriesFrom(ref input, _repeated_finishConditions_codec);
				break;
			}
		}
	}
}
