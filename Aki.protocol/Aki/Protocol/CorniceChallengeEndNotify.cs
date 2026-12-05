using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CorniceChallengeEndNotify)]
public sealed class CorniceChallengeEndNotify : IMessage<CorniceChallengeEndNotify>, IMessage, IEquatable<CorniceChallengeEndNotify>, IDeepCloneable<CorniceChallengeEndNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelPlayIdFieldNumber = 15;

	private int levelPlayId_;

	public const int ScoreFieldNumber = 12;

	private int score_;

	public const int RemainingTimeFieldNumber = 8;

	private int remainingTime_;

	public const int NewScoreRecordFieldNumber = 2;

	private bool newScoreRecord_;

	public const int NewRemainingTimeRecordFieldNumber = 13;

	private bool newRemainingTimeRecord_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelPlayId
	{
		get
		{
			return levelPlayId_;
		}
		set
		{
			levelPlayId_ = value;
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
	public bool NewScoreRecord
	{
		get
		{
			return newScoreRecord_;
		}
		set
		{
			newScoreRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NewRemainingTimeRecord
	{
		get
		{
			return newRemainingTimeRecord_;
		}
		set
		{
			newRemainingTimeRecord_ = value;
		}
	}

	public static CorniceChallengeEndNotify Create()
	{
		return new CorniceChallengeEndNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceChallengeEndNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceChallengeEndNotify(CorniceChallengeEndNotify other)
		: this()
	{
		levelPlayId_ = other.levelPlayId_;
		score_ = other.score_;
		remainingTime_ = other.remainingTime_;
		newScoreRecord_ = other.newScoreRecord_;
		newRemainingTimeRecord_ = other.newRemainingTimeRecord_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceChallengeEndNotify Clone()
	{
		return new CorniceChallengeEndNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CorniceChallengeEndNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CorniceChallengeEndNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelPlayId != other.LevelPlayId)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (RemainingTime != other.RemainingTime)
		{
			return false;
		}
		if (NewScoreRecord != other.NewScoreRecord)
		{
			return false;
		}
		if (NewRemainingTimeRecord != other.NewRemainingTimeRecord)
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
		if (LevelPlayId != 0)
		{
			num ^= LevelPlayId.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (RemainingTime != 0)
		{
			num ^= RemainingTime.GetHashCode();
		}
		if (NewScoreRecord)
		{
			num ^= NewScoreRecord.GetHashCode();
		}
		if (NewRemainingTimeRecord)
		{
			num ^= NewRemainingTimeRecord.GetHashCode();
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
		if (NewScoreRecord)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(NewScoreRecord);
		}
		if (RemainingTime != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RemainingTime);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Score);
		}
		if (NewRemainingTimeRecord)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(NewRemainingTimeRecord);
		}
		if (LevelPlayId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(LevelPlayId);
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
		if (LevelPlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelPlayId);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (RemainingTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainingTime);
		}
		if (NewScoreRecord)
		{
			num += 2;
		}
		if (NewRemainingTimeRecord)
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
	public void MergeFrom(CorniceChallengeEndNotify other)
	{
		if (other != null)
		{
			if (other.LevelPlayId != 0)
			{
				LevelPlayId = other.LevelPlayId;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.RemainingTime != 0)
			{
				RemainingTime = other.RemainingTime;
			}
			if (other.NewScoreRecord)
			{
				NewScoreRecord = other.NewScoreRecord;
			}
			if (other.NewRemainingTimeRecord)
			{
				NewRemainingTimeRecord = other.NewRemainingTimeRecord;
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
			case 16u:
				NewScoreRecord = input.ReadBool();
				break;
			case 64u:
				RemainingTime = input.ReadInt32();
				break;
			case 96u:
				Score = input.ReadInt32();
				break;
			case 104u:
				NewRemainingTimeRecord = input.ReadBool();
				break;
			case 120u:
				LevelPlayId = input.ReadInt32();
				break;
			}
		}
	}
}
