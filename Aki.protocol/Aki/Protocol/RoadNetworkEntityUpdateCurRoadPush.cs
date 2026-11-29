using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoadNetworkEntityUpdateCurRoadPush)]
public sealed class RoadNetworkEntityUpdateCurRoadPush : IMessage<RoadNetworkEntityUpdateCurRoadPush>, IMessage, IEquatable<RoadNetworkEntityUpdateCurRoadPush>, IDeepCloneable<RoadNetworkEntityUpdateCurRoadPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 5;

	private long entityId_;

	public const int CurRoadIdFieldNumber = 11;

	private int curRoadId_;

	public const int CurRoadIndexFieldNumber = 8;

	private int curRoadIndex_;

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
	public int CurRoadId
	{
		get
		{
			return curRoadId_;
		}
		set
		{
			curRoadId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRoadIndex
	{
		get
		{
			return curRoadIndex_;
		}
		set
		{
			curRoadIndex_ = value;
		}
	}

	public static RoadNetworkEntityUpdateCurRoadPush Create()
	{
		return new RoadNetworkEntityUpdateCurRoadPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkEntityUpdateCurRoadPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkEntityUpdateCurRoadPush(RoadNetworkEntityUpdateCurRoadPush other)
		: this()
	{
		entityId_ = other.entityId_;
		curRoadId_ = other.curRoadId_;
		curRoadIndex_ = other.curRoadIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoadNetworkEntityUpdateCurRoadPush Clone()
	{
		return new RoadNetworkEntityUpdateCurRoadPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoadNetworkEntityUpdateCurRoadPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoadNetworkEntityUpdateCurRoadPush other)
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
		if (CurRoadId != other.CurRoadId)
		{
			return false;
		}
		if (CurRoadIndex != other.CurRoadIndex)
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
		if (CurRoadId != 0)
		{
			num ^= CurRoadId.GetHashCode();
		}
		if (CurRoadIndex != 0)
		{
			num ^= CurRoadIndex.GetHashCode();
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
			output.WriteRawTag((byte)40);
			output.WriteInt64(EntityId);
		}
		if (CurRoadIndex != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CurRoadIndex);
		}
		if (CurRoadId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(CurRoadId);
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
		if (CurRoadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRoadId);
		}
		if (CurRoadIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRoadIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoadNetworkEntityUpdateCurRoadPush other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.CurRoadId != 0)
			{
				CurRoadId = other.CurRoadId;
			}
			if (other.CurRoadIndex != 0)
			{
				CurRoadIndex = other.CurRoadIndex;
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
			case 40u:
				EntityId = input.ReadInt64();
				break;
			case 64u:
				CurRoadIndex = input.ReadInt32();
				break;
			case 88u:
				CurRoadId = input.ReadInt32();
				break;
			}
		}
	}
}
