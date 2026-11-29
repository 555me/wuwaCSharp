using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightResultBase : IMessage<MotorFightResultBase>, IMessage, IEquatable<MotorFightResultBase>, IDeepCloneable<MotorFightResultBase>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int PassedWaveNumFieldNumber = 3;

	private int passedWaveNum_;

	public const int RoleIdFieldNumber = 4;

	private int roleId_;

	public const int ItemsFieldNumber = 5;

	private static readonly FieldCodec<MotorFightCollectItemInfo> _repeated_items_codec = FieldCodec.ForMessage<MotorFightCollectItemInfo>(42u, MotorFightCollectItemInfo.Parser);

	private readonly RepeatedField<MotorFightCollectItemInfo> items_ = new RepeatedField<MotorFightCollectItemInfo>();

	public const int SelectedBuffGateCountFieldNumber = 9;

	private int selectedBuffGateCount_;

	public const int TotalScoreFieldNumber = 6;

	private int totalScore_;

	public const int ScoreDetailFieldNumber = 7;

	private MotorFightScoreDetailPb scoreDetail_;

	public const int KillMonsterCountFieldNumber = 8;

	private int killMonsterCount_;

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
	public int PassedWaveNum
	{
		get
		{
			return passedWaveNum_;
		}
		set
		{
			passedWaveNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorFightCollectItemInfo> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SelectedBuffGateCount
	{
		get
		{
			return selectedBuffGateCount_;
		}
		set
		{
			selectedBuffGateCount_ = value;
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
	public MotorFightScoreDetailPb ScoreDetail
	{
		get
		{
			return scoreDetail_;
		}
		set
		{
			scoreDetail_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KillMonsterCount
	{
		get
		{
			return killMonsterCount_;
		}
		set
		{
			killMonsterCount_ = value;
		}
	}

	public static MotorFightResultBase Create()
	{
		return new MotorFightResultBase();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightResultBase()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightResultBase(MotorFightResultBase other)
		: this()
	{
		levelId_ = other.levelId_;
		passedWaveNum_ = other.passedWaveNum_;
		roleId_ = other.roleId_;
		items_ = other.items_.Clone();
		selectedBuffGateCount_ = other.selectedBuffGateCount_;
		totalScore_ = other.totalScore_;
		scoreDetail_ = ((other.scoreDetail_ != null) ? other.scoreDetail_.Clone() : null);
		killMonsterCount_ = other.killMonsterCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightResultBase Clone()
	{
		return new MotorFightResultBase(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightResultBase);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightResultBase other)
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
		if (PassedWaveNum != other.PassedWaveNum)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (SelectedBuffGateCount != other.SelectedBuffGateCount)
		{
			return false;
		}
		if (TotalScore != other.TotalScore)
		{
			return false;
		}
		if (!object.Equals(ScoreDetail, other.ScoreDetail))
		{
			return false;
		}
		if (KillMonsterCount != other.KillMonsterCount)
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
		if (PassedWaveNum != 0)
		{
			num ^= PassedWaveNum.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		num ^= ((object)items_).GetHashCode();
		if (SelectedBuffGateCount != 0)
		{
			num ^= SelectedBuffGateCount.GetHashCode();
		}
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
		}
		if (scoreDetail_ != null)
		{
			num ^= ScoreDetail.GetHashCode();
		}
		if (KillMonsterCount != 0)
		{
			num ^= KillMonsterCount.GetHashCode();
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
		if (PassedWaveNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PassedWaveNum);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleId);
		}
		items_.WriteTo(ref output, _repeated_items_codec);
		if (TotalScore != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(TotalScore);
		}
		if (scoreDetail_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)ScoreDetail);
		}
		if (KillMonsterCount != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(KillMonsterCount);
		}
		if (SelectedBuffGateCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(SelectedBuffGateCount);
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
		if (PassedWaveNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassedWaveNum);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		num += items_.CalculateSize(_repeated_items_codec);
		if (SelectedBuffGateCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedBuffGateCount);
		}
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		if (scoreDetail_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ScoreDetail);
		}
		if (KillMonsterCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillMonsterCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightResultBase other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LevelId != 0)
		{
			LevelId = other.LevelId;
		}
		if (other.PassedWaveNum != 0)
		{
			PassedWaveNum = other.PassedWaveNum;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		items_.Add((IEnumerable<MotorFightCollectItemInfo>)other.items_);
		if (other.SelectedBuffGateCount != 0)
		{
			SelectedBuffGateCount = other.SelectedBuffGateCount;
		}
		if (other.TotalScore != 0)
		{
			TotalScore = other.TotalScore;
		}
		if (other.scoreDetail_ != null)
		{
			if (scoreDetail_ == null)
			{
				ScoreDetail = new MotorFightScoreDetailPb();
			}
			ScoreDetail.MergeFrom(other.ScoreDetail);
		}
		if (other.KillMonsterCount != 0)
		{
			KillMonsterCount = other.KillMonsterCount;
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
			case 24u:
				PassedWaveNum = input.ReadInt32();
				break;
			case 32u:
				RoleId = input.ReadInt32();
				break;
			case 42u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 48u:
				TotalScore = input.ReadInt32();
				break;
			case 58u:
				if (scoreDetail_ == null)
				{
					ScoreDetail = new MotorFightScoreDetailPb();
				}
				input.ReadMessage((IMessage)(object)ScoreDetail);
				break;
			case 64u:
				KillMonsterCount = input.ReadInt32();
				break;
			case 72u:
				SelectedBuffGateCount = input.ReadInt32();
				break;
			}
		}
	}
}
