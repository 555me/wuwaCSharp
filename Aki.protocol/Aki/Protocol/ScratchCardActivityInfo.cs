using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ScratchCardActivityInfo : IMessage<ScratchCardActivityInfo>, IMessage, IEquatable<ScratchCardActivityInfo>, IDeepCloneable<ScratchCardActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoundInfosFieldNumber = 1;

	private static readonly FieldCodec<ScratchCardRoundInfo> _repeated_roundInfos_codec = FieldCodec.ForMessage<ScratchCardRoundInfo>(10u, ScratchCardRoundInfo.Parser);

	private readonly RepeatedField<ScratchCardRoundInfo> roundInfos_ = new RepeatedField<ScratchCardRoundInfo>();

	public const int ScratchTimeInfosFieldNumber = 2;

	private static readonly FieldCodec<ScratchCardTimeInfo> _repeated_scratchTimeInfos_codec = FieldCodec.ForMessage<ScratchCardTimeInfo>(18u, ScratchCardTimeInfo.Parser);

	private readonly RepeatedField<ScratchCardTimeInfo> scratchTimeInfos_ = new RepeatedField<ScratchCardTimeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ScratchCardRoundInfo> RoundInfos => roundInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ScratchCardTimeInfo> ScratchTimeInfos => scratchTimeInfos_;

	public static ScratchCardActivityInfo Create()
	{
		return new ScratchCardActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardActivityInfo(ScratchCardActivityInfo other)
		: this()
	{
		roundInfos_ = other.roundInfos_.Clone();
		scratchTimeInfos_ = other.scratchTimeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScratchCardActivityInfo Clone()
	{
		return new ScratchCardActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ScratchCardActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ScratchCardActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roundInfos_.Equals(other.roundInfos_))
		{
			return false;
		}
		if (!scratchTimeInfos_.Equals(other.scratchTimeInfos_))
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
		num ^= ((object)roundInfos_).GetHashCode();
		num ^= ((object)scratchTimeInfos_).GetHashCode();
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
		roundInfos_.WriteTo(ref output, _repeated_roundInfos_codec);
		scratchTimeInfos_.WriteTo(ref output, _repeated_scratchTimeInfos_codec);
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
		num += roundInfos_.CalculateSize(_repeated_roundInfos_codec);
		num += scratchTimeInfos_.CalculateSize(_repeated_scratchTimeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ScratchCardActivityInfo other)
	{
		if (other != null)
		{
			roundInfos_.Add((IEnumerable<ScratchCardRoundInfo>)other.roundInfos_);
			scratchTimeInfos_.Add((IEnumerable<ScratchCardTimeInfo>)other.scratchTimeInfos_);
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
			case 10u:
				roundInfos_.AddEntriesFrom(ref input, _repeated_roundInfos_codec);
				break;
			case 18u:
				scratchTimeInfos_.AddEntriesFrom(ref input, _repeated_scratchTimeInfos_codec);
				break;
			}
		}
	}
}
