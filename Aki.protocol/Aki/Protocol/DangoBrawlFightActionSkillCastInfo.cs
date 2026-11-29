using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionSkillCastInfo : IMessage<DangoBrawlFightActionSkillCastInfo>, IMessage, IEquatable<DangoBrawlFightActionSkillCastInfo>, IDeepCloneable<DangoBrawlFightActionSkillCastInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SourceFighterUIdFieldNumber = 1;

	private int sourceFighterUId_;

	public const int SkillConfigIdFieldNumber = 2;

	private int skillConfigId_;

	public const int WeaponItemIdFieldNumber = 3;

	private int weaponItemId_;

	public const int TargetFighterUIdFieldNumber = 4;

	private int targetFighterUId_;

	public const int DamageInfoFieldNumber = 5;

	private DangoBrawlDamageInfo damageInfo_;

	public const int WeaponItemUIdFieldNumber = 6;

	private int weaponItemUId_;

	public const int NextReadyMsFieldNumber = 7;

	private int nextReadyMs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourceFighterUId
	{
		get
		{
			return sourceFighterUId_;
		}
		set
		{
			sourceFighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillConfigId
	{
		get
		{
			return skillConfigId_;
		}
		set
		{
			skillConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponItemId
	{
		get
		{
			return weaponItemId_;
		}
		set
		{
			weaponItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetFighterUId
	{
		get
		{
			return targetFighterUId_;
		}
		set
		{
			targetFighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageInfo DamageInfo
	{
		get
		{
			return damageInfo_;
		}
		set
		{
			damageInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponItemUId
	{
		get
		{
			return weaponItemUId_;
		}
		set
		{
			weaponItemUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NextReadyMs
	{
		get
		{
			return nextReadyMs_;
		}
		set
		{
			nextReadyMs_ = value;
		}
	}

	public static DangoBrawlFightActionSkillCastInfo Create()
	{
		return new DangoBrawlFightActionSkillCastInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionSkillCastInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionSkillCastInfo(DangoBrawlFightActionSkillCastInfo other)
		: this()
	{
		sourceFighterUId_ = other.sourceFighterUId_;
		skillConfigId_ = other.skillConfigId_;
		weaponItemId_ = other.weaponItemId_;
		targetFighterUId_ = other.targetFighterUId_;
		damageInfo_ = ((other.damageInfo_ != null) ? other.damageInfo_.Clone() : null);
		weaponItemUId_ = other.weaponItemUId_;
		nextReadyMs_ = other.nextReadyMs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionSkillCastInfo Clone()
	{
		return new DangoBrawlFightActionSkillCastInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionSkillCastInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionSkillCastInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SourceFighterUId != other.SourceFighterUId)
		{
			return false;
		}
		if (SkillConfigId != other.SkillConfigId)
		{
			return false;
		}
		if (WeaponItemId != other.WeaponItemId)
		{
			return false;
		}
		if (TargetFighterUId != other.TargetFighterUId)
		{
			return false;
		}
		if (!object.Equals(DamageInfo, other.DamageInfo))
		{
			return false;
		}
		if (WeaponItemUId != other.WeaponItemUId)
		{
			return false;
		}
		if (NextReadyMs != other.NextReadyMs)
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
		if (SourceFighterUId != 0)
		{
			num ^= SourceFighterUId.GetHashCode();
		}
		if (SkillConfigId != 0)
		{
			num ^= SkillConfigId.GetHashCode();
		}
		if (WeaponItemId != 0)
		{
			num ^= WeaponItemId.GetHashCode();
		}
		if (TargetFighterUId != 0)
		{
			num ^= TargetFighterUId.GetHashCode();
		}
		if (damageInfo_ != null)
		{
			num ^= DamageInfo.GetHashCode();
		}
		if (WeaponItemUId != 0)
		{
			num ^= WeaponItemUId.GetHashCode();
		}
		if (NextReadyMs != 0)
		{
			num ^= NextReadyMs.GetHashCode();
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
		if (SourceFighterUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SourceFighterUId);
		}
		if (SkillConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SkillConfigId);
		}
		if (WeaponItemId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(WeaponItemId);
		}
		if (TargetFighterUId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TargetFighterUId);
		}
		if (damageInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)DamageInfo);
		}
		if (WeaponItemUId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(WeaponItemUId);
		}
		if (NextReadyMs != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(NextReadyMs);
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
		if (SourceFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceFighterUId);
		}
		if (SkillConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillConfigId);
		}
		if (WeaponItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponItemId);
		}
		if (TargetFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetFighterUId);
		}
		if (damageInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageInfo);
		}
		if (WeaponItemUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponItemUId);
		}
		if (NextReadyMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextReadyMs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionSkillCastInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SourceFighterUId != 0)
		{
			SourceFighterUId = other.SourceFighterUId;
		}
		if (other.SkillConfigId != 0)
		{
			SkillConfigId = other.SkillConfigId;
		}
		if (other.WeaponItemId != 0)
		{
			WeaponItemId = other.WeaponItemId;
		}
		if (other.TargetFighterUId != 0)
		{
			TargetFighterUId = other.TargetFighterUId;
		}
		if (other.damageInfo_ != null)
		{
			if (damageInfo_ == null)
			{
				DamageInfo = new DangoBrawlDamageInfo();
			}
			DamageInfo.MergeFrom(other.DamageInfo);
		}
		if (other.WeaponItemUId != 0)
		{
			WeaponItemUId = other.WeaponItemUId;
		}
		if (other.NextReadyMs != 0)
		{
			NextReadyMs = other.NextReadyMs;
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
				SourceFighterUId = input.ReadInt32();
				break;
			case 16u:
				SkillConfigId = input.ReadInt32();
				break;
			case 24u:
				WeaponItemId = input.ReadInt32();
				break;
			case 32u:
				TargetFighterUId = input.ReadInt32();
				break;
			case 42u:
				if (damageInfo_ == null)
				{
					DamageInfo = new DangoBrawlDamageInfo();
				}
				input.ReadMessage((IMessage)(object)DamageInfo);
				break;
			case 48u:
				WeaponItemUId = input.ReadInt32();
				break;
			case 56u:
				NextReadyMs = input.ReadInt32();
				break;
			}
		}
	}
}
