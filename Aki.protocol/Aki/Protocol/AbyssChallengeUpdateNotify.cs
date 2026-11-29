using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AbyssChallengeUpdateNotify)]
public sealed class AbyssChallengeUpdateNotify : IMessage<AbyssChallengeUpdateNotify>, IMessage, IEquatable<AbyssChallengeUpdateNotify>, IDeepCloneable<AbyssChallengeUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockChallengeIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_unlockChallengeIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> unlockChallengeIds_ = new RepeatedField<int>();

	public const int ChallengeInfosFieldNumber = 5;

	private static readonly FieldCodec<AbyssChallenge> _repeated_challengeInfos_codec = FieldCodec.ForMessage<AbyssChallenge>(42u, AbyssChallenge.Parser);

	private readonly RepeatedField<AbyssChallenge> challengeInfos_ = new RepeatedField<AbyssChallenge>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockChallengeIds => unlockChallengeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssChallenge> ChallengeInfos => challengeInfos_;

	public static AbyssChallengeUpdateNotify Create()
	{
		return new AbyssChallengeUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeUpdateNotify(AbyssChallengeUpdateNotify other)
		: this()
	{
		unlockChallengeIds_ = other.unlockChallengeIds_.Clone();
		challengeInfos_ = other.challengeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeUpdateNotify Clone()
	{
		return new AbyssChallengeUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssChallengeUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssChallengeUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockChallengeIds_.Equals(other.unlockChallengeIds_))
		{
			return false;
		}
		if (!challengeInfos_.Equals(other.challengeInfos_))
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
		num ^= ((object)unlockChallengeIds_).GetHashCode();
		num ^= ((object)challengeInfos_).GetHashCode();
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
		challengeInfos_.WriteTo(ref output, _repeated_challengeInfos_codec);
		unlockChallengeIds_.WriteTo(ref output, _repeated_unlockChallengeIds_codec);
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
		num += unlockChallengeIds_.CalculateSize(_repeated_unlockChallengeIds_codec);
		num += challengeInfos_.CalculateSize(_repeated_challengeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssChallengeUpdateNotify other)
	{
		if (other != null)
		{
			unlockChallengeIds_.Add((IEnumerable<int>)other.unlockChallengeIds_);
			challengeInfos_.Add((IEnumerable<AbyssChallenge>)other.challengeInfos_);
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
			case 42u:
				challengeInfos_.AddEntriesFrom(ref input, _repeated_challengeInfos_codec);
				break;
			case 104u:
			case 106u:
				unlockChallengeIds_.AddEntriesFrom(ref input, _repeated_unlockChallengeIds_codec);
				break;
			}
		}
	}
}
