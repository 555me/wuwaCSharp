using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaSyncSettleNotify)]
public sealed class MechaSyncSettleNotify : IMessage<MechaSyncSettleNotify>, IMessage, IEquatable<MechaSyncSettleNotify>, IDeepCloneable<MechaSyncSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 11;

	private int levelId_;

	public const int IsSuccessFieldNumber = 6;

	private bool isSuccess_;

	public const int ScoreFieldNumber = 8;

	private int score_;

	public const int CostTimeFieldNumber = 5;

	private long costTime_;

	public const int BestScoreFieldNumber = 1;

	private int bestScore_;

	public const int IsNewBestScoreFieldNumber = 4;

	private bool isNewBestScore_;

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
	public bool IsSuccess
	{
		get
		{
			return isSuccess_;
		}
		set
		{
			isSuccess_ = value;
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
	public long CostTime
	{
		get
		{
			return costTime_;
		}
		set
		{
			costTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BestScore
	{
		get
		{
			return bestScore_;
		}
		set
		{
			bestScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewBestScore
	{
		get
		{
			return isNewBestScore_;
		}
		set
		{
			isNewBestScore_ = value;
		}
	}

	public static MechaSyncSettleNotify Create()
	{
		return new MechaSyncSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncSettleNotify(MechaSyncSettleNotify other)
		: this()
	{
		levelId_ = other.levelId_;
		isSuccess_ = other.isSuccess_;
		score_ = other.score_;
		costTime_ = other.costTime_;
		bestScore_ = other.bestScore_;
		isNewBestScore_ = other.isNewBestScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncSettleNotify Clone()
	{
		return new MechaSyncSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaSyncSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaSyncSettleNotify other)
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
		if (IsSuccess != other.IsSuccess)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (CostTime != other.CostTime)
		{
			return false;
		}
		if (BestScore != other.BestScore)
		{
			return false;
		}
		if (IsNewBestScore != other.IsNewBestScore)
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
		if (IsSuccess)
		{
			num ^= IsSuccess.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (CostTime != 0L)
		{
			num ^= CostTime.GetHashCode();
		}
		if (BestScore != 0)
		{
			num ^= BestScore.GetHashCode();
		}
		if (IsNewBestScore)
		{
			num ^= IsNewBestScore.GetHashCode();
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
		if (BestScore != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BestScore);
		}
		if (IsNewBestScore)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsNewBestScore);
		}
		if (CostTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(CostTime);
		}
		if (IsSuccess)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsSuccess);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Score);
		}
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(LevelId);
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
		if (IsSuccess)
		{
			num += 2;
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (CostTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CostTime);
		}
		if (BestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestScore);
		}
		if (IsNewBestScore)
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
	public void MergeFrom(MechaSyncSettleNotify other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.IsSuccess)
			{
				IsSuccess = other.IsSuccess;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.CostTime != 0L)
			{
				CostTime = other.CostTime;
			}
			if (other.BestScore != 0)
			{
				BestScore = other.BestScore;
			}
			if (other.IsNewBestScore)
			{
				IsNewBestScore = other.IsNewBestScore;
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
				BestScore = input.ReadInt32();
				break;
			case 32u:
				IsNewBestScore = input.ReadBool();
				break;
			case 40u:
				CostTime = input.ReadInt64();
				break;
			case 48u:
				IsSuccess = input.ReadBool();
				break;
			case 64u:
				Score = input.ReadInt32();
				break;
			case 88u:
				LevelId = input.ReadInt32();
				break;
			}
		}
	}
}
