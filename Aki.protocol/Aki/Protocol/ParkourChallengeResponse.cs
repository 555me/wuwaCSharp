using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ParkourChallengeResponse)]
public sealed class ParkourChallengeResponse : IMessage<ParkourChallengeResponse>, IMessage, IEquatable<ParkourChallengeResponse>, IDeepCloneable<ParkourChallengeResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengesFieldNumber = 6;

	private static readonly FieldCodec<ParkourChallenge> _repeated_challenges_codec = FieldCodec.ForMessage<ParkourChallenge>(50u, ParkourChallenge.Parser);

	private readonly RepeatedField<ParkourChallenge> challenges_ = new RepeatedField<ParkourChallenge>();

	public const int OpenIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_openIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> openIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ParkourChallenge> Challenges => challenges_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> OpenIds => openIds_;

	public static ParkourChallengeResponse Create()
	{
		return new ParkourChallengeResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParkourChallengeResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParkourChallengeResponse(ParkourChallengeResponse other)
		: this()
	{
		challenges_ = other.challenges_.Clone();
		openIds_ = other.openIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParkourChallengeResponse Clone()
	{
		return new ParkourChallengeResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ParkourChallengeResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ParkourChallengeResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!challenges_.Equals(other.challenges_))
		{
			return false;
		}
		if (!openIds_.Equals(other.openIds_))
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
		num ^= ((object)challenges_).GetHashCode();
		num ^= ((object)openIds_).GetHashCode();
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
		openIds_.WriteTo(ref output, _repeated_openIds_codec);
		challenges_.WriteTo(ref output, _repeated_challenges_codec);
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
		num += challenges_.CalculateSize(_repeated_challenges_codec);
		num += openIds_.CalculateSize(_repeated_openIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ParkourChallengeResponse other)
	{
		if (other != null)
		{
			challenges_.Add((IEnumerable<ParkourChallenge>)other.challenges_);
			openIds_.Add((IEnumerable<int>)other.openIds_);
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
			case 32u:
			case 34u:
				openIds_.AddEntriesFrom(ref input, _repeated_openIds_codec);
				break;
			case 50u:
				challenges_.AddEntriesFrom(ref input, _repeated_challenges_codec);
				break;
			}
		}
	}
}
