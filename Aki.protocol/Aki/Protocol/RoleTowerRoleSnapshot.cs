using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerRoleSnapshot : IMessage<RoleTowerRoleSnapshot>, IMessage, IEquatable<RoleTowerRoleSnapshot>, IDeepCloneable<RoleTowerRoleSnapshot>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerRoleSnapshot> _parser = new MessageParser<RoleTowerRoleSnapshot>((Func<RoleTowerRoleSnapshot>)(() => new RoleTowerRoleSnapshot()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdOrTrialRoleIdFieldNumber = 1;

	private int roleIdOrTrialRoleId_;

	public const int RoleLevelFieldNumber = 3;

	private int roleLevel_;

	public const int WeaponIncIdFieldNumber = 5;

	private int weaponIncId_;

	public const int PhantomIncIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_phantomIncIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> phantomIncIds_ = new RepeatedField<int>();

	public const int SkillBranchIdFieldNumber = 7;

	private int skillBranchId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerRoleSnapshot> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleIdOrTrialRoleId
	{
		get
		{
			return roleIdOrTrialRoleId_;
		}
		set
		{
			roleIdOrTrialRoleId_ = value;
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
	public int WeaponIncId
	{
		get
		{
			return weaponIncId_;
		}
		set
		{
			weaponIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PhantomIncIds => phantomIncIds_;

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

	public static RoleTowerRoleSnapshot Create()
	{
		return new RoleTowerRoleSnapshot();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleSnapshot()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleSnapshot(RoleTowerRoleSnapshot other)
		: this()
	{
		roleIdOrTrialRoleId_ = other.roleIdOrTrialRoleId_;
		roleLevel_ = other.roleLevel_;
		weaponIncId_ = other.weaponIncId_;
		phantomIncIds_ = other.phantomIncIds_.Clone();
		skillBranchId_ = other.skillBranchId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleSnapshot Clone()
	{
		return new RoleTowerRoleSnapshot(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerRoleSnapshot);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerRoleSnapshot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleIdOrTrialRoleId != other.RoleIdOrTrialRoleId)
		{
			return false;
		}
		if (RoleLevel != other.RoleLevel)
		{
			return false;
		}
		if (WeaponIncId != other.WeaponIncId)
		{
			return false;
		}
		if (!phantomIncIds_.Equals(other.phantomIncIds_))
		{
			return false;
		}
		if (SkillBranchId != other.SkillBranchId)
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
		if (RoleIdOrTrialRoleId != 0)
		{
			num ^= RoleIdOrTrialRoleId.GetHashCode();
		}
		if (RoleLevel != 0)
		{
			num ^= RoleLevel.GetHashCode();
		}
		if (WeaponIncId != 0)
		{
			num ^= WeaponIncId.GetHashCode();
		}
		num ^= ((object)phantomIncIds_).GetHashCode();
		if (SkillBranchId != 0)
		{
			num ^= SkillBranchId.GetHashCode();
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
		if (RoleIdOrTrialRoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleIdOrTrialRoleId);
		}
		if (RoleLevel != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoleLevel);
		}
		if (WeaponIncId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(WeaponIncId);
		}
		phantomIncIds_.WriteTo(ref output, _repeated_phantomIncIds_codec);
		if (SkillBranchId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SkillBranchId);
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
		if (RoleIdOrTrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleIdOrTrialRoleId);
		}
		if (RoleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleLevel);
		}
		if (WeaponIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponIncId);
		}
		num += phantomIncIds_.CalculateSize(_repeated_phantomIncIds_codec);
		if (SkillBranchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillBranchId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerRoleSnapshot other)
	{
		if (other != null)
		{
			if (other.RoleIdOrTrialRoleId != 0)
			{
				RoleIdOrTrialRoleId = other.RoleIdOrTrialRoleId;
			}
			if (other.RoleLevel != 0)
			{
				RoleLevel = other.RoleLevel;
			}
			if (other.WeaponIncId != 0)
			{
				WeaponIncId = other.WeaponIncId;
			}
			phantomIncIds_.Add((IEnumerable<int>)other.phantomIncIds_);
			if (other.SkillBranchId != 0)
			{
				SkillBranchId = other.SkillBranchId;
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
				RoleIdOrTrialRoleId = input.ReadInt32();
				break;
			case 24u:
				RoleLevel = input.ReadInt32();
				break;
			case 40u:
				WeaponIncId = input.ReadInt32();
				break;
			case 48u:
			case 50u:
				phantomIncIds_.AddEntriesFrom(ref input, _repeated_phantomIncIds_codec);
				break;
			case 56u:
				SkillBranchId = input.ReadInt32();
				break;
			}
		}
	}
}
