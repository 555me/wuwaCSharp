using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FlowOptionInfoList : IMessage<FlowOptionInfoList>, IMessage, IEquatable<FlowOptionInfoList>, IDeepCloneable<FlowOptionInfoList>, IBufferMessage
{
	private static readonly MessageParser<FlowOptionInfoList> _parser = new MessageParser<FlowOptionInfoList>((Func<FlowOptionInfoList>)(() => new FlowOptionInfoList()));

	private UnknownFieldSet _unknownFields;

	public const int OptionIndexListFieldNumber = 1;

	private static readonly FieldCodec<FlowOptionInfo> _repeated_optionIndexList_codec = FieldCodec.ForMessage<FlowOptionInfo>(10u, FlowOptionInfo.Parser);

	private readonly RepeatedField<FlowOptionInfo> optionIndexList_ = new RepeatedField<FlowOptionInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FlowOptionInfoList> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FlowOptionInfo> OptionIndexList => optionIndexList_;

	public static FlowOptionInfoList Create()
	{
		return new FlowOptionInfoList();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowOptionInfoList()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowOptionInfoList(FlowOptionInfoList other)
		: this()
	{
		optionIndexList_ = other.optionIndexList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowOptionInfoList Clone()
	{
		return new FlowOptionInfoList(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowOptionInfoList);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowOptionInfoList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!optionIndexList_.Equals(other.optionIndexList_))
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
		num ^= ((object)optionIndexList_).GetHashCode();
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
		optionIndexList_.WriteTo(ref output, _repeated_optionIndexList_codec);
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
		num += optionIndexList_.CalculateSize(_repeated_optionIndexList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowOptionInfoList other)
	{
		if (other != null)
		{
			optionIndexList_.Add((IEnumerable<FlowOptionInfo>)other.optionIndexList_);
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
				optionIndexList_.AddEntriesFrom(ref input, _repeated_optionIndexList_codec);
			}
		}
	}
}
