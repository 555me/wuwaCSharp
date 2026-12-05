using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CountryExploreScoreInfoResponse)]
public sealed class CountryExploreScoreInfoResponse : IMessage<CountryExploreScoreInfoResponse>, IMessage, IEquatable<CountryExploreScoreInfoResponse>, IDeepCloneable<CountryExploreScoreInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CountryExploreScoreFieldNumber = 8;

	private int countryExploreScore_;

	public const int ExploreProgressRewardTakesFieldNumber = 15;

	private static readonly FieldCodec<ExploreProgressRewardTake> _repeated_exploreProgressRewardTakes_codec = FieldCodec.ForMessage<ExploreProgressRewardTake>(122u, ExploreProgressRewardTake.Parser);

	private readonly RepeatedField<ExploreProgressRewardTake> exploreProgressRewardTakes_ = new RepeatedField<ExploreProgressRewardTake>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CountryExploreScore
	{
		get
		{
			return countryExploreScore_;
		}
		set
		{
			countryExploreScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ExploreProgressRewardTake> ExploreProgressRewardTakes => exploreProgressRewardTakes_;

	public static CountryExploreScoreInfoResponse Create()
	{
		return new CountryExploreScoreInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CountryExploreScoreInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CountryExploreScoreInfoResponse(CountryExploreScoreInfoResponse other)
		: this()
	{
		countryExploreScore_ = other.countryExploreScore_;
		exploreProgressRewardTakes_ = other.exploreProgressRewardTakes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CountryExploreScoreInfoResponse Clone()
	{
		return new CountryExploreScoreInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CountryExploreScoreInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CountryExploreScoreInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CountryExploreScore != other.CountryExploreScore)
		{
			return false;
		}
		if (!exploreProgressRewardTakes_.Equals(other.exploreProgressRewardTakes_))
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
		if (CountryExploreScore != 0)
		{
			num ^= CountryExploreScore.GetHashCode();
		}
		num ^= ((object)exploreProgressRewardTakes_).GetHashCode();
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
		if (CountryExploreScore != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CountryExploreScore);
		}
		exploreProgressRewardTakes_.WriteTo(ref output, _repeated_exploreProgressRewardTakes_codec);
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
		if (CountryExploreScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CountryExploreScore);
		}
		num += exploreProgressRewardTakes_.CalculateSize(_repeated_exploreProgressRewardTakes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CountryExploreScoreInfoResponse other)
	{
		if (other != null)
		{
			if (other.CountryExploreScore != 0)
			{
				CountryExploreScore = other.CountryExploreScore;
			}
			exploreProgressRewardTakes_.Add((IEnumerable<ExploreProgressRewardTake>)other.exploreProgressRewardTakes_);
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
			case 64u:
				CountryExploreScore = input.ReadInt32();
				break;
			case 122u:
				exploreProgressRewardTakes_.AddEntriesFrom(ref input, _repeated_exploreProgressRewardTakes_codec);
				break;
			}
		}
	}
}
