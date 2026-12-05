using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightRoundInfoNotify)]
public sealed class MotorFightRoundInfoNotify : IMessage<MotorFightRoundInfoNotify>, IMessage, IEquatable<MotorFightRoundInfoNotify>, IDeepCloneable<MotorFightRoundInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PassSubLevelIndexFieldNumber = 12;

	private int passSubLevelIndex_;

	public const int PlayerHpFieldNumber = 6;

	private int playerHp_;

	public const int BuffsFieldNumber = 1;

	private static readonly FieldCodec<MotorFightRoundBuffPb> _repeated_buffs_codec = FieldCodec.ForMessage<MotorFightRoundBuffPb>(10u, MotorFightRoundBuffPb.Parser);

	private readonly RepeatedField<MotorFightRoundBuffPb> buffs_ = new RepeatedField<MotorFightRoundBuffPb>();

	public const int CollectionsFieldNumber = 4;

	private static readonly FieldCodec<MotorFightRoundCollectionPb> _repeated_collections_codec = FieldCodec.ForMessage<MotorFightRoundCollectionPb>(34u, MotorFightRoundCollectionPb.Parser);

	private readonly RepeatedField<MotorFightRoundCollectionPb> collections_ = new RepeatedField<MotorFightRoundCollectionPb>();

	public const int EnemyBuffsFieldNumber = 14;

	private static readonly FieldCodec<MotorFightRoundBuffPb> _repeated_enemyBuffs_codec = FieldCodec.ForMessage<MotorFightRoundBuffPb>(114u, MotorFightRoundBuffPb.Parser);

	private readonly RepeatedField<MotorFightRoundBuffPb> enemyBuffs_ = new RepeatedField<MotorFightRoundBuffPb>();

	public const int RefreshCollectionTimesFieldNumber = 10;

	private int refreshCollectionTimes_;

	public const int BossIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_bossIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> bossIds_ = new RepeatedField<int>();

	public const int GameTimeFieldNumber = 11;

	private int gameTime_;

	public const int ScoreFieldNumber = 9;

	private int score_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassSubLevelIndex
	{
		get
		{
			return passSubLevelIndex_;
		}
		set
		{
			passSubLevelIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerHp
	{
		get
		{
			return playerHp_;
		}
		set
		{
			playerHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightRoundBuffPb> Buffs => buffs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightRoundCollectionPb> Collections => collections_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightRoundBuffPb> EnemyBuffs => enemyBuffs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCollectionTimes
	{
		get
		{
			return refreshCollectionTimes_;
		}
		set
		{
			refreshCollectionTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BossIds => bossIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GameTime
	{
		get
		{
			return gameTime_;
		}
		set
		{
			gameTime_ = value;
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

	public static MotorFightRoundInfoNotify Create()
	{
		return new MotorFightRoundInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRoundInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRoundInfoNotify(MotorFightRoundInfoNotify other)
		: this()
	{
		passSubLevelIndex_ = other.passSubLevelIndex_;
		playerHp_ = other.playerHp_;
		buffs_ = other.buffs_.Clone();
		collections_ = other.collections_.Clone();
		enemyBuffs_ = other.enemyBuffs_.Clone();
		refreshCollectionTimes_ = other.refreshCollectionTimes_;
		bossIds_ = other.bossIds_.Clone();
		gameTime_ = other.gameTime_;
		score_ = other.score_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRoundInfoNotify Clone()
	{
		return new MotorFightRoundInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightRoundInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightRoundInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PassSubLevelIndex != other.PassSubLevelIndex)
		{
			return false;
		}
		if (PlayerHp != other.PlayerHp)
		{
			return false;
		}
		if (!buffs_.Equals(other.buffs_))
		{
			return false;
		}
		if (!collections_.Equals(other.collections_))
		{
			return false;
		}
		if (!enemyBuffs_.Equals(other.enemyBuffs_))
		{
			return false;
		}
		if (RefreshCollectionTimes != other.RefreshCollectionTimes)
		{
			return false;
		}
		if (!bossIds_.Equals(other.bossIds_))
		{
			return false;
		}
		if (GameTime != other.GameTime)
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
		if (PassSubLevelIndex != 0)
		{
			num ^= PassSubLevelIndex.GetHashCode();
		}
		if (PlayerHp != 0)
		{
			num ^= PlayerHp.GetHashCode();
		}
		num ^= ((object)buffs_).GetHashCode();
		num ^= ((object)collections_).GetHashCode();
		num ^= ((object)enemyBuffs_).GetHashCode();
		if (RefreshCollectionTimes != 0)
		{
			num ^= RefreshCollectionTimes.GetHashCode();
		}
		num ^= ((object)bossIds_).GetHashCode();
		if (GameTime != 0)
		{
			num ^= GameTime.GetHashCode();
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
		buffs_.WriteTo(ref output, _repeated_buffs_codec);
		bossIds_.WriteTo(ref output, _repeated_bossIds_codec);
		collections_.WriteTo(ref output, _repeated_collections_codec);
		if (PlayerHp != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(PlayerHp);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Score);
		}
		if (RefreshCollectionTimes != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(RefreshCollectionTimes);
		}
		if (GameTime != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(GameTime);
		}
		if (PassSubLevelIndex != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(PassSubLevelIndex);
		}
		enemyBuffs_.WriteTo(ref output, _repeated_enemyBuffs_codec);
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
		if (PassSubLevelIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassSubLevelIndex);
		}
		if (PlayerHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerHp);
		}
		num += buffs_.CalculateSize(_repeated_buffs_codec);
		num += collections_.CalculateSize(_repeated_collections_codec);
		num += enemyBuffs_.CalculateSize(_repeated_enemyBuffs_codec);
		if (RefreshCollectionTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCollectionTimes);
		}
		num += bossIds_.CalculateSize(_repeated_bossIds_codec);
		if (GameTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameTime);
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
	public void MergeFrom(MotorFightRoundInfoNotify other)
	{
		if (other != null)
		{
			if (other.PassSubLevelIndex != 0)
			{
				PassSubLevelIndex = other.PassSubLevelIndex;
			}
			if (other.PlayerHp != 0)
			{
				PlayerHp = other.PlayerHp;
			}
			buffs_.Add((IEnumerable<MotorFightRoundBuffPb>)other.buffs_);
			collections_.Add((IEnumerable<MotorFightRoundCollectionPb>)other.collections_);
			enemyBuffs_.Add((IEnumerable<MotorFightRoundBuffPb>)other.enemyBuffs_);
			if (other.RefreshCollectionTimes != 0)
			{
				RefreshCollectionTimes = other.RefreshCollectionTimes;
			}
			bossIds_.Add((IEnumerable<int>)other.bossIds_);
			if (other.GameTime != 0)
			{
				GameTime = other.GameTime;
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
			case 10u:
				buffs_.AddEntriesFrom(ref input, _repeated_buffs_codec);
				break;
			case 24u:
			case 26u:
				bossIds_.AddEntriesFrom(ref input, _repeated_bossIds_codec);
				break;
			case 34u:
				collections_.AddEntriesFrom(ref input, _repeated_collections_codec);
				break;
			case 48u:
				PlayerHp = input.ReadInt32();
				break;
			case 72u:
				Score = input.ReadInt32();
				break;
			case 80u:
				RefreshCollectionTimes = input.ReadInt32();
				break;
			case 88u:
				GameTime = input.ReadInt32();
				break;
			case 96u:
				PassSubLevelIndex = input.ReadInt32();
				break;
			case 114u:
				enemyBuffs_.AddEntriesFrom(ref input, _repeated_enemyBuffs_codec);
				break;
			}
		}
	}
}
