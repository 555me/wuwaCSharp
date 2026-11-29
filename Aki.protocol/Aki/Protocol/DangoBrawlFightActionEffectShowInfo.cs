using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionEffectShowInfo : IMessage<DangoBrawlFightActionEffectShowInfo>, IMessage, IEquatable<DangoBrawlFightActionEffectShowInfo>, IDeepCloneable<DangoBrawlFightActionEffectShowInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OwnerFighterUIdFieldNumber = 1;

	private int ownerFighterUId_;

	public const int EffectIdFieldNumber = 2;

	private int effectId_;

	public const int ItemUIdFieldNumber = 3;

	private int itemUId_;

	public const int IsTriggerLimitFieldNumber = 4;

	private bool isTriggerLimit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerFighterUId
	{
		get
		{
			return ownerFighterUId_;
		}
		set
		{
			ownerFighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectId
	{
		get
		{
			return effectId_;
		}
		set
		{
			effectId_ = value;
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
	public bool IsTriggerLimit
	{
		get
		{
			return isTriggerLimit_;
		}
		set
		{
			isTriggerLimit_ = value;
		}
	}

	public static DangoBrawlFightActionEffectShowInfo Create()
	{
		return new DangoBrawlFightActionEffectShowInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionEffectShowInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionEffectShowInfo(DangoBrawlFightActionEffectShowInfo other)
		: this()
	{
		ownerFighterUId_ = other.ownerFighterUId_;
		effectId_ = other.effectId_;
		itemUId_ = other.itemUId_;
		isTriggerLimit_ = other.isTriggerLimit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionEffectShowInfo Clone()
	{
		return new DangoBrawlFightActionEffectShowInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionEffectShowInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionEffectShowInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OwnerFighterUId != other.OwnerFighterUId)
		{
			return false;
		}
		if (EffectId != other.EffectId)
		{
			return false;
		}
		if (ItemUId != other.ItemUId)
		{
			return false;
		}
		if (IsTriggerLimit != other.IsTriggerLimit)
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
		if (OwnerFighterUId != 0)
		{
			num ^= OwnerFighterUId.GetHashCode();
		}
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
		}
		if (ItemUId != 0)
		{
			num ^= ItemUId.GetHashCode();
		}
		if (IsTriggerLimit)
		{
			num ^= IsTriggerLimit.GetHashCode();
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
		if (OwnerFighterUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(OwnerFighterUId);
		}
		if (EffectId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EffectId);
		}
		if (ItemUId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ItemUId);
		}
		if (IsTriggerLimit)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsTriggerLimit);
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
		if (OwnerFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerFighterUId);
		}
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		if (ItemUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemUId);
		}
		if (IsTriggerLimit)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionEffectShowInfo other)
	{
		if (other != null)
		{
			if (other.OwnerFighterUId != 0)
			{
				OwnerFighterUId = other.OwnerFighterUId;
			}
			if (other.EffectId != 0)
			{
				EffectId = other.EffectId;
			}
			if (other.ItemUId != 0)
			{
				ItemUId = other.ItemUId;
			}
			if (other.IsTriggerLimit)
			{
				IsTriggerLimit = other.IsTriggerLimit;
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
				OwnerFighterUId = input.ReadInt32();
				break;
			case 16u:
				EffectId = input.ReadInt32();
				break;
			case 24u:
				ItemUId = input.ReadInt32();
				break;
			case 32u:
				IsTriggerLimit = input.ReadBool();
				break;
			}
		}
	}
}
