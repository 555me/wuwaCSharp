using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsInstanceDangoInfo : IMessage<RacingBetsInstanceDangoInfo>, IMessage, IEquatable<RacingBetsInstanceDangoInfo>, IDeepCloneable<RacingBetsInstanceDangoInfo>, IBufferMessage
{
	private static readonly MessageParser<RacingBetsInstanceDangoInfo> _parser = new MessageParser<RacingBetsInstanceDangoInfo>((Func<RacingBetsInstanceDangoInfo>)(() => new RacingBetsInstanceDangoInfo()));

	private UnknownFieldSet _unknownFields;

	public const int DangoIdFieldNumber = 1;

	private int dangoId_;

	public const int CurPointFieldNumber = 2;

	private int curPoint_;

	public const int DiceIdFieldNumber = 3;

	private int diceId_;

	public const int HighFieldNumber = 4;

	private int high_;

	public const int EntityIdFieldNumber = 5;

	private long entityId_;

	public const int BpIdFieldNumber = 6;

	private int bpId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsInstanceDangoInfo> Parser => _parser;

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
	public int CurPoint
	{
		get
		{
			return curPoint_;
		}
		set
		{
			curPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiceId
	{
		get
		{
			return diceId_;
		}
		set
		{
			diceId_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BpId
	{
		get
		{
			return bpId_;
		}
		set
		{
			bpId_ = value;
		}
	}

	public static RacingBetsInstanceDangoInfo Create()
	{
		return new RacingBetsInstanceDangoInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsInstanceDangoInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsInstanceDangoInfo(RacingBetsInstanceDangoInfo other)
		: this()
	{
		dangoId_ = other.dangoId_;
		curPoint_ = other.curPoint_;
		diceId_ = other.diceId_;
		high_ = other.high_;
		entityId_ = other.entityId_;
		bpId_ = other.bpId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsInstanceDangoInfo Clone()
	{
		return new RacingBetsInstanceDangoInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsInstanceDangoInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsInstanceDangoInfo other)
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
		if (CurPoint != other.CurPoint)
		{
			return false;
		}
		if (DiceId != other.DiceId)
		{
			return false;
		}
		if (High != other.High)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (BpId != other.BpId)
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
		if (CurPoint != 0)
		{
			num ^= CurPoint.GetHashCode();
		}
		if (DiceId != 0)
		{
			num ^= DiceId.GetHashCode();
		}
		if (High != 0)
		{
			num ^= High.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (BpId != 0)
		{
			num ^= BpId.GetHashCode();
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
		if (CurPoint != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurPoint);
		}
		if (DiceId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(DiceId);
		}
		if (High != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(High);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EntityId);
		}
		if (BpId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(BpId);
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
		if (CurPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurPoint);
		}
		if (DiceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiceId);
		}
		if (High != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(High);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (BpId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BpId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsInstanceDangoInfo other)
	{
		if (other != null)
		{
			if (other.DangoId != 0)
			{
				DangoId = other.DangoId;
			}
			if (other.CurPoint != 0)
			{
				CurPoint = other.CurPoint;
			}
			if (other.DiceId != 0)
			{
				DiceId = other.DiceId;
			}
			if (other.High != 0)
			{
				High = other.High;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.BpId != 0)
			{
				BpId = other.BpId;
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
				CurPoint = input.ReadInt32();
				break;
			case 24u:
				DiceId = input.ReadInt32();
				break;
			case 32u:
				High = input.ReadInt32();
				break;
			case 40u:
				EntityId = input.ReadInt64();
				break;
			case 48u:
				BpId = input.ReadInt32();
				break;
			}
		}
	}
}
