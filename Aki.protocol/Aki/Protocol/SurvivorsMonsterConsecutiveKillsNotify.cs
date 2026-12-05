using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsMonsterConsecutiveKillsNotify)]
public sealed class SurvivorsMonsterConsecutiveKillsNotify : IMessage<SurvivorsMonsterConsecutiveKillsNotify>, IMessage, IEquatable<SurvivorsMonsterConsecutiveKillsNotify>, IDeepCloneable<SurvivorsMonsterConsecutiveKillsNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConsecutiveKillCountFieldNumber = 13;

	private int consecutiveKillCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConsecutiveKillCount
	{
		get
		{
			return consecutiveKillCount_;
		}
		set
		{
			consecutiveKillCount_ = value;
		}
	}

	public static SurvivorsMonsterConsecutiveKillsNotify Create()
	{
		return new SurvivorsMonsterConsecutiveKillsNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsMonsterConsecutiveKillsNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsMonsterConsecutiveKillsNotify(SurvivorsMonsterConsecutiveKillsNotify other)
		: this()
	{
		consecutiveKillCount_ = other.consecutiveKillCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsMonsterConsecutiveKillsNotify Clone()
	{
		return new SurvivorsMonsterConsecutiveKillsNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsMonsterConsecutiveKillsNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsMonsterConsecutiveKillsNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConsecutiveKillCount != other.ConsecutiveKillCount)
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
		if (ConsecutiveKillCount != 0)
		{
			num ^= ConsecutiveKillCount.GetHashCode();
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
		if (ConsecutiveKillCount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ConsecutiveKillCount);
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
		if (ConsecutiveKillCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConsecutiveKillCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsMonsterConsecutiveKillsNotify other)
	{
		if (other != null)
		{
			if (other.ConsecutiveKillCount != 0)
			{
				ConsecutiveKillCount = other.ConsecutiveKillCount;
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
			if (num != 104)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ConsecutiveKillCount = input.ReadInt32();
			}
		}
	}
}
