using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CalabashMsgResponse)]
public sealed class CalabashMsgResponse : IMessage<CalabashMsgResponse>, IMessage, IEquatable<CalabashMsgResponse>, IDeepCloneable<CalabashMsgResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 7;

	private ErrorCode errCode_;

	public const int CalabashMsgFieldNumber = 15;

	private CalabashMsg calabashMsg_;

	public const int CalabashCfgFieldNumber = 14;

	private CalabashCfg calabashCfg_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashMsg CalabashMsg
	{
		get
		{
			return calabashMsg_;
		}
		set
		{
			calabashMsg_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashCfg CalabashCfg
	{
		get
		{
			return calabashCfg_;
		}
		set
		{
			calabashCfg_ = value;
		}
	}

	public static CalabashMsgResponse Create()
	{
		return new CalabashMsgResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashMsgResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashMsgResponse(CalabashMsgResponse other)
		: this()
	{
		errCode_ = other.errCode_;
		calabashMsg_ = ((other.calabashMsg_ != null) ? other.calabashMsg_.Clone() : null);
		calabashCfg_ = ((other.calabashCfg_ != null) ? other.calabashCfg_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashMsgResponse Clone()
	{
		return new CalabashMsgResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalabashMsgResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalabashMsgResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (!object.Equals(CalabashMsg, other.CalabashMsg))
		{
			return false;
		}
		if (!object.Equals(CalabashCfg, other.CalabashCfg))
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
		if (ErrCode != ErrorCode.Success)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (calabashMsg_ != null)
		{
			num ^= CalabashMsg.GetHashCode();
		}
		if (calabashCfg_ != null)
		{
			num ^= CalabashCfg.GetHashCode();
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
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrCode);
		}
		if (calabashCfg_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)CalabashCfg);
		}
		if (calabashMsg_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)CalabashMsg);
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
		if (ErrCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrCode);
		}
		if (calabashMsg_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CalabashMsg);
		}
		if (calabashCfg_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CalabashCfg);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CalabashMsgResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrCode != ErrorCode.Success)
		{
			ErrCode = other.ErrCode;
		}
		if (other.calabashMsg_ != null)
		{
			if (calabashMsg_ == null)
			{
				CalabashMsg = new CalabashMsg();
			}
			CalabashMsg.MergeFrom(other.CalabashMsg);
		}
		if (other.calabashCfg_ != null)
		{
			if (calabashCfg_ == null)
			{
				CalabashCfg = new CalabashCfg();
			}
			CalabashCfg.MergeFrom(other.CalabashCfg);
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
				ErrCode = (ErrorCode)input.ReadEnum();
				break;
			case 114u:
				if (calabashCfg_ == null)
				{
					CalabashCfg = new CalabashCfg();
				}
				input.ReadMessage((IMessage)(object)CalabashCfg);
				break;
			case 122u:
				if (calabashMsg_ == null)
				{
					CalabashMsg = new CalabashMsg();
				}
				input.ReadMessage((IMessage)(object)CalabashMsg);
				break;
			}
		}
	}
}
