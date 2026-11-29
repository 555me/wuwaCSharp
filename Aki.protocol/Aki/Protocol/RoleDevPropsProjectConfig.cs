using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleDevPropsProjectConfig : IMessage<RoleDevPropsProjectConfig>, IMessage, IEquatable<RoleDevPropsProjectConfig>, IDeepCloneable<RoleDevPropsProjectConfig>, IBufferMessage
{
	private static readonly MessageParser<RoleDevPropsProjectConfig> _parser = new MessageParser<RoleDevPropsProjectConfig>((Func<RoleDevPropsProjectConfig>)(() => new RoleDevPropsProjectConfig()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int ElementIdFieldNumber = 2;

	private int elementId_;

	public const int RoleNameFieldNumber = 3;

	private string roleName_ = "";

	public const int RoleExperienceFieldNumber = 4;

	private int roleExperience_;

	public const int RoleGoalLevelFieldNumber = 5;

	private int roleGoalLevel_;

	public const int WeaponGoalLevelFieldNumber = 6;

	private int weaponGoalLevel_;

	public const int WeaponExperienceFieldNumber = 7;

	private int weaponExperience_;

	public const int RoleItemGroupFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_roleItemGroup_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> roleItemGroup_ = new RepeatedField<int>();

	public const int WeaponBreachItemGroupFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_weaponBreachItemGroup_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> weaponBreachItemGroup_ = new RepeatedField<int>();

	public const int WeaponTypeFieldNumber = 10;

	private int weaponType_;

	public const int SkillItemGroupFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_skillItemGroup_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> skillItemGroup_ = new RepeatedField<int>();

	public const int PrefectSkillLevelFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_prefectSkillLevel_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> prefectSkillLevel_ = new RepeatedField<int>();

	public const int RoleHeadIconFieldNumber = 13;

	private string roleHeadIcon_ = "";

	public const int RoleHeadIconSmallFieldNumber = 14;

	private string roleHeadIconSmall_ = "";

	public const int FormationRoleCardFieldNumber = 15;

	private string formationRoleCard_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleDevPropsProjectConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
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
	public int ElementId
	{
		get
		{
			return elementId_;
		}
		set
		{
			elementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string RoleName
	{
		get
		{
			return roleName_;
		}
		set
		{
			roleName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleExperience
	{
		get
		{
			return roleExperience_;
		}
		set
		{
			roleExperience_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleGoalLevel
	{
		get
		{
			return roleGoalLevel_;
		}
		set
		{
			roleGoalLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponGoalLevel
	{
		get
		{
			return weaponGoalLevel_;
		}
		set
		{
			weaponGoalLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponExperience
	{
		get
		{
			return weaponExperience_;
		}
		set
		{
			weaponExperience_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleItemGroup => roleItemGroup_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> WeaponBreachItemGroup => weaponBreachItemGroup_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponType
	{
		get
		{
			return weaponType_;
		}
		set
		{
			weaponType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillItemGroup => skillItemGroup_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PrefectSkillLevel => prefectSkillLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string RoleHeadIcon
	{
		get
		{
			return roleHeadIcon_;
		}
		set
		{
			roleHeadIcon_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string RoleHeadIconSmall
	{
		get
		{
			return roleHeadIconSmall_;
		}
		set
		{
			roleHeadIconSmall_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FormationRoleCard
	{
		get
		{
			return formationRoleCard_;
		}
		set
		{
			formationRoleCard_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static RoleDevPropsProjectConfig Create()
	{
		return new RoleDevPropsProjectConfig();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevPropsProjectConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevPropsProjectConfig(RoleDevPropsProjectConfig other)
		: this()
	{
		id_ = other.id_;
		elementId_ = other.elementId_;
		roleName_ = other.roleName_;
		roleExperience_ = other.roleExperience_;
		roleGoalLevel_ = other.roleGoalLevel_;
		weaponGoalLevel_ = other.weaponGoalLevel_;
		weaponExperience_ = other.weaponExperience_;
		roleItemGroup_ = other.roleItemGroup_.Clone();
		weaponBreachItemGroup_ = other.weaponBreachItemGroup_.Clone();
		weaponType_ = other.weaponType_;
		skillItemGroup_ = other.skillItemGroup_.Clone();
		prefectSkillLevel_ = other.prefectSkillLevel_.Clone();
		roleHeadIcon_ = other.roleHeadIcon_;
		roleHeadIconSmall_ = other.roleHeadIconSmall_;
		formationRoleCard_ = other.formationRoleCard_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleDevPropsProjectConfig Clone()
	{
		return new RoleDevPropsProjectConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleDevPropsProjectConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleDevPropsProjectConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (ElementId != other.ElementId)
		{
			return false;
		}
		if (RoleName != other.RoleName)
		{
			return false;
		}
		if (RoleExperience != other.RoleExperience)
		{
			return false;
		}
		if (RoleGoalLevel != other.RoleGoalLevel)
		{
			return false;
		}
		if (WeaponGoalLevel != other.WeaponGoalLevel)
		{
			return false;
		}
		if (WeaponExperience != other.WeaponExperience)
		{
			return false;
		}
		if (!roleItemGroup_.Equals(other.roleItemGroup_))
		{
			return false;
		}
		if (!weaponBreachItemGroup_.Equals(other.weaponBreachItemGroup_))
		{
			return false;
		}
		if (WeaponType != other.WeaponType)
		{
			return false;
		}
		if (!skillItemGroup_.Equals(other.skillItemGroup_))
		{
			return false;
		}
		if (!prefectSkillLevel_.Equals(other.prefectSkillLevel_))
		{
			return false;
		}
		if (RoleHeadIcon != other.RoleHeadIcon)
		{
			return false;
		}
		if (RoleHeadIconSmall != other.RoleHeadIconSmall)
		{
			return false;
		}
		if (FormationRoleCard != other.FormationRoleCard)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (ElementId != 0)
		{
			num ^= ElementId.GetHashCode();
		}
		if (RoleName.Length != 0)
		{
			num ^= RoleName.GetHashCode();
		}
		if (RoleExperience != 0)
		{
			num ^= RoleExperience.GetHashCode();
		}
		if (RoleGoalLevel != 0)
		{
			num ^= RoleGoalLevel.GetHashCode();
		}
		if (WeaponGoalLevel != 0)
		{
			num ^= WeaponGoalLevel.GetHashCode();
		}
		if (WeaponExperience != 0)
		{
			num ^= WeaponExperience.GetHashCode();
		}
		num ^= ((object)roleItemGroup_).GetHashCode();
		num ^= ((object)weaponBreachItemGroup_).GetHashCode();
		if (WeaponType != 0)
		{
			num ^= WeaponType.GetHashCode();
		}
		num ^= ((object)skillItemGroup_).GetHashCode();
		num ^= ((object)prefectSkillLevel_).GetHashCode();
		if (RoleHeadIcon.Length != 0)
		{
			num ^= RoleHeadIcon.GetHashCode();
		}
		if (RoleHeadIconSmall.Length != 0)
		{
			num ^= RoleHeadIconSmall.GetHashCode();
		}
		if (FormationRoleCard.Length != 0)
		{
			num ^= FormationRoleCard.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (ElementId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ElementId);
		}
		if (RoleName.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(RoleName);
		}
		if (RoleExperience != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleExperience);
		}
		if (RoleGoalLevel != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RoleGoalLevel);
		}
		if (WeaponGoalLevel != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(WeaponGoalLevel);
		}
		if (WeaponExperience != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(WeaponExperience);
		}
		roleItemGroup_.WriteTo(ref output, _repeated_roleItemGroup_codec);
		weaponBreachItemGroup_.WriteTo(ref output, _repeated_weaponBreachItemGroup_codec);
		if (WeaponType != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(WeaponType);
		}
		skillItemGroup_.WriteTo(ref output, _repeated_skillItemGroup_codec);
		prefectSkillLevel_.WriteTo(ref output, _repeated_prefectSkillLevel_codec);
		if (RoleHeadIcon.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(RoleHeadIcon);
		}
		if (RoleHeadIconSmall.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(RoleHeadIconSmall);
		}
		if (FormationRoleCard.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(FormationRoleCard);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (ElementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ElementId);
		}
		if (RoleName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoleName);
		}
		if (RoleExperience != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleExperience);
		}
		if (RoleGoalLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleGoalLevel);
		}
		if (WeaponGoalLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponGoalLevel);
		}
		if (WeaponExperience != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponExperience);
		}
		num += roleItemGroup_.CalculateSize(_repeated_roleItemGroup_codec);
		num += weaponBreachItemGroup_.CalculateSize(_repeated_weaponBreachItemGroup_codec);
		if (WeaponType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponType);
		}
		num += skillItemGroup_.CalculateSize(_repeated_skillItemGroup_codec);
		num += prefectSkillLevel_.CalculateSize(_repeated_prefectSkillLevel_codec);
		if (RoleHeadIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoleHeadIcon);
		}
		if (RoleHeadIconSmall.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoleHeadIconSmall);
		}
		if (FormationRoleCard.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FormationRoleCard);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleDevPropsProjectConfig other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.ElementId != 0)
			{
				ElementId = other.ElementId;
			}
			if (other.RoleName.Length != 0)
			{
				RoleName = other.RoleName;
			}
			if (other.RoleExperience != 0)
			{
				RoleExperience = other.RoleExperience;
			}
			if (other.RoleGoalLevel != 0)
			{
				RoleGoalLevel = other.RoleGoalLevel;
			}
			if (other.WeaponGoalLevel != 0)
			{
				WeaponGoalLevel = other.WeaponGoalLevel;
			}
			if (other.WeaponExperience != 0)
			{
				WeaponExperience = other.WeaponExperience;
			}
			roleItemGroup_.Add((IEnumerable<int>)other.roleItemGroup_);
			weaponBreachItemGroup_.Add((IEnumerable<int>)other.weaponBreachItemGroup_);
			if (other.WeaponType != 0)
			{
				WeaponType = other.WeaponType;
			}
			skillItemGroup_.Add((IEnumerable<int>)other.skillItemGroup_);
			prefectSkillLevel_.Add((IEnumerable<int>)other.prefectSkillLevel_);
			if (other.RoleHeadIcon.Length != 0)
			{
				RoleHeadIcon = other.RoleHeadIcon;
			}
			if (other.RoleHeadIconSmall.Length != 0)
			{
				RoleHeadIconSmall = other.RoleHeadIconSmall;
			}
			if (other.FormationRoleCard.Length != 0)
			{
				FormationRoleCard = other.FormationRoleCard;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				ElementId = input.ReadInt32();
				break;
			case 26u:
				RoleName = input.ReadString();
				break;
			case 32u:
				RoleExperience = input.ReadInt32();
				break;
			case 40u:
				RoleGoalLevel = input.ReadInt32();
				break;
			case 48u:
				WeaponGoalLevel = input.ReadInt32();
				break;
			case 56u:
				WeaponExperience = input.ReadInt32();
				break;
			case 64u:
			case 66u:
				roleItemGroup_.AddEntriesFrom(ref input, _repeated_roleItemGroup_codec);
				break;
			case 72u:
			case 74u:
				weaponBreachItemGroup_.AddEntriesFrom(ref input, _repeated_weaponBreachItemGroup_codec);
				break;
			case 80u:
				WeaponType = input.ReadInt32();
				break;
			case 88u:
			case 90u:
				skillItemGroup_.AddEntriesFrom(ref input, _repeated_skillItemGroup_codec);
				break;
			case 96u:
			case 98u:
				prefectSkillLevel_.AddEntriesFrom(ref input, _repeated_prefectSkillLevel_codec);
				break;
			case 106u:
				RoleHeadIcon = input.ReadString();
				break;
			case 114u:
				RoleHeadIconSmall = input.ReadString();
				break;
			case 122u:
				FormationRoleCard = input.ReadString();
				break;
			}
		}
	}
}
