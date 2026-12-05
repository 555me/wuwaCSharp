using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DropCatchLevelInfo : IMessage<DropCatchLevelInfo>, IMessage, IEquatable<DropCatchLevelInfo>, IDeepCloneable<DropCatchLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<DropCatchLevelInfo> _parser = new MessageParser<DropCatchLevelInfo>((Func<DropCatchLevelInfo>)(() => new DropCatchLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int DropCatchIdFieldNumber = 1;

	private int dropCatchId_;

	public const int RewardStatesFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_rewardStates_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> rewardStates_ = new RepeatedField<int>();

	public const int UnlockTimeFieldNumber = 3;

	private long unlockTime_;

	public const int ScoreFieldNumber = 4;

	private int score_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DropCatchLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DropCatchId
	{
		get
		{
			return dropCatchId_;
		}
		set
		{
			dropCatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardStates => rewardStates_;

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
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	public static DropCatchLevelInfo Create()
	{
		return new DropCatchLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DropCatchLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DropCatchLevelInfo(DropCatchLevelInfo other)
		: this()
	{
		dropCatchId_ = other.dropCatchId_;
		rewardStates_ = other.rewardStates_.Clone();
		unlockTime_ = other.unlockTime_;
		score_ = other.score_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DropCatchLevelInfo Clone()
	{
		return new DropCatchLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DropCatchLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DropCatchLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DropCatchId != other.DropCatchId)
		{
			return false;
		}
		if (!rewardStates_.Equals(other.rewardStates_))
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (Score != other.Score)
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
		if (DropCatchId != 0)
		{
			num ^= DropCatchId.GetHashCode();
		}
		num ^= ((object)rewardStates_).GetHashCode();
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (DropCatchId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DropCatchId);
		}
		rewardStates_.WriteTo(ref output, _repeated_rewardStates_codec);
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(UnlockTime);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Score);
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
		if (DropCatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropCatchId);
		}
		num += rewardStates_.CalculateSize(_repeated_rewardStates_codec);
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DropCatchLevelInfo other)
	{
		if (other != null)
		{
			if (other.DropCatchId != 0)
			{
				DropCatchId = other.DropCatchId;
			}
			rewardStates_.Add((IEnumerable<int>)other.rewardStates_);
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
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
				DropCatchId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				rewardStates_.AddEntriesFrom(ref input, _repeated_rewardStates_codec);
				break;
			case 24u:
				UnlockTime = input.ReadInt64();
				break;
			case 32u:
				Score = input.ReadInt32();
				break;
			}
		}
	}
}
