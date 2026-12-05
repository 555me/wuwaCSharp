using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleFavorUnLockRequest)]
public sealed class RoleFavorUnLockRequest : IMessage<RoleFavorUnLockRequest>, IMessage, IEquatable<RoleFavorUnLockRequest>, IDeepCloneable<RoleFavorUnLockRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemTypeFieldNumber = 9;

	private FavorItemType itemType_;

	public const int RoleIdFieldNumber = 4;

	private int roleId_;

	public const int UnLockIdFieldNumber = 14;

	private int unLockId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static RoleFavorUnLockRequest Create()
	{
		return new RoleFavorUnLockRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorUnLockRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorUnLockRequest(RoleFavorUnLockRequest other)
		: this()
	{
		itemType_ = other.itemType_;
		roleId_ = other.roleId_;
		unLockId_ = other.unLockId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorUnLockRequest Clone()
	{
		return new RoleFavorUnLockRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleFavorUnLockRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleFavorUnLockRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleId);
		}
		if (ItemType != FavorItemType.Word)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)ItemType);
		}
		if (UnLockId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(UnLockId);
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
	public void MergeFrom(RoleFavorUnLockRequest other)
	{
		if (other != null)
		{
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
			case 32u:
				RoleId = input.ReadInt32();
				break;
			case 72u:
				ItemType = (FavorItemType)input.ReadEnum();
				break;
			case 112u:
				UnLockId = input.ReadInt32();
				break;
			}
		}
	}
}
