using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchGrabAction : IMessage<DiceGameMatchGrabAction>, IMessage, IEquatable<DiceGameMatchGrabAction>, IDeepCloneable<DiceGameMatchGrabAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GrabSlotIncIdFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_grabSlotIncId_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> grabSlotIncId_ = new RepeatedField<int>();

	public const int ScoreEntryListFieldNumber = 2;

	private static readonly FieldCodec<DiceGameMatchScoreEntry> _repeated_scoreEntryList_codec = FieldCodec.ForMessage<DiceGameMatchScoreEntry>(18u, DiceGameMatchScoreEntry.Parser);

	private readonly RepeatedField<DiceGameMatchScoreEntry> scoreEntryList_ = new RepeatedField<DiceGameMatchScoreEntry>();

	public const int RoundBankFieldNumber = 3;

	private int roundBank_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GrabSlotIncId => grabSlotIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchScoreEntry> ScoreEntryList => scoreEntryList_;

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

	public static DiceGameMatchGrabAction Create()
	{
		return new DiceGameMatchGrabAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchGrabAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchGrabAction(DiceGameMatchGrabAction other)
		: this()
	{
		grabSlotIncId_ = other.grabSlotIncId_.Clone();
		scoreEntryList_ = other.scoreEntryList_.Clone();
		roundBank_ = other.roundBank_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchGrabAction Clone()
	{
		return new DiceGameMatchGrabAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchGrabAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchGrabAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!grabSlotIncId_.Equals(other.grabSlotIncId_))
		{
			return false;
		}
		if (!scoreEntryList_.Equals(other.scoreEntryList_))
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
		num ^= ((object)grabSlotIncId_).GetHashCode();
		num ^= ((object)scoreEntryList_).GetHashCode();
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
		grabSlotIncId_.WriteTo(ref output, _repeated_grabSlotIncId_codec);
		scoreEntryList_.WriteTo(ref output, _repeated_scoreEntryList_codec);
		if (RoundBank != 0)
		{
			output.WriteRawTag((byte)24);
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
		num += grabSlotIncId_.CalculateSize(_repeated_grabSlotIncId_codec);
		num += scoreEntryList_.CalculateSize(_repeated_scoreEntryList_codec);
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
	public void MergeFrom(DiceGameMatchGrabAction other)
	{
		if (other != null)
		{
			grabSlotIncId_.Add((IEnumerable<int>)other.grabSlotIncId_);
			scoreEntryList_.Add((IEnumerable<DiceGameMatchScoreEntry>)other.scoreEntryList_);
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
			case 10u:
				grabSlotIncId_.AddEntriesFrom(ref input, _repeated_grabSlotIncId_codec);
				break;
			case 18u:
				scoreEntryList_.AddEntriesFrom(ref input, _repeated_scoreEntryList_codec);
				break;
			case 24u:
				RoundBank = input.ReadInt32();
				break;
			}
		}
	}
}
