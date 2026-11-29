using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameMatchSelectDiceRequest)]
public sealed class DiceGameMatchSelectDiceRequest : IMessage<DiceGameMatchSelectDiceRequest>, IMessage, IEquatable<DiceGameMatchSelectDiceRequest>, IDeepCloneable<DiceGameMatchSelectDiceRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchIdFieldNumber = 9;

	private long matchId_;

	public const int DiceUnitIncIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_diceUnitIncIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> diceUnitIncIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MatchId
	{
		get
		{
			return matchId_;
		}
		set
		{
			matchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DiceUnitIncIds => diceUnitIncIds_;

	public static DiceGameMatchSelectDiceRequest Create()
	{
		return new DiceGameMatchSelectDiceRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSelectDiceRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSelectDiceRequest(DiceGameMatchSelectDiceRequest other)
		: this()
	{
		matchId_ = other.matchId_;
		diceUnitIncIds_ = other.diceUnitIncIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSelectDiceRequest Clone()
	{
		return new DiceGameMatchSelectDiceRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchSelectDiceRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchSelectDiceRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MatchId != other.MatchId)
		{
			return false;
		}
		if (!diceUnitIncIds_.Equals(other.diceUnitIncIds_))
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
		if (MatchId != 0L)
		{
			num ^= MatchId.GetHashCode();
		}
		num ^= ((object)diceUnitIncIds_).GetHashCode();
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
		if (MatchId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(MatchId);
		}
		diceUnitIncIds_.WriteTo(ref output, _repeated_diceUnitIncIds_codec);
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
		if (MatchId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MatchId);
		}
		num += diceUnitIncIds_.CalculateSize(_repeated_diceUnitIncIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchSelectDiceRequest other)
	{
		if (other != null)
		{
			if (other.MatchId != 0L)
			{
				MatchId = other.MatchId;
			}
			diceUnitIncIds_.Add((IEnumerable<int>)other.diceUnitIncIds_);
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
			case 72u:
				MatchId = input.ReadInt64();
				break;
			case 104u:
			case 106u:
				diceUnitIncIds_.AddEntriesFrom(ref input, _repeated_diceUnitIncIds_codec);
				break;
			}
		}
	}
}
