using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsDangoActionMove : IMessage<RacingBetsDangoActionMove>, IMessage, IEquatable<RacingBetsDangoActionMove>, IDeepCloneable<RacingBetsDangoActionMove>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DangoIdFieldNumber = 1;

	private int dangoId_;

	public const int StartPointFieldNumber = 2;

	private int startPoint_;

	public const int EndPointFieldNumber = 3;

	private int endPoint_;

	public const int CarryDangoFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_carryDango_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> carryDango_ = new RepeatedField<int>();

	public const int DirectionFieldNumber = 5;

	private RacingBetsDangoMoveDirection direction_;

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
	public int StartPoint
	{
		get
		{
			return startPoint_;
		}
		set
		{
			startPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EndPoint
	{
		get
		{
			return endPoint_;
		}
		set
		{
			endPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CarryDango => carryDango_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoMoveDirection Direction
	{
		get
		{
			return direction_;
		}
		set
		{
			direction_ = value;
		}
	}

	public static RacingBetsDangoActionMove Create()
	{
		return new RacingBetsDangoActionMove();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionMove()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionMove(RacingBetsDangoActionMove other)
		: this()
	{
		dangoId_ = other.dangoId_;
		startPoint_ = other.startPoint_;
		endPoint_ = other.endPoint_;
		carryDango_ = other.carryDango_.Clone();
		direction_ = other.direction_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionMove Clone()
	{
		return new RacingBetsDangoActionMove(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsDangoActionMove);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsDangoActionMove other)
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
		if (StartPoint != other.StartPoint)
		{
			return false;
		}
		if (EndPoint != other.EndPoint)
		{
			return false;
		}
		if (!carryDango_.Equals(other.carryDango_))
		{
			return false;
		}
		if (Direction != other.Direction)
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
		if (StartPoint != 0)
		{
			num ^= StartPoint.GetHashCode();
		}
		if (EndPoint != 0)
		{
			num ^= EndPoint.GetHashCode();
		}
		num ^= ((object)carryDango_).GetHashCode();
		if (Direction != RacingBetsDangoMoveDirection.DangoForward)
		{
			num ^= Direction.GetHashCode();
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
		if (StartPoint != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StartPoint);
		}
		if (EndPoint != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(EndPoint);
		}
		carryDango_.WriteTo(ref output, _repeated_carryDango_codec);
		if (Direction != RacingBetsDangoMoveDirection.DangoForward)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Direction);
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
		if (StartPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartPoint);
		}
		if (EndPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndPoint);
		}
		num += carryDango_.CalculateSize(_repeated_carryDango_codec);
		if (Direction != RacingBetsDangoMoveDirection.DangoForward)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Direction);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsDangoActionMove other)
	{
		if (other != null)
		{
			if (other.DangoId != 0)
			{
				DangoId = other.DangoId;
			}
			if (other.StartPoint != 0)
			{
				StartPoint = other.StartPoint;
			}
			if (other.EndPoint != 0)
			{
				EndPoint = other.EndPoint;
			}
			carryDango_.Add((IEnumerable<int>)other.carryDango_);
			if (other.Direction != RacingBetsDangoMoveDirection.DangoForward)
			{
				Direction = other.Direction;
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
				StartPoint = input.ReadInt32();
				break;
			case 24u:
				EndPoint = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				carryDango_.AddEntriesFrom(ref input, _repeated_carryDango_codec);
				break;
			case 40u:
				Direction = (RacingBetsDangoMoveDirection)input.ReadEnum();
				break;
			}
		}
	}
}
