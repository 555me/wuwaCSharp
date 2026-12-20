using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SolarSchoolBatchSyncRequest)]
public sealed class SolarSchoolBatchSyncRequest : IMessage<SolarSchoolBatchSyncRequest>, IMessage, IEquatable<SolarSchoolBatchSyncRequest>, IDeepCloneable<SolarSchoolBatchSyncRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 7;

	private int activityId_;

	public const int SyncDataFieldNumber = 2;

	private static readonly FieldCodec<SolarSchoolBatchSyncData> _repeated_syncData_codec = FieldCodec.ForMessage<SolarSchoolBatchSyncData>(18u, SolarSchoolBatchSyncData.Parser);

	private readonly RepeatedField<SolarSchoolBatchSyncData> syncData_ = new RepeatedField<SolarSchoolBatchSyncData>();

	public const int TraceIdFieldNumber = 14;

	private int traceId_;

	public const int GameDayNowFieldNumber = 11;

	private int gameDayNow_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolBatchSyncData> SyncData => syncData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TraceId
	{
		get
		{
			return traceId_;
		}
		set
		{
			traceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GameDayNow
	{
		get
		{
			return gameDayNow_;
		}
		set
		{
			gameDayNow_ = value;
		}
	}

	public static SolarSchoolBatchSyncRequest Create()
	{
		return new SolarSchoolBatchSyncRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBatchSyncRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBatchSyncRequest(SolarSchoolBatchSyncRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		syncData_ = other.syncData_.Clone();
		traceId_ = other.traceId_;
		gameDayNow_ = other.gameDayNow_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolBatchSyncRequest Clone()
	{
		return new SolarSchoolBatchSyncRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolBatchSyncRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolBatchSyncRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!syncData_.Equals(other.syncData_))
		{
			return false;
		}
		if (TraceId != other.TraceId)
		{
			return false;
		}
		if (GameDayNow != other.GameDayNow)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ((object)syncData_).GetHashCode();
		if (TraceId != 0)
		{
			num ^= TraceId.GetHashCode();
		}
		if (GameDayNow != 0)
		{
			num ^= GameDayNow.GetHashCode();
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
		syncData_.WriteTo(ref output, _repeated_syncData_codec);
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ActivityId);
		}
		if (GameDayNow != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(GameDayNow);
		}
		if (TraceId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TraceId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += syncData_.CalculateSize(_repeated_syncData_codec);
		if (TraceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TraceId);
		}
		if (GameDayNow != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameDayNow);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolBatchSyncRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			syncData_.Add((IEnumerable<SolarSchoolBatchSyncData>)other.syncData_);
			if (other.TraceId != 0)
			{
				TraceId = other.TraceId;
			}
			if (other.GameDayNow != 0)
			{
				GameDayNow = other.GameDayNow;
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
			case 18u:
				syncData_.AddEntriesFrom(ref input, _repeated_syncData_codec);
				break;
			case 56u:
				ActivityId = input.ReadInt32();
				break;
			case 88u:
				GameDayNow = input.ReadInt32();
				break;
			case 112u:
				TraceId = input.ReadInt32();
				break;
			}
		}
	}
}
