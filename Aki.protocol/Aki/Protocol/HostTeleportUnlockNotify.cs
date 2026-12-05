using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HostTeleportUnlockNotify)]
public sealed class HostTeleportUnlockNotify : IMessage<HostTeleportUnlockNotify>, IMessage, IEquatable<HostTeleportUnlockNotify>, IDeepCloneable<HostTeleportUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HostPlayerIdFieldNumber = 4;

	private int hostPlayerId_;

	public const int HostTeleportIdFieldNumber = 11;

	private int hostTeleportId_;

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
	public int HostTeleportId
	{
		get
		{
			return hostTeleportId_;
		}
		set
		{
			hostTeleportId_ = value;
		}
	}

	public static HostTeleportUnlockNotify Create()
	{
		return new HostTeleportUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HostTeleportUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HostTeleportUnlockNotify(HostTeleportUnlockNotify other)
		: this()
	{
		hostPlayerId_ = other.hostPlayerId_;
		hostTeleportId_ = other.hostTeleportId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HostTeleportUnlockNotify Clone()
	{
		return new HostTeleportUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HostTeleportUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HostTeleportUnlockNotify other)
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
		if (HostTeleportId != other.HostTeleportId)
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
		if (HostTeleportId != 0)
		{
			num ^= HostTeleportId.GetHashCode();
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
		if (HostPlayerId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(HostPlayerId);
		}
		if (HostTeleportId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(HostTeleportId);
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
		if (HostTeleportId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostTeleportId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HostTeleportUnlockNotify other)
	{
		if (other != null)
		{
			if (other.HostPlayerId != 0)
			{
				HostPlayerId = other.HostPlayerId;
			}
			if (other.HostTeleportId != 0)
			{
				HostTeleportId = other.HostTeleportId;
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
			case 32u:
				HostPlayerId = input.ReadInt32();
				break;
			case 88u:
				HostTeleportId = input.ReadInt32();
				break;
			}
		}
	}
}
