using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WeaponItem : IMessage<WeaponItem>, IMessage, IEquatable<WeaponItem>, IDeepCloneable<WeaponItem>, IBufferMessage
{
	private static readonly MessageParser<WeaponItem> _parser = new MessageParser<WeaponItem>((Func<WeaponItem>)(() => new WeaponItem()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int IncrIdFieldNumber = 2;

	private int incrId_;

	public const int FuncValueFieldNumber = 3;

	private int funcValue_;

	public const int WeaponLevelFieldNumber = 4;

	private int weaponLevel_;

	public const int WeaponExpFieldNumber = 5;

	private int weaponExp_;

	public const int WeaponBreachFieldNumber = 6;

	private int weaponBreach_;

	public const int WeaponResonLevelFieldNumber = 7;

	private int weaponResonLevel_;

	public const int RoleIdFieldNumber = 8;

	private int roleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WeaponItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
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
	public int WeaponLevel
	{
		get
		{
			return weaponLevel_;
		}
		set
		{
			weaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponExp
	{
		get
		{
			return weaponExp_;
		}
		set
		{
			weaponExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponBreach
	{
		get
		{
			return weaponBreach_;
		}
		set
		{
			weaponBreach_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponResonLevel
	{
		get
		{
			return weaponResonLevel_;
		}
		set
		{
			weaponResonLevel_ = value;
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

	public static WeaponItem Create()
	{
		return new WeaponItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItem(WeaponItem other)
		: this()
	{
		id_ = other.id_;
		incrId_ = other.incrId_;
		funcValue_ = other.funcValue_;
		weaponLevel_ = other.weaponLevel_;
		weaponExp_ = other.weaponExp_;
		weaponBreach_ = other.weaponBreach_;
		weaponResonLevel_ = other.weaponResonLevel_;
		roleId_ = other.roleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponItem Clone()
	{
		return new WeaponItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeaponItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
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
		if (WeaponLevel != other.WeaponLevel)
		{
			return false;
		}
		if (WeaponExp != other.WeaponExp)
		{
			return false;
		}
		if (WeaponBreach != other.WeaponBreach)
		{
			return false;
		}
		if (WeaponResonLevel != other.WeaponResonLevel)
		{
			return false;
		}
		if (RoleId != other.RoleId)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
		}
		if (FuncValue != 0)
		{
			num ^= FuncValue.GetHashCode();
		}
		if (WeaponLevel != 0)
		{
			num ^= WeaponLevel.GetHashCode();
		}
		if (WeaponExp != 0)
		{
			num ^= WeaponExp.GetHashCode();
		}
		if (WeaponBreach != 0)
		{
			num ^= WeaponBreach.GetHashCode();
		}
		if (WeaponResonLevel != 0)
		{
			num ^= WeaponResonLevel.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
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
		if (WeaponLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(WeaponLevel);
		}
		if (WeaponExp != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(WeaponExp);
		}
		if (WeaponBreach != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(WeaponBreach);
		}
		if (WeaponResonLevel != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(WeaponResonLevel);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)64);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (FuncValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncValue);
		}
		if (WeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponLevel);
		}
		if (WeaponExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponExp);
		}
		if (WeaponBreach != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponBreach);
		}
		if (WeaponResonLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponResonLevel);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeaponItem other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.IncrId != 0)
			{
				IncrId = other.IncrId;
			}
			if (other.FuncValue != 0)
			{
				FuncValue = other.FuncValue;
			}
			if (other.WeaponLevel != 0)
			{
				WeaponLevel = other.WeaponLevel;
			}
			if (other.WeaponExp != 0)
			{
				WeaponExp = other.WeaponExp;
			}
			if (other.WeaponBreach != 0)
			{
				WeaponBreach = other.WeaponBreach;
			}
			if (other.WeaponResonLevel != 0)
			{
				WeaponResonLevel = other.WeaponResonLevel;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				IncrId = input.ReadInt32();
				break;
			case 24u:
				FuncValue = input.ReadInt32();
				break;
			case 32u:
				WeaponLevel = input.ReadInt32();
				break;
			case 40u:
				WeaponExp = input.ReadInt32();
				break;
			case 48u:
				WeaponBreach = input.ReadInt32();
				break;
			case 56u:
				WeaponResonLevel = input.ReadInt32();
				break;
			case 64u:
				RoleId = input.ReadInt32();
				break;
			}
		}
	}
}
