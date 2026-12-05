using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueBossLinkSettleNotify)]
public sealed class RogueBossLinkSettleNotify : IMessage<RogueBossLinkSettleNotify>, IMessage, IEquatable<RogueBossLinkSettleNotify>, IDeepCloneable<RogueBossLinkSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsSuccFieldNumber = 9;

	private bool isSucc_;

	public const int TotalScoreFieldNumber = 4;

	private int totalScore_;

	public const int TimeScoreFieldNumber = 1;

	private int timeScore_;

	public const int LifeScoreFieldNumber = 10;

	private int lifeScore_;

	public const int StepScoreFieldNumber = 11;

	private int stepScore_;

	public const int IsNewRecordFieldNumber = 5;

	private bool isNewRecord_;

	public const int HistoryTotalScoreFieldNumber = 3;

	private int historyTotalScore_;

	public const int CostTimeFieldNumber = 15;

	private int costTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSucc
	{
		get
		{
			return isSucc_;
		}
		set
		{
			isSucc_ = value;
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
	public int TimeScore
	{
		get
		{
			return timeScore_;
		}
		set
		{
			timeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LifeScore
	{
		get
		{
			return lifeScore_;
		}
		set
		{
			lifeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StepScore
	{
		get
		{
			return stepScore_;
		}
		set
		{
			stepScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewRecord
	{
		get
		{
			return isNewRecord_;
		}
		set
		{
			isNewRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HistoryTotalScore
	{
		get
		{
			return historyTotalScore_;
		}
		set
		{
			historyTotalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostTime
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

	public static RogueBossLinkSettleNotify Create()
	{
		return new RogueBossLinkSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueBossLinkSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueBossLinkSettleNotify(RogueBossLinkSettleNotify other)
		: this()
	{
		isSucc_ = other.isSucc_;
		totalScore_ = other.totalScore_;
		timeScore_ = other.timeScore_;
		lifeScore_ = other.lifeScore_;
		stepScore_ = other.stepScore_;
		isNewRecord_ = other.isNewRecord_;
		historyTotalScore_ = other.historyTotalScore_;
		costTime_ = other.costTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueBossLinkSettleNotify Clone()
	{
		return new RogueBossLinkSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueBossLinkSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueBossLinkSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsSucc != other.IsSucc)
		{
			return false;
		}
		if (TotalScore != other.TotalScore)
		{
			return false;
		}
		if (TimeScore != other.TimeScore)
		{
			return false;
		}
		if (LifeScore != other.LifeScore)
		{
			return false;
		}
		if (StepScore != other.StepScore)
		{
			return false;
		}
		if (IsNewRecord != other.IsNewRecord)
		{
			return false;
		}
		if (HistoryTotalScore != other.HistoryTotalScore)
		{
			return false;
		}
		if (CostTime != other.CostTime)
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
		if (IsSucc)
		{
			num ^= IsSucc.GetHashCode();
		}
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
		}
		if (TimeScore != 0)
		{
			num ^= TimeScore.GetHashCode();
		}
		if (LifeScore != 0)
		{
			num ^= LifeScore.GetHashCode();
		}
		if (StepScore != 0)
		{
			num ^= StepScore.GetHashCode();
		}
		if (IsNewRecord)
		{
			num ^= IsNewRecord.GetHashCode();
		}
		if (HistoryTotalScore != 0)
		{
			num ^= HistoryTotalScore.GetHashCode();
		}
		if (CostTime != 0)
		{
			num ^= CostTime.GetHashCode();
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
		if (TimeScore != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TimeScore);
		}
		if (HistoryTotalScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HistoryTotalScore);
		}
		if (TotalScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TotalScore);
		}
		if (IsNewRecord)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsNewRecord);
		}
		if (IsSucc)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsSucc);
		}
		if (LifeScore != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(LifeScore);
		}
		if (StepScore != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(StepScore);
		}
		if (CostTime != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CostTime);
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
		if (IsSucc)
		{
			num += 2;
		}
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		if (TimeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeScore);
		}
		if (LifeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LifeScore);
		}
		if (StepScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StepScore);
		}
		if (IsNewRecord)
		{
			num += 2;
		}
		if (HistoryTotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistoryTotalScore);
		}
		if (CostTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueBossLinkSettleNotify other)
	{
		if (other != null)
		{
			if (other.IsSucc)
			{
				IsSucc = other.IsSucc;
			}
			if (other.TotalScore != 0)
			{
				TotalScore = other.TotalScore;
			}
			if (other.TimeScore != 0)
			{
				TimeScore = other.TimeScore;
			}
			if (other.LifeScore != 0)
			{
				LifeScore = other.LifeScore;
			}
			if (other.StepScore != 0)
			{
				StepScore = other.StepScore;
			}
			if (other.IsNewRecord)
			{
				IsNewRecord = other.IsNewRecord;
			}
			if (other.HistoryTotalScore != 0)
			{
				HistoryTotalScore = other.HistoryTotalScore;
			}
			if (other.CostTime != 0)
			{
				CostTime = other.CostTime;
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
				TimeScore = input.ReadInt32();
				break;
			case 24u:
				HistoryTotalScore = input.ReadInt32();
				break;
			case 32u:
				TotalScore = input.ReadInt32();
				break;
			case 40u:
				IsNewRecord = input.ReadBool();
				break;
			case 72u:
				IsSucc = input.ReadBool();
				break;
			case 80u:
				LifeScore = input.ReadInt32();
				break;
			case 88u:
				StepScore = input.ReadInt32();
				break;
			case 120u:
				CostTime = input.ReadInt32();
				break;
			}
		}
	}
}
