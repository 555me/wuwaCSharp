using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleFavorUnLockResponse)]
public sealed class RoleFavorUnLockResponse : IMessage<RoleFavorUnLockResponse>, IMessage, IEquatable<RoleFavorUnLockResponse>, IDeepCloneable<RoleFavorUnLockResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 7;

	private ErrorCode errCode_;

	public const int ItemTypeFieldNumber = 3;

	private FavorItemType itemType_;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int UnLockIdFieldNumber = 6;

	private int unLockId_;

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
	public FavorItemType ItemType
	{
		get
		{
			return itemType_;
		}
		set
		{
			itemType_ = value;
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
	public int UnLockId
	{
		get
		{
			return unLockId_;
		}
		set
		{
			unLockId_ = value;
		}
	}

	public static RoleFavorUnLockResponse Create()
	{
		return new RoleFavorUnLockResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorUnLockResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorUnLockResponse(RoleFavorUnLockResponse other)
		: this()
	{
		errCode_ = other.errCode_;
		itemType_ = other.itemType_;
		roleId_ = other.roleId_;
		unLockId_ = other.unLockId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorUnLockResponse Clone()
	{
		return new RoleFavorUnLockResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleFavorUnLockResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleFavorUnLockResponse other)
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
		if (ItemType != other.ItemType)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (UnLockId != other.UnLockId)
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
		if (ItemType != FavorItemType.Word)
		{
			num ^= ItemType.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (UnLockId != 0)
		{
			num ^= UnLockId.GetHashCode();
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
		if (ItemType != FavorItemType.Word)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ItemType);
		}
		if (UnLockId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(UnLockId);
		}
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrCode);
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
		if (ItemType != FavorItemType.Word)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ItemType);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (UnLockId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleFavorUnLockResponse other)
	{
		if (other != null)
		{
			if (other.ErrCode != ErrorCode.Success)
			{
				ErrCode = other.ErrCode;
			}
			if (other.ItemType != FavorItemType.Word)
			{
				ItemType = other.ItemType;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.UnLockId != 0)
			{
				UnLockId = other.UnLockId;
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
			case 24u:
				ItemType = (FavorItemType)input.ReadEnum();
				break;
			case 48u:
				UnLockId = input.ReadInt32();
				break;
			case 56u:
				ErrCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
