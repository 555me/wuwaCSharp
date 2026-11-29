using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchRollAction : IMessage<DiceGameMatchRollAction>, IMessage, IEquatable<DiceGameMatchRollAction>, IDeepCloneable<DiceGameMatchRollAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DiceThrowResultFieldNumber = 1;

	private static readonly FieldCodec<DiceGameDiceThrowResult> _repeated_diceThrowResult_codec = FieldCodec.ForMessage<DiceGameDiceThrowResult>(10u, DiceGameDiceThrowResult.Parser);

	private readonly RepeatedField<DiceGameDiceThrowResult> diceThrowResult_ = new RepeatedField<DiceGameDiceThrowResult>();

	public const int IsFirstRollFieldNumber = 2;

	private bool isFirstRoll_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameDiceThrowResult> DiceThrowResult => diceThrowResult_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFirstRoll
	{
		get
		{
			return isFirstRoll_;
		}
		set
		{
			isFirstRoll_ = value;
		}
	}

	public static DiceGameMatchRollAction Create()
	{
		return new DiceGameMatchRollAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRollAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRollAction(DiceGameMatchRollAction other)
		: this()
	{
		diceThrowResult_ = other.diceThrowResult_.Clone();
		isFirstRoll_ = other.isFirstRoll_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRollAction Clone()
	{
		return new DiceGameMatchRollAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchRollAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchRollAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!diceThrowResult_.Equals(other.diceThrowResult_))
		{
			return false;
		}
		if (IsFirstRoll != other.IsFirstRoll)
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
		num ^= ((object)diceThrowResult_).GetHashCode();
		if (IsFirstRoll)
		{
			num ^= IsFirstRoll.GetHashCode();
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
		diceThrowResult_.WriteTo(ref output, _repeated_diceThrowResult_codec);
		if (IsFirstRoll)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsFirstRoll);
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
		num += diceThrowResult_.CalculateSize(_repeated_diceThrowResult_codec);
		if (IsFirstRoll)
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
	public void MergeFrom(DiceGameMatchRollAction other)
	{
		if (other != null)
		{
			diceThrowResult_.Add((IEnumerable<DiceGameDiceThrowResult>)other.diceThrowResult_);
			if (other.IsFirstRoll)
			{
				IsFirstRoll = other.IsFirstRoll;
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
			case 10u:
				diceThrowResult_.AddEntriesFrom(ref input, _repeated_diceThrowResult_codec);
				break;
			case 16u:
				IsFirstRoll = input.ReadBool();
				break;
			}
		}
	}
}
