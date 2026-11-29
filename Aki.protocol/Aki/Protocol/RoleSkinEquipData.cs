using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleSkinEquipData : IMessage<RoleSkinEquipData>, IMessage, IEquatable<RoleSkinEquipData>, IDeepCloneable<RoleSkinEquipData>, IBufferMessage
{
	private static readonly MessageParser<RoleSkinEquipData> _parser = new MessageParser<RoleSkinEquipData>((Func<RoleSkinEquipData>)(() => new RoleSkinEquipData()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIDFieldNumber = 1;

	private int roleID_;

	public const int SkinItemIdFieldNumber = 2;

	private int skinItemId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleSkinEquipData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleID
	{
		get
		{
			return roleID_;
		}
		set
		{
			roleID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinItemId
	{
		get
		{
			return skinItemId_;
		}
		set
		{
			skinItemId_ = value;
		}
	}

	public static RoleSkinEquipData Create()
	{
		return new RoleSkinEquipData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinEquipData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinEquipData(RoleSkinEquipData other)
		: this()
	{
		roleID_ = other.roleID_;
		skinItemId_ = other.skinItemId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleSkinEquipData Clone()
	{
		return new RoleSkinEquipData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleSkinEquipData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleSkinEquipData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleID != other.RoleID)
		{
			return false;
		}
		if (SkinItemId != other.SkinItemId)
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
		if (RoleID != 0)
		{
			num ^= RoleID.GetHashCode();
		}
		if (SkinItemId != 0)
		{
			num ^= SkinItemId.GetHashCode();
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
		if (RoleID != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleID);
		}
		if (SkinItemId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SkinItemId);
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
		if (RoleID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleID);
		}
		if (SkinItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleSkinEquipData other)
	{
		if (other != null)
		{
			if (other.RoleID != 0)
			{
				RoleID = other.RoleID;
			}
			if (other.SkinItemId != 0)
			{
				SkinItemId = other.SkinItemId;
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
				RoleID = input.ReadInt32();
				break;
			case 16u:
				SkinItemId = input.ReadInt32();
				break;
			}
		}
	}
}
