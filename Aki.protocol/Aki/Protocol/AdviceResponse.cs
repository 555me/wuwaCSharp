using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AdviceResponse)]
public sealed class AdviceResponse : IMessage<AdviceResponse>, IMessage, IEquatable<AdviceResponse>, IDeepCloneable<AdviceResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AdvicesFieldNumber = 6;

	private static readonly FieldCodec<PbAdvice> _repeated_advices_codec = FieldCodec.ForMessage<PbAdvice>(50u, PbAdvice.Parser);

	private readonly RepeatedField<PbAdvice> advices_ = new RepeatedField<PbAdvice>();

	public const int UpVoteIdsFieldNumber = 11;

	private static readonly FieldCodec<long> _repeated_upVoteIds_codec = FieldCodec.ForInt64(90u);

	private readonly RepeatedField<long> upVoteIds_ = new RepeatedField<long>();

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PbAdvice> Advices => advices_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> UpVoteIds => upVoteIds_;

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

	public static AdviceResponse Create()
	{
		return new AdviceResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdviceResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdviceResponse(AdviceResponse other)
		: this()
	{
		advices_ = other.advices_.Clone();
		upVoteIds_ = other.upVoteIds_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdviceResponse Clone()
	{
		return new AdviceResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AdviceResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AdviceResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!advices_.Equals(other.advices_))
		{
			return false;
		}
		if (!upVoteIds_.Equals(other.upVoteIds_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		num ^= ((object)advices_).GetHashCode();
		num ^= ((object)upVoteIds_).GetHashCode();
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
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
		advices_.WriteTo(ref output, _repeated_advices_codec);
		upVoteIds_.WriteTo(ref output, _repeated_upVoteIds_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ErrorCode);
		}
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
		num += advices_.CalculateSize(_repeated_advices_codec);
		num += upVoteIds_.CalculateSize(_repeated_upVoteIds_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AdviceResponse other)
	{
		if (other != null)
		{
			advices_.Add((IEnumerable<PbAdvice>)other.advices_);
			upVoteIds_.Add((IEnumerable<long>)other.upVoteIds_);
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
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
			case 50u:
				advices_.AddEntriesFrom(ref input, _repeated_advices_codec);
				break;
			case 88u:
			case 90u:
				upVoteIds_.AddEntriesFrom(ref input, _repeated_upVoteIds_codec);
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
