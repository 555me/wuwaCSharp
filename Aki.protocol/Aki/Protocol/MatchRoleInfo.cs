using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MatchRoleInfo : IMessage<MatchRoleInfo>, IMessage, IEquatable<MatchRoleInfo>, IDeepCloneable<MatchRoleInfo>, IBufferMessage
{
	private static readonly MessageParser<MatchRoleInfo> _parser = new MessageParser<MatchRoleInfo>((Func<MatchRoleInfo>)(() => new MatchRoleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int RoleLevelFieldNumber = 2;

	private int roleLevel_;

	public const int TowerDefencePhantomIdFieldNumber = 3;

	private int towerDefencePhantomId_;

	public const int RoleSkinIdFieldNumber = 4;

	private int roleSkinId_;

	public const int SkillBranchIdFieldNumber = 5;

	private int skillBranchId_;

	public const int RoleContextFieldNumber = 6;

	private MatchRoleContext roleContext_;

	public const int WeaponIdFieldNumber = 7;

	private int weaponId_;

	public const int WeaponBreachLevelFieldNumber = 8;

	private int weaponBreachLevel_;

	public const int WeaponSkinIdFieldNumber = 9;

	private int weaponSkinId_;

	public const int DressListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_dressList_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> dressList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MatchRoleInfo> Parser => _parser;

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
	public int RoleLevel
	{
		get
		{
			return roleLevel_;
		}
		set
		{
			roleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TowerDefencePhantomId
	{
		get
		{
			return towerDefencePhantomId_;
		}
		set
		{
			towerDefencePhantomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleSkinId
	{
		get
		{
			return roleSkinId_;
		}
		set
		{
			roleSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillBranchId
	{
		get
		{
			return skillBranchId_;
		}
		set
		{
			skillBranchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchRoleContext RoleContext
	{
		get
		{
			return roleContext_;
		}
		set
		{
			roleContext_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponId
	{
		get
		{
			return weaponId_;
		}
		set
		{
			weaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponBreachLevel
	{
		get
		{
			return weaponBreachLevel_;
		}
		set
		{
			weaponBreachLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponSkinId
	{
		get
		{
			return weaponSkinId_;
		}
		set
		{
			weaponSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DressList => dressList_;

	public static MatchRoleInfo Create()
	{
		return new MatchRoleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchRoleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchRoleInfo(MatchRoleInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		roleLevel_ = other.roleLevel_;
		towerDefencePhantomId_ = other.towerDefencePhantomId_;
		roleSkinId_ = other.roleSkinId_;
		skillBranchId_ = other.skillBranchId_;
		roleContext_ = ((other.roleContext_ != null) ? other.roleContext_.Clone() : null);
		weaponId_ = other.weaponId_;
		weaponBreachLevel_ = other.weaponBreachLevel_;
		weaponSkinId_ = other.weaponSkinId_;
		dressList_ = other.dressList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchRoleInfo Clone()
	{
		return new MatchRoleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatchRoleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatchRoleInfo other)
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
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (TowerDefencePhantomId != other.TowerDefencePhantomId)
		{
			return false;
		}
		if (RoleSkinId != other.RoleSkinId)
		{
			return false;
		}
		if (SkillBranchId != other.SkillBranchId)
		{
			return false;
		}
		if (!object.Equals(RoleContext, other.RoleContext))
		{
			return false;
		}
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (WeaponBreachLevel != other.WeaponBreachLevel)
		{
			return false;
		}
		if (WeaponSkinId != other.WeaponSkinId)
		{
			return false;
		}
		if (!dressList_.Equals(other.dressList_))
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
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (TowerDefencePhantomId != 0)
		{
			num ^= TowerDefencePhantomId.GetHashCode();
		}
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (SkillBranchId != 0)
		{
			num ^= SkillBranchId.GetHashCode();
		}
		if (roleContext_ != null)
		{
			num ^= RoleContext.GetHashCode();
		}
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (WeaponBreachLevel != 0)
		{
			num ^= WeaponBreachLevel.GetHashCode();
		}
		if (WeaponSkinId != 0)
		{
			num ^= WeaponSkinId.GetHashCode();
		}
		num ^= ((object)dressList_).GetHashCode();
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
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoleLevel);
		}
		if (TowerDefencePhantomId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TowerDefencePhantomId);
		}
		if (RoleSkinId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleSkinId);
		}
		if (SkillBranchId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SkillBranchId);
		}
		if (roleContext_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RoleContext);
		}
		if (WeaponId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(WeaponId);
		}
		if (WeaponBreachLevel != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(WeaponBreachLevel);
		}
		if (WeaponSkinId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(WeaponSkinId);
		}
		dressList_.WriteTo(ref output, _repeated_dressList_codec);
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
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (TowerDefencePhantomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerDefencePhantomId);
		}
		if (RoleSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (SkillBranchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillBranchId);
		}
		if (roleContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleContext);
		}
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (WeaponBreachLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponBreachLevel);
		}
		if (WeaponSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponSkinId);
		}
		num += dressList_.CalculateSize(_repeated_dressList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MatchRoleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.RoleLevel != 0)
		{
			RoleLevel = other.RoleLevel;
		}
		if (other.TowerDefencePhantomId != 0)
		{
			TowerDefencePhantomId = other.TowerDefencePhantomId;
		}
		if (other.RoleSkinId != 0)
		{
			RoleSkinId = other.RoleSkinId;
		}
		if (other.SkillBranchId != 0)
		{
			SkillBranchId = other.SkillBranchId;
		}
		if (other.roleContext_ != null)
		{
			if (roleContext_ == null)
			{
				RoleContext = new MatchRoleContext();
			}
			RoleContext.MergeFrom(other.RoleContext);
		}
		if (other.WeaponId != 0)
		{
			WeaponId = other.WeaponId;
		}
		if (other.WeaponBreachLevel != 0)
		{
			WeaponBreachLevel = other.WeaponBreachLevel;
		}
		if (other.WeaponSkinId != 0)
		{
			WeaponSkinId = other.WeaponSkinId;
		}
		dressList_.Add((IEnumerable<int>)other.dressList_);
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				RoleLevel = input.ReadInt32();
				break;
			case 24u:
				TowerDefencePhantomId = input.ReadInt32();
				break;
			case 32u:
				RoleSkinId = input.ReadInt32();
				break;
			case 40u:
				SkillBranchId = input.ReadInt32();
				break;
			case 50u:
				if (roleContext_ == null)
				{
					RoleContext = new MatchRoleContext();
				}
				input.ReadMessage((IMessage)(object)RoleContext);
				break;
			case 56u:
				WeaponId = input.ReadInt32();
				break;
			case 64u:
				WeaponBreachLevel = input.ReadInt32();
				break;
			case 72u:
				WeaponSkinId = input.ReadInt32();
				break;
			case 80u:
			case 82u:
				dressList_.AddEntriesFrom(ref input, _repeated_dressList_codec);
				break;
			}
		}
	}
}
