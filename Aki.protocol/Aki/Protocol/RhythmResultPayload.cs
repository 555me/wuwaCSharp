using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RhythmResultPayload : IMessage<RhythmResultPayload>, IMessage, IEquatable<RhythmResultPayload>, IDeepCloneable<RhythmResultPayload>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 2;

	private int score_;

	public const int AccuracyFieldNumber = 3;

	private int accuracy_;

	public const int JudgementCountFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_judgementCount_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> judgementCount_ = new RepeatedField<int>();

	public const int MaxComboFieldNumber = 5;

	private int maxCombo_;

	public const int CompletionFieldNumber = 6;

	private int completion_;

	public const int RankFieldNumber = 7;

	private RhythmShipRank rank_;

	public const int CostSecondFieldNumber = 8;

	private int costSecond_;

	public const int FeverCountFieldNumber = 9;

	private int feverCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Accuracy
	{
		get
		{
			return accuracy_;
		}
		set
		{
			accuracy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> JudgementCount => judgementCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxCombo
	{
		get
		{
			return maxCombo_;
		}
		set
		{
			maxCombo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Completion
	{
		get
		{
			return completion_;
		}
		set
		{
			completion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipRank Rank
	{
		get
		{
			return rank_;
		}
		set
		{
			rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostSecond
	{
		get
		{
			return costSecond_;
		}
		set
		{
			costSecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FeverCount
	{
		get
		{
			return feverCount_;
		}
		set
		{
			feverCount_ = value;
		}
	}

	public static RhythmResultPayload Create()
	{
		return new RhythmResultPayload();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmResultPayload()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmResultPayload(RhythmResultPayload other)
		: this()
	{
		score_ = other.score_;
		accuracy_ = other.accuracy_;
		judgementCount_ = other.judgementCount_.Clone();
		maxCombo_ = other.maxCombo_;
		completion_ = other.completion_;
		rank_ = other.rank_;
		costSecond_ = other.costSecond_;
		feverCount_ = other.feverCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmResultPayload Clone()
	{
		return new RhythmResultPayload(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmResultPayload);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmResultPayload other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (Accuracy != other.Accuracy)
		{
			return false;
		}
		if (!judgementCount_.Equals(other.judgementCount_))
		{
			return false;
		}
		if (MaxCombo != other.MaxCombo)
		{
			return false;
		}
		if (Completion != other.Completion)
		{
			return false;
		}
		if (Rank != other.Rank)
		{
			return false;
		}
		if (CostSecond != other.CostSecond)
		{
			return false;
		}
		if (FeverCount != other.FeverCount)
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Accuracy != 0)
		{
			num ^= Accuracy.GetHashCode();
		}
		num ^= ((object)judgementCount_).GetHashCode();
		if (MaxCombo != 0)
		{
			num ^= MaxCombo.GetHashCode();
		}
		if (Completion != 0)
		{
			num ^= Completion.GetHashCode();
		}
		if (Rank != RhythmShipRank.Undefined)
		{
			num ^= Rank.GetHashCode();
		}
		if (CostSecond != 0)
		{
			num ^= CostSecond.GetHashCode();
		}
		if (FeverCount != 0)
		{
			num ^= FeverCount.GetHashCode();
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
		if (Score != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Score);
		}
		if (Accuracy != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Accuracy);
		}
		judgementCount_.WriteTo(ref output, _repeated_judgementCount_codec);
		if (MaxCombo != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MaxCombo);
		}
		if (Completion != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Completion);
		}
		if (Rank != RhythmShipRank.Undefined)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)Rank);
		}
		if (CostSecond != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CostSecond);
		}
		if (FeverCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(FeverCount);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Accuracy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Accuracy);
		}
		num += judgementCount_.CalculateSize(_repeated_judgementCount_codec);
		if (MaxCombo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCombo);
		}
		if (Completion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Completion);
		}
		if (Rank != RhythmShipRank.Undefined)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rank);
		}
		if (CostSecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostSecond);
		}
		if (FeverCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FeverCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmResultPayload other)
	{
		if (other != null)
		{
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.Accuracy != 0)
			{
				Accuracy = other.Accuracy;
			}
			judgementCount_.Add((IEnumerable<int>)other.judgementCount_);
			if (other.MaxCombo != 0)
			{
				MaxCombo = other.MaxCombo;
			}
			if (other.Completion != 0)
			{
				Completion = other.Completion;
			}
			if (other.Rank != RhythmShipRank.Undefined)
			{
				Rank = other.Rank;
			}
			if (other.CostSecond != 0)
			{
				CostSecond = other.CostSecond;
			}
			if (other.FeverCount != 0)
			{
				FeverCount = other.FeverCount;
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
			case 16u:
				Score = input.ReadInt32();
				break;
			case 24u:
				Accuracy = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				judgementCount_.AddEntriesFrom(ref input, _repeated_judgementCount_codec);
				break;
			case 40u:
				MaxCombo = input.ReadInt32();
				break;
			case 48u:
				Completion = input.ReadInt32();
				break;
			case 56u:
				Rank = (RhythmShipRank)input.ReadEnum();
				break;
			case 64u:
				CostSecond = input.ReadInt32();
				break;
			case 72u:
				FeverCount = input.ReadInt32();
				break;
			}
		}
	}
}
