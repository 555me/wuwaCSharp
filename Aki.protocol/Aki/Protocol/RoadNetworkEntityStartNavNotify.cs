using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoadNetworkEntityStartNavNotify)]
public sealed class RoadNetworkEntityStartNavNotify : IMessage<RoadNetworkEntityStartNavNotify>, IMessage, IEquatable<RoadNetworkEntityStartNavNotify>, IDeepCloneable<RoadNetworkEntityStartNavNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 6;

	private long entityId_;

	public const int DestRoadIdFieldNumber = 9;

	private int destRoadId_;

	public const int DestIndexFieldNumber = 13;

	private int destIndex_;

	public const int StartRoadIdFieldNumber = 12;

	private int startRoadId_;

	public const int StartRoadIndexFieldNumber = 10;

	private int startRoadIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int DestRoadId
	{
		get
		{
			return destRoadId_;
		}
		set
		{
			destRoadId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DestIndex
	{
		get
		{
			return destIndex_;
		}
		set
		{
			destIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartRoadId
	{
		get
		{
			return startRoadId_;
		}
		set
		{
			startRoadId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartRoadIndex
	{
		get
		{
			return startRoadIndex_;
		}
		set
		{
			startRoadIndex_ = value;
		}
	}

	public static RoadNetworkEntityStartNavNotify Create()
	{
		return new RoadNetworkEntityStartNavNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkEntityStartNavNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkEntityStartNavNotify(RoadNetworkEntityStartNavNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		destRoadId_ = other.destRoadId_;
		destIndex_ = other.destIndex_;
		startRoadId_ = other.startRoadId_;
		startRoadIndex_ = other.startRoadIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkEntityStartNavNotify Clone()
	{
		return new RoadNetworkEntityStartNavNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoadNetworkEntityStartNavNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoadNetworkEntityStartNavNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (DestRoadId != other.DestRoadId)
		{
			return false;
		}
		if (DestIndex != other.DestIndex)
		{
			return false;
		}
		if (StartRoadId != other.StartRoadId)
		{
			return false;
		}
		if (StartRoadIndex != other.StartRoadIndex)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (DestRoadId != 0)
		{
			num ^= DestRoadId.GetHashCode();
		}
		if (DestIndex != 0)
		{
			num ^= DestIndex.GetHashCode();
		}
		if (StartRoadId != 0)
		{
			num ^= StartRoadId.GetHashCode();
		}
		if (StartRoadIndex != 0)
		{
			num ^= StartRoadIndex.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EntityId);
		}
		if (DestRoadId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(DestRoadId);
		}
		if (StartRoadIndex != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(StartRoadIndex);
		}
		if (StartRoadId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(StartRoadId);
		}
		if (DestIndex != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(DestIndex);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (DestRoadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DestRoadId);
		}
		if (DestIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DestIndex);
		}
		if (StartRoadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartRoadId);
		}
		if (StartRoadIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartRoadIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoadNetworkEntityStartNavNotify other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.DestRoadId != 0)
			{
				DestRoadId = other.DestRoadId;
			}
			if (other.DestIndex != 0)
			{
				DestIndex = other.DestIndex;
			}
			if (other.StartRoadId != 0)
			{
				StartRoadId = other.StartRoadId;
			}
			if (other.StartRoadIndex != 0)
			{
				StartRoadIndex = other.StartRoadIndex;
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
			case 48u:
				EntityId = input.ReadInt64();
				break;
			case 72u:
				DestRoadId = input.ReadInt32();
				break;
			case 80u:
				StartRoadIndex = input.ReadInt32();
				break;
			case 96u:
				StartRoadId = input.ReadInt32();
				break;
			case 104u:
				DestIndex = input.ReadInt32();
				break;
			}
		}
	}
}
