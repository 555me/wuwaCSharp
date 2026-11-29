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

	public const int ErrorCodeFieldNumber = 122;

	private ErrorCode errorCode_;

	public const int AttackerEntityIdFieldNumber = 197;

	private long attackerEntityId_;

	public const int TargetEntityIdFieldNumber = 225;

	private long targetEntityId_;

	public const int DamageFieldNumber = 53;

	private int damage_;

	public const int PartIdFieldNumber = 161;

	private int partId_;

	public const int IsCritFieldNumber = 186;

	private bool isCrit_;

	public const int KilledTargetFieldNumber = 235;

	private bool killedTarget_;

	public const int ShieldCoverDamageFieldNumber = 76;

	private int shieldCoverDamage_;

	public const int ImmuneTypeFieldNumber = 241;

	private EDamageImmune immuneType_;

	public const int ElementTypeFieldNumber = 49;

	private int elementType_;

	public const int ChangeLifeFieldNumber = 120;

	private int changeLife_;

	public const int ChangeWeaknessFieldNumber = 246;

	private int changeWeakness_;

	public const int ElementDamageFieldNumber = 243;

	private int elementDamage_;

	public const int ElementDamageAtkIdFieldNumber = 98;

	private EAttributeType elementDamageAtkId_;

	public const int DamageAtkIdFieldNumber = 107;

	private EAttributeType damageAtkId_;

	public const int IsExecuteKillAmplifyFieldNumber = 236;

	private bool isExecuteKillAmplify_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementDamage
	{
		get
		{
			return elementDamage_;
		}
		set
		{
			elementDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EAttributeType ElementDamageAtkId
	{
		get
		{
			return elementDamageAtkId_;
		}
		set
		{
			elementDamageAtkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EAttributeType DamageAtkId
	{
		get
		{
			return damageAtkId_;
		}
		set
		{
			damageAtkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsExecuteKillAmplify
	{
		get
		{
			return isExecuteKillAmplify_;
		}
		set
		{
			isExecuteKillAmplify_ = value;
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
		elementDamage_ = other.elementDamage_;
		elementDamageAtkId_ = other.elementDamageAtkId_;
		damageAtkId_ = other.damageAtkId_;
		isExecuteKillAmplify_ = other.isExecuteKillAmplify_;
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
		if (ElementDamage != other.ElementDamage)
		{
			return false;
		}
		if (ElementDamageAtkId != other.ElementDamageAtkId)
		{
			return false;
		}
		if (DamageAtkId != other.DamageAtkId)
		{
			return false;
		}
		if (IsExecuteKillAmplify != other.IsExecuteKillAmplify)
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
		if (ElementDamage != 0)
		{
			num ^= ElementDamage.GetHashCode();
		}
		if (ElementDamageAtkId != EAttributeType.None)
		{
			num ^= ElementDamageAtkId.GetHashCode();
		}
		if (DamageAtkId != EAttributeType.None)
		{
			num ^= DamageAtkId.GetHashCode();
		}
		if (IsExecuteKillAmplify)
		{
			num ^= IsExecuteKillAmplify.GetHashCode();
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
		if (ElementType != 0)
		{
			output.WriteRawTag((byte)136, (byte)3);
			output.WriteInt32(ElementType);
		}
		if (Damage != 0)
		{
			output.WriteRawTag((byte)168, (byte)3);
			output.WriteInt32(Damage);
		}
		if (ShieldCoverDamage != 0)
		{
			output.WriteRawTag((byte)224, (byte)4);
			output.WriteInt32(ShieldCoverDamage);
		}
		if (ElementDamageAtkId != EAttributeType.None)
		{
			output.WriteRawTag((byte)144, (byte)6);
			output.WriteEnum((int)ElementDamageAtkId);
		}
		if (DamageAtkId != EAttributeType.None)
		{
			output.WriteRawTag((byte)216, (byte)6);
			output.WriteEnum((int)DamageAtkId);
		}
		if (ChangeLife != 0)
		{
			output.WriteRawTag((byte)192, (byte)7);
			output.WriteInt32(ChangeLife);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)208, (byte)7);
			output.WriteEnum((int)ErrorCode);
		}
		if (PartId != 0)
		{
			output.WriteRawTag((byte)136, (byte)10);
			output.WriteInt32(PartId);
		}
		if (IsCrit)
		{
			output.WriteRawTag((byte)208, (byte)11);
			output.WriteBool(IsCrit);
		}
		if (AttackerEntityId != 0L)
		{
			output.WriteRawTag((byte)168, (byte)12);
			output.WriteInt64(AttackerEntityId);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)136, (byte)14);
			output.WriteInt64(TargetEntityId);
		}
		if (KilledTarget)
		{
			output.WriteRawTag((byte)216, (byte)14);
			output.WriteBool(KilledTarget);
		}
		if (IsExecuteKillAmplify)
		{
			output.WriteRawTag((byte)224, (byte)14);
			output.WriteBool(IsExecuteKillAmplify);
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			output.WriteRawTag((byte)136, (byte)15);
			output.WriteEnum((int)ImmuneType);
		}
		if (ElementDamage != 0)
		{
			output.WriteRawTag((byte)152, (byte)15);
			output.WriteInt32(ElementDamage);
		}
		if (ChangeWeakness != 0)
		{
			output.WriteRawTag((byte)176, (byte)15);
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
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (AttackerEntityId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(AttackerEntityId);
		}
		if (TargetEntityId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (Damage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (PartId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (IsCrit)
		{
			num += 3;
		}
		if (KilledTarget)
		{
			num += 3;
		}
		if (ShieldCoverDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShieldCoverDamage);
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ImmuneType);
		}
		if (ElementType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementType);
		}
		if (ChangeLife != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ChangeLife);
		}
		if (ChangeWeakness != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ChangeWeakness);
		}
		if (ElementDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementDamage);
		}
		if (ElementDamageAtkId != EAttributeType.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ElementDamageAtkId);
		}
		if (DamageAtkId != EAttributeType.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DamageAtkId);
		}
		if (IsExecuteKillAmplify)
		{
			num += 3;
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
			if (other.ElementDamage != 0)
			{
				ElementDamage = other.ElementDamage;
			}
			if (other.ElementDamageAtkId != EAttributeType.None)
			{
				ElementDamageAtkId = other.ElementDamageAtkId;
			}
			if (other.DamageAtkId != EAttributeType.None)
			{
				DamageAtkId = other.DamageAtkId;
			}
			if (other.IsExecuteKillAmplify)
			{
				IsExecuteKillAmplify = other.IsExecuteKillAmplify;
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
			case 392u:
				ElementType = input.ReadInt32();
				break;
			case 424u:
				Damage = input.ReadInt32();
				break;
			case 608u:
				ShieldCoverDamage = input.ReadInt32();
				break;
			case 784u:
				ElementDamageAtkId = (EAttributeType)input.ReadEnum();
				break;
			case 856u:
				DamageAtkId = (EAttributeType)input.ReadEnum();
				break;
			case 960u:
				ChangeLife = input.ReadInt32();
				break;
			case 976u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 1288u:
				PartId = input.ReadInt32();
				break;
			case 1488u:
				IsCrit = input.ReadBool();
				break;
			case 1576u:
				AttackerEntityId = input.ReadInt64();
				break;
			case 1800u:
				TargetEntityId = input.ReadInt64();
				break;
			case 1880u:
				KilledTarget = input.ReadBool();
				break;
			case 1888u:
				IsExecuteKillAmplify = input.ReadBool();
				break;
			case 1928u:
				ImmuneType = (EDamageImmune)input.ReadEnum();
				break;
			case 1944u:
				ElementDamage = input.ReadInt32();
				break;
			case 1968u:
				ChangeWeakness = input.ReadInt32();
				break;
			}
		}
	}
}
