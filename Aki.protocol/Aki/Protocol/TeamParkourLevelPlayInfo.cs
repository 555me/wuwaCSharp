using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TeamParkourLevelPlayInfo : IMessage<TeamParkourLevelPlayInfo>, IMessage, IEquatable<TeamParkourLevelPlayInfo>, IDeepCloneable<TeamParkourLevelPlayInfo>, IBufferMessage
{
	private static readonly MessageParser<TeamParkourLevelPlayInfo> _parser = new MessageParser<TeamParkourLevelPlayInfo>((Func<TeamParkourLevelPlayInfo>)(() => new TeamParkourLevelPlayInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int ScoreFieldNumber = 2;

	private int score_;

	public const int RankingFieldNumber = 3;

	private int ranking_;

	public const int StartTimeFieldNumber = 4;

	private int startTime_;

	public const int TimeCostFieldNumber = 5;

	private int timeCost_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TeamParkourLevelPlayInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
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
	public int Ranking
	{
		get
		{
			return ranking_;
		}
		set
		{
			ranking_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TimeCost
	{
		get
		{
			return timeCost_;
		}
		set
		{
			timeCost_ = value;
		}
	}

	public static TeamParkourLevelPlayInfo Create()
	{
		return new TeamParkourLevelPlayInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamParkourLevelPlayInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamParkourLevelPlayInfo(TeamParkourLevelPlayInfo other)
		: this()
	{
		levelId_ = other.levelId_;
		score_ = other.score_;
		ranking_ = other.ranking_;
		startTime_ = other.startTime_;
		timeCost_ = other.timeCost_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamParkourLevelPlayInfo Clone()
	{
		return new TeamParkourLevelPlayInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamParkourLevelPlayInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamParkourLevelPlayInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (Ranking != other.Ranking)
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (TimeCost != other.TimeCost)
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Ranking != 0)
		{
			num ^= Ranking.GetHashCode();
		}
		if (StartTime != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (TimeCost != 0)
		{
			num ^= TimeCost.GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Score);
		}
		if (Ranking != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Ranking);
		}
		if (StartTime != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(StartTime);
		}
		if (TimeCost != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(TimeCost);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Ranking != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ranking);
		}
		if (StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTime);
		}
		if (TimeCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeCost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamParkourLevelPlayInfo other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.Ranking != 0)
			{
				Ranking = other.Ranking;
			}
			if (other.StartTime != 0)
			{
				StartTime = other.StartTime;
			}
			if (other.TimeCost != 0)
			{
				TimeCost = other.TimeCost;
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
				LevelId = input.ReadInt32();
				break;
			case 16u:
				Score = input.ReadInt32();
				break;
			case 24u:
				Ranking = input.ReadInt32();
				break;
			case 32u:
				StartTime = input.ReadInt32();
				break;
			case 40u:
				TimeCost = input.ReadInt32();
				break;
			}
		}
	}
}
