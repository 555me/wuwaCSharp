using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrOneRoad : IMessage<InfrOneRoad>, IMessage, IEquatable<InfrOneRoad>, IDeepCloneable<InfrOneRoad>, IBufferMessage
{
	private static readonly MessageParser<InfrOneRoad> _parser = new MessageParser<InfrOneRoad>((Func<InfrOneRoad>)(() => new InfrOneRoad()));

	private UnknownFieldSet _unknownFields;

	public const int RoadIdFieldNumber = 1;

	private int roadId_;

	public const int StatusFieldNumber = 2;

	private InfrStatusPb status_;

	public const int CompleteTimeFieldNumber = 3;

	private long completeTime_;

	public const int TotalGiftCountFieldNumber = 4;

	private long totalGiftCount_;

	public const int LastGiftTimeFieldNumber = 5;

	private long lastGiftTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InfrOneRoad> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoadId
	{
		get
		{
			return roadId_;
		}
		set
		{
			roadId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrStatusPb Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CompleteTime
	{
		get
		{
			return completeTime_;
		}
		set
		{
			completeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalGiftCount
	{
		get
		{
			return totalGiftCount_;
		}
		set
		{
			totalGiftCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastGiftTime
	{
		get
		{
			return lastGiftTime_;
		}
		set
		{
			lastGiftTime_ = value;
		}
	}

	public static InfrOneRoad Create()
	{
		return new InfrOneRoad();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrOneRoad()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrOneRoad(InfrOneRoad other)
		: this()
	{
		roadId_ = other.roadId_;
		status_ = other.status_;
		completeTime_ = other.completeTime_;
		totalGiftCount_ = other.totalGiftCount_;
		lastGiftTime_ = other.lastGiftTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrOneRoad Clone()
	{
		return new InfrOneRoad(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrOneRoad);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrOneRoad other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoadId != other.RoadId)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (CompleteTime != other.CompleteTime)
		{
			return false;
		}
		if (TotalGiftCount != other.TotalGiftCount)
		{
			return false;
		}
		if (LastGiftTime != other.LastGiftTime)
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
		if (RoadId != 0)
		{
			num ^= RoadId.GetHashCode();
		}
		if (Status != InfrStatusPb.InfrStatusLock)
		{
			num ^= Status.GetHashCode();
		}
		if (CompleteTime != 0L)
		{
			num ^= CompleteTime.GetHashCode();
		}
		if (TotalGiftCount != 0L)
		{
			num ^= TotalGiftCount.GetHashCode();
		}
		if (LastGiftTime != 0L)
		{
			num ^= LastGiftTime.GetHashCode();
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
		if (RoadId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoadId);
		}
		if (Status != InfrStatusPb.InfrStatusLock)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Status);
		}
		if (CompleteTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(CompleteTime);
		}
		if (TotalGiftCount != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(TotalGiftCount);
		}
		if (LastGiftTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(LastGiftTime);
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
		if (RoadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoadId);
		}
		if (Status != InfrStatusPb.InfrStatusLock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (CompleteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CompleteTime);
		}
		if (TotalGiftCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalGiftCount);
		}
		if (LastGiftTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastGiftTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrOneRoad other)
	{
		if (other != null)
		{
			if (other.RoadId != 0)
			{
				RoadId = other.RoadId;
			}
			if (other.Status != InfrStatusPb.InfrStatusLock)
			{
				Status = other.Status;
			}
			if (other.CompleteTime != 0L)
			{
				CompleteTime = other.CompleteTime;
			}
			if (other.TotalGiftCount != 0L)
			{
				TotalGiftCount = other.TotalGiftCount;
			}
			if (other.LastGiftTime != 0L)
			{
				LastGiftTime = other.LastGiftTime;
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
				RoadId = input.ReadInt32();
				break;
			case 16u:
				Status = (InfrStatusPb)input.ReadEnum();
				break;
			case 24u:
				CompleteTime = input.ReadInt64();
				break;
			case 32u:
				TotalGiftCount = input.ReadInt64();
				break;
			case 40u:
				LastGiftTime = input.ReadInt64();
				break;
			}
		}
	}
}
