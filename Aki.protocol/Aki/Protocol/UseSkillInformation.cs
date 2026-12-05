using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class UseSkillInformation : IMessage<UseSkillInformation>, IMessage, IEquatable<UseSkillInformation>, IDeepCloneable<UseSkillInformation>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 1;

	private CombatCommon combatCommon_;

	public const int IdFieldNumber = 2;

	private long id_;

	public const int SkillIdFieldNumber = 3;

	private long skillId_;

	public const int MovementInformationFieldNumber = 4;

	private MovementInformation movementInformation_;

	public const int LocationFieldNumber = 5;

	private Vector location_;

	public const int TargetIdFieldNumber = 6;

	private long targetId_;

	public const int TimeStampFieldNumber = 7;

	private float timeStamp_;

	public const int IsSpecialSkillFieldNumber = 8;

	private bool isSpecialSkill_;

	public const int DurationFieldNumber = 9;

	private int duration_;

	public const int SkillInterruptLevelFieldNumber = 10;

	private int skillInterruptLevel_;

	public const int FightStateFieldNumber = 11;

	private int fightState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon CombatCommon
	{
		get
		{
			return combatCommon_;
		}
		set
		{
			combatCommon_ = value;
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
	public MovementInformation MovementInformation
	{
		get
		{
			return movementInformation_;
		}
		set
		{
			movementInformation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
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
	public float TimeStamp
	{
		get
		{
			return timeStamp_;
		}
		set
		{
			timeStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSpecialSkill
	{
		get
		{
			return isSpecialSkill_;
		}
		set
		{
			isSpecialSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Duration
	{
		get
		{
			return duration_;
		}
		set
		{
			duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillInterruptLevel
	{
		get
		{
			return skillInterruptLevel_;
		}
		set
		{
			skillInterruptLevel_ = value;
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

	public static UseSkillInformation Create()
	{
		return new UseSkillInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillInformation(UseSkillInformation other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		id_ = other.id_;
		skillId_ = other.skillId_;
		movementInformation_ = ((other.movementInformation_ != null) ? other.movementInformation_.Clone() : null);
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		targetId_ = other.targetId_;
		timeStamp_ = other.timeStamp_;
		isSpecialSkill_ = other.isSpecialSkill_;
		duration_ = other.duration_;
		skillInterruptLevel_ = other.skillInterruptLevel_;
		fightState_ = other.fightState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillInformation Clone()
	{
		return new UseSkillInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UseSkillInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UseSkillInformation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombatCommon, other.CombatCommon))
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (!object.Equals(MovementInformation, other.MovementInformation))
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (TargetId != other.TargetId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TimeStamp, other.TimeStamp))
		{
			return false;
		}
		if (IsSpecialSkill != other.IsSpecialSkill)
		{
			return false;
		}
		if (Duration != other.Duration)
		{
			return false;
		}
		if (SkillInterruptLevel != other.SkillInterruptLevel)
		{
			return false;
		}
		if (FightState != other.FightState)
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
		if (combatCommon_ != null)
		{
			num ^= CombatCommon.GetHashCode();
		}
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (SkillId != 0L)
		{
			num ^= SkillId.GetHashCode();
		}
		if (movementInformation_ != null)
		{
			num ^= MovementInformation.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (TargetId != 0L)
		{
			num ^= TargetId.GetHashCode();
		}
		if (TimeStamp != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TimeStamp);
		}
		if (IsSpecialSkill)
		{
			num ^= IsSpecialSkill.GetHashCode();
		}
		if (Duration != 0)
		{
			num ^= Duration.GetHashCode();
		}
		if (SkillInterruptLevel != 0)
		{
			num ^= SkillInterruptLevel.GetHashCode();
		}
		if (FightState != 0)
		{
			num ^= FightState.GetHashCode();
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
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		if (Id != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(Id);
		}
		if (SkillId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(SkillId);
		}
		if (movementInformation_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)MovementInformation);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (TargetId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(TargetId);
		}
		if (TimeStamp != 0f)
		{
			output.WriteRawTag((byte)61);
			output.WriteFloat(TimeStamp);
		}
		if (IsSpecialSkill)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsSpecialSkill);
		}
		if (Duration != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Duration);
		}
		if (SkillInterruptLevel != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(SkillInterruptLevel);
		}
		if (FightState != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(FightState);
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
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (SkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SkillId);
		}
		if (movementInformation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MovementInformation);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (TargetId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetId);
		}
		if (TimeStamp != 0f)
		{
			num += 5;
		}
		if (IsSpecialSkill)
		{
			num += 2;
		}
		if (Duration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Duration);
		}
		if (SkillInterruptLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillInterruptLevel);
		}
		if (FightState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UseSkillInformation other)
	{
		if (other == null)
		{
			return;
		}
		if (other.combatCommon_ != null)
		{
			if (combatCommon_ == null)
			{
				CombatCommon = new CombatCommon();
			}
			CombatCommon.MergeFrom(other.CombatCommon);
		}
		if (other.Id != 0L)
		{
			Id = other.Id;
		}
		if (other.SkillId != 0L)
		{
			SkillId = other.SkillId;
		}
		if (other.movementInformation_ != null)
		{
			if (movementInformation_ == null)
			{
				MovementInformation = new MovementInformation();
			}
			MovementInformation.MergeFrom(other.MovementInformation);
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.TargetId != 0L)
		{
			TargetId = other.TargetId;
		}
		if (other.TimeStamp != 0f)
		{
			TimeStamp = other.TimeStamp;
		}
		if (other.IsSpecialSkill)
		{
			IsSpecialSkill = other.IsSpecialSkill;
		}
		if (other.Duration != 0)
		{
			Duration = other.Duration;
		}
		if (other.SkillInterruptLevel != 0)
		{
			SkillInterruptLevel = other.SkillInterruptLevel;
		}
		if (other.FightState != 0)
		{
			FightState = other.FightState;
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
			case 10u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 16u:
				Id = input.ReadInt64();
				break;
			case 24u:
				SkillId = input.ReadInt64();
				break;
			case 34u:
				if (movementInformation_ == null)
				{
					MovementInformation = new MovementInformation();
				}
				input.ReadMessage((IMessage)(object)MovementInformation);
				break;
			case 42u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 48u:
				TargetId = input.ReadInt64();
				break;
			case 61u:
				TimeStamp = input.ReadFloat();
				break;
			case 64u:
				IsSpecialSkill = input.ReadBool();
				break;
			case 72u:
				Duration = input.ReadInt32();
				break;
			case 80u:
				SkillInterruptLevel = input.ReadInt32();
				break;
			case 88u:
				FightState = input.ReadInt32();
				break;
			}
		}
	}
}
