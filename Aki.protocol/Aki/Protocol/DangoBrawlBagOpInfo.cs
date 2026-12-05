using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlBagOpInfo : IMessage<DangoBrawlBagOpInfo>, IMessage, IEquatable<DangoBrawlBagOpInfo>, IDeepCloneable<DangoBrawlBagOpInfo>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlBagOpInfo> _parser = new MessageParser<DangoBrawlBagOpInfo>((Func<DangoBrawlBagOpInfo>)(() => new DangoBrawlBagOpInfo()));

	private UnknownFieldSet _unknownFields;

	public const int OpTypeFieldNumber = 1;

	private DangoBrawlBagOpType opType_;

	public const int FromUidFieldNumber = 2;

	private int fromUid_;

	public const int SlotFieldNumber = 3;

	private DangoBrawlBagSlotInfo slot_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlBagOpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagOpType OpType
	{
		get
		{
			return opType_;
		}
		set
		{
			opType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FromUid
	{
		get
		{
			return fromUid_;
		}
		set
		{
			fromUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagSlotInfo Slot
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

	public static DangoBrawlBagOpInfo Create()
	{
		return new DangoBrawlBagOpInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagOpInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagOpInfo(DangoBrawlBagOpInfo other)
		: this()
	{
		opType_ = other.opType_;
		fromUid_ = other.fromUid_;
		slot_ = ((other.slot_ != null) ? other.slot_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlBagOpInfo Clone()
	{
		return new DangoBrawlBagOpInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlBagOpInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlBagOpInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OpType != other.OpType)
		{
			return false;
		}
		if (FromUid != other.FromUid)
		{
			return false;
		}
		if (!object.Equals(Slot, other.Slot))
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
		if (OpType != DangoBrawlBagOpType.NormalChange)
		{
			num ^= OpType.GetHashCode();
		}
		if (FromUid != 0)
		{
			num ^= FromUid.GetHashCode();
		}
		if (slot_ != null)
		{
			num ^= Slot.GetHashCode();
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
		if (OpType != DangoBrawlBagOpType.NormalChange)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)OpType);
		}
		if (FromUid != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FromUid);
		}
		if (slot_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Slot);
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
		if (OpType != DangoBrawlBagOpType.NormalChange)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OpType);
		}
		if (FromUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromUid);
		}
		if (slot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Slot);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlBagOpInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.OpType != DangoBrawlBagOpType.NormalChange)
		{
			OpType = other.OpType;
		}
		if (other.FromUid != 0)
		{
			FromUid = other.FromUid;
		}
		if (other.slot_ != null)
		{
			if (slot_ == null)
			{
				Slot = new DangoBrawlBagSlotInfo();
			}
			Slot.MergeFrom(other.Slot);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				OpType = (DangoBrawlBagOpType)input.ReadEnum();
				break;
			case 16u:
				FromUid = input.ReadInt32();
				break;
			case 26u:
				if (slot_ == null)
				{
					Slot = new DangoBrawlBagSlotInfo();
				}
				input.ReadMessage((IMessage)(object)Slot);
				break;
			}
		}
	}
}
