using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ParkourChallenge : IMessage<ParkourChallenge>, IMessage, IEquatable<ParkourChallenge>, IDeepCloneable<ParkourChallenge>, IBufferMessage
{
	private static readonly MessageParser<ParkourChallenge> _parser = new MessageParser<ParkourChallenge>((Func<ParkourChallenge>)(() => new ParkourChallenge()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int MaxScoreFieldNumber = 3;

	private int maxScore_;

	public const int MinDurationFieldNumber = 4;

	private int minDuration_;

	public const int TakenScoreIndexFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_takenScoreIndex_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> takenScoreIndex_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ParkourChallenge> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxScore
	{
		get
		{
			return maxScore_;
		}
		set
		{
			maxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinDuration
	{
		get
		{
			return minDuration_;
		}
		set
		{
			minDuration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TakenScoreIndex => takenScoreIndex_;

	public static ParkourChallenge Create()
	{
		return new ParkourChallenge();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParkourChallenge()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParkourChallenge(ParkourChallenge other)
		: this()
	{
		challengeId_ = other.challengeId_;
		maxScore_ = other.maxScore_;
		minDuration_ = other.minDuration_;
		takenScoreIndex_ = other.takenScoreIndex_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParkourChallenge Clone()
	{
		return new ParkourChallenge(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ParkourChallenge);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ParkourChallenge other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (MaxScore != other.MaxScore)
		{
			return false;
		}
		if (MinDuration != other.MinDuration)
		{
			return false;
		}
		if (!takenScoreIndex_.Equals(other.takenScoreIndex_))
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (MaxScore != 0)
		{
			num ^= MaxScore.GetHashCode();
		}
		if (MinDuration != 0)
		{
			num ^= MinDuration.GetHashCode();
		}
		num ^= ((object)takenScoreIndex_).GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (MaxScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxScore);
		}
		if (MinDuration != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MinDuration);
		}
		takenScoreIndex_.WriteTo(ref output, _repeated_takenScoreIndex_codec);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (MaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxScore);
		}
		if (MinDuration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinDuration);
		}
		num += takenScoreIndex_.CalculateSize(_repeated_takenScoreIndex_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ParkourChallenge other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.MaxScore != 0)
			{
				MaxScore = other.MaxScore;
			}
			if (other.MinDuration != 0)
			{
				MinDuration = other.MinDuration;
			}
			takenScoreIndex_.Add((IEnumerable<int>)other.takenScoreIndex_);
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
				ChallengeId = input.ReadInt32();
				break;
			case 24u:
				MaxScore = input.ReadInt32();
				break;
			case 32u:
				MinDuration = input.ReadInt32();
				break;
			case 40u:
			case 42u:
				takenScoreIndex_.AddEntriesFrom(ref input, _repeated_takenScoreIndex_codec);
				break;
			}
		}
	}
}
