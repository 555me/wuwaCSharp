using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballWeapon : IMessage<PinballWeapon>, IMessage, IEquatable<PinballWeapon>, IDeepCloneable<PinballWeapon>, IBufferMessage
{
	private static readonly MessageParser<PinballWeapon> _parser = new MessageParser<PinballWeapon>((Func<PinballWeapon>)(() => new PinballWeapon()));

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int IncrIdFieldNumber = 2;

	private int incrId_;

	public const int FuncValueFieldNumber = 3;

	private int funcValue_;

	public const int RoleIdFieldNumber = 4;

	private int roleId_;

	public const int SubEntryIdFieldNumber = 5;

	private int subEntryId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PinballWeapon> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncrId
	{
		get
		{
			return incrId_;
		}
		set
		{
			incrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FuncValue
	{
		get
		{
			return funcValue_;
		}
		set
		{
			funcValue_ = value;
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
	public int SubEntryId
	{
		get
		{
			return subEntryId_;
		}
		set
		{
			subEntryId_ = value;
		}
	}

	public static PinballWeapon Create()
	{
		return new PinballWeapon();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballWeapon()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballWeapon(PinballWeapon other)
		: this()
	{
		configId_ = other.configId_;
		incrId_ = other.incrId_;
		funcValue_ = other.funcValue_;
		roleId_ = other.roleId_;
		subEntryId_ = other.subEntryId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballWeapon Clone()
	{
		return new PinballWeapon(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballWeapon);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballWeapon other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (IncrId != other.IncrId)
		{
			return false;
		}
		if (FuncValue != other.FuncValue)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (SubEntryId != other.SubEntryId)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
		}
		if (FuncValue != 0)
		{
			num ^= FuncValue.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (SubEntryId != 0)
		{
			num ^= SubEntryId.GetHashCode();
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(IncrId);
		}
		if (FuncValue != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(FuncValue);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleId);
		}
		if (SubEntryId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SubEntryId);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (FuncValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncValue);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (SubEntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubEntryId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballWeapon other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.IncrId != 0)
			{
				IncrId = other.IncrId;
			}
			if (other.FuncValue != 0)
			{
				FuncValue = other.FuncValue;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.SubEntryId != 0)
			{
				SubEntryId = other.SubEntryId;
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
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				IncrId = input.ReadInt32();
				break;
			case 24u:
				FuncValue = input.ReadInt32();
				break;
			case 32u:
				RoleId = input.ReadInt32();
				break;
			case 40u:
				SubEntryId = input.ReadInt32();
				break;
			}
		}
	}
}
