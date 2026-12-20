using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SimpleTrackReportResponse)]
public sealed class SimpleTrackReportResponse : IMessage<SimpleTrackReportResponse>, IMessage, IEquatable<SimpleTrackReportResponse>, IDeepCloneable<SimpleTrackReportResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 12;

	private ErrorCode errorCode_;

	public const int SimpleTrackReportMsgsFieldNumber = 8;

	private static readonly FieldCodec<SimpleTrackReportMsg> _repeated_simpleTrackReportMsgs_codec = FieldCodec.ForMessage<SimpleTrackReportMsg>(66u, SimpleTrackReportMsg.Parser);

	private readonly RepeatedField<SimpleTrackReportMsg> simpleTrackReportMsgs_ = new RepeatedField<SimpleTrackReportMsg>();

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
	public RepeatedField<SimpleTrackReportMsg> SimpleTrackReportMsgs => simpleTrackReportMsgs_;

	public static SimpleTrackReportResponse Create()
	{
		return new SimpleTrackReportResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleTrackReportResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleTrackReportResponse(SimpleTrackReportResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		simpleTrackReportMsgs_ = other.simpleTrackReportMsgs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleTrackReportResponse Clone()
	{
		return new SimpleTrackReportResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimpleTrackReportResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimpleTrackReportResponse other)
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
		if (!simpleTrackReportMsgs_.Equals(other.simpleTrackReportMsgs_))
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
		num ^= ((object)simpleTrackReportMsgs_).GetHashCode();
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
		simpleTrackReportMsgs_.WriteTo(ref output, _repeated_simpleTrackReportMsgs_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += simpleTrackReportMsgs_.CalculateSize(_repeated_simpleTrackReportMsgs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimpleTrackReportResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			simpleTrackReportMsgs_.Add((IEnumerable<SimpleTrackReportMsg>)other.simpleTrackReportMsgs_);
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
			case 66u:
				simpleTrackReportMsgs_.AddEntriesFrom(ref input, _repeated_simpleTrackReportMsgs_codec);
				break;
			case 96u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
