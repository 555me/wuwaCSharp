using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaEquipFreeStuntRequest)]
public sealed class MechaEquipFreeStuntRequest : IMessage<MechaEquipFreeStuntRequest>, IMessage, IEquatable<MechaEquipFreeStuntRequest>, IDeepCloneable<MechaEquipFreeStuntRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 1;

	private int modelId_;

	public const int SlotIndexFieldNumber = 3;

	private int slotIndex_;

	public const int StuntIdFieldNumber = 6;

	private int stuntId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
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
	public int StuntId
	{
		get
		{
			return stuntId_;
		}
		set
		{
			stuntId_ = value;
		}
	}

	public static MechaEquipFreeStuntRequest Create()
	{
		return new MechaEquipFreeStuntRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaEquipFreeStuntRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaEquipFreeStuntRequest(MechaEquipFreeStuntRequest other)
		: this()
	{
		modelId_ = other.modelId_;
		slotIndex_ = other.slotIndex_;
		stuntId_ = other.stuntId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaEquipFreeStuntRequest Clone()
	{
		return new MechaEquipFreeStuntRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaEquipFreeStuntRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaEquipFreeStuntRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelId != other.ModelId)
		{
			return false;
		}
		if (SlotIndex != other.SlotIndex)
		{
			return false;
		}
		if (StuntId != other.StuntId)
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
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (SlotIndex != 0)
		{
			num ^= SlotIndex.GetHashCode();
		}
		if (StuntId != 0)
		{
			num ^= StuntId.GetHashCode();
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
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ModelId);
		}
		if (SlotIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SlotIndex);
		}
		if (StuntId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(StuntId);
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
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (SlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndex);
		}
		if (StuntId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StuntId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaEquipFreeStuntRequest other)
	{
		if (other != null)
		{
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			if (other.SlotIndex != 0)
			{
				SlotIndex = other.SlotIndex;
			}
			if (other.StuntId != 0)
			{
				StuntId = other.StuntId;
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
				ModelId = input.ReadInt32();
				break;
			case 24u:
				SlotIndex = input.ReadInt32();
				break;
			case 48u:
				StuntId = input.ReadInt32();
				break;
			}
		}
	}
}
