using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InstFightEndPush)]
public sealed class InstFightEndPush : IMessage<InstFightEndPush>, IMessage, IEquatable<InstFightEndPush>, IDeepCloneable<InstFightEndPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 12;

	private int instId_;

	public const int FightIdFieldNumber = 1;

	private string fightId_ = "";

	public const int CostTimeFieldNumber = 9;

	private int costTime_;

	public const int AccDamageFieldNumber = 10;

	private long accDamage_;

	public const int AccShieldDamageFieldNumber = 7;

	private long accShieldDamage_;

	public const int AccSelfDamageFieldNumber = 6;

	private long accSelfDamage_;

	public const int AccSkillHealFieldNumber = 4;

	private long accSkillHeal_;

	public const int AccItemHealFieldNumber = 14;

	private long accItemHeal_;

	public const int StopTimesFieldNumber = 11;

	private int stopTimes_;

	public const int DamageMaxFieldNumber = 8;

	private int damageMax_;

	public const int ComboMaxFieldNumber = 15;

	private int comboMax_;

	public const int AccDodgaTimesFieldNumber = 13;

	private int accDodgaTimes_;

	public const int DodgeSuccTimesFieldNumber = 3;

	private int dodgeSuccTimes_;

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
	public string FightId
	{
		get
		{
			return fightId_;
		}
		set
		{
			fightId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AccDamage
	{
		get
		{
			return accDamage_;
		}
		set
		{
			accDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AccShieldDamage
	{
		get
		{
			return accShieldDamage_;
		}
		set
		{
			accShieldDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AccSelfDamage
	{
		get
		{
			return accSelfDamage_;
		}
		set
		{
			accSelfDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AccSkillHeal
	{
		get
		{
			return accSkillHeal_;
		}
		set
		{
			accSkillHeal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AccItemHeal
	{
		get
		{
			return accItemHeal_;
		}
		set
		{
			accItemHeal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StopTimes
	{
		get
		{
			return stopTimes_;
		}
		set
		{
			stopTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DamageMax
	{
		get
		{
			return damageMax_;
		}
		set
		{
			damageMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ComboMax
	{
		get
		{
			return comboMax_;
		}
		set
		{
			comboMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AccDodgaTimes
	{
		get
		{
			return accDodgaTimes_;
		}
		set
		{
			accDodgaTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DodgeSuccTimes
	{
		get
		{
			return dodgeSuccTimes_;
		}
		set
		{
			dodgeSuccTimes_ = value;
		}
	}

	public static InstFightEndPush Create()
	{
		return new InstFightEndPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstFightEndPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstFightEndPush(InstFightEndPush other)
		: this()
	{
		instId_ = other.instId_;
		fightId_ = other.fightId_;
		costTime_ = other.costTime_;
		accDamage_ = other.accDamage_;
		accShieldDamage_ = other.accShieldDamage_;
		accSelfDamage_ = other.accSelfDamage_;
		accSkillHeal_ = other.accSkillHeal_;
		accItemHeal_ = other.accItemHeal_;
		stopTimes_ = other.stopTimes_;
		damageMax_ = other.damageMax_;
		comboMax_ = other.comboMax_;
		accDodgaTimes_ = other.accDodgaTimes_;
		dodgeSuccTimes_ = other.dodgeSuccTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstFightEndPush Clone()
	{
		return new InstFightEndPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InstFightEndPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InstFightEndPush other)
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
		if (FightId != other.FightId)
		{
			return false;
		}
		if (CostTime != other.CostTime)
		{
			return false;
		}
		if (AccDamage != other.AccDamage)
		{
			return false;
		}
		if (AccShieldDamage != other.AccShieldDamage)
		{
			return false;
		}
		if (AccSelfDamage != other.AccSelfDamage)
		{
			return false;
		}
		if (AccSkillHeal != other.AccSkillHeal)
		{
			return false;
		}
		if (AccItemHeal != other.AccItemHeal)
		{
			return false;
		}
		if (StopTimes != other.StopTimes)
		{
			return false;
		}
		if (DamageMax != other.DamageMax)
		{
			return false;
		}
		if (ComboMax != other.ComboMax)
		{
			return false;
		}
		if (AccDodgaTimes != other.AccDodgaTimes)
		{
			return false;
		}
		if (DodgeSuccTimes != other.DodgeSuccTimes)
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
		if (FightId.Length != 0)
		{
			num ^= FightId.GetHashCode();
		}
		if (CostTime != 0)
		{
			num ^= CostTime.GetHashCode();
		}
		if (AccDamage != 0L)
		{
			num ^= AccDamage.GetHashCode();
		}
		if (AccShieldDamage != 0L)
		{
			num ^= AccShieldDamage.GetHashCode();
		}
		if (AccSelfDamage != 0L)
		{
			num ^= AccSelfDamage.GetHashCode();
		}
		if (AccSkillHeal != 0L)
		{
			num ^= AccSkillHeal.GetHashCode();
		}
		if (AccItemHeal != 0L)
		{
			num ^= AccItemHeal.GetHashCode();
		}
		if (StopTimes != 0)
		{
			num ^= StopTimes.GetHashCode();
		}
		if (DamageMax != 0)
		{
			num ^= DamageMax.GetHashCode();
		}
		if (ComboMax != 0)
		{
			num ^= ComboMax.GetHashCode();
		}
		if (AccDodgaTimes != 0)
		{
			num ^= AccDodgaTimes.GetHashCode();
		}
		if (DodgeSuccTimes != 0)
		{
			num ^= DodgeSuccTimes.GetHashCode();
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
		if (FightId.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(FightId);
		}
		if (DodgeSuccTimes != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(DodgeSuccTimes);
		}
		if (AccSkillHeal != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(AccSkillHeal);
		}
		if (AccSelfDamage != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(AccSelfDamage);
		}
		if (AccShieldDamage != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(AccShieldDamage);
		}
		if (DamageMax != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(DamageMax);
		}
		if (CostTime != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(CostTime);
		}
		if (AccDamage != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(AccDamage);
		}
		if (StopTimes != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(StopTimes);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(InstId);
		}
		if (AccDodgaTimes != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(AccDodgaTimes);
		}
		if (AccItemHeal != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(AccItemHeal);
		}
		if (ComboMax != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ComboMax);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (FightId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FightId);
		}
		if (CostTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostTime);
		}
		if (AccDamage != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AccDamage);
		}
		if (AccShieldDamage != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AccShieldDamage);
		}
		if (AccSelfDamage != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AccSelfDamage);
		}
		if (AccSkillHeal != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AccSkillHeal);
		}
		if (AccItemHeal != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AccItemHeal);
		}
		if (StopTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StopTimes);
		}
		if (DamageMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageMax);
		}
		if (ComboMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComboMax);
		}
		if (AccDodgaTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccDodgaTimes);
		}
		if (DodgeSuccTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DodgeSuccTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InstFightEndPush other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.FightId.Length != 0)
			{
				FightId = other.FightId;
			}
			if (other.CostTime != 0)
			{
				CostTime = other.CostTime;
			}
			if (other.AccDamage != 0L)
			{
				AccDamage = other.AccDamage;
			}
			if (other.AccShieldDamage != 0L)
			{
				AccShieldDamage = other.AccShieldDamage;
			}
			if (other.AccSelfDamage != 0L)
			{
				AccSelfDamage = other.AccSelfDamage;
			}
			if (other.AccSkillHeal != 0L)
			{
				AccSkillHeal = other.AccSkillHeal;
			}
			if (other.AccItemHeal != 0L)
			{
				AccItemHeal = other.AccItemHeal;
			}
			if (other.StopTimes != 0)
			{
				StopTimes = other.StopTimes;
			}
			if (other.DamageMax != 0)
			{
				DamageMax = other.DamageMax;
			}
			if (other.ComboMax != 0)
			{
				ComboMax = other.ComboMax;
			}
			if (other.AccDodgaTimes != 0)
			{
				AccDodgaTimes = other.AccDodgaTimes;
			}
			if (other.DodgeSuccTimes != 0)
			{
				DodgeSuccTimes = other.DodgeSuccTimes;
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
				FightId = input.ReadString();
				break;
			case 24u:
				DodgeSuccTimes = input.ReadInt32();
				break;
			case 32u:
				AccSkillHeal = input.ReadInt64();
				break;
			case 48u:
				AccSelfDamage = input.ReadInt64();
				break;
			case 56u:
				AccShieldDamage = input.ReadInt64();
				break;
			case 64u:
				DamageMax = input.ReadInt32();
				break;
			case 72u:
				CostTime = input.ReadInt32();
				break;
			case 80u:
				AccDamage = input.ReadInt64();
				break;
			case 88u:
				StopTimes = input.ReadInt32();
				break;
			case 96u:
				InstId = input.ReadInt32();
				break;
			case 104u:
				AccDodgaTimes = input.ReadInt32();
				break;
			case 112u:
				AccItemHeal = input.ReadInt64();
				break;
			case 120u:
				ComboMax = input.ReadInt32();
				break;
			}
		}
	}
}
