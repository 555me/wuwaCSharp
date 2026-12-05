using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

[NetMessage(EMessageId.DamageRecordNotify)]
public sealed class DamageRecordNotify : IMessage<DamageRecordNotify>, IMessage, IEquatable<DamageRecordNotify>, IDeepCloneable<DamageRecordNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TimestampMsFieldNumber = 13;

	private long timestampMs_;

	public const int DamageConfIdFieldNumber = 12;

	private long damageConfId_;

	public const int DamageValueFieldNumber = 5;

	private int damageValue_;

	public const int SkillIdFieldNumber = 3;

	private long skillId_;

	public const int SkillLevelFieldNumber = 6;

	private int skillLevel_;

	public const int BulletIdFieldNumber = 8;

	private long bulletId_;

	public const int DamageSourceTypeFieldNumber = 4;

	private DamageSourceType damageSourceType_;

	public const int IsCriticalFieldNumber = 15;

	private bool isCritical_;

	public const int AttackerFieldNumber = 7;

	private DamageRecordEntity attacker_;

	public const int VictimFieldNumber = 11;

	private DamageRecordEntity victim_;

	public const int DamageCalculationDetailsFieldNumber = 10;

	private DamageCalculationDetails damageCalculationDetails_;

	public const int IsWeaknessFieldNumber = 2;

	private bool isWeakness_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimestampMs
	{
		get
		{
			return timestampMs_;
		}
		set
		{
			timestampMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DamageConfId
	{
		get
		{
			return damageConfId_;
		}
		set
		{
			damageConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DamageValue
	{
		get
		{
			return damageValue_;
		}
		set
		{
			damageValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillLevel
	{
		get
		{
			return skillLevel_;
		}
		set
		{
			skillLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BulletId
	{
		get
		{
			return bulletId_;
		}
		set
		{
			bulletId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageSourceType DamageSourceType
	{
		get
		{
			return damageSourceType_;
		}
		set
		{
			damageSourceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCritical
	{
		get
		{
			return isCritical_;
		}
		set
		{
			isCritical_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordEntity Attacker
	{
		get
		{
			return attacker_;
		}
		set
		{
			attacker_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordEntity Victim
	{
		get
		{
			return victim_;
		}
		set
		{
			victim_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageCalculationDetails DamageCalculationDetails
	{
		get
		{
			return damageCalculationDetails_;
		}
		set
		{
			damageCalculationDetails_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsWeakness
	{
		get
		{
			return isWeakness_;
		}
		set
		{
			isWeakness_ = value;
		}
	}

	public static DamageRecordNotify Create()
	{
		return new DamageRecordNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordNotify(DamageRecordNotify other)
		: this()
	{
		timestampMs_ = other.timestampMs_;
		damageConfId_ = other.damageConfId_;
		damageValue_ = other.damageValue_;
		skillId_ = other.skillId_;
		skillLevel_ = other.skillLevel_;
		bulletId_ = other.bulletId_;
		damageSourceType_ = other.damageSourceType_;
		isCritical_ = other.isCritical_;
		attacker_ = ((other.attacker_ != null) ? other.attacker_.Clone() : null);
		victim_ = ((other.victim_ != null) ? other.victim_.Clone() : null);
		damageCalculationDetails_ = ((other.damageCalculationDetails_ != null) ? other.damageCalculationDetails_.Clone() : null);
		isWeakness_ = other.isWeakness_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageRecordNotify Clone()
	{
		return new DamageRecordNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DamageRecordNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DamageRecordNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TimestampMs != other.TimestampMs)
		{
			return false;
		}
		if (DamageConfId != other.DamageConfId)
		{
			return false;
		}
		if (DamageValue != other.DamageValue)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (SkillLevel != other.SkillLevel)
		{
			return false;
		}
		if (BulletId != other.BulletId)
		{
			return false;
		}
		if (DamageSourceType != other.DamageSourceType)
		{
			return false;
		}
		if (IsCritical != other.IsCritical)
		{
			return false;
		}
		if (!object.Equals(Attacker, other.Attacker))
		{
			return false;
		}
		if (!object.Equals(Victim, other.Victim))
		{
			return false;
		}
		if (!object.Equals(DamageCalculationDetails, other.DamageCalculationDetails))
		{
			return false;
		}
		if (IsWeakness != other.IsWeakness)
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
		if (TimestampMs != 0L)
		{
			num ^= TimestampMs.GetHashCode();
		}
		if (DamageConfId != 0L)
		{
			num ^= DamageConfId.GetHashCode();
		}
		if (DamageValue != 0)
		{
			num ^= DamageValue.GetHashCode();
		}
		if (SkillId != 0L)
		{
			num ^= SkillId.GetHashCode();
		}
		if (SkillLevel != 0)
		{
			num ^= SkillLevel.GetHashCode();
		}
		if (BulletId != 0L)
		{
			num ^= BulletId.GetHashCode();
		}
		if (DamageSourceType != DamageSourceType.FromBullet)
		{
			num ^= DamageSourceType.GetHashCode();
		}
		if (IsCritical)
		{
			num ^= IsCritical.GetHashCode();
		}
		if (attacker_ != null)
		{
			num ^= Attacker.GetHashCode();
		}
		if (victim_ != null)
		{
			num ^= Victim.GetHashCode();
		}
		if (damageCalculationDetails_ != null)
		{
			num ^= DamageCalculationDetails.GetHashCode();
		}
		if (IsWeakness)
		{
			num ^= IsWeakness.GetHashCode();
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
		if (IsWeakness)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsWeakness);
		}
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(SkillId);
		}
		if (DamageSourceType != DamageSourceType.FromBullet)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)DamageSourceType);
		}
		if (DamageValue != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(DamageValue);
		}
		if (SkillLevel != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(SkillLevel);
		}
		if (attacker_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Attacker);
		}
		if (BulletId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(BulletId);
		}
		if (damageCalculationDetails_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)DamageCalculationDetails);
		}
		if (victim_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Victim);
		}
		if (DamageConfId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(DamageConfId);
		}
		if (TimestampMs != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(TimestampMs);
		}
		if (IsCritical)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsCritical);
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
		if (TimestampMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimestampMs);
		}
		if (DamageConfId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DamageConfId);
		}
		if (DamageValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageValue);
		}
		if (SkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (SkillLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillLevel);
		}
		if (BulletId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BulletId);
		}
		if (DamageSourceType != DamageSourceType.FromBullet)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DamageSourceType);
		}
		if (IsCritical)
		{
			num += 2;
		}
		if (attacker_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Attacker);
		}
		if (victim_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Victim);
		}
		if (damageCalculationDetails_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageCalculationDetails);
		}
		if (IsWeakness)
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
	public void MergeFrom(DamageRecordNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TimestampMs != 0L)
		{
			TimestampMs = other.TimestampMs;
		}
		if (other.DamageConfId != 0L)
		{
			DamageConfId = other.DamageConfId;
		}
		if (other.DamageValue != 0)
		{
			DamageValue = other.DamageValue;
		}
		if (other.SkillId != 0L)
		{
			SkillId = other.SkillId;
		}
		if (other.SkillLevel != 0)
		{
			SkillLevel = other.SkillLevel;
		}
		if (other.BulletId != 0L)
		{
			BulletId = other.BulletId;
		}
		if (other.DamageSourceType != DamageSourceType.FromBullet)
		{
			DamageSourceType = other.DamageSourceType;
		}
		if (other.IsCritical)
		{
			IsCritical = other.IsCritical;
		}
		if (other.attacker_ != null)
		{
			if (attacker_ == null)
			{
				Attacker = new DamageRecordEntity();
			}
			Attacker.MergeFrom(other.Attacker);
		}
		if (other.victim_ != null)
		{
			if (victim_ == null)
			{
				Victim = new DamageRecordEntity();
			}
			Victim.MergeFrom(other.Victim);
		}
		if (other.damageCalculationDetails_ != null)
		{
			if (damageCalculationDetails_ == null)
			{
				DamageCalculationDetails = new DamageCalculationDetails();
			}
			DamageCalculationDetails.MergeFrom(other.DamageCalculationDetails);
		}
		if (other.IsWeakness)
		{
			IsWeakness = other.IsWeakness;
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
			case 16u:
				IsWeakness = input.ReadBool();
				break;
			case 24u:
				SkillId = input.ReadInt64();
				break;
			case 32u:
				DamageSourceType = (DamageSourceType)input.ReadEnum();
				break;
			case 40u:
				DamageValue = input.ReadInt32();
				break;
			case 48u:
				SkillLevel = input.ReadInt32();
				break;
			case 58u:
				if (attacker_ == null)
				{
					Attacker = new DamageRecordEntity();
				}
				input.ReadMessage((IMessage)(object)Attacker);
				break;
			case 64u:
				BulletId = input.ReadInt64();
				break;
			case 82u:
				if (damageCalculationDetails_ == null)
				{
					DamageCalculationDetails = new DamageCalculationDetails();
				}
				input.ReadMessage((IMessage)(object)DamageCalculationDetails);
				break;
			case 90u:
				if (victim_ == null)
				{
					Victim = new DamageRecordEntity();
				}
				input.ReadMessage((IMessage)(object)Victim);
				break;
			case 96u:
				DamageConfId = input.ReadInt64();
				break;
			case 104u:
				TimestampMs = input.ReadInt64();
				break;
			case 120u:
				IsCritical = input.ReadBool();
				break;
			}
		}
	}
}
