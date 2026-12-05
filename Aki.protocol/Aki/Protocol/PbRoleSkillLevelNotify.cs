using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PbRoleSkillLevelNotify)]
public sealed class PbRoleSkillLevelNotify : IMessage<PbRoleSkillLevelNotify>, IMessage, IEquatable<PbRoleSkillLevelNotify>, IDeepCloneable<PbRoleSkillLevelNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 12;

	private int roleId_;

	public const int SkillInfoFieldNumber = 6;

	private ArrayIntInt skillInfo_;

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
	public ArrayIntInt SkillInfo
	{
		get
		{
			return skillInfo_;
		}
		set
		{
			skillInfo_ = value;
		}
	}

	public static PbRoleSkillLevelNotify Create()
	{
		return new PbRoleSkillLevelNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbRoleSkillLevelNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbRoleSkillLevelNotify(PbRoleSkillLevelNotify other)
		: this()
	{
		roleId_ = other.roleId_;
		skillInfo_ = ((other.skillInfo_ != null) ? other.skillInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbRoleSkillLevelNotify Clone()
	{
		return new PbRoleSkillLevelNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PbRoleSkillLevelNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PbRoleSkillLevelNotify other)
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
		if (!object.Equals(SkillInfo, other.SkillInfo))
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
		if (skillInfo_ != null)
		{
			num ^= SkillInfo.GetHashCode();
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
		if (skillInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)SkillInfo);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(RoleId);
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
		if (skillInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PbRoleSkillLevelNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoleId != 0)
		{
			RoleId = other.RoleId;
		}
		if (other.skillInfo_ != null)
		{
			if (skillInfo_ == null)
			{
				SkillInfo = new ArrayIntInt();
			}
			SkillInfo.MergeFrom(other.SkillInfo);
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
			case 50u:
				if (skillInfo_ == null)
				{
					SkillInfo = new ArrayIntInt();
				}
				input.ReadMessage((IMessage)(object)SkillInfo);
				break;
			case 96u:
				RoleId = input.ReadInt32();
				break;
			}
		}
	}
}
