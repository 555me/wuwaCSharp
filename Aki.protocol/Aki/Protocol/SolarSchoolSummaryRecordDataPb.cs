using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolSummaryRecordDataPb : IMessage<SolarSchoolSummaryRecordDataPb>, IMessage, IEquatable<SolarSchoolSummaryRecordDataPb>, IDeepCloneable<SolarSchoolSummaryRecordDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SpanIdFieldNumber = 1;

	private int spanId_;

	public const int MonthSummaryFieldNumber = 2;

	private SolarSchoolSummaryDataPb monthSummary_;

	public const int TotalSummaryFieldNumber = 3;

	private SolarSchoolSummaryDataPb totalSummary_;

	public const int MonthSettledFieldNumber = 4;

	private bool monthSettled_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpanId
	{
		get
		{
			return spanId_;
		}
		set
		{
			spanId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryDataPb MonthSummary
	{
		get
		{
			return monthSummary_;
		}
		set
		{
			monthSummary_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryDataPb TotalSummary
	{
		get
		{
			return totalSummary_;
		}
		set
		{
			totalSummary_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MonthSettled
	{
		get
		{
			return monthSettled_;
		}
		set
		{
			monthSettled_ = value;
		}
	}

	public static SolarSchoolSummaryRecordDataPb Create()
	{
		return new SolarSchoolSummaryRecordDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryRecordDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryRecordDataPb(SolarSchoolSummaryRecordDataPb other)
		: this()
	{
		spanId_ = other.spanId_;
		monthSummary_ = ((other.monthSummary_ != null) ? other.monthSummary_.Clone() : null);
		totalSummary_ = ((other.totalSummary_ != null) ? other.totalSummary_.Clone() : null);
		monthSettled_ = other.monthSettled_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSummaryRecordDataPb Clone()
	{
		return new SolarSchoolSummaryRecordDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolSummaryRecordDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolSummaryRecordDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SpanId != other.SpanId)
		{
			return false;
		}
		if (!object.Equals(MonthSummary, other.MonthSummary))
		{
			return false;
		}
		if (!object.Equals(TotalSummary, other.TotalSummary))
		{
			return false;
		}
		if (MonthSettled != other.MonthSettled)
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
		if (SpanId != 0)
		{
			num ^= SpanId.GetHashCode();
		}
		if (monthSummary_ != null)
		{
			num ^= MonthSummary.GetHashCode();
		}
		if (totalSummary_ != null)
		{
			num ^= TotalSummary.GetHashCode();
		}
		if (MonthSettled)
		{
			num ^= MonthSettled.GetHashCode();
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
		if (SpanId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SpanId);
		}
		if (monthSummary_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)MonthSummary);
		}
		if (totalSummary_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)TotalSummary);
		}
		if (MonthSettled)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(MonthSettled);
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
		if (SpanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpanId);
		}
		if (monthSummary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonthSummary);
		}
		if (totalSummary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TotalSummary);
		}
		if (MonthSettled)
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
	public void MergeFrom(SolarSchoolSummaryRecordDataPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SpanId != 0)
		{
			SpanId = other.SpanId;
		}
		if (other.monthSummary_ != null)
		{
			if (monthSummary_ == null)
			{
				MonthSummary = new SolarSchoolSummaryDataPb();
			}
			MonthSummary.MergeFrom(other.MonthSummary);
		}
		if (other.totalSummary_ != null)
		{
			if (totalSummary_ == null)
			{
				TotalSummary = new SolarSchoolSummaryDataPb();
			}
			TotalSummary.MergeFrom(other.TotalSummary);
		}
		if (other.MonthSettled)
		{
			MonthSettled = other.MonthSettled;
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
			case 8u:
				SpanId = input.ReadInt32();
				break;
			case 18u:
				if (monthSummary_ == null)
				{
					MonthSummary = new SolarSchoolSummaryDataPb();
				}
				input.ReadMessage((IMessage)(object)MonthSummary);
				break;
			case 26u:
				if (totalSummary_ == null)
				{
					TotalSummary = new SolarSchoolSummaryDataPb();
				}
				input.ReadMessage((IMessage)(object)TotalSummary);
				break;
			case 32u:
				MonthSettled = input.ReadBool();
				break;
			}
		}
	}
}
