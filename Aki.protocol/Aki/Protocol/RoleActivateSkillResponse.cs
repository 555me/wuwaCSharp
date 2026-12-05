using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleActivateSkillResponse)]
public sealed class RoleActivateSkillResponse : IMessage<RoleActivateSkillResponse>, IMessage, IEquatable<RoleActivateSkillResponse>, IDeepCloneable<RoleActivateSkillResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 13;

	private ErrorCode code_;

	public const int RoleIdFieldNumber = 11;

	private int roleId_;

	public const int SkillInfoFieldNumber = 2;

	private ArrayIntInt skillInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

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

	public static RoleActivateSkillResponse Create()
	{
		return new RoleActivateSkillResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleActivateSkillResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleActivateSkillResponse(RoleActivateSkillResponse other)
		: this()
	{
		code_ = other.code_;
		roleId_ = other.roleId_;
		skillInfo_ = ((other.skillInfo_ != null) ? other.skillInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleActivateSkillResponse Clone()
	{
		return new RoleActivateSkillResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleActivateSkillResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleActivateSkillResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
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
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SkillInfo);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(RoleId);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)Code);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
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
	public void MergeFrom(RoleActivateSkillResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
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
			case 18u:
				if (skillInfo_ == null)
				{
					SkillInfo = new ArrayIntInt();
				}
				input.ReadMessage((IMessage)(object)SkillInfo);
				break;
			case 88u:
				RoleId = input.ReadInt32();
				break;
			case 104u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
