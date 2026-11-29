using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GetDetectionLabelInfoResponse)]
public sealed class GetDetectionLabelInfoResponse : IMessage<GetDetectionLabelInfoResponse>, IMessage, IEquatable<GetDetectionLabelInfoResponse>, IDeepCloneable<GetDetectionLabelInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockLabelInfoFieldNumber = 12;

	private UnlockDetectionLabelInfo unlockLabelInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockDetectionLabelInfo UnlockLabelInfo
	{
		get
		{
			return unlockLabelInfo_;
		}
		set
		{
			unlockLabelInfo_ = value;
		}
	}

	public static GetDetectionLabelInfoResponse Create()
	{
		return new GetDetectionLabelInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionLabelInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionLabelInfoResponse(GetDetectionLabelInfoResponse other)
		: this()
	{
		unlockLabelInfo_ = ((other.unlockLabelInfo_ != null) ? other.unlockLabelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GetDetectionLabelInfoResponse Clone()
	{
		return new GetDetectionLabelInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GetDetectionLabelInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GetDetectionLabelInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UnlockLabelInfo, other.UnlockLabelInfo))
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
		if (unlockLabelInfo_ != null)
		{
			num ^= UnlockLabelInfo.GetHashCode();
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
		if (unlockLabelInfo_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)UnlockLabelInfo);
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
		if (unlockLabelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnlockLabelInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GetDetectionLabelInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.unlockLabelInfo_ != null)
		{
			if (unlockLabelInfo_ == null)
			{
				UnlockLabelInfo = new UnlockDetectionLabelInfo();
			}
			UnlockLabelInfo.MergeFrom(other.UnlockLabelInfo);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (unlockLabelInfo_ == null)
			{
				UnlockLabelInfo = new UnlockDetectionLabelInfo();
			}
			input.ReadMessage((IMessage)(object)UnlockLabelInfo);
		}
	}
}
