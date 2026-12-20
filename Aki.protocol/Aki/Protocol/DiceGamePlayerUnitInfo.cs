using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGamePlayerUnitInfo : IMessage<DiceGamePlayerUnitInfo>, IMessage, IEquatable<DiceGamePlayerUnitInfo>, IDeepCloneable<DiceGamePlayerUnitInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsNpcFieldNumber = 2;

	private bool isNpc_;

	public const int HpFieldNumber = 3;

	private int hp_;

	public const int HpMaxFieldNumber = 4;

	private int hpMax_;

	public const int HpBarLeftFieldNumber = 5;

	private int hpBarLeft_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNpc
	{
		get
		{
			return isNpc_;
		}
		set
		{
			isNpc_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Hp
	{
		get
		{
			return hp_;
		}
		set
		{
			hp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HpMax
	{
		get
		{
			return hpMax_;
		}
		set
		{
			hpMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HpBarLeft
	{
		get
		{
			return hpBarLeft_;
		}
		set
		{
			hpBarLeft_ = value;
		}
	}

	public static DiceGamePlayerUnitInfo Create()
	{
		return new DiceGamePlayerUnitInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGamePlayerUnitInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGamePlayerUnitInfo(DiceGamePlayerUnitInfo other)
		: this()
	{
		isNpc_ = other.isNpc_;
		hp_ = other.hp_;
		hpMax_ = other.hpMax_;
		hpBarLeft_ = other.hpBarLeft_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGamePlayerUnitInfo Clone()
	{
		return new DiceGamePlayerUnitInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGamePlayerUnitInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGamePlayerUnitInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsNpc != other.IsNpc)
		{
			return false;
		}
		if (Hp != other.Hp)
		{
			return false;
		}
		if (HpMax != other.HpMax)
		{
			return false;
		}
		if (HpBarLeft != other.HpBarLeft)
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
		if (IsNpc)
		{
			num ^= IsNpc.GetHashCode();
		}
		if (Hp != 0)
		{
			num ^= Hp.GetHashCode();
		}
		if (HpMax != 0)
		{
			num ^= HpMax.GetHashCode();
		}
		if (HpBarLeft != 0)
		{
			num ^= HpBarLeft.GetHashCode();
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
		if (IsNpc)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsNpc);
		}
		if (Hp != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Hp);
		}
		if (HpMax != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(HpMax);
		}
		if (HpBarLeft != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(HpBarLeft);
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
		if (IsNpc)
		{
			num += 2;
		}
		if (Hp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hp);
		}
		if (HpMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpMax);
		}
		if (HpBarLeft != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpBarLeft);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGamePlayerUnitInfo other)
	{
		if (other != null)
		{
			if (other.IsNpc)
			{
				IsNpc = other.IsNpc;
			}
			if (other.Hp != 0)
			{
				Hp = other.Hp;
			}
			if (other.HpMax != 0)
			{
				HpMax = other.HpMax;
			}
			if (other.HpBarLeft != 0)
			{
				HpBarLeft = other.HpBarLeft;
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
			case 16u:
				IsNpc = input.ReadBool();
				break;
			case 24u:
				Hp = input.ReadInt32();
				break;
			case 32u:
				HpMax = input.ReadInt32();
				break;
			case 40u:
				HpBarLeft = input.ReadInt32();
				break;
			}
		}
	}
}
