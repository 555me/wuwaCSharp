using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseChallengeUpdateNotify)]
public sealed class TrapDefenseChallengeUpdateNotify : IMessage<TrapDefenseChallengeUpdateNotify>, IMessage, IEquatable<TrapDefenseChallengeUpdateNotify>, IDeepCloneable<TrapDefenseChallengeUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeInfoFieldNumber = 3;

	private static readonly FieldCodec<TrapDefenseChallengeInfo> _repeated_challengeInfo_codec = FieldCodec.ForMessage<TrapDefenseChallengeInfo>(26u, TrapDefenseChallengeInfo.Parser);

	private readonly RepeatedField<TrapDefenseChallengeInfo> challengeInfo_ = new RepeatedField<TrapDefenseChallengeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseChallengeInfo> ChallengeInfo => challengeInfo_;

	public static TrapDefenseChallengeUpdateNotify Create()
	{
		return new TrapDefenseChallengeUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseChallengeUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseChallengeUpdateNotify(TrapDefenseChallengeUpdateNotify other)
		: this()
	{
		challengeInfo_ = other.challengeInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseChallengeUpdateNotify Clone()
	{
		return new TrapDefenseChallengeUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseChallengeUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseChallengeUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!challengeInfo_.Equals(other.challengeInfo_))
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
		num ^= ((object)challengeInfo_).GetHashCode();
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
		challengeInfo_.WriteTo(ref output, _repeated_challengeInfo_codec);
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
		num += challengeInfo_.CalculateSize(_repeated_challengeInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseChallengeUpdateNotify other)
	{
		if (other != null)
		{
			challengeInfo_.Add((IEnumerable<TrapDefenseChallengeInfo>)other.challengeInfo_);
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
			if (num != 26)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				challengeInfo_.AddEntriesFrom(ref input, _repeated_challengeInfo_codec);
			}
		}
	}
}
