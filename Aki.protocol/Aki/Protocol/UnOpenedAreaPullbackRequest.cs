using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.UnOpenedAreaPullbackRequest)]
public sealed class UnOpenedAreaPullbackRequest : IMessage<UnOpenedAreaPullbackRequest>, IMessage, IEquatable<UnOpenedAreaPullbackRequest>, IDeepCloneable<UnOpenedAreaPullbackRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ReasonFieldNumber = 15;

	private static readonly TeleportReason ReasonDefaultValue;

	private TeleportReason reason_;

	public const int TransferEffectIdFieldNumber = 10;

	private static readonly int TransferEffectIdDefaultValue;

	private int transferEffectId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeleportReason Reason
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return reason_;
			}
			return ReasonDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReason => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TransferEffectId
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return transferEffectId_;
			}
			return TransferEffectIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			transferEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTransferEffectId => (_hasBits0 & 1) != 0;

	public static UnOpenedAreaPullbackRequest Create()
	{
		return new UnOpenedAreaPullbackRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnOpenedAreaPullbackRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnOpenedAreaPullbackRequest(UnOpenedAreaPullbackRequest other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		reason_ = other.reason_;
		transferEffectId_ = other.transferEffectId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnOpenedAreaPullbackRequest Clone()
	{
		return new UnOpenedAreaPullbackRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReason()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTransferEffectId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UnOpenedAreaPullbackRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UnOpenedAreaPullbackRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (TransferEffectId != other.TransferEffectId)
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
		if (HasReason)
		{
			num ^= Reason.GetHashCode();
		}
		if (HasTransferEffectId)
		{
			num ^= TransferEffectId.GetHashCode();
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
		if (HasTransferEffectId)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TransferEffectId);
		}
		if (HasReason)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)Reason);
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
		if (HasReason)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (HasTransferEffectId)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TransferEffectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UnOpenedAreaPullbackRequest other)
	{
		if (other != null)
		{
			if (other.HasReason)
			{
				Reason = other.Reason;
			}
			if (other.HasTransferEffectId)
			{
				TransferEffectId = other.TransferEffectId;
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
			case 80u:
				TransferEffectId = input.ReadInt32();
				break;
			case 120u:
				Reason = (TeleportReason)input.ReadEnum();
				break;
			}
		}
	}
}
