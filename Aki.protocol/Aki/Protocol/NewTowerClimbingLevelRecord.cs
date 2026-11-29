using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewTowerClimbingLevelRecord : IMessage<NewTowerClimbingLevelRecord>, IMessage, IEquatable<NewTowerClimbingLevelRecord>, IDeepCloneable<NewTowerClimbingLevelRecord>, IBufferMessage
{
	private static readonly MessageParser<NewTowerClimbingLevelRecord> _parser = new MessageParser<NewTowerClimbingLevelRecord>((Func<NewTowerClimbingLevelRecord>)(() => new NewTowerClimbingLevelRecord()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int WaveConfigIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_waveConfigIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> waveConfigIds_ = new RepeatedField<int>();

	public const int NextMonsterInfoPreviewFieldNumber = 3;

	private MonsterInfoPreview nextMonsterInfoPreview_;

	public const int TeamChallengeInfosFieldNumber = 4;

	private static readonly FieldCodec<TeamChallengeInfo> _repeated_teamChallengeInfos_codec = FieldCodec.ForMessage<TeamChallengeInfo>(34u, TeamChallengeInfo.Parser);

	private readonly RepeatedField<TeamChallengeInfo> teamChallengeInfos_ = new RepeatedField<TeamChallengeInfo>();

	public const int ScoreFieldNumber = 7;

	private int score_;

	public const int IsUnlockFieldNumber = 8;

	private bool isUnlock_;

	public const int RoleEnergyDictFieldNumber = 9;

	private static readonly Codec<int, int> _map_roleEnergyDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 74u);

	private readonly MapField<int, int> roleEnergyDict_ = new MapField<int, int>();

	public const int HistoryScoreFieldNumber = 10;

	private int historyScore_;

	public const int SpecialBuffRestTimesFieldNumber = 11;

	private int specialBuffRestTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewTowerClimbingLevelRecord> Parser => _parser;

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
	public RepeatedField<int> WaveConfigIds => waveConfigIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterInfoPreview NextMonsterInfoPreview
	{
		get
		{
			return nextMonsterInfoPreview_;
		}
		set
		{
			nextMonsterInfoPreview_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TeamChallengeInfo> TeamChallengeInfos => teamChallengeInfos_;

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
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RoleEnergyDict => roleEnergyDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HistoryScore
	{
		get
		{
			return historyScore_;
		}
		set
		{
			historyScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpecialBuffRestTimes
	{
		get
		{
			return specialBuffRestTimes_;
		}
		set
		{
			specialBuffRestTimes_ = value;
		}
	}

	public static NewTowerClimbingLevelRecord Create()
	{
		return new NewTowerClimbingLevelRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerClimbingLevelRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerClimbingLevelRecord(NewTowerClimbingLevelRecord other)
		: this()
	{
		levelId_ = other.levelId_;
		waveConfigIds_ = other.waveConfigIds_.Clone();
		nextMonsterInfoPreview_ = ((other.nextMonsterInfoPreview_ != null) ? other.nextMonsterInfoPreview_.Clone() : null);
		teamChallengeInfos_ = other.teamChallengeInfos_.Clone();
		score_ = other.score_;
		isUnlock_ = other.isUnlock_;
		roleEnergyDict_ = other.roleEnergyDict_.Clone();
		historyScore_ = other.historyScore_;
		specialBuffRestTimes_ = other.specialBuffRestTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewTowerClimbingLevelRecord Clone()
	{
		return new NewTowerClimbingLevelRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewTowerClimbingLevelRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewTowerClimbingLevelRecord other)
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
		if (!waveConfigIds_.Equals(other.waveConfigIds_))
		{
			return false;
		}
		if (!object.Equals(NextMonsterInfoPreview, other.NextMonsterInfoPreview))
		{
			return false;
		}
		if (!teamChallengeInfos_.Equals(other.teamChallengeInfos_))
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (!RoleEnergyDict.Equals(other.RoleEnergyDict))
		{
			return false;
		}
		if (HistoryScore != other.HistoryScore)
		{
			return false;
		}
		if (SpecialBuffRestTimes != other.SpecialBuffRestTimes)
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
		num ^= ((object)waveConfigIds_).GetHashCode();
		if (nextMonsterInfoPreview_ != null)
		{
			num ^= NextMonsterInfoPreview.GetHashCode();
		}
		num ^= ((object)teamChallengeInfos_).GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		num ^= ((object)RoleEnergyDict).GetHashCode();
		if (HistoryScore != 0)
		{
			num ^= HistoryScore.GetHashCode();
		}
		if (SpecialBuffRestTimes != 0)
		{
			num ^= SpecialBuffRestTimes.GetHashCode();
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
		waveConfigIds_.WriteTo(ref output, _repeated_waveConfigIds_codec);
		if (nextMonsterInfoPreview_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)NextMonsterInfoPreview);
		}
		teamChallengeInfos_.WriteTo(ref output, _repeated_teamChallengeInfos_codec);
		if (Score != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Score);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsUnlock);
		}
		roleEnergyDict_.WriteTo(ref output, _map_roleEnergyDict_codec);
		if (HistoryScore != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(HistoryScore);
		}
		if (SpecialBuffRestTimes != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SpecialBuffRestTimes);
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
		num += waveConfigIds_.CalculateSize(_repeated_waveConfigIds_codec);
		if (nextMonsterInfoPreview_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NextMonsterInfoPreview);
		}
		num += teamChallengeInfos_.CalculateSize(_repeated_teamChallengeInfos_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		num += roleEnergyDict_.CalculateSize(_map_roleEnergyDict_codec);
		if (HistoryScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistoryScore);
		}
		if (SpecialBuffRestTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecialBuffRestTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewTowerClimbingLevelRecord other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LevelId != 0)
		{
			LevelId = other.LevelId;
		}
		waveConfigIds_.Add((IEnumerable<int>)other.waveConfigIds_);
		if (other.nextMonsterInfoPreview_ != null)
		{
			if (nextMonsterInfoPreview_ == null)
			{
				NextMonsterInfoPreview = new MonsterInfoPreview();
			}
			NextMonsterInfoPreview.MergeFrom(other.NextMonsterInfoPreview);
		}
		teamChallengeInfos_.Add((IEnumerable<TeamChallengeInfo>)other.teamChallengeInfos_);
		if (other.Score != 0)
		{
			Score = other.Score;
		}
		if (other.IsUnlock)
		{
			IsUnlock = other.IsUnlock;
		}
		roleEnergyDict_.MergeFrom((IDictionary<int, int>)other.roleEnergyDict_);
		if (other.HistoryScore != 0)
		{
			HistoryScore = other.HistoryScore;
		}
		if (other.SpecialBuffRestTimes != 0)
		{
			SpecialBuffRestTimes = other.SpecialBuffRestTimes;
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
				LevelId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				waveConfigIds_.AddEntriesFrom(ref input, _repeated_waveConfigIds_codec);
				break;
			case 26u:
				if (nextMonsterInfoPreview_ == null)
				{
					NextMonsterInfoPreview = new MonsterInfoPreview();
				}
				input.ReadMessage((IMessage)(object)NextMonsterInfoPreview);
				break;
			case 34u:
				teamChallengeInfos_.AddEntriesFrom(ref input, _repeated_teamChallengeInfos_codec);
				break;
			case 56u:
				Score = input.ReadInt32();
				break;
			case 64u:
				IsUnlock = input.ReadBool();
				break;
			case 74u:
				roleEnergyDict_.AddEntriesFrom(ref input, _map_roleEnergyDict_codec);
				break;
			case 80u:
				HistoryScore = input.ReadInt32();
				break;
			case 88u:
				SpecialBuffRestTimes = input.ReadInt32();
				break;
			}
		}
	}
}
