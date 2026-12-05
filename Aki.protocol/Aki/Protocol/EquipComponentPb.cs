using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EquipComponentPb : IMessage<EquipComponentPb>, IMessage, IEquatable<EquipComponentPb>, IDeepCloneable<EquipComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeaponIdFieldNumber = 1;

	private int weaponId_;

	public const int WeaponBreachLevelFieldNumber = 2;

	private int weaponBreachLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponId
	{
		get
		{
			return weaponId_;
		}
		set
		{
			weaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponBreachLevel
	{
		get
		{
			return weaponBreachLevel_;
		}
		set
		{
			weaponBreachLevel_ = value;
		}
	}

	public static EquipComponentPb Create()
	{
		return new EquipComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EquipComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EquipComponentPb(EquipComponentPb other)
		: this()
	{
		weaponId_ = other.weaponId_;
		weaponBreachLevel_ = other.weaponBreachLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EquipComponentPb Clone()
	{
		return new EquipComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EquipComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EquipComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (WeaponBreachLevel != other.WeaponBreachLevel)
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
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		if (WeaponBreachLevel != 0)
		{
			num ^= WeaponBreachLevel.GetHashCode();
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
		if (WeaponId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WeaponId);
		}
		if (WeaponBreachLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WeaponBreachLevel);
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
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		if (WeaponBreachLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponBreachLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EquipComponentPb other)
	{
		if (other != null)
		{
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.WeaponBreachLevel != 0)
			{
				WeaponBreachLevel = other.WeaponBreachLevel;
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
				WeaponId = input.ReadInt32();
				break;
			case 16u:
				WeaponBreachLevel = input.ReadInt32();
				break;
			}
		}
	}
}
