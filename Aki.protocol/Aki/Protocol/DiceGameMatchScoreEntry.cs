using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchScoreEntry : IMessage<DiceGameMatchScoreEntry>, IMessage, IEquatable<DiceGameMatchScoreEntry>, IDeepCloneable<DiceGameMatchScoreEntry>, IBufferMessage
{
	private static readonly MessageParser<DiceGameMatchScoreEntry> _parser = new MessageParser<DiceGameMatchScoreEntry>((Func<DiceGameMatchScoreEntry>)(() => new DiceGameMatchScoreEntry()));

	private UnknownFieldSet _unknownFields;

	public const int DiceUnitIncIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_diceUnitIncIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> diceUnitIncIds_ = new RepeatedField<int>();

	public const int ScoreFieldNumber = 2;

	private int score_;

	public const int ShowTypeFieldNumber = 3;

	private DiceGameMatchScoreEntryShowType showType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchScoreEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DiceUnitIncIds => diceUnitIncIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreEntryShowType ShowType
	{
		get
		{
			return showType_;
		}
		set
		{
			showType_ = value;
		}
	}

	public static DiceGameMatchScoreEntry Create()
	{
		return new DiceGameMatchScoreEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreEntry(DiceGameMatchScoreEntry other)
		: this()
	{
		diceUnitIncIds_ = other.diceUnitIncIds_.Clone();
		score_ = other.score_;
		showType_ = other.showType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreEntry Clone()
	{
		return new DiceGameMatchScoreEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchScoreEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchScoreEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!diceUnitIncIds_.Equals(other.diceUnitIncIds_))
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (ShowType != other.ShowType)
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
		num ^= ((object)diceUnitIncIds_).GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (ShowType != DiceGameMatchScoreEntryShowType.ScoreEntryShowTypeReal)
		{
			num ^= ShowType.GetHashCode();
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
		diceUnitIncIds_.WriteTo(ref output, _repeated_diceUnitIncIds_codec);
		if (Score != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Score);
		}
		if (ShowType != DiceGameMatchScoreEntryShowType.ScoreEntryShowTypeReal)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ShowType);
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
		num += diceUnitIncIds_.CalculateSize(_repeated_diceUnitIncIds_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (ShowType != DiceGameMatchScoreEntryShowType.ScoreEntryShowTypeReal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShowType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchScoreEntry other)
	{
		if (other != null)
		{
			diceUnitIncIds_.Add((IEnumerable<int>)other.diceUnitIncIds_);
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.ShowType != DiceGameMatchScoreEntryShowType.ScoreEntryShowTypeReal)
			{
				ShowType = other.ShowType;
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
				diceUnitIncIds_.AddEntriesFrom(ref input, _repeated_diceUnitIncIds_codec);
				break;
			case 16u:
				Score = input.ReadInt32();
				break;
			case 24u:
				ShowType = (DiceGameMatchScoreEntryShowType)input.ReadEnum();
				break;
			}
		}
	}
}
