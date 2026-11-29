using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FurnitureDiySlotInfo : IMessage<FurnitureDiySlotInfo>, IMessage, IEquatable<FurnitureDiySlotInfo>, IDeepCloneable<FurnitureDiySlotInfo>, IBufferMessage
{
	private static readonly MessageParser<FurnitureDiySlotInfo> _parser = new MessageParser<FurnitureDiySlotInfo>((Func<FurnitureDiySlotInfo>)(() => new FurnitureDiySlotInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SlotEntityCfgIdFieldNumber = 1;

	private int slotEntityCfgId_;

	public const int RootFurnitureIdFieldNumber = 2;

	private int rootFurnitureId_;

	public const int SubFurnitureIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_subFurnitureIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> subFurnitureIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FurnitureDiySlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotEntityCfgId
	{
		get
		{
			return slotEntityCfgId_;
		}
		set
		{
			slotEntityCfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RootFurnitureId
	{
		get
		{
			return rootFurnitureId_;
		}
		set
		{
			rootFurnitureId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SubFurnitureIds => subFurnitureIds_;

	public static FurnitureDiySlotInfo Create()
	{
		return new FurnitureDiySlotInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureDiySlotInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureDiySlotInfo(FurnitureDiySlotInfo other)
		: this()
	{
		slotEntityCfgId_ = other.slotEntityCfgId_;
		rootFurnitureId_ = other.rootFurnitureId_;
		subFurnitureIds_ = other.subFurnitureIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureDiySlotInfo Clone()
	{
		return new FurnitureDiySlotInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FurnitureDiySlotInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FurnitureDiySlotInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SlotEntityCfgId != other.SlotEntityCfgId)
		{
			return false;
		}
		if (RootFurnitureId != other.RootFurnitureId)
		{
			return false;
		}
		if (!subFurnitureIds_.Equals(other.subFurnitureIds_))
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
		if (SlotEntityCfgId != 0)
		{
			num ^= SlotEntityCfgId.GetHashCode();
		}
		if (RootFurnitureId != 0)
		{
			num ^= RootFurnitureId.GetHashCode();
		}
		num ^= ((object)subFurnitureIds_).GetHashCode();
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
		if (SlotEntityCfgId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SlotEntityCfgId);
		}
		if (RootFurnitureId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RootFurnitureId);
		}
		subFurnitureIds_.WriteTo(ref output, _repeated_subFurnitureIds_codec);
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
		if (SlotEntityCfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotEntityCfgId);
		}
		if (RootFurnitureId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RootFurnitureId);
		}
		num += subFurnitureIds_.CalculateSize(_repeated_subFurnitureIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FurnitureDiySlotInfo other)
	{
		if (other != null)
		{
			if (other.SlotEntityCfgId != 0)
			{
				SlotEntityCfgId = other.SlotEntityCfgId;
			}
			if (other.RootFurnitureId != 0)
			{
				RootFurnitureId = other.RootFurnitureId;
			}
			subFurnitureIds_.Add((IEnumerable<int>)other.subFurnitureIds_);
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
				SlotEntityCfgId = input.ReadInt32();
				break;
			case 16u:
				RootFurnitureId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				subFurnitureIds_.AddEntriesFrom(ref input, _repeated_subFurnitureIds_codec);
				break;
			}
		}
	}
}
