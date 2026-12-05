using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewTowerResultNotify)]
public sealed class NewTowerResultNotify : IMessage<NewTowerResultNotify>, IMessage, IEquatable<NewTowerResultNotify>, IDeepCloneable<NewTowerResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 11;

	private int levelId_;

	public const int ScoreFieldNumber = 12;

	private int score_;

	public const int TotalScoreFieldNumber = 13;

	private int totalScore_;

	public const int TeamChallengeInfoFieldNumber = 2;

	private TeamChallengeInfo teamChallengeInfo_;

	public const int MonsterInfoPreviewsFieldNumber = 6;

	private static readonly FieldCodec<MonsterInfoPreview> _repeated_monsterInfoPreviews_codec = FieldCodec.ForMessage<MonsterInfoPreview>(50u, MonsterInfoPreview.Parser);

	private readonly RepeatedField<MonsterInfoPreview> monsterInfoPreviews_ = new RepeatedField<MonsterInfoPreview>();

	public const int BeforeLevelScoreFieldNumber = 3;

	private int beforeLevelScore_;

	public const int AfterLevelScoreFieldNumber = 10;

	private int afterLevelScore_;

	public const int BeforeTeamScoreFieldNumber = 4;

	private int beforeTeamScore_;

	public const int AfterTeamScoreFieldNumber = 5;

	private int afterTeamScore_;

	public const int CompletedSeasonTaskIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_completedSeasonTaskIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> completedSeasonTaskIds_ = new RepeatedField<int>();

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
	public int TotalScore
	{
		get
		{
			return totalScore_;
		}
		set
		{
			totalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamChallengeInfo TeamChallengeInfo
	{
		get
		{
			return teamChallengeInfo_;
		}
		set
		{
			teamChallengeInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MonsterInfoPreview> MonsterInfoPreviews => monsterInfoPreviews_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BeforeLevelScore
	{
		get
		{
			return beforeLevelScore_;
		}
		set
		{
			beforeLevelScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AfterLevelScore
	{
		get
		{
			return afterLevelScore_;
		}
		set
		{
			afterLevelScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BeforeTeamScore
	{
		get
		{
			return beforeTeamScore_;
		}
		set
		{
			beforeTeamScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AfterTeamScore
	{
		get
		{
			return afterTeamScore_;
		}
		set
		{
			afterTeamScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CompletedSeasonTaskIds => completedSeasonTaskIds_;

	public static NewTowerResultNotify Create()
	{
		return new NewTowerResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerResultNotify(NewTowerResultNotify other)
		: this()
	{
		levelId_ = other.levelId_;
		score_ = other.score_;
		totalScore_ = other.totalScore_;
		teamChallengeInfo_ = ((other.teamChallengeInfo_ != null) ? other.teamChallengeInfo_.Clone() : null);
		monsterInfoPreviews_ = other.monsterInfoPreviews_.Clone();
		beforeLevelScore_ = other.beforeLevelScore_;
		afterLevelScore_ = other.afterLevelScore_;
		beforeTeamScore_ = other.beforeTeamScore_;
		afterTeamScore_ = other.afterTeamScore_;
		completedSeasonTaskIds_ = other.completedSeasonTaskIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerResultNotify Clone()
	{
		return new NewTowerResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerResultNotify other)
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
		if (TotalScore != other.TotalScore)
		{
			return false;
		}
		if (!object.Equals(TeamChallengeInfo, other.TeamChallengeInfo))
		{
			return false;
		}
		if (!monsterInfoPreviews_.Equals(other.monsterInfoPreviews_))
		{
			return false;
		}
		if (BeforeLevelScore != other.BeforeLevelScore)
		{
			return false;
		}
		if (AfterLevelScore != other.AfterLevelScore)
		{
			return false;
		}
		if (BeforeTeamScore != other.BeforeTeamScore)
		{
			return false;
		}
		if (AfterTeamScore != other.AfterTeamScore)
		{
			return false;
		}
		if (!completedSeasonTaskIds_.Equals(other.completedSeasonTaskIds_))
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
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
		}
		if (teamChallengeInfo_ != null)
		{
			num ^= TeamChallengeInfo.GetHashCode();
		}
		num ^= ((object)monsterInfoPreviews_).GetHashCode();
		if (BeforeLevelScore != 0)
		{
			num ^= BeforeLevelScore.GetHashCode();
		}
		if (AfterLevelScore != 0)
		{
			num ^= AfterLevelScore.GetHashCode();
		}
		if (BeforeTeamScore != 0)
		{
			num ^= BeforeTeamScore.GetHashCode();
		}
		if (AfterTeamScore != 0)
		{
			num ^= AfterTeamScore.GetHashCode();
		}
		num ^= ((object)completedSeasonTaskIds_).GetHashCode();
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
		if (teamChallengeInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TeamChallengeInfo);
		}
		if (BeforeLevelScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BeforeLevelScore);
		}
		if (BeforeTeamScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BeforeTeamScore);
		}
		if (AfterTeamScore != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(AfterTeamScore);
		}
		monsterInfoPreviews_.WriteTo(ref output, _repeated_monsterInfoPreviews_codec);
		completedSeasonTaskIds_.WriteTo(ref output, _repeated_completedSeasonTaskIds_codec);
		if (AfterLevelScore != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(AfterLevelScore);
		}
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(LevelId);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Score);
		}
		if (TotalScore != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TotalScore);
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
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		if (teamChallengeInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TeamChallengeInfo);
		}
		num += monsterInfoPreviews_.CalculateSize(_repeated_monsterInfoPreviews_codec);
		if (BeforeLevelScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeforeLevelScore);
		}
		if (AfterLevelScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterLevelScore);
		}
		if (BeforeTeamScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeforeTeamScore);
		}
		if (AfterTeamScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterTeamScore);
		}
		num += completedSeasonTaskIds_.CalculateSize(_repeated_completedSeasonTaskIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerResultNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LevelId != 0)
		{
			LevelId = other.LevelId;
		}
		if (other.Score != 0)
		{
			Score = other.Score;
		}
		if (other.TotalScore != 0)
		{
			TotalScore = other.TotalScore;
		}
		if (other.teamChallengeInfo_ != null)
		{
			if (teamChallengeInfo_ == null)
			{
				TeamChallengeInfo = new TeamChallengeInfo();
			}
			TeamChallengeInfo.MergeFrom(other.TeamChallengeInfo);
		}
		monsterInfoPreviews_.Add((IEnumerable<MonsterInfoPreview>)other.monsterInfoPreviews_);
		if (other.BeforeLevelScore != 0)
		{
			BeforeLevelScore = other.BeforeLevelScore;
		}
		if (other.AfterLevelScore != 0)
		{
			AfterLevelScore = other.AfterLevelScore;
		}
		if (other.BeforeTeamScore != 0)
		{
			BeforeTeamScore = other.BeforeTeamScore;
		}
		if (other.AfterTeamScore != 0)
		{
			AfterTeamScore = other.AfterTeamScore;
		}
		completedSeasonTaskIds_.Add((IEnumerable<int>)other.completedSeasonTaskIds_);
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
			case 18u:
				if (teamChallengeInfo_ == null)
				{
					TeamChallengeInfo = new TeamChallengeInfo();
				}
				input.ReadMessage((IMessage)(object)TeamChallengeInfo);
				break;
			case 24u:
				BeforeLevelScore = input.ReadInt32();
				break;
			case 32u:
				BeforeTeamScore = input.ReadInt32();
				break;
			case 40u:
				AfterTeamScore = input.ReadInt32();
				break;
			case 50u:
				monsterInfoPreviews_.AddEntriesFrom(ref input, _repeated_monsterInfoPreviews_codec);
				break;
			case 72u:
			case 74u:
				completedSeasonTaskIds_.AddEntriesFrom(ref input, _repeated_completedSeasonTaskIds_codec);
				break;
			case 80u:
				AfterLevelScore = input.ReadInt32();
				break;
			case 88u:
				LevelId = input.ReadInt32();
				break;
			case 96u:
				Score = input.ReadInt32();
				break;
			case 104u:
				TotalScore = input.ReadInt32();
				break;
			}
		}
	}
}
