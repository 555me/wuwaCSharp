using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FurnitureComponentPb : IMessage<FurnitureComponentPb>, IMessage, IEquatable<FurnitureComponentPb>, IDeepCloneable<FurnitureComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int slotId_;

	public const int FurnitureIdFieldNumber = 2;

	private int furnitureId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotId
	{
		get
		{
			return slotId_;
		}
		set
		{
			slotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FurnitureId
	{
		get
		{
			return furnitureId_;
		}
		set
		{
			furnitureId_ = value;
		}
	}

	public static FurnitureComponentPb Create()
	{
		return new FurnitureComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureComponentPb(FurnitureComponentPb other)
		: this()
	{
		slotId_ = other.slotId_;
		furnitureId_ = other.furnitureId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureComponentPb Clone()
	{
		return new FurnitureComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FurnitureComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FurnitureComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotId != other.SlotId)
		{
			return false;
		}
		if (FurnitureId != other.FurnitureId)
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
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (FurnitureId != 0)
		{
			num ^= FurnitureId.GetHashCode();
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
		if (SlotId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SlotId);
		}
		if (FurnitureId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FurnitureId);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (FurnitureId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FurnitureId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FurnitureComponentPb other)
	{
		if (other != null)
		{
			if (other.SlotId != 0)
			{
				SlotId = other.SlotId;
			}
			if (other.FurnitureId != 0)
			{
				FurnitureId = other.FurnitureId;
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
			case 8u:
				SlotId = input.ReadInt32();
				break;
			case 16u:
				FurnitureId = input.ReadInt32();
				break;
			}
		}
	}
}
