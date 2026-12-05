using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsWeaponLv : IMessage<SurvivorsWeaponLv>, IMessage, IEquatable<SurvivorsWeaponLv>, IDeepCloneable<SurvivorsWeaponLv>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WeaponIdFieldNumber = 1;

	private int weaponId_;

	public const int SurvivorsWeaponFieldNumber = 2;

	private SurvivorsWeapon survivorsWeapon_;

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
	public SurvivorsWeapon SurvivorsWeapon
	{
		get
		{
			return survivorsWeapon_;
		}
		set
		{
			survivorsWeapon_ = value;
		}
	}

	public static SurvivorsWeaponLv Create()
	{
		return new SurvivorsWeaponLv();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponLv()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponLv(SurvivorsWeaponLv other)
		: this()
	{
		weaponId_ = other.weaponId_;
		survivorsWeapon_ = ((other.survivorsWeapon_ != null) ? other.survivorsWeapon_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeaponLv Clone()
	{
		return new SurvivorsWeaponLv(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsWeaponLv);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsWeaponLv other)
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
		if (!object.Equals(SurvivorsWeapon, other.SurvivorsWeapon))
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
		if (survivorsWeapon_ != null)
		{
			num ^= SurvivorsWeapon.GetHashCode();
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
		if (survivorsWeapon_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SurvivorsWeapon);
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
		if (survivorsWeapon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsWeapon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsWeaponLv other)
	{
		if (other == null)
		{
			return;
		}
		if (other.WeaponId != 0)
		{
			WeaponId = other.WeaponId;
		}
		if (other.survivorsWeapon_ != null)
		{
			if (survivorsWeapon_ == null)
			{
				SurvivorsWeapon = new SurvivorsWeapon();
			}
			SurvivorsWeapon.MergeFrom(other.SurvivorsWeapon);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 18u:
				if (survivorsWeapon_ == null)
				{
					SurvivorsWeapon = new SurvivorsWeapon();
				}
				input.ReadMessage((IMessage)(object)SurvivorsWeapon);
				break;
			}
		}
	}
}
