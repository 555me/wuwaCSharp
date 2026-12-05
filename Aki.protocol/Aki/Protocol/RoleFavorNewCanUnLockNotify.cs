using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleFavorNewCanUnLockNotify)]
public sealed class RoleFavorNewCanUnLockNotify : IMessage<RoleFavorNewCanUnLockNotify>, IMessage, IEquatable<RoleFavorNewCanUnLockNotify>, IDeepCloneable<RoleFavorNewCanUnLockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemTypeFieldNumber = 11;

	private FavorItemType itemType_;

	public const int RoleIdFieldNumber = 10;

	private int roleId_;

	public const int CanUnLockIdFieldNumber = 6;

	private int canUnLockId_;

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
	public int CanUnLockId
	{
		get
		{
			return canUnLockId_;
		}
		set
		{
			canUnLockId_ = value;
		}
	}

	public static RoleFavorNewCanUnLockNotify Create()
	{
		return new RoleFavorNewCanUnLockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorNewCanUnLockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorNewCanUnLockNotify(RoleFavorNewCanUnLockNotify other)
		: this()
	{
		itemType_ = other.itemType_;
		roleId_ = other.roleId_;
		canUnLockId_ = other.canUnLockId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleFavorNewCanUnLockNotify Clone()
	{
		return new RoleFavorNewCanUnLockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleFavorNewCanUnLockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleFavorNewCanUnLockNotify other)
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
		if (CanUnLockId != other.CanUnLockId)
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
		if (CanUnLockId != 0)
		{
			num ^= CanUnLockId.GetHashCode();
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
		if (CanUnLockId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CanUnLockId);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(RoleId);
		}
		if (ItemType != FavorItemType.Word)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)ItemType);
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
		if (CanUnLockId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanUnLockId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleFavorNewCanUnLockNotify other)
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
			if (other.CanUnLockId != 0)
			{
				CanUnLockId = other.CanUnLockId;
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
			case 48u:
				CanUnLockId = input.ReadInt32();
				break;
			case 80u:
				RoleId = input.ReadInt32();
				break;
			case 88u:
				ItemType = (FavorItemType)input.ReadEnum();
				break;
			}
		}
	}
}
