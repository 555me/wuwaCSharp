using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsDangoActionDice : IMessage<RacingBetsDangoActionDice>, IMessage, IEquatable<RacingBetsDangoActionDice>, IDeepCloneable<RacingBetsDangoActionDice>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DiceNumsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_diceNums_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> diceNums_ = new RepeatedField<int>();

	public const int TotalDiceFieldNumber = 2;

	private int totalDice_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DiceNums => diceNums_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalDice
	{
		get
		{
			return totalDice_;
		}
		set
		{
			totalDice_ = value;
		}
	}

	public static RacingBetsDangoActionDice Create()
	{
		return new RacingBetsDangoActionDice();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionDice()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionDice(RacingBetsDangoActionDice other)
		: this()
	{
		diceNums_ = other.diceNums_.Clone();
		totalDice_ = other.totalDice_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionDice Clone()
	{
		return new RacingBetsDangoActionDice(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsDangoActionDice);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsDangoActionDice other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!diceNums_.Equals(other.diceNums_))
		{
			return false;
		}
		if (TotalDice != other.TotalDice)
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
		num ^= ((object)diceNums_).GetHashCode();
		if (TotalDice != 0)
		{
			num ^= TotalDice.GetHashCode();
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
		diceNums_.WriteTo(ref output, _repeated_diceNums_codec);
		if (TotalDice != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalDice);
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
		num += diceNums_.CalculateSize(_repeated_diceNums_codec);
		if (TotalDice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDice);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsDangoActionDice other)
	{
		if (other != null)
		{
			diceNums_.Add((IEnumerable<int>)other.diceNums_);
			if (other.TotalDice != 0)
			{
				TotalDice = other.TotalDice;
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
			case 10u:
				diceNums_.AddEntriesFrom(ref input, _repeated_diceNums_codec);
				break;
			case 16u:
				TotalDice = input.ReadInt32();
				break;
			}
		}
	}
}
