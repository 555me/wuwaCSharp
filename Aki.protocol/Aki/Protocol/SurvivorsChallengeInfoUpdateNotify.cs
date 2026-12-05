using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsChallengeInfoUpdateNotify)]
public sealed class SurvivorsChallengeInfoUpdateNotify : IMessage<SurvivorsChallengeInfoUpdateNotify>, IMessage, IEquatable<SurvivorsChallengeInfoUpdateNotify>, IDeepCloneable<SurvivorsChallengeInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SurvivorsChallengeInfosFieldNumber = 11;

	private static readonly FieldCodec<SurvivorsChallengeInfo> _repeated_survivorsChallengeInfos_codec = FieldCodec.ForMessage<SurvivorsChallengeInfo>(90u, SurvivorsChallengeInfo.Parser);

	private readonly RepeatedField<SurvivorsChallengeInfo> survivorsChallengeInfos_ = new RepeatedField<SurvivorsChallengeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsChallengeInfo> SurvivorsChallengeInfos => survivorsChallengeInfos_;

	public static SurvivorsChallengeInfoUpdateNotify Create()
	{
		return new SurvivorsChallengeInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsChallengeInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsChallengeInfoUpdateNotify(SurvivorsChallengeInfoUpdateNotify other)
		: this()
	{
		survivorsChallengeInfos_ = other.survivorsChallengeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsChallengeInfoUpdateNotify Clone()
	{
		return new SurvivorsChallengeInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsChallengeInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsChallengeInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!survivorsChallengeInfos_.Equals(other.survivorsChallengeInfos_))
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
		num ^= ((object)survivorsChallengeInfos_).GetHashCode();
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
		survivorsChallengeInfos_.WriteTo(ref output, _repeated_survivorsChallengeInfos_codec);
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
		num += survivorsChallengeInfos_.CalculateSize(_repeated_survivorsChallengeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsChallengeInfoUpdateNotify other)
	{
		if (other != null)
		{
			survivorsChallengeInfos_.Add((IEnumerable<SurvivorsChallengeInfo>)other.survivorsChallengeInfos_);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				survivorsChallengeInfos_.AddEntriesFrom(ref input, _repeated_survivorsChallengeInfos_codec);
			}
		}
	}
}
