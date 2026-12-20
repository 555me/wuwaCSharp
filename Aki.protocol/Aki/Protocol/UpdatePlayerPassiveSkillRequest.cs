using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UpdatePlayerPassiveSkillRequest)]
public sealed class UpdatePlayerPassiveSkillRequest : IMessage<UpdatePlayerPassiveSkillRequest>, IMessage, IEquatable<UpdatePlayerPassiveSkillRequest>, IDeepCloneable<UpdatePlayerPassiveSkillRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 10;

	private int roleId_;

	public const int PassiveSkillIdFieldNumber = 13;

	private long passiveSkillId_;

	public const int CdEndTimeFieldNumber = 15;

	private long cdEndTime_;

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
	public long PassiveSkillId
	{
		get
		{
			return passiveSkillId_;
		}
		set
		{
			passiveSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CdEndTime
	{
		get
		{
			return cdEndTime_;
		}
		set
		{
			cdEndTime_ = value;
		}
	}

	public static UpdatePlayerPassiveSkillRequest Create()
	{
		return new UpdatePlayerPassiveSkillRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePlayerPassiveSkillRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePlayerPassiveSkillRequest(UpdatePlayerPassiveSkillRequest other)
		: this()
	{
		roleId_ = other.roleId_;
		passiveSkillId_ = other.passiveSkillId_;
		cdEndTime_ = other.cdEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UpdatePlayerPassiveSkillRequest Clone()
	{
		return new UpdatePlayerPassiveSkillRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UpdatePlayerPassiveSkillRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UpdatePlayerPassiveSkillRequest other)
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
		if (PassiveSkillId != other.PassiveSkillId)
		{
			return false;
		}
		if (CdEndTime != other.CdEndTime)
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
		if (PassiveSkillId != 0L)
		{
			num ^= PassiveSkillId.GetHashCode();
		}
		if (CdEndTime != 0L)
		{
			num ^= CdEndTime.GetHashCode();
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
			output.WriteRawTag((byte)80);
			output.WriteInt32(RoleId);
		}
		if (PassiveSkillId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(PassiveSkillId);
		}
		if (CdEndTime != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(CdEndTime);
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
		if (PassiveSkillId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PassiveSkillId);
		}
		if (CdEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CdEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UpdatePlayerPassiveSkillRequest other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.PassiveSkillId != 0L)
			{
				PassiveSkillId = other.PassiveSkillId;
			}
			if (other.CdEndTime != 0L)
			{
				CdEndTime = other.CdEndTime;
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
			case 80u:
				RoleId = input.ReadInt32();
				break;
			case 104u:
				PassiveSkillId = input.ReadInt64();
				break;
			case 120u:
				CdEndTime = input.ReadInt64();
				break;
			}
		}
	}
}
