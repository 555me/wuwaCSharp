using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewPlayerSupportSetCurUseTrialRoleResponse)]
public sealed class NewPlayerSupportSetCurUseTrialRoleResponse : IMessage<NewPlayerSupportSetCurUseTrialRoleResponse>, IMessage, IEquatable<NewPlayerSupportSetCurUseTrialRoleResponse>, IDeepCloneable<NewPlayerSupportSetCurUseTrialRoleResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 2;

	private ErrorCode code_;

	public const int RoleIdFieldNumber = 4;

	private int roleId_;

	public const int ReplacedCurRoleFieldNumber = 8;

	private bool replacedCurRole_;

	public const int ReplacedRoleIdFieldNumber = 5;

	private int replacedRoleId_;

	public const int CurUseRoleInfoFieldNumber = 10;

	private roleInfo curUseRoleInfo_;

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
	public bool ReplacedCurRole
	{
		get
		{
			return replacedCurRole_;
		}
		set
		{
			replacedCurRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReplacedRoleId
	{
		get
		{
			return replacedRoleId_;
		}
		set
		{
			replacedRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo CurUseRoleInfo
	{
		get
		{
			return curUseRoleInfo_;
		}
		set
		{
			curUseRoleInfo_ = value;
		}
	}

	public static NewPlayerSupportSetCurUseTrialRoleResponse Create()
	{
		return new NewPlayerSupportSetCurUseTrialRoleResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportSetCurUseTrialRoleResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportSetCurUseTrialRoleResponse(NewPlayerSupportSetCurUseTrialRoleResponse other)
		: this()
	{
		code_ = other.code_;
		roleId_ = other.roleId_;
		replacedCurRole_ = other.replacedCurRole_;
		replacedRoleId_ = other.replacedRoleId_;
		curUseRoleInfo_ = ((other.curUseRoleInfo_ != null) ? other.curUseRoleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportSetCurUseTrialRoleResponse Clone()
	{
		return new NewPlayerSupportSetCurUseTrialRoleResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewPlayerSupportSetCurUseTrialRoleResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewPlayerSupportSetCurUseTrialRoleResponse other)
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
		if (ReplacedCurRole != other.ReplacedCurRole)
		{
			return false;
		}
		if (ReplacedRoleId != other.ReplacedRoleId)
		{
			return false;
		}
		if (!object.Equals(CurUseRoleInfo, other.CurUseRoleInfo))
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
		if (ReplacedCurRole)
		{
			num ^= ReplacedCurRole.GetHashCode();
		}
		if (ReplacedRoleId != 0)
		{
			num ^= ReplacedRoleId.GetHashCode();
		}
		if (curUseRoleInfo_ != null)
		{
			num ^= CurUseRoleInfo.GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Code);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleId);
		}
		if (ReplacedRoleId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ReplacedRoleId);
		}
		if (ReplacedCurRole)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(ReplacedCurRole);
		}
		if (curUseRoleInfo_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)CurUseRoleInfo);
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
		if (ReplacedCurRole)
		{
			num += 2;
		}
		if (ReplacedRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplacedRoleId);
		}
		if (curUseRoleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurUseRoleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewPlayerSupportSetCurUseTrialRoleResponse other)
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
		if (other.ReplacedCurRole)
		{
			ReplacedCurRole = other.ReplacedCurRole;
		}
		if (other.ReplacedRoleId != 0)
		{
			ReplacedRoleId = other.ReplacedRoleId;
		}
		if (other.curUseRoleInfo_ != null)
		{
			if (curUseRoleInfo_ == null)
			{
				CurUseRoleInfo = new roleInfo();
			}
			CurUseRoleInfo.MergeFrom(other.CurUseRoleInfo);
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
			case 16u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 32u:
				RoleId = input.ReadInt32();
				break;
			case 40u:
				ReplacedRoleId = input.ReadInt32();
				break;
			case 64u:
				ReplacedCurRole = input.ReadBool();
				break;
			case 82u:
				if (curUseRoleInfo_ == null)
				{
					CurUseRoleInfo = new roleInfo();
				}
				input.ReadMessage((IMessage)(object)CurUseRoleInfo);
				break;
			}
		}
	}
}
