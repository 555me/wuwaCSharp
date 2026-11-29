using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchScoreInfoUnit : IMessage<DiceGameMatchScoreInfoUnit>, IMessage, IEquatable<DiceGameMatchScoreInfoUnit>, IDeepCloneable<DiceGameMatchScoreInfoUnit>, IBufferMessage
{
	private static readonly MessageParser<DiceGameMatchScoreInfoUnit> _parser = new MessageParser<DiceGameMatchScoreInfoUnit>((Func<DiceGameMatchScoreInfoUnit>)(() => new DiceGameMatchScoreInfoUnit()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private DiceGameMatchUnitType type_;

	public const int IncIdFieldNumber = 2;

	private int incId_;

	public const int PointFieldNumber = 3;

	private int point_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchScoreInfoUnit> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUnitType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Point
	{
		get
		{
			return point_;
		}
		set
		{
			point_ = value;
		}
	}

	public static DiceGameMatchScoreInfoUnit Create()
	{
		return new DiceGameMatchScoreInfoUnit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreInfoUnit()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreInfoUnit(DiceGameMatchScoreInfoUnit other)
		: this()
	{
		type_ = other.type_;
		incId_ = other.incId_;
		point_ = other.point_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchScoreInfoUnit Clone()
	{
		return new DiceGameMatchScoreInfoUnit(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchScoreInfoUnit);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchScoreInfoUnit other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (Point != other.Point)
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
		if (Type != DiceGameMatchUnitType.UnitPlayer)
		{
			num ^= Type.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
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
		if (Type != DiceGameMatchUnitType.UnitPlayer)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(IncId);
		}
		if (Point != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Point);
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
		if (Type != DiceGameMatchUnitType.UnitPlayer)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchScoreInfoUnit other)
	{
		if (other != null)
		{
			if (other.Type != DiceGameMatchUnitType.UnitPlayer)
			{
				Type = other.Type;
			}
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.Point != 0)
			{
				Point = other.Point;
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
				Type = (DiceGameMatchUnitType)input.ReadEnum();
				break;
			case 16u:
				IncId = input.ReadInt32();
				break;
			case 24u:
				Point = input.ReadInt32();
				break;
			}
		}
	}
}
