using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PinballQuitRequest)]
public sealed class PinballQuitRequest : IMessage<PinballQuitRequest>, IMessage, IEquatable<PinballQuitRequest>, IDeepCloneable<PinballQuitRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PayloadFieldNumber = 4;

	private PinballSettlePayload payload_;

	public const int NeedNotifyFieldNumber = 10;

	private bool needNotify_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedNotify
	{
		get
		{
			return needNotify_;
		}
		set
		{
			needNotify_ = value;
		}
	}

	public static PinballQuitRequest Create()
	{
		return new PinballQuitRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballQuitRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballQuitRequest(PinballQuitRequest other)
		: this()
	{
		payload_ = ((other.payload_ != null) ? other.payload_.Clone() : null);
		needNotify_ = other.needNotify_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballQuitRequest Clone()
	{
		return new PinballQuitRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballQuitRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballQuitRequest other)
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
		if (NeedNotify != other.NeedNotify)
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
		if (NeedNotify)
		{
			num ^= NeedNotify.GetHashCode();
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
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Payload);
		}
		if (NeedNotify)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(NeedNotify);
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
		if (NeedNotify)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballQuitRequest other)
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
		if (other.NeedNotify)
		{
			NeedNotify = other.NeedNotify;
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
			case 34u:
				if (payload_ == null)
				{
					Payload = new PinballSettlePayload();
				}
				input.ReadMessage((IMessage)(object)Payload);
				break;
			case 80u:
				NeedNotify = input.ReadBool();
				break;
			}
		}
	}
}
