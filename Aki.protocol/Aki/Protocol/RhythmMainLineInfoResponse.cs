using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RhythmMainLineInfoResponse)]
public sealed class RhythmMainLineInfoResponse : IMessage<RhythmMainLineInfoResponse>, IMessage, IEquatable<RhythmMainLineInfoResponse>, IDeepCloneable<RhythmMainLineInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 3;

	private ErrorCode errorCode_;

	public const int RhythmMainLinePbFieldNumber = 13;

	private RhythmActivityPb rhythmMainLinePb_;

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
	public RhythmActivityPb RhythmMainLinePb
	{
		get
		{
			return rhythmMainLinePb_;
		}
		set
		{
			rhythmMainLinePb_ = value;
		}
	}

	public static RhythmMainLineInfoResponse Create()
	{
		return new RhythmMainLineInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmMainLineInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmMainLineInfoResponse(RhythmMainLineInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rhythmMainLinePb_ = ((other.rhythmMainLinePb_ != null) ? other.rhythmMainLinePb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmMainLineInfoResponse Clone()
	{
		return new RhythmMainLineInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmMainLineInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmMainLineInfoResponse other)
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
		if (!object.Equals(RhythmMainLinePb, other.RhythmMainLinePb))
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
		if (rhythmMainLinePb_ != null)
		{
			num ^= RhythmMainLinePb.GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorCode);
		}
		if (rhythmMainLinePb_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)RhythmMainLinePb);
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
		if (rhythmMainLinePb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RhythmMainLinePb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmMainLineInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.rhythmMainLinePb_ != null)
		{
			if (rhythmMainLinePb_ == null)
			{
				RhythmMainLinePb = new RhythmActivityPb();
			}
			RhythmMainLinePb.MergeFrom(other.RhythmMainLinePb);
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
			case 24u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				if (rhythmMainLinePb_ == null)
				{
					RhythmMainLinePb = new RhythmActivityPb();
				}
				input.ReadMessage((IMessage)(object)RhythmMainLinePb);
				break;
			}
		}
	}
}
