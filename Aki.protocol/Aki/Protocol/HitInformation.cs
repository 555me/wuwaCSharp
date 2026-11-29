using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HitInformation : IMessage<HitInformation>, IMessage, IEquatable<HitInformation>, IDeepCloneable<HitInformation>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OriginatorFieldNumber = 1;

	private long originator_;

	public const int IdFieldNumber = 2;

	private long id_;

	public const int TargetIdFieldNumber = 3;

	private long targetId_;

	public const int BulletIdFieldNumber = 4;

	private long bulletId_;

	public const int HasBeHitDataFieldNumber = 5;

	private bool hasBeHitData_;

	public const int HitEffectPosFieldNumber = 6;

	private Vector hitEffectPos_;

	public const int HitEffectRotateFieldNumber = 7;

	private Rotator hitEffectRotate_;

	public const int IsShakeFieldNumber = 8;

	private bool isShake_;

	public const int HitPosFieldNumber = 9;

	private Vector hitPos_;

	public const int EnterFkFieldNumber = 10;

	private bool enterFk_;

	public const int IsHitWeaknessFieldNumber = 11;

	private bool isHitWeakness_;

	public const int IsTriggerCounterattackFieldNumber = 12;

	private bool isTriggerCounterattack_;

	public const int VictimRotationFieldNumber = 13;

	private Rotator victimRotation_;

	public const int IsChangeVictimRotationFieldNumber = 14;

	private bool isChangeVictimRotation_;

	public const int HitPartFieldNumber = 15;

	private string hitPart_ = "";

	public const int IsTriggerVisionCounterAttackFieldNumber = 16;

	private bool isTriggerVisionCounterAttack_;

	public const int SkillIdFieldNumber = 17;

	private long skillId_;

	public const int FightStateFieldNumber = 18;

	private int fightState_;

	public const int BeHitAnimFieldNumber = 19;

	private int beHitAnim_;

	public const int SourceFieldNumber = 20;

	private EBulletCreateSource source_;

	public const int PhantomSkillIdentifyFieldNumber = 21;

	private int phantomSkillIdentify_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Originator
	{
		get
		{
			return originator_;
		}
		set
		{
			originator_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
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
	public long TargetId
	{
		get
		{
			return targetId_;
		}
		set
		{
			targetId_ = value;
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
	public bool HasBeHitData
	{
		get
		{
			return hasBeHitData_;
		}
		set
		{
			hasBeHitData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector HitEffectPos
	{
		get
		{
			return hitEffectPos_;
		}
		set
		{
			hitEffectPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator HitEffectRotate
	{
		get
		{
			return hitEffectRotate_;
		}
		set
		{
			hitEffectRotate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShake
	{
		get
		{
			return isShake_;
		}
		set
		{
			isShake_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector HitPos
	{
		get
		{
			return hitPos_;
		}
		set
		{
			hitPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnterFk
	{
		get
		{
			return enterFk_;
		}
		set
		{
			enterFk_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsHitWeakness
	{
		get
		{
			return isHitWeakness_;
		}
		set
		{
			isHitWeakness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsTriggerCounterattack
	{
		get
		{
			return isTriggerCounterattack_;
		}
		set
		{
			isTriggerCounterattack_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator VictimRotation
	{
		get
		{
			return victimRotation_;
		}
		set
		{
			victimRotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsChangeVictimRotation
	{
		get
		{
			return isChangeVictimRotation_;
		}
		set
		{
			isChangeVictimRotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HitPart
	{
		get
		{
			return hitPart_;
		}
		set
		{
			hitPart_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsTriggerVisionCounterAttack
	{
		get
		{
			return isTriggerVisionCounterAttack_;
		}
		set
		{
			isTriggerVisionCounterAttack_ = value;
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
	public int FightState
	{
		get
		{
			return fightState_;
		}
		set
		{
			fightState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BeHitAnim
	{
		get
		{
			return beHitAnim_;
		}
		set
		{
			beHitAnim_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBulletCreateSource Source
	{
		get
		{
			return source_;
		}
		set
		{
			source_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomSkillIdentify
	{
		get
		{
			return phantomSkillIdentify_;
		}
		set
		{
			phantomSkillIdentify_ = value;
		}
	}

	public static HitInformation Create()
	{
		return new HitInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitInformation(HitInformation other)
		: this()
	{
		originator_ = other.originator_;
		id_ = other.id_;
		targetId_ = other.targetId_;
		bulletId_ = other.bulletId_;
		hasBeHitData_ = other.hasBeHitData_;
		hitEffectPos_ = ((other.hitEffectPos_ != null) ? other.hitEffectPos_.Clone() : null);
		hitEffectRotate_ = ((other.hitEffectRotate_ != null) ? other.hitEffectRotate_.Clone() : null);
		isShake_ = other.isShake_;
		hitPos_ = ((other.hitPos_ != null) ? other.hitPos_.Clone() : null);
		enterFk_ = other.enterFk_;
		isHitWeakness_ = other.isHitWeakness_;
		isTriggerCounterattack_ = other.isTriggerCounterattack_;
		victimRotation_ = ((other.victimRotation_ != null) ? other.victimRotation_.Clone() : null);
		isChangeVictimRotation_ = other.isChangeVictimRotation_;
		hitPart_ = other.hitPart_;
		isTriggerVisionCounterAttack_ = other.isTriggerVisionCounterAttack_;
		skillId_ = other.skillId_;
		fightState_ = other.fightState_;
		beHitAnim_ = other.beHitAnim_;
		source_ = other.source_;
		phantomSkillIdentify_ = other.phantomSkillIdentify_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HitInformation Clone()
	{
		return new HitInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HitInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HitInformation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Originator != other.Originator)
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (TargetId != other.TargetId)
		{
			return false;
		}
		if (BulletId != other.BulletId)
		{
			return false;
		}
		if (HasBeHitData != other.HasBeHitData)
		{
			return false;
		}
		if (!object.Equals(HitEffectPos, other.HitEffectPos))
		{
			return false;
		}
		if (!object.Equals(HitEffectRotate, other.HitEffectRotate))
		{
			return false;
		}
		if (IsShake != other.IsShake)
		{
			return false;
		}
		if (!object.Equals(HitPos, other.HitPos))
		{
			return false;
		}
		if (EnterFk != other.EnterFk)
		{
			return false;
		}
		if (IsHitWeakness != other.IsHitWeakness)
		{
			return false;
		}
		if (IsTriggerCounterattack != other.IsTriggerCounterattack)
		{
			return false;
		}
		if (!object.Equals(VictimRotation, other.VictimRotation))
		{
			return false;
		}
		if (IsChangeVictimRotation != other.IsChangeVictimRotation)
		{
			return false;
		}
		if (HitPart != other.HitPart)
		{
			return false;
		}
		if (IsTriggerVisionCounterAttack != other.IsTriggerVisionCounterAttack)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (FightState != other.FightState)
		{
			return false;
		}
		if (BeHitAnim != other.BeHitAnim)
		{
			return false;
		}
		if (Source != other.Source)
		{
			return false;
		}
		if (PhantomSkillIdentify != other.PhantomSkillIdentify)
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
		if (Originator != 0L)
		{
			num ^= Originator.GetHashCode();
		}
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (TargetId != 0L)
		{
			num ^= TargetId.GetHashCode();
		}
		if (BulletId != 0L)
		{
			num ^= BulletId.GetHashCode();
		}
		if (HasBeHitData)
		{
			num ^= HasBeHitData.GetHashCode();
		}
		if (hitEffectPos_ != null)
		{
			num ^= HitEffectPos.GetHashCode();
		}
		if (hitEffectRotate_ != null)
		{
			num ^= HitEffectRotate.GetHashCode();
		}
		if (IsShake)
		{
			num ^= IsShake.GetHashCode();
		}
		if (hitPos_ != null)
		{
			num ^= HitPos.GetHashCode();
		}
		if (EnterFk)
		{
			num ^= EnterFk.GetHashCode();
		}
		if (IsHitWeakness)
		{
			num ^= IsHitWeakness.GetHashCode();
		}
		if (IsTriggerCounterattack)
		{
			num ^= IsTriggerCounterattack.GetHashCode();
		}
		if (victimRotation_ != null)
		{
			num ^= VictimRotation.GetHashCode();
		}
		if (IsChangeVictimRotation)
		{
			num ^= IsChangeVictimRotation.GetHashCode();
		}
		if (HitPart.Length != 0)
		{
			num ^= HitPart.GetHashCode();
		}
		if (IsTriggerVisionCounterAttack)
		{
			num ^= IsTriggerVisionCounterAttack.GetHashCode();
		}
		if (SkillId != 0L)
		{
			num ^= SkillId.GetHashCode();
		}
		if (FightState != 0)
		{
			num ^= FightState.GetHashCode();
		}
		if (BeHitAnim != 0)
		{
			num ^= BeHitAnim.GetHashCode();
		}
		if (Source != EBulletCreateSource.NormalSource)
		{
			num ^= Source.GetHashCode();
		}
		if (PhantomSkillIdentify != 0)
		{
			num ^= PhantomSkillIdentify.GetHashCode();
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
		if (Originator != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(Originator);
		}
		if (Id != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(Id);
		}
		if (TargetId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(TargetId);
		}
		if (BulletId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(BulletId);
		}
		if (HasBeHitData)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(HasBeHitData);
		}
		if (hitEffectPos_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)HitEffectPos);
		}
		if (hitEffectRotate_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)HitEffectRotate);
		}
		if (IsShake)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsShake);
		}
		if (hitPos_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)HitPos);
		}
		if (EnterFk)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(EnterFk);
		}
		if (IsHitWeakness)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsHitWeakness);
		}
		if (IsTriggerCounterattack)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsTriggerCounterattack);
		}
		if (victimRotation_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)VictimRotation);
		}
		if (IsChangeVictimRotation)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsChangeVictimRotation);
		}
		if (HitPart.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(HitPart);
		}
		if (IsTriggerVisionCounterAttack)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteBool(IsTriggerVisionCounterAttack);
		}
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteInt64(SkillId);
		}
		if (FightState != 0)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt32(FightState);
		}
		if (BeHitAnim != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(BeHitAnim);
		}
		if (Source != EBulletCreateSource.NormalSource)
		{
			output.WriteRawTag((byte)160, (byte)1);
			output.WriteEnum((int)Source);
		}
		if (PhantomSkillIdentify != 0)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteInt32(PhantomSkillIdentify);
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
		if (Originator != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Originator);
		}
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (TargetId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetId);
		}
		if (BulletId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BulletId);
		}
		if (HasBeHitData)
		{
			num += 2;
		}
		if (hitEffectPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitEffectPos);
		}
		if (hitEffectRotate_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitEffectRotate);
		}
		if (IsShake)
		{
			num += 2;
		}
		if (hitPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HitPos);
		}
		if (EnterFk)
		{
			num += 2;
		}
		if (IsHitWeakness)
		{
			num += 2;
		}
		if (IsTriggerCounterattack)
		{
			num += 2;
		}
		if (victimRotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VictimRotation);
		}
		if (IsChangeVictimRotation)
		{
			num += 2;
		}
		if (HitPart.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HitPart);
		}
		if (IsTriggerVisionCounterAttack)
		{
			num += 3;
		}
		if (SkillId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (FightState != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FightState);
		}
		if (BeHitAnim != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BeHitAnim);
		}
		if (Source != EBulletCreateSource.NormalSource)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)Source);
		}
		if (PhantomSkillIdentify != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PhantomSkillIdentify);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HitInformation other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Originator != 0L)
		{
			Originator = other.Originator;
		}
		if (other.Id != 0L)
		{
			Id = other.Id;
		}
		if (other.TargetId != 0L)
		{
			TargetId = other.TargetId;
		}
		if (other.BulletId != 0L)
		{
			BulletId = other.BulletId;
		}
		if (other.HasBeHitData)
		{
			HasBeHitData = other.HasBeHitData;
		}
		if (other.hitEffectPos_ != null)
		{
			if (hitEffectPos_ == null)
			{
				HitEffectPos = new Vector();
			}
			HitEffectPos.MergeFrom(other.HitEffectPos);
		}
		if (other.hitEffectRotate_ != null)
		{
			if (hitEffectRotate_ == null)
			{
				HitEffectRotate = new Rotator();
			}
			HitEffectRotate.MergeFrom(other.HitEffectRotate);
		}
		if (other.IsShake)
		{
			IsShake = other.IsShake;
		}
		if (other.hitPos_ != null)
		{
			if (hitPos_ == null)
			{
				HitPos = new Vector();
			}
			HitPos.MergeFrom(other.HitPos);
		}
		if (other.EnterFk)
		{
			EnterFk = other.EnterFk;
		}
		if (other.IsHitWeakness)
		{
			IsHitWeakness = other.IsHitWeakness;
		}
		if (other.IsTriggerCounterattack)
		{
			IsTriggerCounterattack = other.IsTriggerCounterattack;
		}
		if (other.victimRotation_ != null)
		{
			if (victimRotation_ == null)
			{
				VictimRotation = new Rotator();
			}
			VictimRotation.MergeFrom(other.VictimRotation);
		}
		if (other.IsChangeVictimRotation)
		{
			IsChangeVictimRotation = other.IsChangeVictimRotation;
		}
		if (other.HitPart.Length != 0)
		{
			HitPart = other.HitPart;
		}
		if (other.IsTriggerVisionCounterAttack)
		{
			IsTriggerVisionCounterAttack = other.IsTriggerVisionCounterAttack;
		}
		if (other.SkillId != 0L)
		{
			SkillId = other.SkillId;
		}
		if (other.FightState != 0)
		{
			FightState = other.FightState;
		}
		if (other.BeHitAnim != 0)
		{
			BeHitAnim = other.BeHitAnim;
		}
		if (other.Source != EBulletCreateSource.NormalSource)
		{
			Source = other.Source;
		}
		if (other.PhantomSkillIdentify != 0)
		{
			PhantomSkillIdentify = other.PhantomSkillIdentify;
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
			case 8u:
				Originator = input.ReadInt64();
				break;
			case 16u:
				Id = input.ReadInt64();
				break;
			case 24u:
				TargetId = input.ReadInt64();
				break;
			case 32u:
				BulletId = input.ReadInt64();
				break;
			case 40u:
				HasBeHitData = input.ReadBool();
				break;
			case 50u:
				if (hitEffectPos_ == null)
				{
					HitEffectPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)HitEffectPos);
				break;
			case 58u:
				if (hitEffectRotate_ == null)
				{
					HitEffectRotate = new Rotator();
				}
				input.ReadMessage((IMessage)(object)HitEffectRotate);
				break;
			case 64u:
				IsShake = input.ReadBool();
				break;
			case 74u:
				if (hitPos_ == null)
				{
					HitPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)HitPos);
				break;
			case 80u:
				EnterFk = input.ReadBool();
				break;
			case 88u:
				IsHitWeakness = input.ReadBool();
				break;
			case 96u:
				IsTriggerCounterattack = input.ReadBool();
				break;
			case 106u:
				if (victimRotation_ == null)
				{
					VictimRotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)VictimRotation);
				break;
			case 112u:
				IsChangeVictimRotation = input.ReadBool();
				break;
			case 122u:
				HitPart = input.ReadString();
				break;
			case 128u:
				IsTriggerVisionCounterAttack = input.ReadBool();
				break;
			case 136u:
				SkillId = input.ReadInt64();
				break;
			case 144u:
				FightState = input.ReadInt32();
				break;
			case 152u:
				BeHitAnim = input.ReadInt32();
				break;
			case 160u:
				Source = (EBulletCreateSource)input.ReadEnum();
				break;
			case 168u:
				PhantomSkillIdentify = input.ReadInt32();
				break;
			}
		}
	}
}
