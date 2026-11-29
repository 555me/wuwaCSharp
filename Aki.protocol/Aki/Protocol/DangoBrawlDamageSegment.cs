using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlDamageSegment : IMessage<DangoBrawlDamageSegment>, IMessage, IEquatable<DangoBrawlDamageSegment>, IDeepCloneable<DangoBrawlDamageSegment>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlDamageSegment> _parser = new MessageParser<DangoBrawlDamageSegment>((Func<DangoBrawlDamageSegment>)(() => new DangoBrawlDamageSegment()));

	private UnknownFieldSet _unknownFields;

	public const int DamageTypeFieldNumber = 1;

	private DangoBrawlDamageType damageType_;

	public const int DamageFieldNumber = 2;

	private int damage_;

	public const int ItemUIdFieldNumber = 3;

	private int itemUId_;

	public const int ShowTypeFieldNumber = 4;

	private int showType_;

	public const int BuffConfigIdFieldNumber = 5;

	private int buffConfigId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlDamageSegment> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageType DamageType
	{
		get
		{
			return damageType_;
		}
		set
		{
			damageType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Damage
	{
		get
		{
			return damage_;
		}
		set
		{
			damage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemUId
	{
		get
		{
			return itemUId_;
		}
		set
		{
			itemUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShowType
	{
		get
		{
			return showType_;
		}
		set
		{
			showType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffConfigId
	{
		get
		{
			return buffConfigId_;
		}
		set
		{
			buffConfigId_ = value;
		}
	}

	public static DangoBrawlDamageSegment Create()
	{
		return new DangoBrawlDamageSegment();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageSegment()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageSegment(DangoBrawlDamageSegment other)
		: this()
	{
		damageType_ = other.damageType_;
		damage_ = other.damage_;
		itemUId_ = other.itemUId_;
		showType_ = other.showType_;
		buffConfigId_ = other.buffConfigId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlDamageSegment Clone()
	{
		return new DangoBrawlDamageSegment(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlDamageSegment);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlDamageSegment other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DamageType != other.DamageType)
		{
			return false;
		}
		if (Damage != other.Damage)
		{
			return false;
		}
		if (ItemUId != other.ItemUId)
		{
			return false;
		}
		if (ShowType != other.ShowType)
		{
			return false;
		}
		if (BuffConfigId != other.BuffConfigId)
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
		if (DamageType != DangoBrawlDamageType.DangoBrawlDamageWeapon)
		{
			num ^= DamageType.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (ItemUId != 0)
		{
			num ^= ItemUId.GetHashCode();
		}
		if (ShowType != 0)
		{
			num ^= ShowType.GetHashCode();
		}
		if (BuffConfigId != 0)
		{
			num ^= BuffConfigId.GetHashCode();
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
		if (DamageType != DangoBrawlDamageType.DangoBrawlDamageWeapon)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)DamageType);
		}
		if (Damage != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Damage);
		}
		if (ItemUId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ItemUId);
		}
		if (ShowType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ShowType);
		}
		if (BuffConfigId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(BuffConfigId);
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
		if (DamageType != DangoBrawlDamageType.DangoBrawlDamageWeapon)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DamageType);
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (ItemUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemUId);
		}
		if (ShowType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowType);
		}
		if (BuffConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlDamageSegment other)
	{
		if (other != null)
		{
			if (other.DamageType != DangoBrawlDamageType.DangoBrawlDamageWeapon)
			{
				DamageType = other.DamageType;
			}
			if (other.Damage != 0)
			{
				Damage = other.Damage;
			}
			if (other.ItemUId != 0)
			{
				ItemUId = other.ItemUId;
			}
			if (other.ShowType != 0)
			{
				ShowType = other.ShowType;
			}
			if (other.BuffConfigId != 0)
			{
				BuffConfigId = other.BuffConfigId;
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
				DamageType = (DangoBrawlDamageType)input.ReadEnum();
				break;
			case 16u:
				Damage = input.ReadInt32();
				break;
			case 24u:
				ItemUId = input.ReadInt32();
				break;
			case 32u:
				ShowType = input.ReadInt32();
				break;
			case 40u:
				BuffConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
