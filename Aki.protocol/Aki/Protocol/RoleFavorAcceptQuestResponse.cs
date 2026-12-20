using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleFavorAcceptQuestResponse)]
public sealed class RoleFavorAcceptQuestResponse : IMessage<RoleFavorAcceptQuestResponse>, IMessage, IEquatable<RoleFavorAcceptQuestResponse>, IDeepCloneable<RoleFavorAcceptQuestResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 11;

	private ErrorCode errCode_;

	public const int RoleIdFieldNumber = 14;

	private int roleId_;

	public const int QuestTypeFieldNumber = 13;

	private FavorQuestType questType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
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
	public FavorQuestType QuestType
	{
		get
		{
			return questType_;
		}
		set
		{
			questType_ = value;
		}
	}

	public static RoleFavorAcceptQuestResponse Create()
	{
		return new RoleFavorAcceptQuestResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorAcceptQuestResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorAcceptQuestResponse(RoleFavorAcceptQuestResponse other)
		: this()
	{
		errCode_ = other.errCode_;
		roleId_ = other.roleId_;
		questType_ = other.questType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorAcceptQuestResponse Clone()
	{
		return new RoleFavorAcceptQuestResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleFavorAcceptQuestResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleFavorAcceptQuestResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (QuestType != other.QuestType)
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
		if (ErrCode != ErrorCode.Success)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (QuestType != FavorQuestType.Talk)
		{
			num ^= QuestType.GetHashCode();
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
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)ErrCode);
		}
		if (QuestType != FavorQuestType.Talk)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)QuestType);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)112);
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
		if (ErrCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrCode);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (QuestType != FavorQuestType.Talk)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)QuestType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleFavorAcceptQuestResponse other)
	{
		if (other != null)
		{
			if (other.ErrCode != ErrorCode.Success)
			{
				ErrCode = other.ErrCode;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.QuestType != FavorQuestType.Talk)
			{
				QuestType = other.QuestType;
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
			case 88u:
				ErrCode = (ErrorCode)input.ReadEnum();
				break;
			case 104u:
				QuestType = (FavorQuestType)input.ReadEnum();
				break;
			case 112u:
				RoleId = input.ReadInt32();
				break;
			}
		}
	}
}
