using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FunPlayActivityInfo : IMessage<FunPlayActivityInfo>, IMessage, IEquatable<FunPlayActivityInfo>, IDeepCloneable<FunPlayActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FunPlayChallengeInfosFieldNumber = 1;

	private static readonly FieldCodec<FunPlayChallengeInfo> _repeated_funPlayChallengeInfos_codec = FieldCodec.ForMessage<FunPlayChallengeInfo>(10u, FunPlayChallengeInfo.Parser);

	private readonly RepeatedField<FunPlayChallengeInfo> funPlayChallengeInfos_ = new RepeatedField<FunPlayChallengeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FunPlayChallengeInfo> FunPlayChallengeInfos => funPlayChallengeInfos_;

	public static FunPlayActivityInfo Create()
	{
		return new FunPlayActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayActivityInfo(FunPlayActivityInfo other)
		: this()
	{
		funPlayChallengeInfos_ = other.funPlayChallengeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayActivityInfo Clone()
	{
		return new FunPlayActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FunPlayActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FunPlayActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!funPlayChallengeInfos_.Equals(other.funPlayChallengeInfos_))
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
		num ^= ((object)funPlayChallengeInfos_).GetHashCode();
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
		funPlayChallengeInfos_.WriteTo(ref output, _repeated_funPlayChallengeInfos_codec);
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
		num += funPlayChallengeInfos_.CalculateSize(_repeated_funPlayChallengeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FunPlayActivityInfo other)
	{
		if (other != null)
		{
			funPlayChallengeInfos_.Add((IEnumerable<FunPlayChallengeInfo>)other.funPlayChallengeInfos_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				funPlayChallengeInfos_.AddEntriesFrom(ref input, _repeated_funPlayChallengeInfos_codec);
			}
		}
	}
}
