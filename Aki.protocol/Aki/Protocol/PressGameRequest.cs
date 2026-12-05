using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PressGameRequest)]
public sealed class PressGameRequest : IMessage<PressGameRequest>, IMessage, IEquatable<PressGameRequest>, IDeepCloneable<PressGameRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PayloadSizeFieldNumber = 8;

	private int payloadSize_;

	public const int NotifyCountFieldNumber = 15;

	private int notifyCount_;

	public const int PayloadFieldNumber = 6;

	private ByteString payload_ = ByteString.Empty;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PayloadSize
	{
		get
		{
			return payloadSize_;
		}
		set
		{
			payloadSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NotifyCount
	{
		get
		{
			return notifyCount_;
		}
		set
		{
			notifyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString Payload
	{
		get
		{
			return payload_;
		}
		set
		{
			payload_ = ProtoPreconditions.CheckNotNull<ByteString>(value, "value");
		}
	}

	public static PressGameRequest Create()
	{
		return new PressGameRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PressGameRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PressGameRequest(PressGameRequest other)
		: this()
	{
		payloadSize_ = other.payloadSize_;
		notifyCount_ = other.notifyCount_;
		payload_ = other.payload_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PressGameRequest Clone()
	{
		return new PressGameRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PressGameRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PressGameRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PayloadSize != other.PayloadSize)
		{
			return false;
		}
		if (NotifyCount != other.NotifyCount)
		{
			return false;
		}
		if (Payload != other.Payload)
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
		if (PayloadSize != 0)
		{
			num ^= PayloadSize.GetHashCode();
		}
		if (NotifyCount != 0)
		{
			num ^= NotifyCount.GetHashCode();
		}
		if (Payload.Length != 0)
		{
			num ^= ((object)Payload).GetHashCode();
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
		if (Payload.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteBytes(Payload);
		}
		if (PayloadSize != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(PayloadSize);
		}
		if (NotifyCount != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(NotifyCount);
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
		if (PayloadSize != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PayloadSize);
		}
		if (NotifyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NotifyCount);
		}
		if (Payload.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(Payload);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PressGameRequest other)
	{
		if (other != null)
		{
			if (other.PayloadSize != 0)
			{
				PayloadSize = other.PayloadSize;
			}
			if (other.NotifyCount != 0)
			{
				NotifyCount = other.NotifyCount;
			}
			if (other.Payload.Length != 0)
			{
				Payload = other.Payload;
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
				Payload = input.ReadBytes();
				break;
			case 64u:
				PayloadSize = input.ReadInt32();
				break;
			case 120u:
				NotifyCount = input.ReadInt32();
				break;
			}
		}
	}
}
