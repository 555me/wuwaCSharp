using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BirthDayCardRoleRequest)]
public sealed class BirthDayCardRoleRequest : IMessage<BirthDayCardRoleRequest>, IMessage, IEquatable<BirthDayCardRoleRequest>, IDeepCloneable<BirthDayCardRoleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIDFieldNumber = 5;

	private int roleID_;

	public const int YearIdFieldNumber = 13;

	private int yearId_;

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
	public int YearId
	{
		get
		{
			return yearId_;
		}
		set
		{
			yearId_ = value;
		}
	}

	public static BirthDayCardRoleRequest Create()
	{
		return new BirthDayCardRoleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthDayCardRoleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthDayCardRoleRequest(BirthDayCardRoleRequest other)
		: this()
	{
		roleID_ = other.roleID_;
		yearId_ = other.yearId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthDayCardRoleRequest Clone()
	{
		return new BirthDayCardRoleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BirthDayCardRoleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BirthDayCardRoleRequest other)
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
		if (YearId != other.YearId)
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
		if (YearId != 0)
		{
			num ^= YearId.GetHashCode();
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
			output.WriteRawTag((byte)40);
			output.WriteInt32(RoleID);
		}
		if (YearId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(YearId);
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
		if (YearId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(YearId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BirthDayCardRoleRequest other)
	{
		if (other != null)
		{
			if (other.RoleID != 0)
			{
				RoleID = other.RoleID;
			}
			if (other.YearId != 0)
			{
				YearId = other.YearId;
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
			case 40u:
				RoleID = input.ReadInt32();
				break;
			case 104u:
				YearId = input.ReadInt32();
				break;
			}
		}
	}
}
