using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballResultRolePb : IMessage<PinballResultRolePb>, IMessage, IEquatable<PinballResultRolePb>, IDeepCloneable<PinballResultRolePb>, IBufferMessage
{
	private static readonly MessageParser<PinballResultRolePb> _parser = new MessageParser<PinballResultRolePb>((Func<PinballResultRolePb>)(() => new PinballResultRolePb()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int DamageFieldNumber = 2;

	private long damage_;

	public const int SkillTimesFieldNumber = 3;

	private int skillTimes_;

	public const int DropCostHpFieldNumber = 4;

	private long dropCostHp_;

	public const int HitCostHpFieldNumber = 5;

	private long hitCostHp_;

	public const int TempDieTimesFieldNumber = 6;

	private int tempDieTimes_;

	public const int TempReviveTimesFieldNumber = 7;

	private int tempReviveTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PinballResultRolePb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long Damage
	{
		get
		{
			return damage_;
		}
		set
		{
			damage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillTimes
	{
		get
		{
			return skillTimes_;
		}
		set
		{
			skillTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DropCostHp
	{
		get
		{
			return dropCostHp_;
		}
		set
		{
			dropCostHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HitCostHp
	{
		get
		{
			return hitCostHp_;
		}
		set
		{
			hitCostHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TempDieTimes
	{
		get
		{
			return tempDieTimes_;
		}
		set
		{
			tempDieTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TempReviveTimes
	{
		get
		{
			return tempReviveTimes_;
		}
		set
		{
			tempReviveTimes_ = value;
		}
	}

	public static PinballResultRolePb Create()
	{
		return new PinballResultRolePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballResultRolePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballResultRolePb(PinballResultRolePb other)
		: this()
	{
		roleId_ = other.roleId_;
		damage_ = other.damage_;
		skillTimes_ = other.skillTimes_;
		dropCostHp_ = other.dropCostHp_;
		hitCostHp_ = other.hitCostHp_;
		tempDieTimes_ = other.tempDieTimes_;
		tempReviveTimes_ = other.tempReviveTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballResultRolePb Clone()
	{
		return new PinballResultRolePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballResultRolePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballResultRolePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (Damage != other.Damage)
		{
			return false;
		}
		if (SkillTimes != other.SkillTimes)
		{
			return false;
		}
		if (DropCostHp != other.DropCostHp)
		{
			return false;
		}
		if (HitCostHp != other.HitCostHp)
		{
			return false;
		}
		if (TempDieTimes != other.TempDieTimes)
		{
			return false;
		}
		if (TempReviveTimes != other.TempReviveTimes)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (Damage != 0L)
		{
			num ^= Damage.GetHashCode();
		}
		if (SkillTimes != 0)
		{
			num ^= SkillTimes.GetHashCode();
		}
		if (DropCostHp != 0L)
		{
			num ^= DropCostHp.GetHashCode();
		}
		if (HitCostHp != 0L)
		{
			num ^= HitCostHp.GetHashCode();
		}
		if (TempDieTimes != 0)
		{
			num ^= TempDieTimes.GetHashCode();
		}
		if (TempReviveTimes != 0)
		{
			num ^= TempReviveTimes.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (Damage != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(Damage);
		}
		if (SkillTimes != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SkillTimes);
		}
		if (DropCostHp != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(DropCostHp);
		}
		if (HitCostHp != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(HitCostHp);
		}
		if (TempDieTimes != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(TempDieTimes);
		}
		if (TempReviveTimes != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TempReviveTimes);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (Damage != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Damage);
		}
		if (SkillTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillTimes);
		}
		if (DropCostHp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DropCostHp);
		}
		if (HitCostHp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HitCostHp);
		}
		if (TempDieTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TempDieTimes);
		}
		if (TempReviveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TempReviveTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballResultRolePb other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.Damage != 0L)
			{
				Damage = other.Damage;
			}
			if (other.SkillTimes != 0)
			{
				SkillTimes = other.SkillTimes;
			}
			if (other.DropCostHp != 0L)
			{
				DropCostHp = other.DropCostHp;
			}
			if (other.HitCostHp != 0L)
			{
				HitCostHp = other.HitCostHp;
			}
			if (other.TempDieTimes != 0)
			{
				TempDieTimes = other.TempDieTimes;
			}
			if (other.TempReviveTimes != 0)
			{
				TempReviveTimes = other.TempReviveTimes;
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				Damage = input.ReadInt64();
				break;
			case 24u:
				SkillTimes = input.ReadInt32();
				break;
			case 32u:
				DropCostHp = input.ReadInt64();
				break;
			case 40u:
				HitCostHp = input.ReadInt64();
				break;
			case 48u:
				TempDieTimes = input.ReadInt32();
				break;
			case 56u:
				TempReviveTimes = input.ReadInt32();
				break;
			}
		}
	}
}
