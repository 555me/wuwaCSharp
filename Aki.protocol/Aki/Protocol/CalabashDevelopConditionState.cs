using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CalabashDevelopConditionState : IMessage<CalabashDevelopConditionState>, IMessage, IEquatable<CalabashDevelopConditionState>, IDeepCloneable<CalabashDevelopConditionState>, IBufferMessage
{
	private static readonly MessageParser<CalabashDevelopConditionState> _parser = new MessageParser<CalabashDevelopConditionState>((Func<CalabashDevelopConditionState>)(() => new CalabashDevelopConditionState()));

	private UnknownFieldSet _unknownFields;

	public const int ConditionIdFieldNumber = 1;

	private int conditionId_;

	public const int RewardedFieldNumber = 2;

	private bool rewarded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CalabashDevelopConditionState> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionId
	{
		get
		{
			return conditionId_;
		}
		set
		{
			conditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Rewarded
	{
		get
		{
			return rewarded_;
		}
		set
		{
			rewarded_ = value;
		}
	}

	public static CalabashDevelopConditionState Create()
	{
		return new CalabashDevelopConditionState();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashDevelopConditionState()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashDevelopConditionState(CalabashDevelopConditionState other)
		: this()
	{
		conditionId_ = other.conditionId_;
		rewarded_ = other.rewarded_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashDevelopConditionState Clone()
	{
		return new CalabashDevelopConditionState(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalabashDevelopConditionState);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalabashDevelopConditionState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConditionId != other.ConditionId)
		{
			return false;
		}
		if (Rewarded != other.Rewarded)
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
		if (ConditionId != 0)
		{
			num ^= ConditionId.GetHashCode();
		}
		if (Rewarded)
		{
			num ^= Rewarded.GetHashCode();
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
		if (ConditionId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConditionId);
		}
		if (Rewarded)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Rewarded);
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
		if (ConditionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionId);
		}
		if (Rewarded)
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
	public void MergeFrom(CalabashDevelopConditionState other)
	{
		if (other != null)
		{
			if (other.ConditionId != 0)
			{
				ConditionId = other.ConditionId;
			}
			if (other.Rewarded)
			{
				Rewarded = other.Rewarded;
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
			case 8u:
				ConditionId = input.ReadInt32();
				break;
			case 16u:
				Rewarded = input.ReadBool();
				break;
			}
		}
	}
}
