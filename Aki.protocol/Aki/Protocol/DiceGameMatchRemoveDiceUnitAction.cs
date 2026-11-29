using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchRemoveDiceUnitAction : IMessage<DiceGameMatchRemoveDiceUnitAction>, IMessage, IEquatable<DiceGameMatchRemoveDiceUnitAction>, IDeepCloneable<DiceGameMatchRemoveDiceUnitAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OwnerIncIdFieldNumber = 1;

	private int ownerIncId_;

	public const int DiceUnitIncIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_diceUnitIncId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> diceUnitIncId_ = new RepeatedField<int>();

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
	public RepeatedField<int> DiceUnitIncId => diceUnitIncId_;

	public static DiceGameMatchRemoveDiceUnitAction Create()
	{
		return new DiceGameMatchRemoveDiceUnitAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRemoveDiceUnitAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRemoveDiceUnitAction(DiceGameMatchRemoveDiceUnitAction other)
		: this()
	{
		ownerIncId_ = other.ownerIncId_;
		diceUnitIncId_ = other.diceUnitIncId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRemoveDiceUnitAction Clone()
	{
		return new DiceGameMatchRemoveDiceUnitAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchRemoveDiceUnitAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchRemoveDiceUnitAction other)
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
		if (!diceUnitIncId_.Equals(other.diceUnitIncId_))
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
		num ^= ((object)diceUnitIncId_).GetHashCode();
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
		diceUnitIncId_.WriteTo(ref output, _repeated_diceUnitIncId_codec);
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
		num += diceUnitIncId_.CalculateSize(_repeated_diceUnitIncId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchRemoveDiceUnitAction other)
	{
		if (other != null)
		{
			if (other.OwnerIncId != 0)
			{
				OwnerIncId = other.OwnerIncId;
			}
			diceUnitIncId_.Add((IEnumerable<int>)other.diceUnitIncId_);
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
			case 16u:
			case 18u:
				diceUnitIncId_.AddEntriesFrom(ref input, _repeated_diceUnitIncId_codec);
				break;
			}
		}
	}
}
