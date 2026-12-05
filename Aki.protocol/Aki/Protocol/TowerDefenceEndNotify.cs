using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerDefenceEndNotify)]
public sealed class TowerDefenceEndNotify : IMessage<TowerDefenceEndNotify>, IMessage, IEquatable<TowerDefenceEndNotify>, IDeepCloneable<TowerDefenceEndNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SuccessFieldNumber = 13;

	private bool success_;

	public const int ScoreFieldNumber = 6;

	private int score_;

	public const int MaxScoreFieldNumber = 5;

	private int maxScore_;

	public const int InstIdFieldNumber = 10;

	private int instId_;

	public const int PassTimeFieldNumber = 8;

	private int passTime_;

	public const int MinPassTimeFieldNumber = 11;

	private int minPassTime_;

	public const int BattleInfoFieldNumber = 15;

	private static readonly FieldCodec<TowerDefenceRoleScoreInfo> _repeated_battleInfo_codec = FieldCodec.ForMessage<TowerDefenceRoleScoreInfo>(122u, TowerDefenceRoleScoreInfo.Parser);

	private readonly RepeatedField<TowerDefenceRoleScoreInfo> battleInfo_ = new RepeatedField<TowerDefenceRoleScoreInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Success
	{
		get
		{
			return success_;
		}
		set
		{
			success_ = value;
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
	public int PassTime
	{
		get
		{
			return passTime_;
		}
		set
		{
			passTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinPassTime
	{
		get
		{
			return minPassTime_;
		}
		set
		{
			minPassTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerDefenceRoleScoreInfo> BattleInfo => battleInfo_;

	public static TowerDefenceEndNotify Create()
	{
		return new TowerDefenceEndNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceEndNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceEndNotify(TowerDefenceEndNotify other)
		: this()
	{
		success_ = other.success_;
		score_ = other.score_;
		maxScore_ = other.maxScore_;
		instId_ = other.instId_;
		passTime_ = other.passTime_;
		minPassTime_ = other.minPassTime_;
		battleInfo_ = other.battleInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefenceEndNotify Clone()
	{
		return new TowerDefenceEndNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDefenceEndNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDefenceEndNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Success != other.Success)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (MaxScore != other.MaxScore)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (PassTime != other.PassTime)
		{
			return false;
		}
		if (MinPassTime != other.MinPassTime)
		{
			return false;
		}
		if (!battleInfo_.Equals(other.battleInfo_))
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
		if (Success)
		{
			num ^= Success.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (MaxScore != 0)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (PassTime != 0)
		{
			num ^= PassTime.GetHashCode();
		}
		if (MinPassTime != 0)
		{
			num ^= MinPassTime.GetHashCode();
		}
		num ^= ((object)battleInfo_).GetHashCode();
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
			output.WriteRawTag((byte)40);
			output.WriteInt32(MaxScore);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Score);
		}
		if (PassTime != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PassTime);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(InstId);
		}
		if (MinPassTime != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(MinPassTime);
		}
		if (Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(Success);
		}
		battleInfo_.WriteTo(ref output, _repeated_battleInfo_codec);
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
		if (Success)
		{
			num += 2;
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (MaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxScore);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (PassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassTime);
		}
		if (MinPassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinPassTime);
		}
		num += battleInfo_.CalculateSize(_repeated_battleInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerDefenceEndNotify other)
	{
		if (other != null)
		{
			if (other.Success)
			{
				Success = other.Success;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.MaxScore != 0)
			{
				MaxScore = other.MaxScore;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.PassTime != 0)
			{
				PassTime = other.PassTime;
			}
			if (other.MinPassTime != 0)
			{
				MinPassTime = other.MinPassTime;
			}
			battleInfo_.Add((IEnumerable<TowerDefenceRoleScoreInfo>)other.battleInfo_);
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
			case 40u:
				MaxScore = input.ReadInt32();
				break;
			case 48u:
				Score = input.ReadInt32();
				break;
			case 64u:
				PassTime = input.ReadInt32();
				break;
			case 80u:
				InstId = input.ReadInt32();
				break;
			case 88u:
				MinPassTime = input.ReadInt32();
				break;
			case 104u:
				Success = input.ReadBool();
				break;
			case 122u:
				battleInfo_.AddEntriesFrom(ref input, _repeated_battleInfo_codec);
				break;
			}
		}
	}
}
