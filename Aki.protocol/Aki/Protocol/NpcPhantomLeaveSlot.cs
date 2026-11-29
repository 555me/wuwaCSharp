using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomLeaveSlot : IMessage<NpcPhantomLeaveSlot>, IMessage, IEquatable<NpcPhantomLeaveSlot>, IDeepCloneable<NpcPhantomLeaveSlot>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FighterUIdFieldNumber = 1;

	private int fighterUId_;

	public const int SlotIndexFieldNumber = 2;

	private int slotIndex_;

	public const int HandCardNumFieldNumber = 3;

	private int handCardNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FighterUId
	{
		get
		{
			return fighterUId_;
		}
		set
		{
			fighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotIndex
	{
		get
		{
			return slotIndex_;
		}
		set
		{
			slotIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandCardNum
	{
		get
		{
			return handCardNum_;
		}
		set
		{
			handCardNum_ = value;
		}
	}

	public static NpcPhantomLeaveSlot Create()
	{
		return new NpcPhantomLeaveSlot();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomLeaveSlot()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomLeaveSlot(NpcPhantomLeaveSlot other)
		: this()
	{
		fighterUId_ = other.fighterUId_;
		slotIndex_ = other.slotIndex_;
		handCardNum_ = other.handCardNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomLeaveSlot Clone()
	{
		return new NpcPhantomLeaveSlot(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomLeaveSlot);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomLeaveSlot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FighterUId != other.FighterUId)
		{
			return false;
		}
		if (SlotIndex != other.SlotIndex)
		{
			return false;
		}
		if (HandCardNum != other.HandCardNum)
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
		if (FighterUId != 0)
		{
			num ^= FighterUId.GetHashCode();
		}
		if (SlotIndex != 0)
		{
			num ^= SlotIndex.GetHashCode();
		}
		if (HandCardNum != 0)
		{
			num ^= HandCardNum.GetHashCode();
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
		if (FighterUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FighterUId);
		}
		if (SlotIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SlotIndex);
		}
		if (HandCardNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(HandCardNum);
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
		if (FighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FighterUId);
		}
		if (SlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndex);
		}
		if (HandCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandCardNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomLeaveSlot other)
	{
		if (other != null)
		{
			if (other.FighterUId != 0)
			{
				FighterUId = other.FighterUId;
			}
			if (other.SlotIndex != 0)
			{
				SlotIndex = other.SlotIndex;
			}
			if (other.HandCardNum != 0)
			{
				HandCardNum = other.HandCardNum;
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
				FighterUId = input.ReadInt32();
				break;
			case 16u:
				SlotIndex = input.ReadInt32();
				break;
			case 24u:
				HandCardNum = input.ReadInt32();
				break;
			}
		}
	}
}
