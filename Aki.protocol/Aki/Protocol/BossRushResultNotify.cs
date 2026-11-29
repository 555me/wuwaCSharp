using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BossRushResultNotify)]
public sealed class BossRushResultNotify : IMessage<BossRushResultNotify>, IMessage, IEquatable<BossRushResultNotify>, IDeepCloneable<BossRushResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 3;

	private int activityId_;

	public const int InstIdFieldNumber = 11;

	private int instId_;

	public const int KilMonsterScoreFieldNumber = 15;

	private int kilMonsterScore_;

	public const int TimerScoreFieldNumber = 6;

	private int timerScore_;

	public const int TechnicalScoreFieldNumber = 12;

	private int technicalScore_;

	public const int HighScoreFieldNumber = 9;

	private int highScore_;

	public const int LeftTimeFieldNumber = 2;

	private int leftTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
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
	public int KilMonsterScore
	{
		get
		{
			return kilMonsterScore_;
		}
		set
		{
			kilMonsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TimerScore
	{
		get
		{
			return timerScore_;
		}
		set
		{
			timerScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TechnicalScore
	{
		get
		{
			return technicalScore_;
		}
		set
		{
			technicalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighScore
	{
		get
		{
			return highScore_;
		}
		set
		{
			highScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LeftTime
	{
		get
		{
			return leftTime_;
		}
		set
		{
			leftTime_ = value;
		}
	}

	public static BossRushResultNotify Create()
	{
		return new BossRushResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushResultNotify(BossRushResultNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		instId_ = other.instId_;
		kilMonsterScore_ = other.kilMonsterScore_;
		timerScore_ = other.timerScore_;
		technicalScore_ = other.technicalScore_;
		highScore_ = other.highScore_;
		leftTime_ = other.leftTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushResultNotify Clone()
	{
		return new BossRushResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossRushResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossRushResultNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (KilMonsterScore != other.KilMonsterScore)
		{
			return false;
		}
		if (TimerScore != other.TimerScore)
		{
			return false;
		}
		if (TechnicalScore != other.TechnicalScore)
		{
			return false;
		}
		if (HighScore != other.HighScore)
		{
			return false;
		}
		if (LeftTime != other.LeftTime)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (KilMonsterScore != 0)
		{
			num ^= KilMonsterScore.GetHashCode();
		}
		if (TimerScore != 0)
		{
			num ^= TimerScore.GetHashCode();
		}
		if (TechnicalScore != 0)
		{
			num ^= TechnicalScore.GetHashCode();
		}
		if (HighScore != 0)
		{
			num ^= HighScore.GetHashCode();
		}
		if (LeftTime != 0)
		{
			num ^= LeftTime.GetHashCode();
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
		if (LeftTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LeftTime);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ActivityId);
		}
		if (TimerScore != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(TimerScore);
		}
		if (HighScore != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(HighScore);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(InstId);
		}
		if (TechnicalScore != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(TechnicalScore);
		}
		if (KilMonsterScore != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(KilMonsterScore);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (KilMonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KilMonsterScore);
		}
		if (TimerScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimerScore);
		}
		if (TechnicalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TechnicalScore);
		}
		if (HighScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighScore);
		}
		if (LeftTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossRushResultNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.KilMonsterScore != 0)
			{
				KilMonsterScore = other.KilMonsterScore;
			}
			if (other.TimerScore != 0)
			{
				TimerScore = other.TimerScore;
			}
			if (other.TechnicalScore != 0)
			{
				TechnicalScore = other.TechnicalScore;
			}
			if (other.HighScore != 0)
			{
				HighScore = other.HighScore;
			}
			if (other.LeftTime != 0)
			{
				LeftTime = other.LeftTime;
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
			case 16u:
				LeftTime = input.ReadInt32();
				break;
			case 24u:
				ActivityId = input.ReadInt32();
				break;
			case 48u:
				TimerScore = input.ReadInt32();
				break;
			case 72u:
				HighScore = input.ReadInt32();
				break;
			case 88u:
				InstId = input.ReadInt32();
				break;
			case 96u:
				TechnicalScore = input.ReadInt32();
				break;
			case 120u:
				KilMonsterScore = input.ReadInt32();
				break;
			}
		}
	}
}
