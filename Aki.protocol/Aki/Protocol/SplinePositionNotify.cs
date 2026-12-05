using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SplinePositionNotify)]
public sealed class SplinePositionNotify : IMessage<SplinePositionNotify>, IMessage, IEquatable<SplinePositionNotify>, IDeepCloneable<SplinePositionNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TimeScheduleIdFieldNumber = 15;

	private int timeScheduleId_;

	public const int EntityIdFieldNumber = 3;

	private long entityId_;

	public const int SplineIdFieldNumber = 14;

	private int splineId_;

	public const int SplineIdxFieldNumber = 2;

	private int splineIdx_;

	public const int DirFieldNumber = 10;

	private bool dir_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TimeScheduleId
	{
		get
		{
			return timeScheduleId_;
		}
		set
		{
			timeScheduleId_ = value;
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
	public int SplineId
	{
		get
		{
			return splineId_;
		}
		set
		{
			splineId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SplineIdx
	{
		get
		{
			return splineIdx_;
		}
		set
		{
			splineIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Dir
	{
		get
		{
			return dir_;
		}
		set
		{
			dir_ = value;
		}
	}

	public static SplinePositionNotify Create()
	{
		return new SplinePositionNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplinePositionNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplinePositionNotify(SplinePositionNotify other)
		: this()
	{
		timeScheduleId_ = other.timeScheduleId_;
		entityId_ = other.entityId_;
		splineId_ = other.splineId_;
		splineIdx_ = other.splineIdx_;
		dir_ = other.dir_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplinePositionNotify Clone()
	{
		return new SplinePositionNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SplinePositionNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SplinePositionNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TimeScheduleId != other.TimeScheduleId)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (SplineId != other.SplineId)
		{
			return false;
		}
		if (SplineIdx != other.SplineIdx)
		{
			return false;
		}
		if (Dir != other.Dir)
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
		if (TimeScheduleId != 0)
		{
			num ^= TimeScheduleId.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (SplineId != 0)
		{
			num ^= SplineId.GetHashCode();
		}
		if (SplineIdx != 0)
		{
			num ^= SplineIdx.GetHashCode();
		}
		if (Dir)
		{
			num ^= Dir.GetHashCode();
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
		if (SplineIdx != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SplineIdx);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EntityId);
		}
		if (Dir)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(Dir);
		}
		if (SplineId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(SplineId);
		}
		if (TimeScheduleId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(TimeScheduleId);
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
		if (TimeScheduleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeScheduleId);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (SplineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineId);
		}
		if (SplineIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineIdx);
		}
		if (Dir)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SplinePositionNotify other)
	{
		if (other != null)
		{
			if (other.TimeScheduleId != 0)
			{
				TimeScheduleId = other.TimeScheduleId;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.SplineId != 0)
			{
				SplineId = other.SplineId;
			}
			if (other.SplineIdx != 0)
			{
				SplineIdx = other.SplineIdx;
			}
			if (other.Dir)
			{
				Dir = other.Dir;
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
				SplineIdx = input.ReadInt32();
				break;
			case 24u:
				EntityId = input.ReadInt64();
				break;
			case 80u:
				Dir = input.ReadBool();
				break;
			case 112u:
				SplineId = input.ReadInt32();
				break;
			case 120u:
				TimeScheduleId = input.ReadInt32();
				break;
			}
		}
	}
}
