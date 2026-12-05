using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleSkillBranchModifyRequest)]
public sealed class RoleSkillBranchModifyRequest : IMessage<RoleSkillBranchModifyRequest>, IMessage, IEquatable<RoleSkillBranchModifyRequest>, IDeepCloneable<RoleSkillBranchModifyRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 14;

	private int roleId_;

	public const int SkillBranchFieldNumber = 15;

	private int skillBranch_;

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
	public int SkillBranch
	{
		get
		{
			return skillBranch_;
		}
		set
		{
			skillBranch_ = value;
		}
	}

	public static RoleSkillBranchModifyRequest Create()
	{
		return new RoleSkillBranchModifyRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillBranchModifyRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillBranchModifyRequest(RoleSkillBranchModifyRequest other)
		: this()
	{
		roleId_ = other.roleId_;
		skillBranch_ = other.skillBranch_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillBranchModifyRequest Clone()
	{
		return new RoleSkillBranchModifyRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkillBranchModifyRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkillBranchModifyRequest other)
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
		if (SkillBranch != other.SkillBranch)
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
		if (SkillBranch != 0)
		{
			num ^= SkillBranch.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(RoleId);
		}
		if (SkillBranch != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(SkillBranch);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (SkillBranch != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillBranch);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleSkillBranchModifyRequest other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.SkillBranch != 0)
			{
				SkillBranch = other.SkillBranch;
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
			case 112u:
				RoleId = input.ReadInt32();
				break;
			case 120u:
				SkillBranch = input.ReadInt32();
				break;
			}
		}
	}
}
