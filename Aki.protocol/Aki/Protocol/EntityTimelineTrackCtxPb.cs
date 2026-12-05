using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityTimelineTrackCtxPb : IMessage<EntityTimelineTrackCtxPb>, IMessage, IEquatable<EntityTimelineTrackCtxPb>, IDeepCloneable<EntityTimelineTrackCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityCtxFieldNumber = 1;

	private EntityCtxPb entityCtx_;

	public const int GroupIndexFieldNumber = 2;

	private int groupIndex_;

	public const int ControlPointFieldNumber = 3;

	private int controlPoint_;

	public const int EventTypeFieldNumber = 4;

	private EntityTimelineEventType eventType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityCtxPb EntityCtx
	{
		get
		{
			return entityCtx_;
		}
		set
		{
			entityCtx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GroupIndex
	{
		get
		{
			return groupIndex_;
		}
		set
		{
			groupIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ControlPoint
	{
		get
		{
			return controlPoint_;
		}
		set
		{
			controlPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityTimelineEventType EventType
	{
		get
		{
			return eventType_;
		}
		set
		{
			eventType_ = value;
		}
	}

	public static EntityTimelineTrackCtxPb Create()
	{
		return new EntityTimelineTrackCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityTimelineTrackCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityTimelineTrackCtxPb(EntityTimelineTrackCtxPb other)
		: this()
	{
		entityCtx_ = ((other.entityCtx_ != null) ? other.entityCtx_.Clone() : null);
		groupIndex_ = other.groupIndex_;
		controlPoint_ = other.controlPoint_;
		eventType_ = other.eventType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityTimelineTrackCtxPb Clone()
	{
		return new EntityTimelineTrackCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityTimelineTrackCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityTimelineTrackCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(EntityCtx, other.EntityCtx))
		{
			return false;
		}
		if (GroupIndex != other.GroupIndex)
		{
			return false;
		}
		if (ControlPoint != other.ControlPoint)
		{
			return false;
		}
		if (EventType != other.EventType)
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
		if (entityCtx_ != null)
		{
			num ^= EntityCtx.GetHashCode();
		}
		if (GroupIndex != 0)
		{
			num ^= GroupIndex.GetHashCode();
		}
		if (ControlPoint != 0)
		{
			num ^= ControlPoint.GetHashCode();
		}
		if (EventType != EntityTimelineEventType.LeftIn)
		{
			num ^= EventType.GetHashCode();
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
		if (entityCtx_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)EntityCtx);
		}
		if (GroupIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(GroupIndex);
		}
		if (ControlPoint != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ControlPoint);
		}
		if (EventType != EntityTimelineEventType.LeftIn)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)EventType);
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
		if (entityCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityCtx);
		}
		if (GroupIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupIndex);
		}
		if (ControlPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControlPoint);
		}
		if (EventType != EntityTimelineEventType.LeftIn)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityTimelineTrackCtxPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.entityCtx_ != null)
		{
			if (entityCtx_ == null)
			{
				EntityCtx = new EntityCtxPb();
			}
			EntityCtx.MergeFrom(other.EntityCtx);
		}
		if (other.GroupIndex != 0)
		{
			GroupIndex = other.GroupIndex;
		}
		if (other.ControlPoint != 0)
		{
			ControlPoint = other.ControlPoint;
		}
		if (other.EventType != EntityTimelineEventType.LeftIn)
		{
			EventType = other.EventType;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
				if (entityCtx_ == null)
				{
					EntityCtx = new EntityCtxPb();
				}
				input.ReadMessage((IMessage)(object)EntityCtx);
				break;
			case 16u:
				GroupIndex = input.ReadInt32();
				break;
			case 24u:
				ControlPoint = input.ReadInt32();
				break;
			case 32u:
				EventType = (EntityTimelineEventType)input.ReadEnum();
				break;
			}
		}
	}
}
