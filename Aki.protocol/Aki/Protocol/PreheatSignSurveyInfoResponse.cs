using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PreheatSignSurveyInfoResponse)]
public sealed class PreheatSignSurveyInfoResponse : IMessage<PreheatSignSurveyInfoResponse>, IMessage, IEquatable<PreheatSignSurveyInfoResponse>, IDeepCloneable<PreheatSignSurveyInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PreheatSignSurveyInfoFieldNumber = 15;

	private PreheatSignSurveyInfo preheatSignSurveyInfo_;

	public const int ErrorFieldNumber = 7;

	private ErrorCode error_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfo PreheatSignSurveyInfo
	{
		get
		{
			return preheatSignSurveyInfo_;
		}
		set
		{
			preheatSignSurveyInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Error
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

	public static PreheatSignSurveyInfoResponse Create()
	{
		return new PreheatSignSurveyInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfoResponse(PreheatSignSurveyInfoResponse other)
		: this()
	{
		preheatSignSurveyInfo_ = ((other.preheatSignSurveyInfo_ != null) ? other.preheatSignSurveyInfo_.Clone() : null);
		error_ = other.error_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignSurveyInfoResponse Clone()
	{
		return new PreheatSignSurveyInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PreheatSignSurveyInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PreheatSignSurveyInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PreheatSignSurveyInfo, other.PreheatSignSurveyInfo))
		{
			return false;
		}
		if (Error != other.Error)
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
		if (preheatSignSurveyInfo_ != null)
		{
			num ^= PreheatSignSurveyInfo.GetHashCode();
		}
		if (Error != ErrorCode.Success)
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
		if (Error != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)Error);
		}
		if (preheatSignSurveyInfo_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)PreheatSignSurveyInfo);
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
		if (preheatSignSurveyInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PreheatSignSurveyInfo);
		}
		if (Error != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Error);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PreheatSignSurveyInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.preheatSignSurveyInfo_ != null)
		{
			if (preheatSignSurveyInfo_ == null)
			{
				PreheatSignSurveyInfo = new PreheatSignSurveyInfo();
			}
			PreheatSignSurveyInfo.MergeFrom(other.PreheatSignSurveyInfo);
		}
		if (other.Error != ErrorCode.Success)
		{
			Error = other.Error;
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
			case 56u:
				Error = (ErrorCode)input.ReadEnum();
				break;
			case 122u:
				if (preheatSignSurveyInfo_ == null)
				{
					PreheatSignSurveyInfo = new PreheatSignSurveyInfo();
				}
				input.ReadMessage((IMessage)(object)PreheatSignSurveyInfo);
				break;
			}
		}
	}
}
