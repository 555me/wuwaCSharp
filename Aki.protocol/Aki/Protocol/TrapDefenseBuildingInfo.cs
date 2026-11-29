using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseBuildingInfo : IMessage<TrapDefenseBuildingInfo>, IMessage, IEquatable<TrapDefenseBuildingInfo>, IDeepCloneable<TrapDefenseBuildingInfo>, IBufferMessage
{
	private static readonly MessageParser<TrapDefenseBuildingInfo> _parser = new MessageParser<TrapDefenseBuildingInfo>((Func<TrapDefenseBuildingInfo>)(() => new TrapDefenseBuildingInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int BranchFieldNumber = 3;

	private int branch_;

	public const int CurMaxLevelFieldNumber = 4;

	private int curMaxLevel_;

	public const int CellPriceFieldNumber = 5;

	private int cellPrice_;

	public const int OriginalConstructPriceFieldNumber = 6;

	private int originalConstructPrice_;

	public const int DiscountConstructPriceFieldNumber = 7;

	private int discountConstructPrice_;

	public const int DeconstructReturnFieldNumber = 8;

	private int deconstructReturn_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrapDefenseBuildingInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Branch
	{
		get
		{
			return branch_;
		}
		set
		{
			branch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurMaxLevel
	{
		get
		{
			return curMaxLevel_;
		}
		set
		{
			curMaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CellPrice
	{
		get
		{
			return cellPrice_;
		}
		set
		{
			cellPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OriginalConstructPrice
	{
		get
		{
			return originalConstructPrice_;
		}
		set
		{
			originalConstructPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiscountConstructPrice
	{
		get
		{
			return discountConstructPrice_;
		}
		set
		{
			discountConstructPrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeconstructReturn
	{
		get
		{
			return deconstructReturn_;
		}
		set
		{
			deconstructReturn_ = value;
		}
	}

	public static TrapDefenseBuildingInfo Create()
	{
		return new TrapDefenseBuildingInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuildingInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuildingInfo(TrapDefenseBuildingInfo other)
		: this()
	{
		id_ = other.id_;
		level_ = other.level_;
		branch_ = other.branch_;
		curMaxLevel_ = other.curMaxLevel_;
		cellPrice_ = other.cellPrice_;
		originalConstructPrice_ = other.originalConstructPrice_;
		discountConstructPrice_ = other.discountConstructPrice_;
		deconstructReturn_ = other.deconstructReturn_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuildingInfo Clone()
	{
		return new TrapDefenseBuildingInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseBuildingInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseBuildingInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Branch != other.Branch)
		{
			return false;
		}
		if (CurMaxLevel != other.CurMaxLevel)
		{
			return false;
		}
		if (CellPrice != other.CellPrice)
		{
			return false;
		}
		if (OriginalConstructPrice != other.OriginalConstructPrice)
		{
			return false;
		}
		if (DiscountConstructPrice != other.DiscountConstructPrice)
		{
			return false;
		}
		if (DeconstructReturn != other.DeconstructReturn)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Branch != 0)
		{
			num ^= Branch.GetHashCode();
		}
		if (CurMaxLevel != 0)
		{
			num ^= CurMaxLevel.GetHashCode();
		}
		if (CellPrice != 0)
		{
			num ^= CellPrice.GetHashCode();
		}
		if (OriginalConstructPrice != 0)
		{
			num ^= OriginalConstructPrice.GetHashCode();
		}
		if (DiscountConstructPrice != 0)
		{
			num ^= DiscountConstructPrice.GetHashCode();
		}
		if (DeconstructReturn != 0)
		{
			num ^= DeconstructReturn.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		if (Branch != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Branch);
		}
		if (CurMaxLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CurMaxLevel);
		}
		if (CellPrice != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CellPrice);
		}
		if (OriginalConstructPrice != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(OriginalConstructPrice);
		}
		if (DiscountConstructPrice != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(DiscountConstructPrice);
		}
		if (DeconstructReturn != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(DeconstructReturn);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Branch != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Branch);
		}
		if (CurMaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurMaxLevel);
		}
		if (CellPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CellPrice);
		}
		if (OriginalConstructPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginalConstructPrice);
		}
		if (DiscountConstructPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiscountConstructPrice);
		}
		if (DeconstructReturn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeconstructReturn);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseBuildingInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Branch != 0)
			{
				Branch = other.Branch;
			}
			if (other.CurMaxLevel != 0)
			{
				CurMaxLevel = other.CurMaxLevel;
			}
			if (other.CellPrice != 0)
			{
				CellPrice = other.CellPrice;
			}
			if (other.OriginalConstructPrice != 0)
			{
				OriginalConstructPrice = other.OriginalConstructPrice;
			}
			if (other.DiscountConstructPrice != 0)
			{
				DiscountConstructPrice = other.DiscountConstructPrice;
			}
			if (other.DeconstructReturn != 0)
			{
				DeconstructReturn = other.DeconstructReturn;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				Branch = input.ReadInt32();
				break;
			case 32u:
				CurMaxLevel = input.ReadInt32();
				break;
			case 40u:
				CellPrice = input.ReadInt32();
				break;
			case 48u:
				OriginalConstructPrice = input.ReadInt32();
				break;
			case 56u:
				DiscountConstructPrice = input.ReadInt32();
				break;
			case 64u:
				DeconstructReturn = input.ReadInt32();
				break;
			}
		}
	}
}
