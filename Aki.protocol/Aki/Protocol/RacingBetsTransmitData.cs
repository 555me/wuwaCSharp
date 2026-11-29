using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsTransmitData : IMessage<RacingBetsTransmitData>, IMessage, IEquatable<RacingBetsTransmitData>, IDeepCloneable<RacingBetsTransmitData>, IBufferMessage
{
	private static readonly MessageParser<RacingBetsTransmitData> _parser = new MessageParser<RacingBetsTransmitData>((Func<RacingBetsTransmitData>)(() => new RacingBetsTransmitData()));

	private UnknownFieldSet _unknownFields;

	public const int DangoIdFieldNumber = 1;

	private int dangoId_;

	public const int PointFieldNumber = 2;

	private int point_;

	public const int HighFieldNumber = 3;

	private int high_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsTransmitData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DangoId
	{
		get
		{
			return dangoId_;
		}
		set
		{
			dangoId_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int High
	{
		get
		{
			return high_;
		}
		set
		{
			high_ = value;
		}
	}

	public static RacingBetsTransmitData Create()
	{
		return new RacingBetsTransmitData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsTransmitData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsTransmitData(RacingBetsTransmitData other)
		: this()
	{
		dangoId_ = other.dangoId_;
		point_ = other.point_;
		high_ = other.high_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsTransmitData Clone()
	{
		return new RacingBetsTransmitData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsTransmitData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsTransmitData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DangoId != other.DangoId)
		{
			return false;
		}
		if (Point != other.Point)
		{
			return false;
		}
		if (High != other.High)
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
		if (DangoId != 0)
		{
			num ^= DangoId.GetHashCode();
		}
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
		}
		if (High != 0)
		{
			num ^= High.GetHashCode();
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
		if (DangoId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DangoId);
		}
		if (Point != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Point);
		}
		if (High != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(High);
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
		if (DangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangoId);
		}
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (High != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(High);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsTransmitData other)
	{
		if (other != null)
		{
			if (other.DangoId != 0)
			{
				DangoId = other.DangoId;
			}
			if (other.Point != 0)
			{
				Point = other.Point;
			}
			if (other.High != 0)
			{
				High = other.High;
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
				DangoId = input.ReadInt32();
				break;
			case 16u:
				Point = input.ReadInt32();
				break;
			case 24u:
				High = input.ReadInt32();
				break;
			}
		}
	}
}
