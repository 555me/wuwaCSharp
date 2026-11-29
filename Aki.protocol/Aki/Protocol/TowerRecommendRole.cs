using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerRecommendRole : IMessage<TowerRecommendRole>, IMessage, IEquatable<TowerRecommendRole>, IDeepCloneable<TowerRecommendRole>, IBufferMessage
{
	private static readonly MessageParser<TowerRecommendRole> _parser = new MessageParser<TowerRecommendRole>((Func<TowerRecommendRole>)(() => new TowerRecommendRole()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int LeaveSkillIdFieldNumber = 2;

	private int leaveSkillId_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int SkillBranchIdFieldNumber = 4;

	private int skillBranchId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TowerRecommendRole> Parser => _parser;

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
	public int LeaveSkillId
	{
		get
		{
			return leaveSkillId_;
		}
		set
		{
			leaveSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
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

	public static TowerRecommendRole Create()
	{
		return new TowerRecommendRole();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRecommendRole()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRecommendRole(TowerRecommendRole other)
		: this()
	{
		roleId_ = other.roleId_;
		leaveSkillId_ = other.leaveSkillId_;
		level_ = other.level_;
		skillBranchId_ = other.skillBranchId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerRecommendRole Clone()
	{
		return new TowerRecommendRole(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerRecommendRole);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerRecommendRole other)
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
		if (LeaveSkillId != other.LeaveSkillId)
		{
			return false;
		}
		if (Level != other.Level)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (LeaveSkillId != 0)
		{
			num ^= LeaveSkillId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (LeaveSkillId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LeaveSkillId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		if (SkillBranchId != 0)
		{
			output.WriteRawTag((byte)32);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (LeaveSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeaveSkillId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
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
	public void MergeFrom(TowerRecommendRole other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.LeaveSkillId != 0)
			{
				LeaveSkillId = other.LeaveSkillId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				LeaveSkillId = input.ReadInt32();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
				SkillBranchId = input.ReadInt32();
				break;
			}
		}
	}
}
