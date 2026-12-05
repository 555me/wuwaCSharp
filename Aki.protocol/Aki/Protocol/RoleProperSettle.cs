using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleProperSettle : IMessage<RoleProperSettle>, IMessage, IEquatable<RoleProperSettle>, IDeepCloneable<RoleProperSettle>, IBufferMessage
{
	private static readonly MessageParser<RoleProperSettle> _parser = new MessageParser<RoleProperSettle>((Func<RoleProperSettle>)(() => new RoleProperSettle()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int PropertyAFieldNumber = 2;

	private int propertyA_;

	public const int PropertyBFieldNumber = 3;

	private int propertyB_;

	public const int PropertyCFieldNumber = 4;

	private int propertyC_;

	public const int LevelFieldNumber = 5;

	private int level_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleProperSettle> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int PropertyA
	{
		get
		{
			return propertyA_;
		}
		set
		{
			propertyA_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PropertyB
	{
		get
		{
			return propertyB_;
		}
		set
		{
			propertyB_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PropertyC
	{
		get
		{
			return propertyC_;
		}
		set
		{
			propertyC_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	public static RoleProperSettle Create()
	{
		return new RoleProperSettle();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleProperSettle()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleProperSettle(RoleProperSettle other)
		: this()
	{
		roleId_ = other.roleId_;
		propertyA_ = other.propertyA_;
		propertyB_ = other.propertyB_;
		propertyC_ = other.propertyC_;
		level_ = other.level_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleProperSettle Clone()
	{
		return new RoleProperSettle(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleProperSettle);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleProperSettle other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (PropertyA != other.PropertyA)
		{
			return false;
		}
		if (PropertyB != other.PropertyB)
		{
			return false;
		}
		if (PropertyC != other.PropertyC)
		{
			return false;
		}
		if (Level != other.Level)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (PropertyA != 0)
		{
			num ^= PropertyA.GetHashCode();
		}
		if (PropertyB != 0)
		{
			num ^= PropertyB.GetHashCode();
		}
		if (PropertyC != 0)
		{
			num ^= PropertyC.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (PropertyA != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PropertyA);
		}
		if (PropertyB != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PropertyB);
		}
		if (PropertyC != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PropertyC);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Level);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (PropertyA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyA);
		}
		if (PropertyB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyB);
		}
		if (PropertyC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyC);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleProperSettle other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.PropertyA != 0)
			{
				PropertyA = other.PropertyA;
			}
			if (other.PropertyB != 0)
			{
				PropertyB = other.PropertyB;
			}
			if (other.PropertyC != 0)
			{
				PropertyC = other.PropertyC;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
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
			case 16u:
				PropertyA = input.ReadInt32();
				break;
			case 24u:
				PropertyB = input.ReadInt32();
				break;
			case 32u:
				PropertyC = input.ReadInt32();
				break;
			case 40u:
				Level = input.ReadInt32();
				break;
			}
		}
	}
}
