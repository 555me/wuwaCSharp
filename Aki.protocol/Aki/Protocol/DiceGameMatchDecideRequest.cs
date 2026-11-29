using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameMatchDecideRequest)]
public sealed class DiceGameMatchDecideRequest : IMessage<DiceGameMatchDecideRequest>, IMessage, IEquatable<DiceGameMatchDecideRequest>, IDeepCloneable<DiceGameMatchDecideRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchIdFieldNumber = 11;

	private long matchId_;

	public const int DiceUnitIncIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_diceUnitIncIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> diceUnitIncIds_ = new RepeatedField<int>();

	public const int ContinueFieldNumber = 14;

	private bool continue_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Continue
	{
		get
		{
			return continue_;
		}
		set
		{
			continue_ = value;
		}
	}

	public static DiceGameMatchDecideRequest Create()
	{
		return new DiceGameMatchDecideRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDecideRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDecideRequest(DiceGameMatchDecideRequest other)
		: this()
	{
		matchId_ = other.matchId_;
		diceUnitIncIds_ = other.diceUnitIncIds_.Clone();
		continue_ = other.continue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDecideRequest Clone()
	{
		return new DiceGameMatchDecideRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchDecideRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchDecideRequest other)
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
		if (Continue != other.Continue)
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
		if (Continue)
		{
			num ^= Continue.GetHashCode();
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
		if (MatchId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(MatchId);
		}
		if (Continue)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(Continue);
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
		if (Continue)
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
	public void MergeFrom(DiceGameMatchDecideRequest other)
	{
		if (other != null)
		{
			if (other.MatchId != 0L)
			{
				MatchId = other.MatchId;
			}
			diceUnitIncIds_.Add((IEnumerable<int>)other.diceUnitIncIds_);
			if (other.Continue)
			{
				Continue = other.Continue;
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
			case 88u:
				MatchId = input.ReadInt64();
				break;
			case 112u:
				Continue = input.ReadBool();
				break;
			case 120u:
			case 122u:
				diceUnitIncIds_.AddEntriesFrom(ref input, _repeated_diceUnitIncIds_codec);
				break;
			}
		}
	}
}
