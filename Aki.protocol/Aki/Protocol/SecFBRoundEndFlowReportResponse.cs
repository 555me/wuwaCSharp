using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SecFBRoundEndFlowReportResponse)]
public sealed class SecFBRoundEndFlowReportResponse : IMessage<SecFBRoundEndFlowReportResponse>, IMessage, IEquatable<SecFBRoundEndFlowReportResponse>, IDeepCloneable<SecFBRoundEndFlowReportResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LogIdFieldNumber = 12;

	private long logId_;

	public const int ErrorFieldNumber = 2;

	private DErrorResult error_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LogId
	{
		get
		{
			return logId_;
		}
		set
		{
			logId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DErrorResult Error
	{
		get
		{
			return error_;
		}
		set
		{
			error_ = value;
		}
	}

	public static SecFBRoundEndFlowReportResponse Create()
	{
		return new SecFBRoundEndFlowReportResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecFBRoundEndFlowReportResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecFBRoundEndFlowReportResponse(SecFBRoundEndFlowReportResponse other)
		: this()
	{
		logId_ = other.logId_;
		error_ = ((other.error_ != null) ? other.error_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecFBRoundEndFlowReportResponse Clone()
	{
		return new SecFBRoundEndFlowReportResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SecFBRoundEndFlowReportResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SecFBRoundEndFlowReportResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LogId != other.LogId)
		{
			return false;
		}
		if (!object.Equals(Error, other.Error))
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
		if (LogId != 0L)
		{
			num ^= LogId.GetHashCode();
		}
		if (error_ != null)
		{
			num ^= Error.GetHashCode();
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
		if (error_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Error);
		}
		if (LogId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(LogId);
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
		if (LogId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LogId);
		}
		if (error_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Error);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SecFBRoundEndFlowReportResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LogId != 0L)
		{
			LogId = other.LogId;
		}
		if (other.error_ != null)
		{
			if (error_ == null)
			{
				Error = new DErrorResult();
			}
			Error.MergeFrom(other.Error);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 18u:
				if (error_ == null)
				{
					Error = new DErrorResult();
				}
				input.ReadMessage((IMessage)(object)Error);
				break;
			case 96u:
				LogId = input.ReadInt64();
				break;
			}
		}
	}
}
