using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchContinueAction : IMessage<DiceGameMatchContinueAction>, IMessage, IEquatable<DiceGameMatchContinueAction>, IDeepCloneable<DiceGameMatchContinueAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoundBankFieldNumber = 1;

	private int roundBank_;

	public const int RemainDiceCountFieldNumber = 2;

	private int remainDiceCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainDiceCount
	{
		get
		{
			return remainDiceCount_;
		}
		set
		{
			remainDiceCount_ = value;
		}
	}

	public static DiceGameMatchContinueAction Create()
	{
		return new DiceGameMatchContinueAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchContinueAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchContinueAction(DiceGameMatchContinueAction other)
		: this()
	{
		roundBank_ = other.roundBank_;
		remainDiceCount_ = other.remainDiceCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchContinueAction Clone()
	{
		return new DiceGameMatchContinueAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchContinueAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchContinueAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoundBank != other.RoundBank)
		{
			return false;
		}
		if (RemainDiceCount != other.RemainDiceCount)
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
		if (RoundBank != 0)
		{
			num ^= RoundBank.GetHashCode();
		}
		if (RemainDiceCount != 0)
		{
			num ^= RemainDiceCount.GetHashCode();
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
		if (RoundBank != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoundBank);
		}
		if (RemainDiceCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RemainDiceCount);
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
		if (RoundBank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundBank);
		}
		if (RemainDiceCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainDiceCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchContinueAction other)
	{
		if (other != null)
		{
			if (other.RoundBank != 0)
			{
				RoundBank = other.RoundBank;
			}
			if (other.RemainDiceCount != 0)
			{
				RemainDiceCount = other.RemainDiceCount;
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
				RoundBank = input.ReadInt32();
				break;
			case 16u:
				RemainDiceCount = input.ReadInt32();
				break;
			}
		}
	}
}
