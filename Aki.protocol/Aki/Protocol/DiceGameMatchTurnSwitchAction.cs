using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchTurnSwitchAction : IMessage<DiceGameMatchTurnSwitchAction>, IMessage, IEquatable<DiceGameMatchTurnSwitchAction>, IDeepCloneable<DiceGameMatchTurnSwitchAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsSelfTurnFieldNumber = 1;

	private bool isSelfTurn_;

	public const int EffectsFieldNumber = 2;

	private static readonly FieldCodec<DiceGameMatchEffect> _repeated_effects_codec = FieldCodec.ForMessage<DiceGameMatchEffect>(18u, DiceGameMatchEffect.Parser);

	private readonly RepeatedField<DiceGameMatchEffect> effects_ = new RepeatedField<DiceGameMatchEffect>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSelfTurn
	{
		get
		{
			return isSelfTurn_;
		}
		set
		{
			isSelfTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchEffect> Effects => effects_;

	public static DiceGameMatchTurnSwitchAction Create()
	{
		return new DiceGameMatchTurnSwitchAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchTurnSwitchAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchTurnSwitchAction(DiceGameMatchTurnSwitchAction other)
		: this()
	{
		isSelfTurn_ = other.isSelfTurn_;
		effects_ = other.effects_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchTurnSwitchAction Clone()
	{
		return new DiceGameMatchTurnSwitchAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchTurnSwitchAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchTurnSwitchAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsSelfTurn != other.IsSelfTurn)
		{
			return false;
		}
		if (!effects_.Equals(other.effects_))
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
		if (IsSelfTurn)
		{
			num ^= IsSelfTurn.GetHashCode();
		}
		num ^= ((object)effects_).GetHashCode();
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
		if (IsSelfTurn)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsSelfTurn);
		}
		effects_.WriteTo(ref output, _repeated_effects_codec);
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
		if (IsSelfTurn)
		{
			num += 2;
		}
		num += effects_.CalculateSize(_repeated_effects_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchTurnSwitchAction other)
	{
		if (other != null)
		{
			if (other.IsSelfTurn)
			{
				IsSelfTurn = other.IsSelfTurn;
			}
			effects_.Add((IEnumerable<DiceGameMatchEffect>)other.effects_);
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
				IsSelfTurn = input.ReadBool();
				break;
			case 18u:
				effects_.AddEntriesFrom(ref input, _repeated_effects_codec);
				break;
			}
		}
	}
}
