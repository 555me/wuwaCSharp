using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BirthRoleSelect : IMessage<BirthRoleSelect>, IMessage, IEquatable<BirthRoleSelect>, IDeepCloneable<BirthRoleSelect>, IBufferMessage
{
	private static readonly MessageParser<BirthRoleSelect> _parser = new MessageParser<BirthRoleSelect>((Func<BirthRoleSelect>)(() => new BirthRoleSelect()));

	private UnknownFieldSet _unknownFields;

	public const int YearFieldNumber = 1;

	private int year_;

	public const int RoleFieldNumber = 2;

	private int role_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BirthRoleSelect> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Year
	{
		get
		{
			return year_;
		}
		set
		{
			year_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Role
	{
		get
		{
			return role_;
		}
		set
		{
			role_ = value;
		}
	}

	public static BirthRoleSelect Create()
	{
		return new BirthRoleSelect();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthRoleSelect()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthRoleSelect(BirthRoleSelect other)
		: this()
	{
		year_ = other.year_;
		role_ = other.role_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BirthRoleSelect Clone()
	{
		return new BirthRoleSelect(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BirthRoleSelect);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BirthRoleSelect other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Year != other.Year)
		{
			return false;
		}
		if (Role != other.Role)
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
		if (Year != 0)
		{
			num ^= Year.GetHashCode();
		}
		if (Role != 0)
		{
			num ^= Role.GetHashCode();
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
		if (Year != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Year);
		}
		if (Role != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Role);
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
		if (Year != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Year);
		}
		if (Role != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Role);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BirthRoleSelect other)
	{
		if (other != null)
		{
			if (other.Year != 0)
			{
				Year = other.Year;
			}
			if (other.Role != 0)
			{
				Role = other.Role;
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
				Year = input.ReadInt32();
				break;
			case 16u:
				Role = input.ReadInt32();
				break;
			}
		}
	}
}
