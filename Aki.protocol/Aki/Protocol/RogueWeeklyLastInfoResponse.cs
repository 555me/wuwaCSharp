using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueWeeklyLastInfoResponse)]
public sealed class RogueWeeklyLastInfoResponse : IMessage<RogueWeeklyLastInfoResponse>, IMessage, IEquatable<RogueWeeklyLastInfoResponse>, IDeepCloneable<RogueWeeklyLastInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int RogueWeeklyLastInfoFieldNumber = 15;

	private RogueWeeklyLastInfo rogueWeeklyLastInfo_;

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
	public RogueWeeklyLastInfo RogueWeeklyLastInfo
	{
		get
		{
			return rogueWeeklyLastInfo_;
		}
		set
		{
			rogueWeeklyLastInfo_ = value;
		}
	}

	public static RogueWeeklyLastInfoResponse Create()
	{
		return new RogueWeeklyLastInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyLastInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyLastInfoResponse(RogueWeeklyLastInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rogueWeeklyLastInfo_ = ((other.rogueWeeklyLastInfo_ != null) ? other.rogueWeeklyLastInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyLastInfoResponse Clone()
	{
		return new RogueWeeklyLastInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyLastInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyLastInfoResponse other)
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
		if (!object.Equals(RogueWeeklyLastInfo, other.RogueWeeklyLastInfo))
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
		if (rogueWeeklyLastInfo_ != null)
		{
			num ^= RogueWeeklyLastInfo.GetHashCode();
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
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrorCode);
		}
		if (rogueWeeklyLastInfo_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)RogueWeeklyLastInfo);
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
		if (rogueWeeklyLastInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueWeeklyLastInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyLastInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.rogueWeeklyLastInfo_ != null)
		{
			if (rogueWeeklyLastInfo_ == null)
			{
				RogueWeeklyLastInfo = new RogueWeeklyLastInfo();
			}
			RogueWeeklyLastInfo.MergeFrom(other.RogueWeeklyLastInfo);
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
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 122u:
				if (rogueWeeklyLastInfo_ == null)
				{
					RogueWeeklyLastInfo = new RogueWeeklyLastInfo();
				}
				input.ReadMessage((IMessage)(object)RogueWeeklyLastInfo);
				break;
			}
		}
	}
}
