using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchDirectDamageAction : IMessage<DiceGameMatchDirectDamageAction>, IMessage, IEquatable<DiceGameMatchDirectDamageAction>, IDeepCloneable<DiceGameMatchDirectDamageAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DirectDamageFieldNumber = 1;

	private int directDamage_;

	public const int RealDamageFieldNumber = 2;

	private int realDamage_;

	public const int UnitsFieldNumber = 3;

	private static readonly FieldCodec<DiceGameMatchUnit> _repeated_units_codec = FieldCodec.ForMessage<DiceGameMatchUnit>(26u, DiceGameMatchUnit.Parser);

	private readonly RepeatedField<DiceGameMatchUnit> units_ = new RepeatedField<DiceGameMatchUnit>();

	public const int HpBarBrokenFieldNumber = 4;

	private bool hpBarBroken_;

	public const int TargetIncIdFieldNumber = 5;

	private int targetIncId_;

	public const int ShowTypeFieldNumber = 6;

	private DiceGameMatchDirectDamageShowType showType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DirectDamage
	{
		get
		{
			return directDamage_;
		}
		set
		{
			directDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RealDamage
	{
		get
		{
			return realDamage_;
		}
		set
		{
			realDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchUnit> Units => units_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HpBarBroken
	{
		get
		{
			return hpBarBroken_;
		}
		set
		{
			hpBarBroken_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetIncId
	{
		get
		{
			return targetIncId_;
		}
		set
		{
			targetIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDirectDamageShowType ShowType
	{
		get
		{
			return showType_;
		}
		set
		{
			showType_ = value;
		}
	}

	public static DiceGameMatchDirectDamageAction Create()
	{
		return new DiceGameMatchDirectDamageAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDirectDamageAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDirectDamageAction(DiceGameMatchDirectDamageAction other)
		: this()
	{
		directDamage_ = other.directDamage_;
		realDamage_ = other.realDamage_;
		units_ = other.units_.Clone();
		hpBarBroken_ = other.hpBarBroken_;
		targetIncId_ = other.targetIncId_;
		showType_ = other.showType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDirectDamageAction Clone()
	{
		return new DiceGameMatchDirectDamageAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchDirectDamageAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchDirectDamageAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DirectDamage != other.DirectDamage)
		{
			return false;
		}
		if (RealDamage != other.RealDamage)
		{
			return false;
		}
		if (!units_.Equals(other.units_))
		{
			return false;
		}
		if (HpBarBroken != other.HpBarBroken)
		{
			return false;
		}
		if (TargetIncId != other.TargetIncId)
		{
			return false;
		}
		if (ShowType != other.ShowType)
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
		if (DirectDamage != 0)
		{
			num ^= DirectDamage.GetHashCode();
		}
		if (RealDamage != 0)
		{
			num ^= RealDamage.GetHashCode();
		}
		num ^= ((object)units_).GetHashCode();
		if (HpBarBroken)
		{
			num ^= HpBarBroken.GetHashCode();
		}
		if (TargetIncId != 0)
		{
			num ^= TargetIncId.GetHashCode();
		}
		if (ShowType != DiceGameMatchDirectDamageShowType.Common)
		{
			num ^= ShowType.GetHashCode();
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
		if (DirectDamage != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DirectDamage);
		}
		if (RealDamage != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RealDamage);
		}
		units_.WriteTo(ref output, _repeated_units_codec);
		if (HpBarBroken)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(HpBarBroken);
		}
		if (TargetIncId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(TargetIncId);
		}
		if (ShowType != DiceGameMatchDirectDamageShowType.Common)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)ShowType);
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
		if (DirectDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirectDamage);
		}
		if (RealDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RealDamage);
		}
		num += units_.CalculateSize(_repeated_units_codec);
		if (HpBarBroken)
		{
			num += 2;
		}
		if (TargetIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetIncId);
		}
		if (ShowType != DiceGameMatchDirectDamageShowType.Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShowType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchDirectDamageAction other)
	{
		if (other != null)
		{
			if (other.DirectDamage != 0)
			{
				DirectDamage = other.DirectDamage;
			}
			if (other.RealDamage != 0)
			{
				RealDamage = other.RealDamage;
			}
			units_.Add((IEnumerable<DiceGameMatchUnit>)other.units_);
			if (other.HpBarBroken)
			{
				HpBarBroken = other.HpBarBroken;
			}
			if (other.TargetIncId != 0)
			{
				TargetIncId = other.TargetIncId;
			}
			if (other.ShowType != DiceGameMatchDirectDamageShowType.Common)
			{
				ShowType = other.ShowType;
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
				DirectDamage = input.ReadInt32();
				break;
			case 16u:
				RealDamage = input.ReadInt32();
				break;
			case 26u:
				units_.AddEntriesFrom(ref input, _repeated_units_codec);
				break;
			case 32u:
				HpBarBroken = input.ReadBool();
				break;
			case 40u:
				TargetIncId = input.ReadInt32();
				break;
			case 48u:
				ShowType = (DiceGameMatchDirectDamageShowType)input.ReadEnum();
				break;
			}
		}
	}
}
