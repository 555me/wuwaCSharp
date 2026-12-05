using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsMatchRoundInfo : IMessage<RacingBetsMatchRoundInfo>, IMessage, IEquatable<RacingBetsMatchRoundInfo>, IDeepCloneable<RacingBetsMatchRoundInfo>, IBufferMessage
{
	private static readonly MessageParser<RacingBetsMatchRoundInfo> _parser = new MessageParser<RacingBetsMatchRoundInfo>((Func<RacingBetsMatchRoundInfo>)(() => new RacingBetsMatchRoundInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoundRankFieldNumber = 1;

	private int roundRank_;

	public const int RoundActionFieldNumber = 2;

	private static readonly FieldCodec<RacingBetsInstanceRoundAction> _repeated_roundAction_codec = FieldCodec.ForMessage<RacingBetsInstanceRoundAction>(18u, RacingBetsInstanceRoundAction.Parser);

	private readonly RepeatedField<RacingBetsInstanceRoundAction> roundAction_ = new RepeatedField<RacingBetsInstanceRoundAction>();

	public const int IsFinalRoundFieldNumber = 3;

	private bool isFinalRound_;

	public const int ResultFieldNumber = 4;

	private MatchResult result_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsMatchRoundInfo> Parser => _parser;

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
	public RepeatedField<RacingBetsInstanceRoundAction> RoundAction => roundAction_;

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

	public static RacingBetsMatchRoundInfo Create()
	{
		return new RacingBetsMatchRoundInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsMatchRoundInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsMatchRoundInfo(RacingBetsMatchRoundInfo other)
		: this()
	{
		roundRank_ = other.roundRank_;
		roundAction_ = other.roundAction_.Clone();
		isFinalRound_ = other.isFinalRound_;
		result_ = ((other.result_ != null) ? other.result_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsMatchRoundInfo Clone()
	{
		return new RacingBetsMatchRoundInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsMatchRoundInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsMatchRoundInfo other)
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
		if (!roundAction_.Equals(other.roundAction_))
		{
			return false;
		}
		if (IsFinalRound != other.IsFinalRound)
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
		num ^= ((object)roundAction_).GetHashCode();
		if (IsFinalRound)
		{
			num ^= IsFinalRound.GetHashCode();
		}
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
		roundAction_.WriteTo(ref output, _repeated_roundAction_codec);
		if (IsFinalRound)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsFinalRound);
		}
		if (result_ != null)
		{
			output.WriteRawTag((byte)34);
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
		num += roundAction_.CalculateSize(_repeated_roundAction_codec);
		if (IsFinalRound)
		{
			num += 2;
		}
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
	public void MergeFrom(RacingBetsMatchRoundInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoundRank != 0)
		{
			RoundRank = other.RoundRank;
		}
		roundAction_.Add((IEnumerable<RacingBetsInstanceRoundAction>)other.roundAction_);
		if (other.IsFinalRound)
		{
			IsFinalRound = other.IsFinalRound;
		}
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
			case 18u:
				roundAction_.AddEntriesFrom(ref input, _repeated_roundAction_codec);
				break;
			case 24u:
				IsFinalRound = input.ReadBool();
				break;
			case 34u:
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
