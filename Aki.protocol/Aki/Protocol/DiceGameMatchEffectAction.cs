using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchEffectAction : IMessage<DiceGameMatchEffectAction>, IMessage, IEquatable<DiceGameMatchEffectAction>, IDeepCloneable<DiceGameMatchEffectAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReasonFieldNumber = 1;

	private int reason_;

	public const int EffectsFieldNumber = 2;

	private static readonly FieldCodec<DiceGameMatchEffect> _repeated_effects_codec = FieldCodec.ForMessage<DiceGameMatchEffect>(18u, DiceGameMatchEffect.Parser);

	private readonly RepeatedField<DiceGameMatchEffect> effects_ = new RepeatedField<DiceGameMatchEffect>();

	public const int UnitsFieldNumber = 3;

	private static readonly FieldCodec<DiceGameMatchUnit> _repeated_units_codec = FieldCodec.ForMessage<DiceGameMatchUnit>(26u, DiceGameMatchUnit.Parser);

	private readonly RepeatedField<DiceGameMatchUnit> units_ = new RepeatedField<DiceGameMatchUnit>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchEffect> Effects => effects_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchUnit> Units => units_;

	public static DiceGameMatchEffectAction Create()
	{
		return new DiceGameMatchEffectAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEffectAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEffectAction(DiceGameMatchEffectAction other)
		: this()
	{
		reason_ = other.reason_;
		effects_ = other.effects_.Clone();
		units_ = other.units_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEffectAction Clone()
	{
		return new DiceGameMatchEffectAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchEffectAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchEffectAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (!effects_.Equals(other.effects_))
		{
			return false;
		}
		if (!units_.Equals(other.units_))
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
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
		}
		num ^= ((object)effects_).GetHashCode();
		num ^= ((object)units_).GetHashCode();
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
		if (Reason != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Reason);
		}
		effects_.WriteTo(ref output, _repeated_effects_codec);
		units_.WriteTo(ref output, _repeated_units_codec);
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
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		num += effects_.CalculateSize(_repeated_effects_codec);
		num += units_.CalculateSize(_repeated_units_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchEffectAction other)
	{
		if (other != null)
		{
			if (other.Reason != 0)
			{
				Reason = other.Reason;
			}
			effects_.Add((IEnumerable<DiceGameMatchEffect>)other.effects_);
			units_.Add((IEnumerable<DiceGameMatchUnit>)other.units_);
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
				Reason = input.ReadInt32();
				break;
			case 18u:
				effects_.AddEntriesFrom(ref input, _repeated_effects_codec);
				break;
			case 26u:
				units_.AddEntriesFrom(ref input, _repeated_units_codec);
				break;
			}
		}
	}
}
