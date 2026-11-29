using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BossRushLevelData : IMessage<BossRushLevelData>, IMessage, IEquatable<BossRushLevelData>, IDeepCloneable<BossRushLevelData>, IBufferMessage
{
	private static readonly MessageParser<BossRushLevelData> _parser = new MessageParser<BossRushLevelData>((Func<BossRushLevelData>)(() => new BossRushLevelData()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int StartTimeFieldNumber = 2;

	private int startTime_;

	public const int IsOpenFieldNumber = 3;

	private bool isOpen_;

	public const int ScoreFieldNumber = 4;

	private int score_;

	public const int CharacterSelectionRecordFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_characterSelectionRecord_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> characterSelectionRecord_ = new RepeatedField<int>();

	public const int BuffSelectionRecordFieldNumber = 6;

	private static readonly FieldCodec<BuffSelection> _repeated_buffSelectionRecord_codec = FieldCodec.ForMessage<BuffSelection>(50u, BuffSelection.Parser);

	private readonly RepeatedField<BuffSelection> buffSelectionRecord_ = new RepeatedField<BuffSelection>();

	public const int LevelRewardClaimStatusFieldNumber = 7;

	private BossRushRewardClaimStatus levelRewardClaimStatus_;

	public const int ScoreBuffFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_scoreBuff_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> scoreBuff_ = new RepeatedField<int>();

	public const int LevelScoreRewardStatusFieldNumber = 9;

	private static readonly FieldCodec<BossRushRewardClaimStatus> _repeated_levelScoreRewardStatus_codec = FieldCodec.ForEnum<BossRushRewardClaimStatus>(74u, (Func<BossRushRewardClaimStatus, int>)((BossRushRewardClaimStatus x) => (int)x), (Func<int, BossRushRewardClaimStatus>)((int x) => (BossRushRewardClaimStatus)x));

	private readonly RepeatedField<BossRushRewardClaimStatus> levelScoreRewardStatus_ = new RepeatedField<BossRushRewardClaimStatus>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BossRushLevelData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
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
	public bool IsOpen
	{
		get
		{
			return isOpen_;
		}
		set
		{
			isOpen_ = value;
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
	public RepeatedField<int> CharacterSelectionRecord => characterSelectionRecord_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BuffSelection> BuffSelectionRecord => buffSelectionRecord_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushRewardClaimStatus LevelRewardClaimStatus
	{
		get
		{
			return levelRewardClaimStatus_;
		}
		set
		{
			levelRewardClaimStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreBuff => scoreBuff_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BossRushRewardClaimStatus> LevelScoreRewardStatus => levelScoreRewardStatus_;

	public static BossRushLevelData Create()
	{
		return new BossRushLevelData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushLevelData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushLevelData(BossRushLevelData other)
		: this()
	{
		instId_ = other.instId_;
		startTime_ = other.startTime_;
		isOpen_ = other.isOpen_;
		score_ = other.score_;
		characterSelectionRecord_ = other.characterSelectionRecord_.Clone();
		buffSelectionRecord_ = other.buffSelectionRecord_.Clone();
		levelRewardClaimStatus_ = other.levelRewardClaimStatus_;
		scoreBuff_ = other.scoreBuff_.Clone();
		levelScoreRewardStatus_ = other.levelScoreRewardStatus_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushLevelData Clone()
	{
		return new BossRushLevelData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossRushLevelData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossRushLevelData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (IsOpen != other.IsOpen)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (!characterSelectionRecord_.Equals(other.characterSelectionRecord_))
		{
			return false;
		}
		if (!buffSelectionRecord_.Equals(other.buffSelectionRecord_))
		{
			return false;
		}
		if (LevelRewardClaimStatus != other.LevelRewardClaimStatus)
		{
			return false;
		}
		if (!scoreBuff_.Equals(other.scoreBuff_))
		{
			return false;
		}
		if (!levelScoreRewardStatus_.Equals(other.levelScoreRewardStatus_))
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (StartTime != 0)
		{
			num ^= StartTime.GetHashCode();
		}
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= ((object)characterSelectionRecord_).GetHashCode();
		num ^= ((object)buffSelectionRecord_).GetHashCode();
		if (LevelRewardClaimStatus != BossRushRewardClaimStatus.Incomplete)
		{
			num ^= LevelRewardClaimStatus.GetHashCode();
		}
		num ^= ((object)scoreBuff_).GetHashCode();
		num ^= ((object)levelScoreRewardStatus_).GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		if (StartTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StartTime);
		}
		if (IsOpen)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsOpen);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Score);
		}
		characterSelectionRecord_.WriteTo(ref output, _repeated_characterSelectionRecord_codec);
		buffSelectionRecord_.WriteTo(ref output, _repeated_buffSelectionRecord_codec);
		if (LevelRewardClaimStatus != BossRushRewardClaimStatus.Incomplete)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)LevelRewardClaimStatus);
		}
		scoreBuff_.WriteTo(ref output, _repeated_scoreBuff_codec);
		levelScoreRewardStatus_.WriteTo(ref output, _repeated_levelScoreRewardStatus_codec);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (StartTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartTime);
		}
		if (IsOpen)
		{
			num += 2;
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += characterSelectionRecord_.CalculateSize(_repeated_characterSelectionRecord_codec);
		num += buffSelectionRecord_.CalculateSize(_repeated_buffSelectionRecord_codec);
		if (LevelRewardClaimStatus != BossRushRewardClaimStatus.Incomplete)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LevelRewardClaimStatus);
		}
		num += scoreBuff_.CalculateSize(_repeated_scoreBuff_codec);
		num += levelScoreRewardStatus_.CalculateSize(_repeated_levelScoreRewardStatus_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossRushLevelData other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.StartTime != 0)
			{
				StartTime = other.StartTime;
			}
			if (other.IsOpen)
			{
				IsOpen = other.IsOpen;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			characterSelectionRecord_.Add((IEnumerable<int>)other.characterSelectionRecord_);
			buffSelectionRecord_.Add((IEnumerable<BuffSelection>)other.buffSelectionRecord_);
			if (other.LevelRewardClaimStatus != BossRushRewardClaimStatus.Incomplete)
			{
				LevelRewardClaimStatus = other.LevelRewardClaimStatus;
			}
			scoreBuff_.Add((IEnumerable<int>)other.scoreBuff_);
			levelScoreRewardStatus_.Add((IEnumerable<BossRushRewardClaimStatus>)other.levelScoreRewardStatus_);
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
				InstId = input.ReadInt32();
				break;
			case 16u:
				StartTime = input.ReadInt32();
				break;
			case 24u:
				IsOpen = input.ReadBool();
				break;
			case 32u:
				Score = input.ReadInt32();
				break;
			case 40u:
			case 42u:
				characterSelectionRecord_.AddEntriesFrom(ref input, _repeated_characterSelectionRecord_codec);
				break;
			case 50u:
				buffSelectionRecord_.AddEntriesFrom(ref input, _repeated_buffSelectionRecord_codec);
				break;
			case 56u:
				LevelRewardClaimStatus = (BossRushRewardClaimStatus)input.ReadEnum();
				break;
			case 64u:
			case 66u:
				scoreBuff_.AddEntriesFrom(ref input, _repeated_scoreBuff_codec);
				break;
			case 72u:
			case 74u:
				levelScoreRewardStatus_.AddEntriesFrom(ref input, _repeated_levelScoreRewardStatus_codec);
				break;
			}
		}
	}
}
