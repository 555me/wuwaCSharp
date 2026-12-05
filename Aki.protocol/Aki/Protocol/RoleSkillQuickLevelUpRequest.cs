using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleSkillQuickLevelUpRequest)]
public sealed class RoleSkillQuickLevelUpRequest : IMessage<RoleSkillQuickLevelUpRequest>, IMessage, IEquatable<RoleSkillQuickLevelUpRequest>, IDeepCloneable<RoleSkillQuickLevelUpRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 11;

	private int roleId_;

	public const int SkillIdFieldNumber = 1;

	private int skillId_;

	public const int TargetLevelFieldNumber = 7;

	private int targetLevel_;

	public const int UseBoxFieldNumber = 5;

	private bool useBox_;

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
	public int SkillId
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
	public int TargetLevel
	{
		get
		{
			return targetLevel_;
		}
		set
		{
			targetLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseBox
	{
		get
		{
			return useBox_;
		}
		set
		{
			useBox_ = value;
		}
	}

	public static RoleSkillQuickLevelUpRequest Create()
	{
		return new RoleSkillQuickLevelUpRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillQuickLevelUpRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillQuickLevelUpRequest(RoleSkillQuickLevelUpRequest other)
		: this()
	{
		roleId_ = other.roleId_;
		skillId_ = other.skillId_;
		targetLevel_ = other.targetLevel_;
		useBox_ = other.useBox_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkillQuickLevelUpRequest Clone()
	{
		return new RoleSkillQuickLevelUpRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkillQuickLevelUpRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkillQuickLevelUpRequest other)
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
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (TargetLevel != other.TargetLevel)
		{
			return false;
		}
		if (UseBox != other.UseBox)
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
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (TargetLevel != 0)
		{
			num ^= TargetLevel.GetHashCode();
		}
		if (UseBox)
		{
			num ^= UseBox.GetHashCode();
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
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkillId);
		}
		if (UseBox)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(UseBox);
		}
		if (TargetLevel != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TargetLevel);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)88);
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
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (TargetLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetLevel);
		}
		if (UseBox)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleSkillQuickLevelUpRequest other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.SkillId != 0)
			{
				SkillId = other.SkillId;
			}
			if (other.TargetLevel != 0)
			{
				TargetLevel = other.TargetLevel;
			}
			if (other.UseBox)
			{
				UseBox = other.UseBox;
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
				SkillId = input.ReadInt32();
				break;
			case 40u:
				UseBox = input.ReadBool();
				break;
			case 56u:
				TargetLevel = input.ReadInt32();
				break;
			case 88u:
				RoleId = input.ReadInt32();
				break;
			}
		}
	}
}
