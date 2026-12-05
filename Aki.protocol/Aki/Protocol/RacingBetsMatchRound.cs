using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsMatchRound : IMessage<RacingBetsMatchRound>, IMessage, IEquatable<RacingBetsMatchRound>, IDeepCloneable<RacingBetsMatchRound>, IBufferMessage
{
	private static readonly MessageParser<RacingBetsMatchRound> _parser = new MessageParser<RacingBetsMatchRound>((Func<RacingBetsMatchRound>)(() => new RacingBetsMatchRound()));

	private UnknownFieldSet _unknownFields;

	public const int RoundRankFieldNumber = 1;

	private int roundRank_;

	public const int DangoSequenceFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_dangoSequence_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> dangoSequence_ = new RepeatedField<int>();

	public const int DangoRoundFieldNumber = 3;

	private static readonly FieldCodec<RacingBetsInstanceDangoRound> _repeated_dangoRound_codec = FieldCodec.ForMessage<RacingBetsInstanceDangoRound>(26u, RacingBetsInstanceDangoRound.Parser);

	private readonly RepeatedField<RacingBetsInstanceDangoRound> dangoRound_ = new RepeatedField<RacingBetsInstanceDangoRound>();

	public const int IsFinalRoundFieldNumber = 4;

	private bool isFinalRound_;

	public const int IdToNumFieldNumber = 5;

	private static readonly FieldCodec<DangoIdToDiceNum> _repeated_idToNum_codec = FieldCodec.ForMessage<DangoIdToDiceNum>(42u, DangoIdToDiceNum.Parser);

	private readonly RepeatedField<DangoIdToDiceNum> idToNum_ = new RepeatedField<DangoIdToDiceNum>();

	public const int ResultFieldNumber = 6;

	private MatchResult result_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsMatchRound> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundRank
	{
		get
		{
			return roundRank_;
		}
		set
		{
			roundRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DangoSequence => dangoSequence_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsInstanceDangoRound> DangoRound => dangoRound_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinalRound
	{
		get
		{
			return isFinalRound_;
		}
		set
		{
			isFinalRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoIdToDiceNum> IdToNum => idToNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchResult Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	public static RacingBetsMatchRound Create()
	{
		return new RacingBetsMatchRound();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsMatchRound()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsMatchRound(RacingBetsMatchRound other)
		: this()
	{
		roundRank_ = other.roundRank_;
		dangoSequence_ = other.dangoSequence_.Clone();
		dangoRound_ = other.dangoRound_.Clone();
		isFinalRound_ = other.isFinalRound_;
		idToNum_ = other.idToNum_.Clone();
		result_ = ((other.result_ != null) ? other.result_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsMatchRound Clone()
	{
		return new RacingBetsMatchRound(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsMatchRound);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsMatchRound other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoundRank != other.RoundRank)
		{
			return false;
		}
		if (!dangoSequence_.Equals(other.dangoSequence_))
		{
			return false;
		}
		if (!dangoRound_.Equals(other.dangoRound_))
		{
			return false;
		}
		if (IsFinalRound != other.IsFinalRound)
		{
			return false;
		}
		if (!idToNum_.Equals(other.idToNum_))
		{
			return false;
		}
		if (!object.Equals(Result, other.Result))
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
		if (RoundRank != 0)
		{
			num ^= RoundRank.GetHashCode();
		}
		num ^= ((object)dangoSequence_).GetHashCode();
		num ^= ((object)dangoRound_).GetHashCode();
		if (IsFinalRound)
		{
			num ^= IsFinalRound.GetHashCode();
		}
		num ^= ((object)idToNum_).GetHashCode();
		if (result_ != null)
		{
			num ^= Result.GetHashCode();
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
		if (RoundRank != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoundRank);
		}
		dangoSequence_.WriteTo(ref output, _repeated_dangoSequence_codec);
		dangoRound_.WriteTo(ref output, _repeated_dangoRound_codec);
		if (IsFinalRound)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsFinalRound);
		}
		idToNum_.WriteTo(ref output, _repeated_idToNum_codec);
		if (result_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Result);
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
		if (RoundRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundRank);
		}
		num += dangoSequence_.CalculateSize(_repeated_dangoSequence_codec);
		num += dangoRound_.CalculateSize(_repeated_dangoRound_codec);
		if (IsFinalRound)
		{
			num += 2;
		}
		num += idToNum_.CalculateSize(_repeated_idToNum_codec);
		if (result_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Result);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsMatchRound other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoundRank != 0)
		{
			RoundRank = other.RoundRank;
		}
		dangoSequence_.Add((IEnumerable<int>)other.dangoSequence_);
		dangoRound_.Add((IEnumerable<RacingBetsInstanceDangoRound>)other.dangoRound_);
		if (other.IsFinalRound)
		{
			IsFinalRound = other.IsFinalRound;
		}
		idToNum_.Add((IEnumerable<DangoIdToDiceNum>)other.idToNum_);
		if (other.result_ != null)
		{
			if (result_ == null)
			{
				Result = new MatchResult();
			}
			Result.MergeFrom(other.Result);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				RoundRank = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				dangoSequence_.AddEntriesFrom(ref input, _repeated_dangoSequence_codec);
				break;
			case 26u:
				dangoRound_.AddEntriesFrom(ref input, _repeated_dangoRound_codec);
				break;
			case 32u:
				IsFinalRound = input.ReadBool();
				break;
			case 42u:
				idToNum_.AddEntriesFrom(ref input, _repeated_idToNum_codec);
				break;
			case 50u:
				if (result_ == null)
				{
					Result = new MatchResult();
				}
				input.ReadMessage((IMessage)(object)Result);
				break;
			}
		}
	}
}
