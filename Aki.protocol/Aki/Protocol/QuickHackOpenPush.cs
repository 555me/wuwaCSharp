using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.QuickHackOpenPush)]
public sealed class QuickHackOpenPush : IMessage<QuickHackOpenPush>, IMessage, IEquatable<QuickHackOpenPush>, IDeepCloneable<QuickHackOpenPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DeviceIdFieldNumber = 10;

	private int deviceId_;

	public const int OwnerEntityIdFieldNumber = 3;

	private long ownerEntityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeviceId
	{
		get
		{
			return deviceId_;
		}
		set
		{
			deviceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OwnerEntityId
	{
		get
		{
			return ownerEntityId_;
		}
		set
		{
			ownerEntityId_ = value;
		}
	}

	public static QuickHackOpenPush Create()
	{
		return new QuickHackOpenPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuickHackOpenPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuickHackOpenPush(QuickHackOpenPush other)
		: this()
	{
		deviceId_ = other.deviceId_;
		ownerEntityId_ = other.ownerEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuickHackOpenPush Clone()
	{
		return new QuickHackOpenPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuickHackOpenPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuickHackOpenPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DeviceId != other.DeviceId)
		{
			return false;
		}
		if (OwnerEntityId != other.OwnerEntityId)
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
		if (DeviceId != 0)
		{
			num ^= DeviceId.GetHashCode();
		}
		if (OwnerEntityId != 0L)
		{
			num ^= OwnerEntityId.GetHashCode();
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
		if (OwnerEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(OwnerEntityId);
		}
		if (DeviceId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(DeviceId);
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
		if (DeviceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeviceId);
		}
		if (OwnerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OwnerEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuickHackOpenPush other)
	{
		if (other != null)
		{
			if (other.DeviceId != 0)
			{
				DeviceId = other.DeviceId;
			}
			if (other.OwnerEntityId != 0L)
			{
				OwnerEntityId = other.OwnerEntityId;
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
			case 24u:
				OwnerEntityId = input.ReadInt64();
				break;
			case 80u:
				DeviceId = input.ReadInt32();
				break;
			}
		}
	}
}
