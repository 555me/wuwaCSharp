using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SynthesisInfoUpdateNotify)]
public sealed class SynthesisInfoUpdateNotify : IMessage<SynthesisInfoUpdateNotify>, IMessage, IEquatable<SynthesisInfoUpdateNotify>, IDeepCloneable<SynthesisInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SynthesisInfoListFieldNumber = 10;

	private static readonly FieldCodec<OneSynthesisInfo> _repeated_synthesisInfoList_codec = FieldCodec.ForMessage<OneSynthesisInfo>(82u, OneSynthesisInfo.Parser);

	private readonly RepeatedField<OneSynthesisInfo> synthesisInfoList_ = new RepeatedField<OneSynthesisInfo>();

	public const int HideSynthesisIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_hideSynthesisIdList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> hideSynthesisIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneSynthesisInfo> SynthesisInfoList => synthesisInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> HideSynthesisIdList => hideSynthesisIdList_;

	public static SynthesisInfoUpdateNotify Create()
	{
		return new SynthesisInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisInfoUpdateNotify(SynthesisInfoUpdateNotify other)
		: this()
	{
		synthesisInfoList_ = other.synthesisInfoList_.Clone();
		hideSynthesisIdList_ = other.hideSynthesisIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SynthesisInfoUpdateNotify Clone()
	{
		return new SynthesisInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SynthesisInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SynthesisInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!synthesisInfoList_.Equals(other.synthesisInfoList_))
		{
			return false;
		}
		if (!hideSynthesisIdList_.Equals(other.hideSynthesisIdList_))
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
		num ^= ((object)synthesisInfoList_).GetHashCode();
		num ^= ((object)hideSynthesisIdList_).GetHashCode();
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
		hideSynthesisIdList_.WriteTo(ref output, _repeated_hideSynthesisIdList_codec);
		synthesisInfoList_.WriteTo(ref output, _repeated_synthesisInfoList_codec);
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
		num += synthesisInfoList_.CalculateSize(_repeated_synthesisInfoList_codec);
		num += hideSynthesisIdList_.CalculateSize(_repeated_hideSynthesisIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SynthesisInfoUpdateNotify other)
	{
		if (other != null)
		{
			synthesisInfoList_.Add((IEnumerable<OneSynthesisInfo>)other.synthesisInfoList_);
			hideSynthesisIdList_.Add((IEnumerable<int>)other.hideSynthesisIdList_);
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
			case 40u:
			case 42u:
				hideSynthesisIdList_.AddEntriesFrom(ref input, _repeated_hideSynthesisIdList_codec);
				break;
			case 82u:
				synthesisInfoList_.AddEntriesFrom(ref input, _repeated_synthesisInfoList_codec);
				break;
			}
		}
	}
}
