using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerRoleBrief : IMessage<RoleTowerRoleBrief>, IMessage, IEquatable<RoleTowerRoleBrief>, IDeepCloneable<RoleTowerRoleBrief>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerRoleBrief> _parser = new MessageParser<RoleTowerRoleBrief>((Func<RoleTowerRoleBrief>)(() => new RoleTowerRoleBrief()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdOrTrialRoleIdFieldNumber = 1;

	private int roleIdOrTrialRoleId_;

	public const int SkillBranchIdFieldNumber = 2;

	private int skillBranchId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerRoleBrief> Parser => _parser;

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

	public static RoleTowerRoleBrief Create()
	{
		return new RoleTowerRoleBrief();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleBrief()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleBrief(RoleTowerRoleBrief other)
		: this()
	{
		roleIdOrTrialRoleId_ = other.roleIdOrTrialRoleId_;
		skillBranchId_ = other.skillBranchId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleBrief Clone()
	{
		return new RoleTowerRoleBrief(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerRoleBrief);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerRoleBrief other)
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
		if (SkillBranchId != 0)
		{
			output.WriteRawTag((byte)16);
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
	public void MergeFrom(RoleTowerRoleBrief other)
	{
		if (other != null)
		{
			if (other.RoleIdOrTrialRoleId != 0)
			{
				RoleIdOrTrialRoleId = other.RoleIdOrTrialRoleId;
			}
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
			case 16u:
				SkillBranchId = input.ReadInt32();
				break;
			}
		}
	}
}
