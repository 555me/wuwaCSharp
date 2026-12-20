using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DamageExecuteResponse)]
public sealed class DamageExecuteResponse : IMessage<DamageExecuteResponse>, IMessage, IEquatable<DamageExecuteResponse>, IDeepCloneable<DamageExecuteResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 4;

	private ErrorCode errorCode_;

	public const int AttackerEntityIdFieldNumber = 11;

	private long attackerEntityId_;

	public const int TargetEntityIdFieldNumber = 3;

	private long targetEntityId_;

	public const int DamageFieldNumber = 12;

	private int damage_;

	public const int PartIdFieldNumber = 7;

	private int partId_;

	public const int IsCritFieldNumber = 14;

	private bool isCrit_;

	public const int KilledTargetFieldNumber = 2;

	private bool killedTarget_;

	public const int ShieldCoverDamageFieldNumber = 10;

	private int shieldCoverDamage_;

	public const int ImmuneTypeFieldNumber = 6;

	private EDamageImmune immuneType_;

	public const int ElementTypeFieldNumber = 9;

	private int elementType_;

	public const int ChangeLifeFieldNumber = 1;

	private int changeLife_;

	public const int ChangeWeaknessFieldNumber = 15;

	private int changeWeakness_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AttackerEntityId
	{
		get
		{
			return attackerEntityId_;
		}
		set
		{
			attackerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Damage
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
	public int PartId
	{
		get
		{
			return partId_;
		}
		set
		{
			partId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCrit
	{
		get
		{
			return isCrit_;
		}
		set
		{
			isCrit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KilledTarget
	{
		get
		{
			return killedTarget_;
		}
		set
		{
			killedTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShieldCoverDamage
	{
		get
		{
			return shieldCoverDamage_;
		}
		set
		{
			shieldCoverDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EDamageImmune ImmuneType
	{
		get
		{
			return immuneType_;
		}
		set
		{
			immuneType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementType
	{
		get
		{
			return elementType_;
		}
		set
		{
			elementType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangeLife
	{
		get
		{
			return changeLife_;
		}
		set
		{
			changeLife_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangeWeakness
	{
		get
		{
			return changeWeakness_;
		}
		set
		{
			changeWeakness_ = value;
		}
	}

	public static DamageExecuteResponse Create()
	{
		return new DamageExecuteResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteResponse(DamageExecuteResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		attackerEntityId_ = other.attackerEntityId_;
		targetEntityId_ = other.targetEntityId_;
		damage_ = other.damage_;
		partId_ = other.partId_;
		isCrit_ = other.isCrit_;
		killedTarget_ = other.killedTarget_;
		shieldCoverDamage_ = other.shieldCoverDamage_;
		immuneType_ = other.immuneType_;
		elementType_ = other.elementType_;
		changeLife_ = other.changeLife_;
		changeWeakness_ = other.changeWeakness_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteResponse Clone()
	{
		return new DamageExecuteResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DamageExecuteResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DamageExecuteResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (AttackerEntityId != other.AttackerEntityId)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (Damage != other.Damage)
		{
			return false;
		}
		if (PartId != other.PartId)
		{
			return false;
		}
		if (IsCrit != other.IsCrit)
		{
			return false;
		}
		if (KilledTarget != other.KilledTarget)
		{
			return false;
		}
		if (ShieldCoverDamage != other.ShieldCoverDamage)
		{
			return false;
		}
		if (ImmuneType != other.ImmuneType)
		{
			return false;
		}
		if (ElementType != other.ElementType)
		{
			return false;
		}
		if (ChangeLife != other.ChangeLife)
		{
			return false;
		}
		if (ChangeWeakness != other.ChangeWeakness)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (AttackerEntityId != 0L)
		{
			num ^= AttackerEntityId.GetHashCode();
		}
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
		}
		if (IsCrit)
		{
			num ^= IsCrit.GetHashCode();
		}
		if (KilledTarget)
		{
			num ^= KilledTarget.GetHashCode();
		}
		if (ShieldCoverDamage != 0)
		{
			num ^= ShieldCoverDamage.GetHashCode();
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			num ^= ImmuneType.GetHashCode();
		}
		if (ElementType != 0)
		{
			num ^= ElementType.GetHashCode();
		}
		if (ChangeLife != 0)
		{
			num ^= ChangeLife.GetHashCode();
		}
		if (ChangeWeakness != 0)
		{
			num ^= ChangeWeakness.GetHashCode();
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
		if (ChangeLife != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChangeLife);
		}
		if (KilledTarget)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(KilledTarget);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(TargetEntityId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ErrorCode);
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)ImmuneType);
		}
		if (PartId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(PartId);
		}
		if (ElementType != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ElementType);
		}
		if (ShieldCoverDamage != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ShieldCoverDamage);
		}
		if (AttackerEntityId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(AttackerEntityId);
		}
		if (Damage != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Damage);
		}
		if (IsCrit)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsCrit);
		}
		if (ChangeWeakness != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ChangeWeakness);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (AttackerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AttackerEntityId);
		}
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (IsCrit)
		{
			num += 2;
		}
		if (KilledTarget)
		{
			num += 2;
		}
		if (ShieldCoverDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShieldCoverDamage);
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ImmuneType);
		}
		if (ElementType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ElementType);
		}
		if (ChangeLife != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeLife);
		}
		if (ChangeWeakness != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeWeakness);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DamageExecuteResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.AttackerEntityId != 0L)
			{
				AttackerEntityId = other.AttackerEntityId;
			}
			if (other.TargetEntityId != 0L)
			{
				TargetEntityId = other.TargetEntityId;
			}
			if (other.Damage != 0)
			{
				Damage = other.Damage;
			}
			if (other.PartId != 0)
			{
				PartId = other.PartId;
			}
			if (other.IsCrit)
			{
				IsCrit = other.IsCrit;
			}
			if (other.KilledTarget)
			{
				KilledTarget = other.KilledTarget;
			}
			if (other.ShieldCoverDamage != 0)
			{
				ShieldCoverDamage = other.ShieldCoverDamage;
			}
			if (other.ImmuneType != EDamageImmune.Default)
			{
				ImmuneType = other.ImmuneType;
			}
			if (other.ElementType != 0)
			{
				ElementType = other.ElementType;
			}
			if (other.ChangeLife != 0)
			{
				ChangeLife = other.ChangeLife;
			}
			if (other.ChangeWeakness != 0)
			{
				ChangeWeakness = other.ChangeWeakness;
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
				ChangeLife = input.ReadInt32();
				break;
			case 16u:
				KilledTarget = input.ReadBool();
				break;
			case 24u:
				TargetEntityId = input.ReadInt64();
				break;
			case 32u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 48u:
				ImmuneType = (EDamageImmune)input.ReadEnum();
				break;
			case 56u:
				PartId = input.ReadInt32();
				break;
			case 72u:
				ElementType = input.ReadInt32();
				break;
			case 80u:
				ShieldCoverDamage = input.ReadInt32();
				break;
			case 88u:
				AttackerEntityId = input.ReadInt64();
				break;
			case 96u:
				Damage = input.ReadInt32();
				break;
			case 112u:
				IsCrit = input.ReadBool();
				break;
			case 120u:
				ChangeWeakness = input.ReadInt32();
				break;
			}
		}
	}
}
