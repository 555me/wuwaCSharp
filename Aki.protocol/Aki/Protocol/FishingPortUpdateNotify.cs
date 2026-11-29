using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingPortUpdateNotify)]
public sealed class FishingPortUpdateNotify : IMessage<FishingPortUpdateNotify>, IMessage, IEquatable<FishingPortUpdateNotify>, IDeepCloneable<FishingPortUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsInPortFieldNumber = 7;

	private bool isInPort_;

	public const int PortIdFieldNumber = 15;

	private int portId_;

	public const int LastPortIdFieldNumber = 8;

	private int lastPortId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsInPort
	{
		get
		{
			return isInPort_;
		}
		set
		{
			isInPort_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PortId
	{
		get
		{
			return portId_;
		}
		set
		{
			portId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastPortId
	{
		get
		{
			return lastPortId_;
		}
		set
		{
			lastPortId_ = value;
		}
	}

	public static FishingPortUpdateNotify Create()
	{
		return new FishingPortUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingPortUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingPortUpdateNotify(FishingPortUpdateNotify other)
		: this()
	{
		isInPort_ = other.isInPort_;
		portId_ = other.portId_;
		lastPortId_ = other.lastPortId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingPortUpdateNotify Clone()
	{
		return new FishingPortUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingPortUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingPortUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsInPort != other.IsInPort)
		{
			return false;
		}
		if (PortId != other.PortId)
		{
			return false;
		}
		if (LastPortId != other.LastPortId)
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
		if (IsInPort)
		{
			num ^= IsInPort.GetHashCode();
		}
		if (PortId != 0)
		{
			num ^= PortId.GetHashCode();
		}
		if (LastPortId != 0)
		{
			num ^= LastPortId.GetHashCode();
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
		if (IsInPort)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsInPort);
		}
		if (LastPortId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(LastPortId);
		}
		if (PortId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(PortId);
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
		if (IsInPort)
		{
			num += 2;
		}
		if (PortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PortId);
		}
		if (LastPortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastPortId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingPortUpdateNotify other)
	{
		if (other != null)
		{
			if (other.IsInPort)
			{
				IsInPort = other.IsInPort;
			}
			if (other.PortId != 0)
			{
				PortId = other.PortId;
			}
			if (other.LastPortId != 0)
			{
				LastPortId = other.LastPortId;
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
			case 56u:
				IsInPort = input.ReadBool();
				break;
			case 64u:
				LastPortId = input.ReadInt32();
				break;
			case 120u:
				PortId = input.ReadInt32();
				break;
			}
		}
	}
}
