using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballFormationRolePb : IMessage<PinballFormationRolePb>, IMessage, IEquatable<PinballFormationRolePb>, IDeepCloneable<PinballFormationRolePb>, IBufferMessage
{
	private static readonly MessageParser<PinballFormationRolePb> _parser = new MessageParser<PinballFormationRolePb>((Func<PinballFormationRolePb>)(() => new PinballFormationRolePb()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int TrialFieldNumber = 2;

	private bool trial_;

	public const int LevelIdFieldNumber = 3;

	private int levelId_;

	public const int HasWeaponFieldNumber = 4;

	private bool hasWeapon_;

	public const int WeaponIdFieldNumber = 6;

	private int weaponId_;

	public const int RandomAffixIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_randomAffixIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> randomAffixIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PinballFormationRolePb> Parser => _parser;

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
	public bool Trial
	{
		get
		{
			return trial_;
		}
		set
		{
			trial_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWeapon
	{
		get
		{
			return hasWeapon_;
		}
		set
		{
			hasWeapon_ = value;
		}
	}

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
	public RepeatedField<int> RandomAffixIds => randomAffixIds_;

	public static PinballFormationRolePb Create()
	{
		return new PinballFormationRolePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFormationRolePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFormationRolePb(PinballFormationRolePb other)
		: this()
	{
		roleId_ = other.roleId_;
		trial_ = other.trial_;
		levelId_ = other.levelId_;
		hasWeapon_ = other.hasWeapon_;
		weaponId_ = other.weaponId_;
		randomAffixIds_ = other.randomAffixIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFormationRolePb Clone()
	{
		return new PinballFormationRolePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballFormationRolePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballFormationRolePb other)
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
		if (Trial != other.Trial)
		{
			return false;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (HasWeapon != other.HasWeapon)
		{
			return false;
		}
		if (WeaponId != other.WeaponId)
		{
			return false;
		}
		if (!randomAffixIds_.Equals(other.randomAffixIds_))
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
		if (Trial)
		{
			num ^= Trial.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (HasWeapon)
		{
			num ^= HasWeapon.GetHashCode();
		}
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		num ^= ((object)randomAffixIds_).GetHashCode();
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
		if (Trial)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Trial);
		}
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(LevelId);
		}
		if (HasWeapon)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(HasWeapon);
		}
		if (WeaponId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(WeaponId);
		}
		randomAffixIds_.WriteTo(ref output, _repeated_randomAffixIds_codec);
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
		if (Trial)
		{
			num += 2;
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (HasWeapon)
		{
			num += 2;
		}
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		num += randomAffixIds_.CalculateSize(_repeated_randomAffixIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballFormationRolePb other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.Trial)
			{
				Trial = other.Trial;
			}
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.HasWeapon)
			{
				HasWeapon = other.HasWeapon;
			}
			if (other.WeaponId != 0)
			{
				WeaponId = other.WeaponId;
			}
			randomAffixIds_.Add((IEnumerable<int>)other.randomAffixIds_);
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
				Trial = input.ReadBool();
				break;
			case 24u:
				LevelId = input.ReadInt32();
				break;
			case 32u:
				HasWeapon = input.ReadBool();
				break;
			case 48u:
				WeaponId = input.ReadInt32();
				break;
			case 56u:
			case 58u:
				randomAffixIds_.AddEntriesFrom(ref input, _repeated_randomAffixIds_codec);
				break;
			}
		}
	}
}
