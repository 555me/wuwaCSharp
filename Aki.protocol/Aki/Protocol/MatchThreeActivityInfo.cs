using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MatchThreeActivityInfo : IMessage<MatchThreeActivityInfo>, IMessage, IEquatable<MatchThreeActivityInfo>, IDeepCloneable<MatchThreeActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchThreeLevelInfosFieldNumber = 1;

	private static readonly FieldCodec<MatchThreeLevelInfo> _repeated_matchThreeLevelInfos_codec = FieldCodec.ForMessage<MatchThreeLevelInfo>(10u, MatchThreeLevelInfo.Parser);

	private readonly RepeatedField<MatchThreeLevelInfo> matchThreeLevelInfos_ = new RepeatedField<MatchThreeLevelInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MatchThreeLevelInfo> MatchThreeLevelInfos => matchThreeLevelInfos_;

	public static MatchThreeActivityInfo Create()
	{
		return new MatchThreeActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchThreeActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchThreeActivityInfo(MatchThreeActivityInfo other)
		: this()
	{
		matchThreeLevelInfos_ = other.matchThreeLevelInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchThreeActivityInfo Clone()
	{
		return new MatchThreeActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatchThreeActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatchThreeActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!matchThreeLevelInfos_.Equals(other.matchThreeLevelInfos_))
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
		num ^= ((object)matchThreeLevelInfos_).GetHashCode();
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
		matchThreeLevelInfos_.WriteTo(ref output, _repeated_matchThreeLevelInfos_codec);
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
		num += matchThreeLevelInfos_.CalculateSize(_repeated_matchThreeLevelInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MatchThreeActivityInfo other)
	{
		if (other != null)
		{
			matchThreeLevelInfos_.Add((IEnumerable<MatchThreeLevelInfo>)other.matchThreeLevelInfos_);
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
				matchThreeLevelInfos_.AddEntriesFrom(ref input, _repeated_matchThreeLevelInfos_codec);
			}
		}
	}
}
