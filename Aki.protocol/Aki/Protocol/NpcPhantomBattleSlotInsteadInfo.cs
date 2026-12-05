using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleSlotInsteadInfo : IMessage<NpcPhantomBattleSlotInsteadInfo>, IMessage, IEquatable<NpcPhantomBattleSlotInsteadInfo>, IDeepCloneable<NpcPhantomBattleSlotInsteadInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SlotIndexAFieldNumber = 1;

	private int slotIndexA_;

	public const int SlotIndexBFieldNumber = 2;

	private int slotIndexB_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotIndexA
	{
		get
		{
			return slotIndexA_;
		}
		set
		{
			slotIndexA_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotIndexB
	{
		get
		{
			return slotIndexB_;
		}
		set
		{
			slotIndexB_ = value;
		}
	}

	public static NpcPhantomBattleSlotInsteadInfo Create()
	{
		return new NpcPhantomBattleSlotInsteadInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleSlotInsteadInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleSlotInsteadInfo(NpcPhantomBattleSlotInsteadInfo other)
		: this()
	{
		slotIndexA_ = other.slotIndexA_;
		slotIndexB_ = other.slotIndexB_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleSlotInsteadInfo Clone()
	{
		return new NpcPhantomBattleSlotInsteadInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleSlotInsteadInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleSlotInsteadInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotIndexA != other.SlotIndexA)
		{
			return false;
		}
		if (SlotIndexB != other.SlotIndexB)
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
		if (SlotIndexA != 0)
		{
			num ^= SlotIndexA.GetHashCode();
		}
		if (SlotIndexB != 0)
		{
			num ^= SlotIndexB.GetHashCode();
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
		if (SlotIndexA != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SlotIndexA);
		}
		if (SlotIndexB != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SlotIndexB);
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
		if (SlotIndexA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndexA);
		}
		if (SlotIndexB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndexB);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomBattleSlotInsteadInfo other)
	{
		if (other != null)
		{
			if (other.SlotIndexA != 0)
			{
				SlotIndexA = other.SlotIndexA;
			}
			if (other.SlotIndexB != 0)
			{
				SlotIndexB = other.SlotIndexB;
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
				SlotIndexA = input.ReadInt32();
				break;
			case 16u:
				SlotIndexB = input.ReadInt32();
				break;
			}
		}
	}
}
