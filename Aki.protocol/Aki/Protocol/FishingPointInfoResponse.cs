using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingPointInfoResponse)]
public sealed class FishingPointInfoResponse : IMessage<FishingPointInfoResponse>, IMessage, IEquatable<FishingPointInfoResponse>, IDeepCloneable<FishingPointInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int FishPointInfoFieldNumber = 13;

	private OneFishPointInfo fishPointInfo_;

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
	public OneFishPointInfo FishPointInfo
	{
		get
		{
			return fishPointInfo_;
		}
		set
		{
			fishPointInfo_ = value;
		}
	}

	public static FishingPointInfoResponse Create()
	{
		return new FishingPointInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingPointInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingPointInfoResponse(FishingPointInfoResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		fishPointInfo_ = ((other.fishPointInfo_ != null) ? other.fishPointInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingPointInfoResponse Clone()
	{
		return new FishingPointInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingPointInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingPointInfoResponse other)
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
		if (!object.Equals(FishPointInfo, other.FishPointInfo))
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
		if (fishPointInfo_ != null)
		{
			num ^= FishPointInfo.GetHashCode();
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
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		if (fishPointInfo_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)FishPointInfo);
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
		if (fishPointInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FishPointInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingPointInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.fishPointInfo_ != null)
		{
			if (fishPointInfo_ == null)
			{
				FishPointInfo = new OneFishPointInfo();
			}
			FishPointInfo.MergeFrom(other.FishPointInfo);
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
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				if (fishPointInfo_ == null)
				{
					FishPointInfo = new OneFishPointInfo();
				}
				input.ReadMessage((IMessage)(object)FishPointInfo);
				break;
			}
		}
	}
}
