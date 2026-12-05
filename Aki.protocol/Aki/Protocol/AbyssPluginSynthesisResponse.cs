using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AbyssPluginSynthesisResponse)]
public sealed class AbyssPluginSynthesisResponse : IMessage<AbyssPluginSynthesisResponse>, IMessage, IEquatable<AbyssPluginSynthesisResponse>, IDeepCloneable<AbyssPluginSynthesisResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 7;

	private ErrorCode errorCode_;

	public const int OutputItemsFieldNumber = 13;

	private static readonly FieldCodec<AddCountItemInfo> _repeated_outputItems_codec = FieldCodec.ForMessage<AddCountItemInfo>(106u, AddCountItemInfo.Parser);

	private readonly RepeatedField<AddCountItemInfo> outputItems_ = new RepeatedField<AddCountItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AddCountItemInfo> OutputItems => outputItems_;

	public static AbyssPluginSynthesisResponse Create()
	{
		return new AbyssPluginSynthesisResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginSynthesisResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginSynthesisResponse(AbyssPluginSynthesisResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		outputItems_ = other.outputItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginSynthesisResponse Clone()
	{
		return new AbyssPluginSynthesisResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssPluginSynthesisResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssPluginSynthesisResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!outputItems_.Equals(other.outputItems_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)outputItems_).GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrorCode);
		}
		outputItems_.WriteTo(ref output, _repeated_outputItems_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += outputItems_.CalculateSize(_repeated_outputItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssPluginSynthesisResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			outputItems_.Add((IEnumerable<AddCountItemInfo>)other.outputItems_);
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
			case 56u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				outputItems_.AddEntriesFrom(ref input, _repeated_outputItems_codec);
				break;
			}
		}
	}
}
