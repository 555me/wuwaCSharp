using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CorniceLevelPlayEnrty : IMessage<CorniceLevelPlayEnrty>, IMessage, IEquatable<CorniceLevelPlayEnrty>, IDeepCloneable<CorniceLevelPlayEnrty>, IBufferMessage
{
	private static readonly MessageParser<CorniceLevelPlayEnrty> _parser = new MessageParser<CorniceLevelPlayEnrty>((Func<CorniceLevelPlayEnrty>)(() => new CorniceLevelPlayEnrty()));

	private UnknownFieldSet _unknownFields;

	public const int MaxScoreFieldNumber = 1;

	private int maxScore_;

	public const int RemainingTimeFieldNumber = 2;

	private int remainingTime_;

	public const int UnlockTimeFieldNumber = 3;

	private long unlockTime_;

	public const int GetRewardScoreIndexListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_getRewardScoreIndexList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> getRewardScoreIndexList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CorniceLevelPlayEnrty> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxScore
	{
		get
		{
			return maxScore_;
		}
		set
		{
			maxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainingTime
	{
		get
		{
			return remainingTime_;
		}
		set
		{
			remainingTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GetRewardScoreIndexList => getRewardScoreIndexList_;

	public static CorniceLevelPlayEnrty Create()
	{
		return new CorniceLevelPlayEnrty();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceLevelPlayEnrty()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceLevelPlayEnrty(CorniceLevelPlayEnrty other)
		: this()
	{
		maxScore_ = other.maxScore_;
		remainingTime_ = other.remainingTime_;
		unlockTime_ = other.unlockTime_;
		getRewardScoreIndexList_ = other.getRewardScoreIndexList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceLevelPlayEnrty Clone()
	{
		return new CorniceLevelPlayEnrty(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CorniceLevelPlayEnrty);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CorniceLevelPlayEnrty other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MaxScore != other.MaxScore)
		{
			return false;
		}
		if (RemainingTime != other.RemainingTime)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (!getRewardScoreIndexList_.Equals(other.getRewardScoreIndexList_))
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
		if (MaxScore != 0)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (RemainingTime != 0)
		{
			num ^= RemainingTime.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		num ^= ((object)getRewardScoreIndexList_).GetHashCode();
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
		if (MaxScore != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MaxScore);
		}
		if (RemainingTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RemainingTime);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(UnlockTime);
		}
		getRewardScoreIndexList_.WriteTo(ref output, _repeated_getRewardScoreIndexList_codec);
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
		if (MaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxScore);
		}
		if (RemainingTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainingTime);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		num += getRewardScoreIndexList_.CalculateSize(_repeated_getRewardScoreIndexList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CorniceLevelPlayEnrty other)
	{
		if (other != null)
		{
			if (other.MaxScore != 0)
			{
				MaxScore = other.MaxScore;
			}
			if (other.RemainingTime != 0)
			{
				RemainingTime = other.RemainingTime;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			getRewardScoreIndexList_.Add((IEnumerable<int>)other.getRewardScoreIndexList_);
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
				MaxScore = input.ReadInt32();
				break;
			case 16u:
				RemainingTime = input.ReadInt32();
				break;
			case 24u:
				UnlockTime = input.ReadInt64();
				break;
			case 32u:
			case 34u:
				getRewardScoreIndexList_.AddEntriesFrom(ref input, _repeated_getRewardScoreIndexList_codec);
				break;
			}
		}
	}
}
