using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchHotDiceAction : IMessage<DiceGameMatchHotDiceAction>, IMessage, IEquatable<DiceGameMatchHotDiceAction>, IDeepCloneable<DiceGameMatchHotDiceAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BonusScoreFieldNumber = 1;

	private int bonusScore_;

	public const int RoundBankFieldNumber = 2;

	private int roundBank_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BonusScore
	{
		get
		{
			return bonusScore_;
		}
		set
		{
			bonusScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundBank
	{
		get
		{
			return roundBank_;
		}
		set
		{
			roundBank_ = value;
		}
	}

	public static DiceGameMatchHotDiceAction Create()
	{
		return new DiceGameMatchHotDiceAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchHotDiceAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchHotDiceAction(DiceGameMatchHotDiceAction other)
		: this()
	{
		bonusScore_ = other.bonusScore_;
		roundBank_ = other.roundBank_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchHotDiceAction Clone()
	{
		return new DiceGameMatchHotDiceAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchHotDiceAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchHotDiceAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BonusScore != other.BonusScore)
		{
			return false;
		}
		if (RoundBank != other.RoundBank)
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
		if (BonusScore != 0)
		{
			num ^= BonusScore.GetHashCode();
		}
		if (RoundBank != 0)
		{
			num ^= RoundBank.GetHashCode();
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
		if (BonusScore != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BonusScore);
		}
		if (RoundBank != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoundBank);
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
		if (BonusScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BonusScore);
		}
		if (RoundBank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundBank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchHotDiceAction other)
	{
		if (other != null)
		{
			if (other.BonusScore != 0)
			{
				BonusScore = other.BonusScore;
			}
			if (other.RoundBank != 0)
			{
				RoundBank = other.RoundBank;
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
				BonusScore = input.ReadInt32();
				break;
			case 16u:
				RoundBank = input.ReadInt32();
				break;
			}
		}
	}
}
