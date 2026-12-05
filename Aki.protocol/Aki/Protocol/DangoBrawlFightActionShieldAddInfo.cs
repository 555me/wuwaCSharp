using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionShieldAddInfo : IMessage<DangoBrawlFightActionShieldAddInfo>, IMessage, IEquatable<DangoBrawlFightActionShieldAddInfo>, IDeepCloneable<DangoBrawlFightActionShieldAddInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetFighterUIdFieldNumber = 1;

	private int targetFighterUId_;

	public const int ShieldValueFieldNumber = 2;

	private int shieldValue_;

	public const int ItemUIdFieldNumber = 3;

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
	public int ShieldValue
	{
		get
		{
			return shieldValue_;
		}
		set
		{
			shieldValue_ = value;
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

	public static DangoBrawlFightActionShieldAddInfo Create()
	{
		return new DangoBrawlFightActionShieldAddInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionShieldAddInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionShieldAddInfo(DangoBrawlFightActionShieldAddInfo other)
		: this()
	{
		targetFighterUId_ = other.targetFighterUId_;
		shieldValue_ = other.shieldValue_;
		itemUId_ = other.itemUId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionShieldAddInfo Clone()
	{
		return new DangoBrawlFightActionShieldAddInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionShieldAddInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionShieldAddInfo other)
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
		if (ShieldValue != other.ShieldValue)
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
		if (ShieldValue != 0)
		{
			num ^= ShieldValue.GetHashCode();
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
		if (ShieldValue != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ShieldValue);
		}
		if (ItemUId != 0)
		{
			output.WriteRawTag((byte)24);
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
		if (ShieldValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShieldValue);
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
	public void MergeFrom(DangoBrawlFightActionShieldAddInfo other)
	{
		if (other != null)
		{
			if (other.TargetFighterUId != 0)
			{
				TargetFighterUId = other.TargetFighterUId;
			}
			if (other.ShieldValue != 0)
			{
				ShieldValue = other.ShieldValue;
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
				ShieldValue = input.ReadInt32();
				break;
			case 24u:
				ItemUId = input.ReadInt32();
				break;
			}
		}
	}
}
