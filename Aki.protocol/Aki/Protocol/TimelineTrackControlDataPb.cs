using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TimelineTrackControlDataPb : IMessage<TimelineTrackControlDataPb>, IMessage, IEquatable<TimelineTrackControlDataPb>, IDeepCloneable<TimelineTrackControlDataPb>, IBufferMessage
{
	private static readonly MessageParser<TimelineTrackControlDataPb> _parser = new MessageParser<TimelineTrackControlDataPb>((Func<TimelineTrackControlDataPb>)(() => new TimelineTrackControlDataPb()));

	private UnknownFieldSet _unknownFields;

	public const int ControlPointFieldNumber = 1;

	private int controlPoint_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TimelineTrackControlDataPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static TimelineTrackControlDataPb Create()
	{
		return new TimelineTrackControlDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimelineTrackControlDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimelineTrackControlDataPb(TimelineTrackControlDataPb other)
		: this()
	{
		controlPoint_ = other.controlPoint_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimelineTrackControlDataPb Clone()
	{
		return new TimelineTrackControlDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimelineTrackControlDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimelineTrackControlDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ControlPoint != other.ControlPoint)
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
		if (ControlPoint != 0)
		{
			num ^= ControlPoint.GetHashCode();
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
		if (ControlPoint != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ControlPoint);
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
		if (ControlPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControlPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimelineTrackControlDataPb other)
	{
		if (other != null)
		{
			if (other.ControlPoint != 0)
			{
				ControlPoint = other.ControlPoint;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ControlPoint = input.ReadInt32();
			}
		}
	}
}
