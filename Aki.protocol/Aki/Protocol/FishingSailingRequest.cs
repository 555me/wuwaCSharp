using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingSailingRequest)]
public sealed class FishingSailingRequest : IMessage<FishingSailingRequest>, IMessage, IEquatable<FishingSailingRequest>, IDeepCloneable<FishingSailingRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FixFieldNumber = 6;

	private bool fix_;

	public const int PortIdFieldNumber = 11;

	private int portId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Fix
	{
		get
		{
			return fix_;
		}
		set
		{
			fix_ = value;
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

	public static FishingSailingRequest Create()
	{
		return new FishingSailingRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingSailingRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingSailingRequest(FishingSailingRequest other)
		: this()
	{
		fix_ = other.fix_;
		portId_ = other.portId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingSailingRequest Clone()
	{
		return new FishingSailingRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingSailingRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingSailingRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Fix != other.Fix)
		{
			return false;
		}
		if (PortId != other.PortId)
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
		if (Fix)
		{
			num ^= Fix.GetHashCode();
		}
		if (PortId != 0)
		{
			num ^= PortId.GetHashCode();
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
		if (Fix)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(Fix);
		}
		if (PortId != 0)
		{
			output.WriteRawTag((byte)88);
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
		if (Fix)
		{
			num += 2;
		}
		if (PortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PortId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingSailingRequest other)
	{
		if (other != null)
		{
			if (other.Fix)
			{
				Fix = other.Fix;
			}
			if (other.PortId != 0)
			{
				PortId = other.PortId;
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
			case 48u:
				Fix = input.ReadBool();
				break;
			case 88u:
				PortId = input.ReadInt32();
				break;
			}
		}
	}
}
