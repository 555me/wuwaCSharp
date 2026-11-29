using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PbBattlePass : IMessage<PbBattlePass>, IMessage, IEquatable<PbBattlePass>, IDeepCloneable<PbBattlePass>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InTimeRangeFieldNumber = 1;

	private bool inTimeRange_;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int ExpFieldNumber = 4;

	private int exp_;

	public const int WeeklyTotalExpFieldNumber = 5;

	private int weeklyTotalExp_;

	public const int PayStatusFieldNumber = 6;

	private BattlePassPayStatus payStatus_;

	public const int TakenRewardsFieldNumber = 7;

	private static readonly FieldCodec<PbBattlePassReward> _repeated_takenRewards_codec = FieldCodec.ForMessage<PbBattlePassReward>(58u, PbBattlePassReward.Parser);

	private readonly RepeatedField<PbBattlePassReward> takenRewards_ = new RepeatedField<PbBattlePassReward>();

	public const int BeginTimeFieldNumber = 8;

	private long beginTime_;

	public const int EndTimeFieldNumber = 9;

	private long endTime_;

	public const int RecurringRewardsFieldNumber = 10;

	private static readonly FieldCodec<PbBattlePassRecurringReward> _repeated_recurringRewards_codec = FieldCodec.ForMessage<PbBattlePassRecurringReward>(82u, PbBattlePassRecurringReward.Parser);

	private readonly RepeatedField<PbBattlePassRecurringReward> recurringRewards_ = new RepeatedField<PbBattlePassRecurringReward>();

	public const int HadEnterFieldNumber = 11;

	private bool hadEnter_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InTimeRange
	{
		get
		{
			return inTimeRange_;
		}
		set
		{
			inTimeRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeeklyTotalExp
	{
		get
		{
			return weeklyTotalExp_;
		}
		set
		{
			weeklyTotalExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassPayStatus PayStatus
	{
		get
		{
			return payStatus_;
		}
		set
		{
			payStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PbBattlePassReward> TakenRewards => takenRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginTime
	{
		get
		{
			return beginTime_;
		}
		set
		{
			beginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PbBattlePassRecurringReward> RecurringRewards => recurringRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HadEnter
	{
		get
		{
			return hadEnter_;
		}
		set
		{
			hadEnter_ = value;
		}
	}

	public static PbBattlePass Create()
	{
		return new PbBattlePass();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbBattlePass()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbBattlePass(PbBattlePass other)
		: this()
	{
		inTimeRange_ = other.inTimeRange_;
		id_ = other.id_;
		level_ = other.level_;
		exp_ = other.exp_;
		weeklyTotalExp_ = other.weeklyTotalExp_;
		payStatus_ = other.payStatus_;
		takenRewards_ = other.takenRewards_.Clone();
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		recurringRewards_ = other.recurringRewards_.Clone();
		hadEnter_ = other.hadEnter_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbBattlePass Clone()
	{
		return new PbBattlePass(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PbBattlePass);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PbBattlePass other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InTimeRange != other.InTimeRange)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (WeeklyTotalExp != other.WeeklyTotalExp)
		{
			return false;
		}
		if (PayStatus != other.PayStatus)
		{
			return false;
		}
		if (!takenRewards_.Equals(other.takenRewards_))
		{
			return false;
		}
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (!recurringRewards_.Equals(other.recurringRewards_))
		{
			return false;
		}
		if (HadEnter != other.HadEnter)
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
		if (InTimeRange)
		{
			num ^= InTimeRange.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (WeeklyTotalExp != 0)
		{
			num ^= WeeklyTotalExp.GetHashCode();
		}
		if (PayStatus != BattlePassPayStatus.NoPaid)
		{
			num ^= PayStatus.GetHashCode();
		}
		num ^= ((object)takenRewards_).GetHashCode();
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		num ^= ((object)recurringRewards_).GetHashCode();
		if (HadEnter)
		{
			num ^= HadEnter.GetHashCode();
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
		if (InTimeRange)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(InTimeRange);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Id);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Exp);
		}
		if (WeeklyTotalExp != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(WeeklyTotalExp);
		}
		if (PayStatus != BattlePassPayStatus.NoPaid)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)PayStatus);
		}
		takenRewards_.WriteTo(ref output, _repeated_takenRewards_codec);
		if (BeginTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(EndTime);
		}
		recurringRewards_.WriteTo(ref output, _repeated_recurringRewards_codec);
		if (HadEnter)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(HadEnter);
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
		if (InTimeRange)
		{
			num += 2;
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (WeeklyTotalExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeeklyTotalExp);
		}
		if (PayStatus != BattlePassPayStatus.NoPaid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PayStatus);
		}
		num += takenRewards_.CalculateSize(_repeated_takenRewards_codec);
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		num += recurringRewards_.CalculateSize(_repeated_recurringRewards_codec);
		if (HadEnter)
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
	public void MergeFrom(PbBattlePass other)
	{
		if (other != null)
		{
			if (other.InTimeRange)
			{
				InTimeRange = other.InTimeRange;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Exp != 0)
			{
				Exp = other.Exp;
			}
			if (other.WeeklyTotalExp != 0)
			{
				WeeklyTotalExp = other.WeeklyTotalExp;
			}
			if (other.PayStatus != BattlePassPayStatus.NoPaid)
			{
				PayStatus = other.PayStatus;
			}
			takenRewards_.Add((IEnumerable<PbBattlePassReward>)other.takenRewards_);
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			recurringRewards_.Add((IEnumerable<PbBattlePassRecurringReward>)other.recurringRewards_);
			if (other.HadEnter)
			{
				HadEnter = other.HadEnter;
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
				InTimeRange = input.ReadBool();
				break;
			case 16u:
				Id = input.ReadInt32();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
				Exp = input.ReadInt32();
				break;
			case 40u:
				WeeklyTotalExp = input.ReadInt32();
				break;
			case 48u:
				PayStatus = (BattlePassPayStatus)input.ReadEnum();
				break;
			case 58u:
				takenRewards_.AddEntriesFrom(ref input, _repeated_takenRewards_codec);
				break;
			case 64u:
				BeginTime = input.ReadInt64();
				break;
			case 72u:
				EndTime = input.ReadInt64();
				break;
			case 82u:
				recurringRewards_.AddEntriesFrom(ref input, _repeated_recurringRewards_codec);
				break;
			case 88u:
				HadEnter = input.ReadBool();
				break;
			}
		}
	}
}
