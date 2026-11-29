using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneWeaponItemInfo : IMessage<OneWeaponItemInfo>, IMessage, IEquatable<OneWeaponItemInfo>, IDeepCloneable<OneWeaponItemInfo>, IBufferMessage
{
	private static readonly MessageParser<OneWeaponItemInfo> _parser = new MessageParser<OneWeaponItemInfo>((Func<OneWeaponItemInfo>)(() => new OneWeaponItemInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 1;

	private int incId_;

	public const int WeaponLevelFieldNumber = 2;

	private int weaponLevel_;

	public const int WeaponExpFieldNumber = 3;

	private int weaponExp_;

	public const int WeaponBreachFieldNumber = 4;

	private int weaponBreach_;

	public const int WeaponResonLevelFieldNumber = 5;

	private int weaponResonLevel_;

	public const int RoleIdFieldNumber = 6;

	private int roleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneWeaponItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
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

	public static OneWeaponItemInfo Create()
	{
		return new OneWeaponItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneWeaponItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneWeaponItemInfo(OneWeaponItemInfo other)
		: this()
	{
		incId_ = other.incId_;
		weaponLevel_ = other.weaponLevel_;
		weaponExp_ = other.weaponExp_;
		weaponBreach_ = other.weaponBreach_;
		weaponResonLevel_ = other.weaponResonLevel_;
		roleId_ = other.roleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneWeaponItemInfo Clone()
	{
		return new OneWeaponItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneWeaponItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneWeaponItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(IncId);
		}
		if (WeaponLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WeaponLevel);
		}
		if (WeaponExp != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(WeaponExp);
		}
		if (WeaponBreach != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(WeaponBreach);
		}
		if (WeaponResonLevel != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(WeaponResonLevel);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)48);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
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
	public void MergeFrom(OneWeaponItemInfo other)
	{
		if (other != null)
		{
			if (other.IncId != 0)
			{
				IncId = other.IncId;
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
				IncId = input.ReadInt32();
				break;
			case 16u:
				WeaponLevel = input.ReadInt32();
				break;
			case 24u:
				WeaponExp = input.ReadInt32();
				break;
			case 32u:
				WeaponBreach = input.ReadInt32();
				break;
			case 40u:
				WeaponResonLevel = input.ReadInt32();
				break;
			case 48u:
				RoleId = input.ReadInt32();
				break;
			}
		}
	}
}
