using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PinballInGameSyncPayloadRequest)]
public sealed class PinballInGameSyncPayloadRequest : IMessage<PinballInGameSyncPayloadRequest>, IMessage, IEquatable<PinballInGameSyncPayloadRequest>, IDeepCloneable<PinballInGameSyncPayloadRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PayloadFieldNumber = 9;

	private PinballSettlePayload payload_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballSettlePayload Payload
	{
		get
		{
			return payload_;
		}
		set
		{
			payload_ = value;
		}
	}

	public static PinballInGameSyncPayloadRequest Create()
	{
		return new PinballInGameSyncPayloadRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInGameSyncPayloadRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInGameSyncPayloadRequest(PinballInGameSyncPayloadRequest other)
		: this()
	{
		payload_ = ((other.payload_ != null) ? other.payload_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInGameSyncPayloadRequest Clone()
	{
		return new PinballInGameSyncPayloadRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballInGameSyncPayloadRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballInGameSyncPayloadRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Payload, other.Payload))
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
		if (payload_ != null)
		{
			num ^= Payload.GetHashCode();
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
		if (payload_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)Payload);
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
		if (payload_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Payload);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballInGameSyncPayloadRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.payload_ != null)
		{
			if (payload_ == null)
			{
				Payload = new PinballSettlePayload();
			}
			Payload.MergeFrom(other.Payload);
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
			if (num != 74)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (payload_ == null)
			{
				Payload = new PinballSettlePayload();
			}
			input.ReadMessage((IMessage)(object)Payload);
		}
	}
}
