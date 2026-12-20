using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchRefreshDiceAction : IMessage<DiceGameMatchRefreshDiceAction>, IMessage, IEquatable<DiceGameMatchRefreshDiceAction>, IDeepCloneable<DiceGameMatchRefreshDiceAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RefreshDiceFieldNumber = 1;

	private static readonly FieldCodec<DiceGameMatchAddDiceUnitAction> _repeated_refreshDice_codec = FieldCodec.ForMessage<DiceGameMatchAddDiceUnitAction>(10u, DiceGameMatchAddDiceUnitAction.Parser);

	private readonly RepeatedField<DiceGameMatchAddDiceUnitAction> refreshDice_ = new RepeatedField<DiceGameMatchAddDiceUnitAction>();

	public const int RefreshTypeFieldNumber = 2;

	private DiceGameMatchRefreshType refreshType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchAddDiceUnitAction> RefreshDice => refreshDice_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRefreshType RefreshType
	{
		get
		{
			return refreshType_;
		}
		set
		{
			refreshType_ = value;
		}
	}

	public static DiceGameMatchRefreshDiceAction Create()
	{
		return new DiceGameMatchRefreshDiceAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRefreshDiceAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRefreshDiceAction(DiceGameMatchRefreshDiceAction other)
		: this()
	{
		refreshDice_ = other.refreshDice_.Clone();
		refreshType_ = other.refreshType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRefreshDiceAction Clone()
	{
		return new DiceGameMatchRefreshDiceAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchRefreshDiceAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchRefreshDiceAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!refreshDice_.Equals(other.refreshDice_))
		{
			return false;
		}
		if (RefreshType != other.RefreshType)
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
		num ^= ((object)refreshDice_).GetHashCode();
		if (RefreshType != DiceGameMatchRefreshType.Scramble)
		{
			num ^= RefreshType.GetHashCode();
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
		refreshDice_.WriteTo(ref output, _repeated_refreshDice_codec);
		if (RefreshType != DiceGameMatchRefreshType.Scramble)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)RefreshType);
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
		num += refreshDice_.CalculateSize(_repeated_refreshDice_codec);
		if (RefreshType != DiceGameMatchRefreshType.Scramble)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RefreshType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchRefreshDiceAction other)
	{
		if (other != null)
		{
			refreshDice_.Add((IEnumerable<DiceGameMatchAddDiceUnitAction>)other.refreshDice_);
			if (other.RefreshType != DiceGameMatchRefreshType.Scramble)
			{
				RefreshType = other.RefreshType;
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
				refreshDice_.AddEntriesFrom(ref input, _repeated_refreshDice_codec);
				break;
			case 16u:
				RefreshType = (DiceGameMatchRefreshType)input.ReadEnum();
				break;
			}
		}
	}
}
