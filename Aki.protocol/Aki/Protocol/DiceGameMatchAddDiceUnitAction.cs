using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchAddDiceUnitAction : IMessage<DiceGameMatchAddDiceUnitAction>, IMessage, IEquatable<DiceGameMatchAddDiceUnitAction>, IDeepCloneable<DiceGameMatchAddDiceUnitAction>, IBufferMessage
{
	private static readonly MessageParser<DiceGameMatchAddDiceUnitAction> _parser = new MessageParser<DiceGameMatchAddDiceUnitAction>((Func<DiceGameMatchAddDiceUnitAction>)(() => new DiceGameMatchAddDiceUnitAction()));

	private UnknownFieldSet _unknownFields;

	public const int OwnerIncIdFieldNumber = 1;

	private int ownerIncId_;

	public const int DiceUnitFieldNumber = 2;

	private static readonly FieldCodec<DiceGameMatchUnit> _repeated_diceUnit_codec = FieldCodec.ForMessage<DiceGameMatchUnit>(18u, DiceGameMatchUnit.Parser);

	private readonly RepeatedField<DiceGameMatchUnit> diceUnit_ = new RepeatedField<DiceGameMatchUnit>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchAddDiceUnitAction> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerIncId
	{
		get
		{
			return ownerIncId_;
		}
		set
		{
			ownerIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchUnit> DiceUnit => diceUnit_;

	public static DiceGameMatchAddDiceUnitAction Create()
	{
		return new DiceGameMatchAddDiceUnitAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAddDiceUnitAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAddDiceUnitAction(DiceGameMatchAddDiceUnitAction other)
		: this()
	{
		ownerIncId_ = other.ownerIncId_;
		diceUnit_ = other.diceUnit_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAddDiceUnitAction Clone()
	{
		return new DiceGameMatchAddDiceUnitAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchAddDiceUnitAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchAddDiceUnitAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OwnerIncId != other.OwnerIncId)
		{
			return false;
		}
		if (!diceUnit_.Equals(other.diceUnit_))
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
		if (OwnerIncId != 0)
		{
			num ^= OwnerIncId.GetHashCode();
		}
		num ^= ((object)diceUnit_).GetHashCode();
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
		if (OwnerIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(OwnerIncId);
		}
		diceUnit_.WriteTo(ref output, _repeated_diceUnit_codec);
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
		if (OwnerIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerIncId);
		}
		num += diceUnit_.CalculateSize(_repeated_diceUnit_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchAddDiceUnitAction other)
	{
		if (other != null)
		{
			if (other.OwnerIncId != 0)
			{
				OwnerIncId = other.OwnerIncId;
			}
			diceUnit_.Add((IEnumerable<DiceGameMatchUnit>)other.diceUnit_);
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
				OwnerIncId = input.ReadInt32();
				break;
			case 18u:
				diceUnit_.AddEntriesFrom(ref input, _repeated_diceUnit_codec);
				break;
			}
		}
	}
}
