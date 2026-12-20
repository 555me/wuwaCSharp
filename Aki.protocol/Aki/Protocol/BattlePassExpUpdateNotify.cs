using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattlePassExpUpdateNotify)]
public sealed class BattlePassExpUpdateNotify : IMessage<BattlePassExpUpdateNotify>, IMessage, IEquatable<BattlePassExpUpdateNotify>, IDeepCloneable<BattlePassExpUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 5;

	private int level_;

	public const int ExpFieldNumber = 12;

	private int exp_;

	public const int WeeklyTotalExpFieldNumber = 10;

	private int weeklyTotalExp_;

	public const int RecurringRewardsFieldNumber = 13;

	private static readonly FieldCodec<PbBattlePassRecurringReward> _repeated_recurringRewards_codec = FieldCodec.ForMessage<PbBattlePassRecurringReward>(106u, PbBattlePassRecurringReward.Parser);

	private readonly RepeatedField<PbBattlePassRecurringReward> recurringRewards_ = new RepeatedField<PbBattlePassRecurringReward>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<PbBattlePassRecurringReward> RecurringRewards => recurringRewards_;

	public static BattlePassExpUpdateNotify Create()
	{
		return new BattlePassExpUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassExpUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassExpUpdateNotify(BattlePassExpUpdateNotify other)
		: this()
	{
		level_ = other.level_;
		exp_ = other.exp_;
		weeklyTotalExp_ = other.weeklyTotalExp_;
		recurringRewards_ = other.recurringRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassExpUpdateNotify Clone()
	{
		return new BattlePassExpUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattlePassExpUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattlePassExpUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (!recurringRewards_.Equals(other.recurringRewards_))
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
		num ^= ((object)recurringRewards_).GetHashCode();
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
		if (Level != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Level);
		}
		if (WeeklyTotalExp != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(WeeklyTotalExp);
		}
		if (Exp != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Exp);
		}
		recurringRewards_.WriteTo(ref output, _repeated_recurringRewards_codec);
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
		num += recurringRewards_.CalculateSize(_repeated_recurringRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattlePassExpUpdateNotify other)
	{
		if (other != null)
		{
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
			recurringRewards_.Add((IEnumerable<PbBattlePassRecurringReward>)other.recurringRewards_);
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
				Level = input.ReadInt32();
				break;
			case 80u:
				WeeklyTotalExp = input.ReadInt32();
				break;
			case 96u:
				Exp = input.ReadInt32();
				break;
			case 106u:
				recurringRewards_.AddEntriesFrom(ref input, _repeated_recurringRewards_codec);
				break;
			}
		}
	}
}
