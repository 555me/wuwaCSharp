using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsWeapon : IMessage<SurvivorsWeapon>, IMessage, IEquatable<SurvivorsWeapon>, IDeepCloneable<SurvivorsWeapon>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int level_;

	public const int MaxLevelFieldNumber = 2;

	private int maxLevel_;

	public const int AffixsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_affixs_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> affixs_ = new RepeatedField<int>();

	public const int EvolvesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_evolves_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> evolves_ = new RepeatedField<int>();

	public const int KillMonsterCountFieldNumber = 5;

	private int killMonsterCount_;

	public const int WeaponBondIdFieldNumber = 6;

	private int weaponBondId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLevel
	{
		get
		{
			return maxLevel_;
		}
		set
		{
			maxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Affixs => affixs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Evolves => evolves_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KillMonsterCount
	{
		get
		{
			return killMonsterCount_;
		}
		set
		{
			killMonsterCount_ = value;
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

	public static SurvivorsWeapon Create()
	{
		return new SurvivorsWeapon();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeapon()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeapon(SurvivorsWeapon other)
		: this()
	{
		level_ = other.level_;
		maxLevel_ = other.maxLevel_;
		affixs_ = other.affixs_.Clone();
		evolves_ = other.evolves_.Clone();
		killMonsterCount_ = other.killMonsterCount_;
		weaponBondId_ = other.weaponBondId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsWeapon Clone()
	{
		return new SurvivorsWeapon(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsWeapon);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsWeapon other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (MaxLevel != other.MaxLevel)
		{
			return false;
		}
		if (!affixs_.Equals(other.affixs_))
		{
			return false;
		}
		if (!evolves_.Equals(other.evolves_))
		{
			return false;
		}
		if (KillMonsterCount != other.KillMonsterCount)
		{
			return false;
		}
		if (WeaponBondId != other.WeaponBondId)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (MaxLevel != 0)
		{
			num ^= MaxLevel.GetHashCode();
		}
		num ^= ((object)affixs_).GetHashCode();
		num ^= ((object)evolves_).GetHashCode();
		if (KillMonsterCount != 0)
		{
			num ^= KillMonsterCount.GetHashCode();
		}
		if (WeaponBondId != 0)
		{
			num ^= WeaponBondId.GetHashCode();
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
		if (Level != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Level);
		}
		if (MaxLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MaxLevel);
		}
		affixs_.WriteTo(ref output, _repeated_affixs_codec);
		evolves_.WriteTo(ref output, _repeated_evolves_codec);
		if (KillMonsterCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(KillMonsterCount);
		}
		if (WeaponBondId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(WeaponBondId);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (MaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLevel);
		}
		num += affixs_.CalculateSize(_repeated_affixs_codec);
		num += evolves_.CalculateSize(_repeated_evolves_codec);
		if (KillMonsterCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillMonsterCount);
		}
		if (WeaponBondId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponBondId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsWeapon other)
	{
		if (other != null)
		{
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.MaxLevel != 0)
			{
				MaxLevel = other.MaxLevel;
			}
			affixs_.Add((IEnumerable<int>)other.affixs_);
			evolves_.Add((IEnumerable<int>)other.evolves_);
			if (other.KillMonsterCount != 0)
			{
				KillMonsterCount = other.KillMonsterCount;
			}
			if (other.WeaponBondId != 0)
			{
				WeaponBondId = other.WeaponBondId;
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
				Level = input.ReadInt32();
				break;
			case 16u:
				MaxLevel = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				affixs_.AddEntriesFrom(ref input, _repeated_affixs_codec);
				break;
			case 32u:
			case 34u:
				evolves_.AddEntriesFrom(ref input, _repeated_evolves_codec);
				break;
			case 40u:
				KillMonsterCount = input.ReadInt32();
				break;
			case 48u:
				WeaponBondId = input.ReadInt32();
				break;
			}
		}
	}
}
