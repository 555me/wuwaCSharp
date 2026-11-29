using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SplinePositionUpdateRequest)]
public sealed class SplinePositionUpdateRequest : IMessage<SplinePositionUpdateRequest>, IMessage, IEquatable<SplinePositionUpdateRequest>, IDeepCloneable<SplinePositionUpdateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 4;

	private int instId_;

	public const int SplineIdFieldNumber = 5;

	private int splineId_;

	public const int SplineIdxFieldNumber = 15;

	private int splineIdx_;

	public const int EntityIdFieldNumber = 11;

	private long entityId_;

	public const int DirFieldNumber = 3;

	private bool dir_;

	public const int SplineTypeFieldNumber = 9;

	private NpcTimeScheduleSplineType splineType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcTimeScheduleSplineType SplineType
	{
		get
		{
			return splineType_;
		}
		set
		{
			splineType_ = value;
		}
	}

	public static SplinePositionUpdateRequest Create()
	{
		return new SplinePositionUpdateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplinePositionUpdateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplinePositionUpdateRequest(SplinePositionUpdateRequest other)
		: this()
	{
		instId_ = other.instId_;
		splineId_ = other.splineId_;
		splineIdx_ = other.splineIdx_;
		entityId_ = other.entityId_;
		dir_ = other.dir_;
		splineType_ = other.splineType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplinePositionUpdateRequest Clone()
	{
		return new SplinePositionUpdateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SplinePositionUpdateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SplinePositionUpdateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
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
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (Dir != other.Dir)
		{
			return false;
		}
		if (SplineType != other.SplineType)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (SplineId != 0)
		{
			num ^= SplineId.GetHashCode();
		}
		if (SplineIdx != 0)
		{
			num ^= SplineIdx.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (Dir)
		{
			num ^= Dir.GetHashCode();
		}
		if (SplineType != NpcTimeScheduleSplineType.PathSpline)
		{
			num ^= SplineType.GetHashCode();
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
		if (Dir)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Dir);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(InstId);
		}
		if (SplineId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SplineId);
		}
		if (SplineType != NpcTimeScheduleSplineType.PathSpline)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)SplineType);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(EntityId);
		}
		if (SplineIdx != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(SplineIdx);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (SplineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineId);
		}
		if (SplineIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineIdx);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (Dir)
		{
			num += 2;
		}
		if (SplineType != NpcTimeScheduleSplineType.PathSpline)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SplineType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SplinePositionUpdateRequest other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.SplineId != 0)
			{
				SplineId = other.SplineId;
			}
			if (other.SplineIdx != 0)
			{
				SplineIdx = other.SplineIdx;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.Dir)
			{
				Dir = other.Dir;
			}
			if (other.SplineType != NpcTimeScheduleSplineType.PathSpline)
			{
				SplineType = other.SplineType;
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
			case 24u:
				Dir = input.ReadBool();
				break;
			case 32u:
				InstId = input.ReadInt32();
				break;
			case 40u:
				SplineId = input.ReadInt32();
				break;
			case 72u:
				SplineType = (NpcTimeScheduleSplineType)input.ReadEnum();
				break;
			case 88u:
				EntityId = input.ReadInt64();
				break;
			case 120u:
				SplineIdx = input.ReadInt32();
				break;
			}
		}
	}
}
