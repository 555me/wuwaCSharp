using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchAttackAction : IMessage<DiceGameMatchAttackAction>, IMessage, IEquatable<DiceGameMatchAttackAction>, IDeepCloneable<DiceGameMatchAttackAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private DiceGameMatchAttackResult result_;

	public const int UnitsFieldNumber = 2;

	private static readonly FieldCodec<DiceGameMatchUnit> _repeated_units_codec = FieldCodec.ForMessage<DiceGameMatchUnit>(18u, DiceGameMatchUnit.Parser);

	private readonly RepeatedField<DiceGameMatchUnit> units_ = new RepeatedField<DiceGameMatchUnit>();

	public const int HpBarBrokenFieldNumber = 3;

	private bool hpBarBroken_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAttackResult Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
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

	public static DiceGameMatchAttackAction Create()
	{
		return new DiceGameMatchAttackAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAttackAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAttackAction(DiceGameMatchAttackAction other)
		: this()
	{
		result_ = ((other.result_ != null) ? other.result_.Clone() : null);
		units_ = other.units_.Clone();
		hpBarBroken_ = other.hpBarBroken_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAttackAction Clone()
	{
		return new DiceGameMatchAttackAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchAttackAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchAttackAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Result, other.Result))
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (result_ != null)
		{
			num ^= Result.GetHashCode();
		}
		num ^= ((object)units_).GetHashCode();
		if (HpBarBroken)
		{
			num ^= HpBarBroken.GetHashCode();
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
		if (result_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Result);
		}
		units_.WriteTo(ref output, _repeated_units_codec);
		if (HpBarBroken)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(HpBarBroken);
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
		if (result_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Result);
		}
		num += units_.CalculateSize(_repeated_units_codec);
		if (HpBarBroken)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchAttackAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.result_ != null)
		{
			if (result_ == null)
			{
				Result = new DiceGameMatchAttackResult();
			}
			Result.MergeFrom(other.Result);
		}
		units_.Add((IEnumerable<DiceGameMatchUnit>)other.units_);
		if (other.HpBarBroken)
		{
			HpBarBroken = other.HpBarBroken;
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
			case 10u:
				if (result_ == null)
				{
					Result = new DiceGameMatchAttackResult();
				}
				input.ReadMessage((IMessage)(object)Result);
				break;
			case 18u:
				units_.AddEntriesFrom(ref input, _repeated_units_codec);
				break;
			case 24u:
				HpBarBroken = input.ReadBool();
				break;
			}
		}
	}
}
