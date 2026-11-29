using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseSlot : IMessage<TrapDefenseSlot>, IMessage, IEquatable<TrapDefenseSlot>, IDeepCloneable<TrapDefenseSlot>, IBufferMessage
{
	public enum EquipOneofCase
	{
		None = 0,
		Building = 2,
		Auxiliary = 3
	}

	private static readonly MessageParser<TrapDefenseSlot> _parser = new MessageParser<TrapDefenseSlot>((Func<TrapDefenseSlot>)(() => new TrapDefenseSlot()));

	private UnknownFieldSet _unknownFields;

	public const int SlotFieldNumber = 1;

	private int slot_;

	public const int BuildingFieldNumber = 2;

	public const int AuxiliaryFieldNumber = 3;

	private object equip_;

	private EquipOneofCase equipCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrapDefenseSlot> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TrapDefenseBuildingInfo Building
	{
		get
		{
			if (equipCase_ != EquipOneofCase.Building)
			{
				return null;
			}
			return (TrapDefenseBuildingInfo)equip_;
		}
		set
		{
			equip_ = value;
			equipCase_ = ((value != null) ? EquipOneofCase.Building : EquipOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseAuxiliaryInfo Auxiliary
	{
		get
		{
			if (equipCase_ != EquipOneofCase.Auxiliary)
			{
				return null;
			}
			return (TrapDefenseAuxiliaryInfo)equip_;
		}
		set
		{
			equip_ = value;
			equipCase_ = ((value != null) ? EquipOneofCase.Auxiliary : EquipOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EquipOneofCase EquipCase => equipCase_;

	public static TrapDefenseSlot Create()
	{
		return new TrapDefenseSlot();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSlot()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSlot(TrapDefenseSlot other)
		: this()
	{
		slot_ = other.slot_;
		switch (other.EquipCase)
		{
		case EquipOneofCase.Building:
			Building = other.Building.Clone();
			break;
		case EquipOneofCase.Auxiliary:
			Auxiliary = other.Auxiliary.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSlot Clone()
	{
		return new TrapDefenseSlot(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEquip()
	{
		equipCase_ = EquipOneofCase.None;
		equip_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseSlot);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseSlot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Slot != other.Slot)
		{
			return false;
		}
		if (!object.Equals(Building, other.Building))
		{
			return false;
		}
		if (!object.Equals(Auxiliary, other.Auxiliary))
		{
			return false;
		}
		if (EquipCase != other.EquipCase)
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
		if (Slot != 0)
		{
			num ^= Slot.GetHashCode();
		}
		if (equipCase_ == EquipOneofCase.Building)
		{
			num ^= Building.GetHashCode();
		}
		if (equipCase_ == EquipOneofCase.Auxiliary)
		{
			num ^= Auxiliary.GetHashCode();
		}
		num ^= (int)equipCase_;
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
		if (Slot != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Slot);
		}
		if (equipCase_ == EquipOneofCase.Building)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Building);
		}
		if (equipCase_ == EquipOneofCase.Auxiliary)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Auxiliary);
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
		if (Slot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Slot);
		}
		if (equipCase_ == EquipOneofCase.Building)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Building);
		}
		if (equipCase_ == EquipOneofCase.Auxiliary)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Auxiliary);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseSlot other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Slot != 0)
		{
			Slot = other.Slot;
		}
		switch (other.EquipCase)
		{
		case EquipOneofCase.Building:
			if (Building == null)
			{
				Building = new TrapDefenseBuildingInfo();
			}
			Building.MergeFrom(other.Building);
			break;
		case EquipOneofCase.Auxiliary:
			if (Auxiliary == null)
			{
				Auxiliary = new TrapDefenseAuxiliaryInfo();
			}
			Auxiliary.MergeFrom(other.Auxiliary);
			break;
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
				Slot = input.ReadInt32();
				break;
			case 18u:
			{
				TrapDefenseBuildingInfo trapDefenseBuildingInfo = new TrapDefenseBuildingInfo();
				if (equipCase_ == EquipOneofCase.Building)
				{
					trapDefenseBuildingInfo.MergeFrom(Building);
				}
				input.ReadMessage((IMessage)(object)trapDefenseBuildingInfo);
				Building = trapDefenseBuildingInfo;
				break;
			}
			case 26u:
			{
				TrapDefenseAuxiliaryInfo trapDefenseAuxiliaryInfo = new TrapDefenseAuxiliaryInfo();
				if (equipCase_ == EquipOneofCase.Auxiliary)
				{
					trapDefenseAuxiliaryInfo.MergeFrom(Auxiliary);
				}
				input.ReadMessage((IMessage)(object)trapDefenseAuxiliaryInfo);
				Auxiliary = trapDefenseAuxiliaryInfo;
				break;
			}
			}
		}
	}
}
