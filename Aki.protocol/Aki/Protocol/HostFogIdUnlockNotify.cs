using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HostFogIdUnlockNotify)]
public sealed class HostFogIdUnlockNotify : IMessage<HostFogIdUnlockNotify>, IMessage, IEquatable<HostFogIdUnlockNotify>, IDeepCloneable<HostFogIdUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HostPlayerIdFieldNumber = 13;

	private int hostPlayerId_;

	public const int HostFogIdFieldNumber = 11;

	private int hostFogId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HostPlayerId
	{
		get
		{
			return hostPlayerId_;
		}
		set
		{
			hostPlayerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HostFogId
	{
		get
		{
			return hostFogId_;
		}
		set
		{
			hostFogId_ = value;
		}
	}

	public static HostFogIdUnlockNotify Create()
	{
		return new HostFogIdUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HostFogIdUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HostFogIdUnlockNotify(HostFogIdUnlockNotify other)
		: this()
	{
		hostPlayerId_ = other.hostPlayerId_;
		hostFogId_ = other.hostFogId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HostFogIdUnlockNotify Clone()
	{
		return new HostFogIdUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HostFogIdUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HostFogIdUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HostPlayerId != other.HostPlayerId)
		{
			return false;
		}
		if (HostFogId != other.HostFogId)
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
		if (HostPlayerId != 0)
		{
			num ^= HostPlayerId.GetHashCode();
		}
		if (HostFogId != 0)
		{
			num ^= HostFogId.GetHashCode();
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
		if (HostFogId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(HostFogId);
		}
		if (HostPlayerId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(HostPlayerId);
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
		if (HostPlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostPlayerId);
		}
		if (HostFogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostFogId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HostFogIdUnlockNotify other)
	{
		if (other != null)
		{
			if (other.HostPlayerId != 0)
			{
				HostPlayerId = other.HostPlayerId;
			}
			if (other.HostFogId != 0)
			{
				HostFogId = other.HostFogId;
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
			case 88u:
				HostFogId = input.ReadInt32();
				break;
			case 104u:
				HostPlayerId = input.ReadInt32();
				break;
			}
		}
	}
}
