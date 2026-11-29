using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BuffSelection : IMessage<BuffSelection>, IMessage, IEquatable<BuffSelection>, IDeepCloneable<BuffSelection>, IBufferMessage
{
	private static readonly MessageParser<BuffSelection> _parser = new MessageParser<BuffSelection>((Func<BuffSelection>)(() => new BuffSelection()));

	private UnknownFieldSet _unknownFields;

	public const int BuffIdFieldNumber = 1;

	private int buffId_;

	public const int SlotFieldNumber = 2;

	private int slot_;

	public const int BuffSelectionStatusFieldNumber = 3;

	private BossRushBuffSelectionStatus buffSelectionStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BuffSelection> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffId
	{
		get
		{
			return buffId_;
		}
		set
		{
			buffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Slot
	{
		get
		{
			return slot_;
		}
		set
		{
			slot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushBuffSelectionStatus BuffSelectionStatus
	{
		get
		{
			return buffSelectionStatus_;
		}
		set
		{
			buffSelectionStatus_ = value;
		}
	}

	public static BuffSelection Create()
	{
		return new BuffSelection();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffSelection()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffSelection(BuffSelection other)
		: this()
	{
		buffId_ = other.buffId_;
		slot_ = other.slot_;
		buffSelectionStatus_ = other.buffSelectionStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffSelection Clone()
	{
		return new BuffSelection(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffSelection);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffSelection other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffId != other.BuffId)
		{
			return false;
		}
		if (Slot != other.Slot)
		{
			return false;
		}
		if (BuffSelectionStatus != other.BuffSelectionStatus)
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
		if (BuffId != 0)
		{
			num ^= BuffId.GetHashCode();
		}
		if (Slot != 0)
		{
			num ^= Slot.GetHashCode();
		}
		if (BuffSelectionStatus != BossRushBuffSelectionStatus.BuffEmpty)
		{
			num ^= BuffSelectionStatus.GetHashCode();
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
		if (BuffId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BuffId);
		}
		if (Slot != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Slot);
		}
		if (BuffSelectionStatus != BossRushBuffSelectionStatus.BuffEmpty)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)BuffSelectionStatus);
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
		if (BuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffId);
		}
		if (Slot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Slot);
		}
		if (BuffSelectionStatus != BossRushBuffSelectionStatus.BuffEmpty)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BuffSelectionStatus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuffSelection other)
	{
		if (other != null)
		{
			if (other.BuffId != 0)
			{
				BuffId = other.BuffId;
			}
			if (other.Slot != 0)
			{
				Slot = other.Slot;
			}
			if (other.BuffSelectionStatus != BossRushBuffSelectionStatus.BuffEmpty)
			{
				BuffSelectionStatus = other.BuffSelectionStatus;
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
				BuffId = input.ReadInt32();
				break;
			case 16u:
				Slot = input.ReadInt32();
				break;
			case 24u:
				BuffSelectionStatus = (BossRushBuffSelectionStatus)input.ReadEnum();
				break;
			}
		}
	}
}
