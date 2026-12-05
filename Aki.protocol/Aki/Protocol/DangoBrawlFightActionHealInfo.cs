using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionHealInfo : IMessage<DangoBrawlFightActionHealInfo>, IMessage, IEquatable<DangoBrawlFightActionHealInfo>, IDeepCloneable<DangoBrawlFightActionHealInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetFighterUIdFieldNumber = 1;

	private int targetFighterUId_;

	public const int HealValuesFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_healValues_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> healValues_ = new RepeatedField<int>();

	public const int ItemConfigIdFieldNumber = 3;

	private int itemConfigId_;

	public const int ItemUIdFieldNumber = 4;

	private int itemUId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetFighterUId
	{
		get
		{
			return targetFighterUId_;
		}
		set
		{
			targetFighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> HealValues => healValues_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemConfigId
	{
		get
		{
			return itemConfigId_;
		}
		set
		{
			itemConfigId_ = value;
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

	public static DangoBrawlFightActionHealInfo Create()
	{
		return new DangoBrawlFightActionHealInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionHealInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionHealInfo(DangoBrawlFightActionHealInfo other)
		: this()
	{
		targetFighterUId_ = other.targetFighterUId_;
		healValues_ = other.healValues_.Clone();
		itemConfigId_ = other.itemConfigId_;
		itemUId_ = other.itemUId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionHealInfo Clone()
	{
		return new DangoBrawlFightActionHealInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionHealInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionHealInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetFighterUId != other.TargetFighterUId)
		{
			return false;
		}
		if (!healValues_.Equals(other.healValues_))
		{
			return false;
		}
		if (ItemConfigId != other.ItemConfigId)
		{
			return false;
		}
		if (ItemUId != other.ItemUId)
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
		if (TargetFighterUId != 0)
		{
			num ^= TargetFighterUId.GetHashCode();
		}
		num ^= ((object)healValues_).GetHashCode();
		if (ItemConfigId != 0)
		{
			num ^= ItemConfigId.GetHashCode();
		}
		if (ItemUId != 0)
		{
			num ^= ItemUId.GetHashCode();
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
		if (TargetFighterUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetFighterUId);
		}
		healValues_.WriteTo(ref output, _repeated_healValues_codec);
		if (ItemConfigId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ItemConfigId);
		}
		if (ItemUId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ItemUId);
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
		if (TargetFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetFighterUId);
		}
		num += healValues_.CalculateSize(_repeated_healValues_codec);
		if (ItemConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemConfigId);
		}
		if (ItemUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemUId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionHealInfo other)
	{
		if (other != null)
		{
			if (other.TargetFighterUId != 0)
			{
				TargetFighterUId = other.TargetFighterUId;
			}
			healValues_.Add((IEnumerable<int>)other.healValues_);
			if (other.ItemConfigId != 0)
			{
				ItemConfigId = other.ItemConfigId;
			}
			if (other.ItemUId != 0)
			{
				ItemUId = other.ItemUId;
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
				TargetFighterUId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				healValues_.AddEntriesFrom(ref input, _repeated_healValues_codec);
				break;
			case 24u:
				ItemConfigId = input.ReadInt32();
				break;
			case 32u:
				ItemUId = input.ReadInt32();
				break;
			}
		}
	}
}
