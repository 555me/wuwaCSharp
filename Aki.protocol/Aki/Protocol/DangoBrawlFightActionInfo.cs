using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionInfo : IMessage<DangoBrawlFightActionInfo>, IMessage, IEquatable<DangoBrawlFightActionInfo>, IDeepCloneable<DangoBrawlFightActionInfo>, IBufferMessage
{
	public enum BodyOneofCase
	{
		None = 0,
		SkillCast = 3,
		FatigueDamage = 4,
		BuffChange = 5,
		BuffRemove = 6,
		AttrChange = 7,
		Death = 8,
		BuffTick = 9,
		Heal = 10,
		ReflectDamage = 11,
		WeaponStop = 12,
		ShieldAdd = 13,
		Lifesteal = 14,
		EffectShow = 15,
		InitWeaponCd = 16
	}

	private static readonly MessageParser<DangoBrawlFightActionInfo> _parser = new MessageParser<DangoBrawlFightActionInfo>((Func<DangoBrawlFightActionInfo>)(() => new DangoBrawlFightActionInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TimeMsFieldNumber = 1;

	private int timeMs_;

	public const int ActionGroupUIdFieldNumber = 2;

	private int actionGroupUId_;

	public const int SkillCastFieldNumber = 3;

	public const int FatigueDamageFieldNumber = 4;

	public const int BuffChangeFieldNumber = 5;

	public const int BuffRemoveFieldNumber = 6;

	public const int AttrChangeFieldNumber = 7;

	public const int DeathFieldNumber = 8;

	public const int BuffTickFieldNumber = 9;

	public const int HealFieldNumber = 10;

	public const int ReflectDamageFieldNumber = 11;

	public const int WeaponStopFieldNumber = 12;

	public const int ShieldAddFieldNumber = 13;

	public const int LifestealFieldNumber = 14;

	public const int EffectShowFieldNumber = 15;

	public const int InitWeaponCdFieldNumber = 16;

	private object body_;

	private BodyOneofCase bodyCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlFightActionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TimeMs
	{
		get
		{
			return timeMs_;
		}
		set
		{
			timeMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActionGroupUId
	{
		get
		{
			return actionGroupUId_;
		}
		set
		{
			actionGroupUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionSkillCastInfo SkillCast
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.SkillCast)
			{
				return null;
			}
			return (DangoBrawlFightActionSkillCastInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.SkillCast : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionFatigueDamageInfo FatigueDamage
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.FatigueDamage)
			{
				return null;
			}
			return (DangoBrawlFightActionFatigueDamageInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.FatigueDamage : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffChangeInfo BuffChange
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.BuffChange)
			{
				return null;
			}
			return (DangoBrawlFightActionBuffChangeInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.BuffChange : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffRemoveInfo BuffRemove
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.BuffRemove)
			{
				return null;
			}
			return (DangoBrawlFightActionBuffRemoveInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.BuffRemove : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionAttrChangeInfo AttrChange
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.AttrChange)
			{
				return null;
			}
			return (DangoBrawlFightActionAttrChangeInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.AttrChange : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionDeathInfo Death
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.Death)
			{
				return null;
			}
			return (DangoBrawlFightActionDeathInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.Death : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffTickInfo BuffTick
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.BuffTick)
			{
				return null;
			}
			return (DangoBrawlFightActionBuffTickInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.BuffTick : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionHealInfo Heal
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.Heal)
			{
				return null;
			}
			return (DangoBrawlFightActionHealInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.Heal : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionReflectDamageInfo ReflectDamage
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.ReflectDamage)
			{
				return null;
			}
			return (DangoBrawlFightActionReflectDamageInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.ReflectDamage : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionWeaponStopInfo WeaponStop
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.WeaponStop)
			{
				return null;
			}
			return (DangoBrawlFightActionWeaponStopInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.WeaponStop : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionShieldAddInfo ShieldAdd
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.ShieldAdd)
			{
				return null;
			}
			return (DangoBrawlFightActionShieldAddInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.ShieldAdd : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionLifestealInfo Lifesteal
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.Lifesteal)
			{
				return null;
			}
			return (DangoBrawlFightActionLifestealInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.Lifesteal : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionEffectShowInfo EffectShow
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.EffectShow)
			{
				return null;
			}
			return (DangoBrawlFightActionEffectShowInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.EffectShow : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionInitWeaponCdInfo InitWeaponCd
	{
		get
		{
			if (bodyCase_ != BodyOneofCase.InitWeaponCd)
			{
				return null;
			}
			return (DangoBrawlFightActionInitWeaponCdInfo)body_;
		}
		set
		{
			body_ = value;
			bodyCase_ = ((value != null) ? BodyOneofCase.InitWeaponCd : BodyOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BodyOneofCase BodyCase => bodyCase_;

	public static DangoBrawlFightActionInfo Create()
	{
		return new DangoBrawlFightActionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionInfo(DangoBrawlFightActionInfo other)
		: this()
	{
		timeMs_ = other.timeMs_;
		actionGroupUId_ = other.actionGroupUId_;
		switch (other.BodyCase)
		{
		case BodyOneofCase.SkillCast:
			SkillCast = other.SkillCast.Clone();
			break;
		case BodyOneofCase.FatigueDamage:
			FatigueDamage = other.FatigueDamage.Clone();
			break;
		case BodyOneofCase.BuffChange:
			BuffChange = other.BuffChange.Clone();
			break;
		case BodyOneofCase.BuffRemove:
			BuffRemove = other.BuffRemove.Clone();
			break;
		case BodyOneofCase.AttrChange:
			AttrChange = other.AttrChange.Clone();
			break;
		case BodyOneofCase.Death:
			Death = other.Death.Clone();
			break;
		case BodyOneofCase.BuffTick:
			BuffTick = other.BuffTick.Clone();
			break;
		case BodyOneofCase.Heal:
			Heal = other.Heal.Clone();
			break;
		case BodyOneofCase.ReflectDamage:
			ReflectDamage = other.ReflectDamage.Clone();
			break;
		case BodyOneofCase.WeaponStop:
			WeaponStop = other.WeaponStop.Clone();
			break;
		case BodyOneofCase.ShieldAdd:
			ShieldAdd = other.ShieldAdd.Clone();
			break;
		case BodyOneofCase.Lifesteal:
			Lifesteal = other.Lifesteal.Clone();
			break;
		case BodyOneofCase.EffectShow:
			EffectShow = other.EffectShow.Clone();
			break;
		case BodyOneofCase.InitWeaponCd:
			InitWeaponCd = other.InitWeaponCd.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionInfo Clone()
	{
		return new DangoBrawlFightActionInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBody()
	{
		bodyCase_ = BodyOneofCase.None;
		body_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TimeMs != other.TimeMs)
		{
			return false;
		}
		if (ActionGroupUId != other.ActionGroupUId)
		{
			return false;
		}
		if (!object.Equals(SkillCast, other.SkillCast))
		{
			return false;
		}
		if (!object.Equals(FatigueDamage, other.FatigueDamage))
		{
			return false;
		}
		if (!object.Equals(BuffChange, other.BuffChange))
		{
			return false;
		}
		if (!object.Equals(BuffRemove, other.BuffRemove))
		{
			return false;
		}
		if (!object.Equals(AttrChange, other.AttrChange))
		{
			return false;
		}
		if (!object.Equals(Death, other.Death))
		{
			return false;
		}
		if (!object.Equals(BuffTick, other.BuffTick))
		{
			return false;
		}
		if (!object.Equals(Heal, other.Heal))
		{
			return false;
		}
		if (!object.Equals(ReflectDamage, other.ReflectDamage))
		{
			return false;
		}
		if (!object.Equals(WeaponStop, other.WeaponStop))
		{
			return false;
		}
		if (!object.Equals(ShieldAdd, other.ShieldAdd))
		{
			return false;
		}
		if (!object.Equals(Lifesteal, other.Lifesteal))
		{
			return false;
		}
		if (!object.Equals(EffectShow, other.EffectShow))
		{
			return false;
		}
		if (!object.Equals(InitWeaponCd, other.InitWeaponCd))
		{
			return false;
		}
		if (BodyCase != other.BodyCase)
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
		if (TimeMs != 0)
		{
			num ^= TimeMs.GetHashCode();
		}
		if (ActionGroupUId != 0)
		{
			num ^= ActionGroupUId.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.SkillCast)
		{
			num ^= SkillCast.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.FatigueDamage)
		{
			num ^= FatigueDamage.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.BuffChange)
		{
			num ^= BuffChange.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.BuffRemove)
		{
			num ^= BuffRemove.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.AttrChange)
		{
			num ^= AttrChange.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.Death)
		{
			num ^= Death.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.BuffTick)
		{
			num ^= BuffTick.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.Heal)
		{
			num ^= Heal.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.ReflectDamage)
		{
			num ^= ReflectDamage.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.WeaponStop)
		{
			num ^= WeaponStop.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.ShieldAdd)
		{
			num ^= ShieldAdd.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.Lifesteal)
		{
			num ^= Lifesteal.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.EffectShow)
		{
			num ^= EffectShow.GetHashCode();
		}
		if (bodyCase_ == BodyOneofCase.InitWeaponCd)
		{
			num ^= InitWeaponCd.GetHashCode();
		}
		num ^= (int)bodyCase_;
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
		if (TimeMs != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TimeMs);
		}
		if (ActionGroupUId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ActionGroupUId);
		}
		if (bodyCase_ == BodyOneofCase.SkillCast)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)SkillCast);
		}
		if (bodyCase_ == BodyOneofCase.FatigueDamage)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)FatigueDamage);
		}
		if (bodyCase_ == BodyOneofCase.BuffChange)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)BuffChange);
		}
		if (bodyCase_ == BodyOneofCase.BuffRemove)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)BuffRemove);
		}
		if (bodyCase_ == BodyOneofCase.AttrChange)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)AttrChange);
		}
		if (bodyCase_ == BodyOneofCase.Death)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Death);
		}
		if (bodyCase_ == BodyOneofCase.BuffTick)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)BuffTick);
		}
		if (bodyCase_ == BodyOneofCase.Heal)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Heal);
		}
		if (bodyCase_ == BodyOneofCase.ReflectDamage)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ReflectDamage);
		}
		if (bodyCase_ == BodyOneofCase.WeaponStop)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)WeaponStop);
		}
		if (bodyCase_ == BodyOneofCase.ShieldAdd)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)ShieldAdd);
		}
		if (bodyCase_ == BodyOneofCase.Lifesteal)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)Lifesteal);
		}
		if (bodyCase_ == BodyOneofCase.EffectShow)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)EffectShow);
		}
		if (bodyCase_ == BodyOneofCase.InitWeaponCd)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)InitWeaponCd);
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
		if (TimeMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeMs);
		}
		if (ActionGroupUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionGroupUId);
		}
		if (bodyCase_ == BodyOneofCase.SkillCast)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillCast);
		}
		if (bodyCase_ == BodyOneofCase.FatigueDamage)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FatigueDamage);
		}
		if (bodyCase_ == BodyOneofCase.BuffChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffChange);
		}
		if (bodyCase_ == BodyOneofCase.BuffRemove)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffRemove);
		}
		if (bodyCase_ == BodyOneofCase.AttrChange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AttrChange);
		}
		if (bodyCase_ == BodyOneofCase.Death)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Death);
		}
		if (bodyCase_ == BodyOneofCase.BuffTick)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuffTick);
		}
		if (bodyCase_ == BodyOneofCase.Heal)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Heal);
		}
		if (bodyCase_ == BodyOneofCase.ReflectDamage)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ReflectDamage);
		}
		if (bodyCase_ == BodyOneofCase.WeaponStop)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WeaponStop);
		}
		if (bodyCase_ == BodyOneofCase.ShieldAdd)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShieldAdd);
		}
		if (bodyCase_ == BodyOneofCase.Lifesteal)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Lifesteal);
		}
		if (bodyCase_ == BodyOneofCase.EffectShow)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EffectShow);
		}
		if (bodyCase_ == BodyOneofCase.InitWeaponCd)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InitWeaponCd);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TimeMs != 0)
		{
			TimeMs = other.TimeMs;
		}
		if (other.ActionGroupUId != 0)
		{
			ActionGroupUId = other.ActionGroupUId;
		}
		switch (other.BodyCase)
		{
		case BodyOneofCase.SkillCast:
			if (SkillCast == null)
			{
				SkillCast = new DangoBrawlFightActionSkillCastInfo();
			}
			SkillCast.MergeFrom(other.SkillCast);
			break;
		case BodyOneofCase.FatigueDamage:
			if (FatigueDamage == null)
			{
				FatigueDamage = new DangoBrawlFightActionFatigueDamageInfo();
			}
			FatigueDamage.MergeFrom(other.FatigueDamage);
			break;
		case BodyOneofCase.BuffChange:
			if (BuffChange == null)
			{
				BuffChange = new DangoBrawlFightActionBuffChangeInfo();
			}
			BuffChange.MergeFrom(other.BuffChange);
			break;
		case BodyOneofCase.BuffRemove:
			if (BuffRemove == null)
			{
				BuffRemove = new DangoBrawlFightActionBuffRemoveInfo();
			}
			BuffRemove.MergeFrom(other.BuffRemove);
			break;
		case BodyOneofCase.AttrChange:
			if (AttrChange == null)
			{
				AttrChange = new DangoBrawlFightActionAttrChangeInfo();
			}
			AttrChange.MergeFrom(other.AttrChange);
			break;
		case BodyOneofCase.Death:
			if (Death == null)
			{
				Death = new DangoBrawlFightActionDeathInfo();
			}
			Death.MergeFrom(other.Death);
			break;
		case BodyOneofCase.BuffTick:
			if (BuffTick == null)
			{
				BuffTick = new DangoBrawlFightActionBuffTickInfo();
			}
			BuffTick.MergeFrom(other.BuffTick);
			break;
		case BodyOneofCase.Heal:
			if (Heal == null)
			{
				Heal = new DangoBrawlFightActionHealInfo();
			}
			Heal.MergeFrom(other.Heal);
			break;
		case BodyOneofCase.ReflectDamage:
			if (ReflectDamage == null)
			{
				ReflectDamage = new DangoBrawlFightActionReflectDamageInfo();
			}
			ReflectDamage.MergeFrom(other.ReflectDamage);
			break;
		case BodyOneofCase.WeaponStop:
			if (WeaponStop == null)
			{
				WeaponStop = new DangoBrawlFightActionWeaponStopInfo();
			}
			WeaponStop.MergeFrom(other.WeaponStop);
			break;
		case BodyOneofCase.ShieldAdd:
			if (ShieldAdd == null)
			{
				ShieldAdd = new DangoBrawlFightActionShieldAddInfo();
			}
			ShieldAdd.MergeFrom(other.ShieldAdd);
			break;
		case BodyOneofCase.Lifesteal:
			if (Lifesteal == null)
			{
				Lifesteal = new DangoBrawlFightActionLifestealInfo();
			}
			Lifesteal.MergeFrom(other.Lifesteal);
			break;
		case BodyOneofCase.EffectShow:
			if (EffectShow == null)
			{
				EffectShow = new DangoBrawlFightActionEffectShowInfo();
			}
			EffectShow.MergeFrom(other.EffectShow);
			break;
		case BodyOneofCase.InitWeaponCd:
			if (InitWeaponCd == null)
			{
				InitWeaponCd = new DangoBrawlFightActionInitWeaponCdInfo();
			}
			InitWeaponCd.MergeFrom(other.InitWeaponCd);
			break;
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
				TimeMs = input.ReadInt32();
				break;
			case 16u:
				ActionGroupUId = input.ReadInt32();
				break;
			case 26u:
			{
				DangoBrawlFightActionSkillCastInfo dangoBrawlFightActionSkillCastInfo = new DangoBrawlFightActionSkillCastInfo();
				if (bodyCase_ == BodyOneofCase.SkillCast)
				{
					dangoBrawlFightActionSkillCastInfo.MergeFrom(SkillCast);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionSkillCastInfo);
				SkillCast = dangoBrawlFightActionSkillCastInfo;
				break;
			}
			case 34u:
			{
				DangoBrawlFightActionFatigueDamageInfo dangoBrawlFightActionFatigueDamageInfo = new DangoBrawlFightActionFatigueDamageInfo();
				if (bodyCase_ == BodyOneofCase.FatigueDamage)
				{
					dangoBrawlFightActionFatigueDamageInfo.MergeFrom(FatigueDamage);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionFatigueDamageInfo);
				FatigueDamage = dangoBrawlFightActionFatigueDamageInfo;
				break;
			}
			case 42u:
			{
				DangoBrawlFightActionBuffChangeInfo dangoBrawlFightActionBuffChangeInfo = new DangoBrawlFightActionBuffChangeInfo();
				if (bodyCase_ == BodyOneofCase.BuffChange)
				{
					dangoBrawlFightActionBuffChangeInfo.MergeFrom(BuffChange);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionBuffChangeInfo);
				BuffChange = dangoBrawlFightActionBuffChangeInfo;
				break;
			}
			case 50u:
			{
				DangoBrawlFightActionBuffRemoveInfo dangoBrawlFightActionBuffRemoveInfo = new DangoBrawlFightActionBuffRemoveInfo();
				if (bodyCase_ == BodyOneofCase.BuffRemove)
				{
					dangoBrawlFightActionBuffRemoveInfo.MergeFrom(BuffRemove);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionBuffRemoveInfo);
				BuffRemove = dangoBrawlFightActionBuffRemoveInfo;
				break;
			}
			case 58u:
			{
				DangoBrawlFightActionAttrChangeInfo dangoBrawlFightActionAttrChangeInfo = new DangoBrawlFightActionAttrChangeInfo();
				if (bodyCase_ == BodyOneofCase.AttrChange)
				{
					dangoBrawlFightActionAttrChangeInfo.MergeFrom(AttrChange);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionAttrChangeInfo);
				AttrChange = dangoBrawlFightActionAttrChangeInfo;
				break;
			}
			case 66u:
			{
				DangoBrawlFightActionDeathInfo dangoBrawlFightActionDeathInfo = new DangoBrawlFightActionDeathInfo();
				if (bodyCase_ == BodyOneofCase.Death)
				{
					dangoBrawlFightActionDeathInfo.MergeFrom(Death);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionDeathInfo);
				Death = dangoBrawlFightActionDeathInfo;
				break;
			}
			case 74u:
			{
				DangoBrawlFightActionBuffTickInfo dangoBrawlFightActionBuffTickInfo = new DangoBrawlFightActionBuffTickInfo();
				if (bodyCase_ == BodyOneofCase.BuffTick)
				{
					dangoBrawlFightActionBuffTickInfo.MergeFrom(BuffTick);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionBuffTickInfo);
				BuffTick = dangoBrawlFightActionBuffTickInfo;
				break;
			}
			case 82u:
			{
				DangoBrawlFightActionHealInfo dangoBrawlFightActionHealInfo = new DangoBrawlFightActionHealInfo();
				if (bodyCase_ == BodyOneofCase.Heal)
				{
					dangoBrawlFightActionHealInfo.MergeFrom(Heal);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionHealInfo);
				Heal = dangoBrawlFightActionHealInfo;
				break;
			}
			case 90u:
			{
				DangoBrawlFightActionReflectDamageInfo dangoBrawlFightActionReflectDamageInfo = new DangoBrawlFightActionReflectDamageInfo();
				if (bodyCase_ == BodyOneofCase.ReflectDamage)
				{
					dangoBrawlFightActionReflectDamageInfo.MergeFrom(ReflectDamage);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionReflectDamageInfo);
				ReflectDamage = dangoBrawlFightActionReflectDamageInfo;
				break;
			}
			case 98u:
			{
				DangoBrawlFightActionWeaponStopInfo dangoBrawlFightActionWeaponStopInfo = new DangoBrawlFightActionWeaponStopInfo();
				if (bodyCase_ == BodyOneofCase.WeaponStop)
				{
					dangoBrawlFightActionWeaponStopInfo.MergeFrom(WeaponStop);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionWeaponStopInfo);
				WeaponStop = dangoBrawlFightActionWeaponStopInfo;
				break;
			}
			case 106u:
			{
				DangoBrawlFightActionShieldAddInfo dangoBrawlFightActionShieldAddInfo = new DangoBrawlFightActionShieldAddInfo();
				if (bodyCase_ == BodyOneofCase.ShieldAdd)
				{
					dangoBrawlFightActionShieldAddInfo.MergeFrom(ShieldAdd);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionShieldAddInfo);
				ShieldAdd = dangoBrawlFightActionShieldAddInfo;
				break;
			}
			case 114u:
			{
				DangoBrawlFightActionLifestealInfo dangoBrawlFightActionLifestealInfo = new DangoBrawlFightActionLifestealInfo();
				if (bodyCase_ == BodyOneofCase.Lifesteal)
				{
					dangoBrawlFightActionLifestealInfo.MergeFrom(Lifesteal);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionLifestealInfo);
				Lifesteal = dangoBrawlFightActionLifestealInfo;
				break;
			}
			case 122u:
			{
				DangoBrawlFightActionEffectShowInfo dangoBrawlFightActionEffectShowInfo = new DangoBrawlFightActionEffectShowInfo();
				if (bodyCase_ == BodyOneofCase.EffectShow)
				{
					dangoBrawlFightActionEffectShowInfo.MergeFrom(EffectShow);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionEffectShowInfo);
				EffectShow = dangoBrawlFightActionEffectShowInfo;
				break;
			}
			case 130u:
			{
				DangoBrawlFightActionInitWeaponCdInfo dangoBrawlFightActionInitWeaponCdInfo = new DangoBrawlFightActionInitWeaponCdInfo();
				if (bodyCase_ == BodyOneofCase.InitWeaponCd)
				{
					dangoBrawlFightActionInitWeaponCdInfo.MergeFrom(InitWeaponCd);
				}
				input.ReadMessage((IMessage)(object)dangoBrawlFightActionInitWeaponCdInfo);
				InitWeaponCd = dangoBrawlFightActionInitWeaponCdInfo;
				break;
			}
			}
		}
	}
}
