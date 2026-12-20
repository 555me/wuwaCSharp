using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TimelineTraceStartResponse)]
public sealed class TimelineTraceStartResponse : IMessage<TimelineTraceStartResponse>, IMessage, IEquatable<TimelineTraceStartResponse>, IDeepCloneable<TimelineTraceStartResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 14;

	private ErrorCode code_;

	public const int IndexFieldNumber = 7;

	private int index_;

	public const int ControlPointFieldNumber = 13;

	private int controlPoint_;

	public const int EntityIdsFieldNumber = 12;

	private static readonly FieldCodec<long> _repeated_entityIds_codec = FieldCodec.ForInt64(98u);

	private readonly RepeatedField<long> entityIds_ = new RepeatedField<long>();

	public const int PointDatasFieldNumber = 6;

	private static readonly FieldCodec<ControlPointData> _repeated_pointDatas_codec = FieldCodec.ForMessage<ControlPointData>(50u, ControlPointData.Parser);

	private readonly RepeatedField<ControlPointData> pointDatas_ = new RepeatedField<ControlPointData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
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
	public RepeatedField<long> EntityIds => entityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ControlPointData> PointDatas => pointDatas_;

	public static TimelineTraceStartResponse Create()
	{
		return new TimelineTraceStartResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimelineTraceStartResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimelineTraceStartResponse(TimelineTraceStartResponse other)
		: this()
	{
		code_ = other.code_;
		index_ = other.index_;
		controlPoint_ = other.controlPoint_;
		entityIds_ = other.entityIds_.Clone();
		pointDatas_ = other.pointDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimelineTraceStartResponse Clone()
	{
		return new TimelineTraceStartResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimelineTraceStartResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimelineTraceStartResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (ControlPoint != other.ControlPoint)
		{
			return false;
		}
		if (!entityIds_.Equals(other.entityIds_))
		{
			return false;
		}
		if (!pointDatas_.Equals(other.pointDatas_))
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (ControlPoint != 0)
		{
			num ^= ControlPoint.GetHashCode();
		}
		num ^= ((object)entityIds_).GetHashCode();
		num ^= ((object)pointDatas_).GetHashCode();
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
		pointDatas_.WriteTo(ref output, _repeated_pointDatas_codec);
		if (Index != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Index);
		}
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
		if (ControlPoint != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ControlPoint);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)Code);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (ControlPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControlPoint);
		}
		num += entityIds_.CalculateSize(_repeated_entityIds_codec);
		num += pointDatas_.CalculateSize(_repeated_pointDatas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimelineTraceStartResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.ControlPoint != 0)
			{
				ControlPoint = other.ControlPoint;
			}
			entityIds_.Add((IEnumerable<long>)other.entityIds_);
			pointDatas_.Add((IEnumerable<ControlPointData>)other.pointDatas_);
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
			case 50u:
				pointDatas_.AddEntriesFrom(ref input, _repeated_pointDatas_codec);
				break;
			case 56u:
				Index = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			case 104u:
				ControlPoint = input.ReadInt32();
				break;
			case 112u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
