using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeeklyFrameworkInfoResponse)]
public sealed class WeeklyFrameworkInfoResponse : IMessage<WeeklyFrameworkInfoResponse>, IMessage, IEquatable<WeeklyFrameworkInfoResponse>, IDeepCloneable<WeeklyFrameworkInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 6;

	private ErrorCode errorCode_;

	public const int FrameworkInfoFieldNumber = 2;

	private WeeklyFrameworkInfo frameworkInfo_;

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
	public WeeklyFrameworkInfo FrameworkInfo
	{
		get
		{
			return frameworkInfo_;
		}
		set
		{
			frameworkInfo_ = value;
		}
	}

	public static WeeklyFrameworkInfoResponse Create()
	{
		return new WeeklyFrameworkInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyFrameworkInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyFrameworkInfoResponse(WeeklyFrameworkInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		frameworkInfo_ = ((other.frameworkInfo_ != null) ? other.frameworkInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeeklyFrameworkInfoResponse Clone()
	{
		return new WeeklyFrameworkInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeeklyFrameworkInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeeklyFrameworkInfoResponse other)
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
		if (!object.Equals(FrameworkInfo, other.FrameworkInfo))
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
		if (frameworkInfo_ != null)
		{
			num ^= FrameworkInfo.GetHashCode();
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
		if (frameworkInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)FrameworkInfo);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)48);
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
		if (frameworkInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FrameworkInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeeklyFrameworkInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.frameworkInfo_ != null)
		{
			if (frameworkInfo_ == null)
			{
				FrameworkInfo = new WeeklyFrameworkInfo();
			}
			FrameworkInfo.MergeFrom(other.FrameworkInfo);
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
				if (frameworkInfo_ == null)
				{
					FrameworkInfo = new WeeklyFrameworkInfo();
				}
				input.ReadMessage((IMessage)(object)FrameworkInfo);
				break;
			case 48u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
