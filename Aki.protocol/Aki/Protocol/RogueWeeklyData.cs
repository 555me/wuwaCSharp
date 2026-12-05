using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueWeeklyData : IMessage<RogueWeeklyData>, IMessage, IEquatable<RogueWeeklyData>, IDeepCloneable<RogueWeeklyData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CycleIdFieldNumber = 1;

	private int cycleId_;

	public const int ScoreFieldNumber = 2;

	private int score_;

	public const int RogueWeeklyLastInfoFieldNumber = 3;

	private RogueWeeklyLastInfo rogueWeeklyLastInfo_;

	public const int RogueWeeklyAwardsFieldNumber = 4;

	private static readonly FieldCodec<RogueWeeklyAward> _repeated_rogueWeeklyAwards_codec = FieldCodec.ForMessage<RogueWeeklyAward>(34u, RogueWeeklyAward.Parser);

	private readonly RepeatedField<RogueWeeklyAward> rogueWeeklyAwards_ = new RepeatedField<RogueWeeklyAward>();

	public const int MaxScoreFieldNumber = 7;

	private int maxScore_;

	public const int CurWorldLevelFieldNumber = 8;

	private int curWorldLevel_;

	public const int UseFreeCountFieldNumber = 9;

	private int useFreeCount_;

	public const int MaxFreeCountFieldNumber = 10;

	private int maxFreeCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleId
	{
		get
		{
			return cycleId_;
		}
		set
		{
			cycleId_ = value;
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
	public RogueWeeklyLastInfo RogueWeeklyLastInfo
	{
		get
		{
			return rogueWeeklyLastInfo_;
		}
		set
		{
			rogueWeeklyLastInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueWeeklyAward> RogueWeeklyAwards => rogueWeeklyAwards_;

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
	public int CurWorldLevel
	{
		get
		{
			return curWorldLevel_;
		}
		set
		{
			curWorldLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseFreeCount
	{
		get
		{
			return useFreeCount_;
		}
		set
		{
			useFreeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxFreeCount
	{
		get
		{
			return maxFreeCount_;
		}
		set
		{
			maxFreeCount_ = value;
		}
	}

	public static RogueWeeklyData Create()
	{
		return new RogueWeeklyData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyData(RogueWeeklyData other)
		: this()
	{
		cycleId_ = other.cycleId_;
		score_ = other.score_;
		rogueWeeklyLastInfo_ = ((other.rogueWeeklyLastInfo_ != null) ? other.rogueWeeklyLastInfo_.Clone() : null);
		rogueWeeklyAwards_ = other.rogueWeeklyAwards_.Clone();
		maxScore_ = other.maxScore_;
		curWorldLevel_ = other.curWorldLevel_;
		useFreeCount_ = other.useFreeCount_;
		maxFreeCount_ = other.maxFreeCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyData Clone()
	{
		return new RogueWeeklyData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CycleId != other.CycleId)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (!object.Equals(RogueWeeklyLastInfo, other.RogueWeeklyLastInfo))
		{
			return false;
		}
		if (!rogueWeeklyAwards_.Equals(other.rogueWeeklyAwards_))
		{
			return false;
		}
		if (MaxScore != other.MaxScore)
		{
			return false;
		}
		if (CurWorldLevel != other.CurWorldLevel)
		{
			return false;
		}
		if (UseFreeCount != other.UseFreeCount)
		{
			return false;
		}
		if (MaxFreeCount != other.MaxFreeCount)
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
		if (CycleId != 0)
		{
			num ^= CycleId.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (rogueWeeklyLastInfo_ != null)
		{
			num ^= RogueWeeklyLastInfo.GetHashCode();
		}
		num ^= ((object)rogueWeeklyAwards_).GetHashCode();
		if (MaxScore != 0)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (CurWorldLevel != 0)
		{
			num ^= CurWorldLevel.GetHashCode();
		}
		if (UseFreeCount != 0)
		{
			num ^= UseFreeCount.GetHashCode();
		}
		if (MaxFreeCount != 0)
		{
			num ^= MaxFreeCount.GetHashCode();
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
		if (CycleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CycleId);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Score);
		}
		if (rogueWeeklyLastInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)RogueWeeklyLastInfo);
		}
		rogueWeeklyAwards_.WriteTo(ref output, _repeated_rogueWeeklyAwards_codec);
		if (MaxScore != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(MaxScore);
		}
		if (CurWorldLevel != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CurWorldLevel);
		}
		if (UseFreeCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(UseFreeCount);
		}
		if (MaxFreeCount != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(MaxFreeCount);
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
		if (CycleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleId);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (rogueWeeklyLastInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueWeeklyLastInfo);
		}
		num += rogueWeeklyAwards_.CalculateSize(_repeated_rogueWeeklyAwards_codec);
		if (MaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxScore);
		}
		if (CurWorldLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurWorldLevel);
		}
		if (UseFreeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseFreeCount);
		}
		if (MaxFreeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFreeCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CycleId != 0)
		{
			CycleId = other.CycleId;
		}
		if (other.Score != 0)
		{
			Score = other.Score;
		}
		if (other.rogueWeeklyLastInfo_ != null)
		{
			if (rogueWeeklyLastInfo_ == null)
			{
				RogueWeeklyLastInfo = new RogueWeeklyLastInfo();
			}
			RogueWeeklyLastInfo.MergeFrom(other.RogueWeeklyLastInfo);
		}
		rogueWeeklyAwards_.Add((IEnumerable<RogueWeeklyAward>)other.rogueWeeklyAwards_);
		if (other.MaxScore != 0)
		{
			MaxScore = other.MaxScore;
		}
		if (other.CurWorldLevel != 0)
		{
			CurWorldLevel = other.CurWorldLevel;
		}
		if (other.UseFreeCount != 0)
		{
			UseFreeCount = other.UseFreeCount;
		}
		if (other.MaxFreeCount != 0)
		{
			MaxFreeCount = other.MaxFreeCount;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				CycleId = input.ReadInt32();
				break;
			case 16u:
				Score = input.ReadInt32();
				break;
			case 26u:
				if (rogueWeeklyLastInfo_ == null)
				{
					RogueWeeklyLastInfo = new RogueWeeklyLastInfo();
				}
				input.ReadMessage((IMessage)(object)RogueWeeklyLastInfo);
				break;
			case 34u:
				rogueWeeklyAwards_.AddEntriesFrom(ref input, _repeated_rogueWeeklyAwards_codec);
				break;
			case 56u:
				MaxScore = input.ReadInt32();
				break;
			case 64u:
				CurWorldLevel = input.ReadInt32();
				break;
			case 72u:
				UseFreeCount = input.ReadInt32();
				break;
			case 80u:
				MaxFreeCount = input.ReadInt32();
				break;
			}
		}
	}
}
