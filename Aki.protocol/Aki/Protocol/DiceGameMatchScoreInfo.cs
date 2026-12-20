using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchScoreInfo : IMessage<DiceGameMatchScoreInfo>, IMessage, IEquatable<DiceGameMatchScoreInfo>, IDeepCloneable<DiceGameMatchScoreInfo>, IBufferMessage
{
	private static readonly MessageParser<DiceGameMatchScoreInfo> _parser = new MessageParser<DiceGameMatchScoreInfo>((Func<DiceGameMatchScoreInfo>)(() => new DiceGameMatchScoreInfo()));

	private UnknownFieldSet _unknownFields;

	public const int UnitListFieldNumber = 1;

	private static readonly FieldCodec<DiceGameMatchScoreInfoUnit> _repeated_unitList_codec = FieldCodec.ForMessage<DiceGameMatchScoreInfoUnit>(10u, DiceGameMatchScoreInfoUnit.Parser);

	private readonly RepeatedField<DiceGameMatchScoreInfoUnit> unitList_ = new RepeatedField<DiceGameMatchScoreInfoUnit>();

	public const int ScoreFieldNumber = 2;

	private int score_;

	public const int IsNewFieldNumber = 3;

	private bool isNew_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchScoreInfoUnit> UnitList => unitList_;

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
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	public static DiceGameMatchScoreInfo Create()
	{
		return new DiceGameMatchScoreInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreInfo(DiceGameMatchScoreInfo other)
		: this()
	{
		unitList_ = other.unitList_.Clone();
		score_ = other.score_;
		isNew_ = other.isNew_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreInfo Clone()
	{
		return new DiceGameMatchScoreInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchScoreInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchScoreInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unitList_.Equals(other.unitList_))
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (IsNew != other.IsNew)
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
		num ^= ((object)unitList_).GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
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
		unitList_.WriteTo(ref output, _repeated_unitList_codec);
		if (Score != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Score);
		}
		if (IsNew)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsNew);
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
		num += unitList_.CalculateSize(_repeated_unitList_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (IsNew)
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
	public void MergeFrom(DiceGameMatchScoreInfo other)
	{
		if (other != null)
		{
			unitList_.Add((IEnumerable<DiceGameMatchScoreInfoUnit>)other.unitList_);
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.IsNew)
			{
				IsNew = other.IsNew;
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
				unitList_.AddEntriesFrom(ref input, _repeated_unitList_codec);
				break;
			case 16u:
				Score = input.ReadInt32();
				break;
			case 24u:
				IsNew = input.ReadBool();
				break;
			}
		}
	}
}
