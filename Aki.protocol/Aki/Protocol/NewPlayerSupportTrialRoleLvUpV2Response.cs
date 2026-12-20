using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewPlayerSupportTrialRoleLvUpV2Response)]
public sealed class NewPlayerSupportTrialRoleLvUpV2Response : IMessage<NewPlayerSupportTrialRoleLvUpV2Response>, IMessage, IEquatable<NewPlayerSupportTrialRoleLvUpV2Response>, IDeepCloneable<NewPlayerSupportTrialRoleLvUpV2Response>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 10;

	private ErrorCode code_;

	public const int RoleIdFieldNumber = 3;

	private int roleId_;

	public const int CurUseRoleInfoFieldNumber = 2;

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

	public static NewPlayerSupportTrialRoleLvUpV2Response Create()
	{
		return new NewPlayerSupportTrialRoleLvUpV2Response();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportTrialRoleLvUpV2Response()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportTrialRoleLvUpV2Response(NewPlayerSupportTrialRoleLvUpV2Response other)
		: this()
	{
		code_ = other.code_;
		roleId_ = other.roleId_;
		curUseRoleInfo_ = ((other.curUseRoleInfo_ != null) ? other.curUseRoleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportTrialRoleLvUpV2Response Clone()
	{
		return new NewPlayerSupportTrialRoleLvUpV2Response(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewPlayerSupportTrialRoleLvUpV2Response);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewPlayerSupportTrialRoleLvUpV2Response other)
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
		if (curUseRoleInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)CurUseRoleInfo);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoleId);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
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
	public void MergeFrom(NewPlayerSupportTrialRoleLvUpV2Response other)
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
			case 18u:
				if (curUseRoleInfo_ == null)
				{
					CurUseRoleInfo = new roleInfo();
				}
				input.ReadMessage((IMessage)(object)CurUseRoleInfo);
				break;
			case 24u:
				RoleId = input.ReadInt32();
				break;
			case 80u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
