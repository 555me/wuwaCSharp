using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FlagChallengeLevelInfoUpdateNotify)]
public sealed class FlagChallengeLevelInfoUpdateNotify : IMessage<FlagChallengeLevelInfoUpdateNotify>, IMessage, IEquatable<FlagChallengeLevelInfoUpdateNotify>, IDeepCloneable<FlagChallengeLevelInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FlagChallengeLevelInfoFieldNumber = 13;

	private static readonly FieldCodec<FlagChallengeLevelInfo> _repeated_flagChallengeLevelInfo_codec = FieldCodec.ForMessage<FlagChallengeLevelInfo>(106u, Aki.Protocol.FlagChallengeLevelInfo.Parser);

	private readonly RepeatedField<FlagChallengeLevelInfo> flagChallengeLevelInfo_ = new RepeatedField<FlagChallengeLevelInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FlagChallengeLevelInfo> FlagChallengeLevelInfo => flagChallengeLevelInfo_;

	public static FlagChallengeLevelInfoUpdateNotify Create()
	{
		return new FlagChallengeLevelInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeLevelInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeLevelInfoUpdateNotify(FlagChallengeLevelInfoUpdateNotify other)
		: this()
	{
		flagChallengeLevelInfo_ = other.flagChallengeLevelInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlagChallengeLevelInfoUpdateNotify Clone()
	{
		return new FlagChallengeLevelInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlagChallengeLevelInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlagChallengeLevelInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!flagChallengeLevelInfo_.Equals(other.flagChallengeLevelInfo_))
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
		num ^= ((object)flagChallengeLevelInfo_).GetHashCode();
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
		flagChallengeLevelInfo_.WriteTo(ref output, _repeated_flagChallengeLevelInfo_codec);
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
		num += flagChallengeLevelInfo_.CalculateSize(_repeated_flagChallengeLevelInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlagChallengeLevelInfoUpdateNotify other)
	{
		if (other != null)
		{
			flagChallengeLevelInfo_.Add((IEnumerable<FlagChallengeLevelInfo>)other.flagChallengeLevelInfo_);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				flagChallengeLevelInfo_.AddEntriesFrom(ref input, _repeated_flagChallengeLevelInfo_codec);
			}
		}
	}
}
