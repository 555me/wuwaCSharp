using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsWeaponEvolve : IMessage<SurvivorsWeaponEvolve>, IMessage, IEquatable<SurvivorsWeaponEvolve>, IDeepCloneable<SurvivorsWeaponEvolve>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeaponIdFieldNumber = 1;

	private int weaponId_;

	public const int WeaponBondIdFieldNumber = 2;

	private int weaponBondId_;

	public const int WeaponIncIdFieldNumber = 3;

	private int weaponIncId_;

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
	public int WeaponBondId
	{
		get
		{
			return weaponBondId_;
		}
		set
		{
			weaponBondId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponIncId
	{
		get
		{
			return weaponIncId_;
		}
		set
		{
			weaponIncId_ = value;
		}
	}

	public static SurvivorsWeaponEvolve Create()
	{
		return new SurvivorsWeaponEvolve();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponEvolve()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponEvolve(SurvivorsWeaponEvolve other)
		: this()
	{
		weaponId_ = other.weaponId_;
		weaponBondId_ = other.weaponBondId_;
		weaponIncId_ = other.weaponIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponEvolve Clone()
	{
		return new SurvivorsWeaponEvolve(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsWeaponEvolve);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsWeaponEvolve other)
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
		if (WeaponBondId != other.WeaponBondId)
		{
			return false;
		}
		if (WeaponIncId != other.WeaponIncId)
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
		if (WeaponBondId != 0)
		{
			num ^= WeaponBondId.GetHashCode();
		}
		if (WeaponIncId != 0)
		{
			num ^= WeaponIncId.GetHashCode();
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
		if (WeaponBondId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WeaponBondId);
		}
		if (WeaponIncId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(WeaponIncId);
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
		if (WeaponBondId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponBondId);
		}
		if (WeaponIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsWeaponEvolve other)
	{
		if (other != null)
		{
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			if (other.WeaponBondId != 0)
			{
				WeaponBondId = other.WeaponBondId;
			}
			if (other.WeaponIncId != 0)
			{
				WeaponIncId = other.WeaponIncId;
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
				WeaponBondId = input.ReadInt32();
				break;
			case 24u:
				WeaponIncId = input.ReadInt32();
				break;
			}
		}
	}
}
