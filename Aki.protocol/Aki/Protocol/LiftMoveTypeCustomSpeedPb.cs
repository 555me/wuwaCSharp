using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LiftMoveTypeCustomSpeedPb : IMessage<LiftMoveTypeCustomSpeedPb>, IMessage, IEquatable<LiftMoveTypeCustomSpeedPb>, IDeepCloneable<LiftMoveTypeCustomSpeedPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TotalTimeFieldNumber = 1;

	private float totalTime_;

	public const int TimePathCurveFieldNumber = 2;

	private string timePathCurve_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TotalTime
	{
		get
		{
			return totalTime_;
		}
		set
		{
			totalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TimePathCurve
	{
		get
		{
			return timePathCurve_;
		}
		set
		{
			timePathCurve_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static LiftMoveTypeCustomSpeedPb Create()
	{
		return new LiftMoveTypeCustomSpeedPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeCustomSpeedPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeCustomSpeedPb(LiftMoveTypeCustomSpeedPb other)
		: this()
	{
		totalTime_ = other.totalTime_;
		timePathCurve_ = other.timePathCurve_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LiftMoveTypeCustomSpeedPb Clone()
	{
		return new LiftMoveTypeCustomSpeedPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LiftMoveTypeCustomSpeedPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LiftMoveTypeCustomSpeedPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TotalTime, other.TotalTime))
		{
			return false;
		}
		if (TimePathCurve != other.TimePathCurve)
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
		if (TotalTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TotalTime);
		}
		if (TimePathCurve.Length != 0)
		{
			num ^= TimePathCurve.GetHashCode();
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
		if (TotalTime != 0f)
		{
			output.WriteRawTag((byte)13);
			output.WriteFloat(TotalTime);
		}
		if (TimePathCurve.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(TimePathCurve);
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
		if (TotalTime != 0f)
		{
			num += 5;
		}
		if (TimePathCurve.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TimePathCurve);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LiftMoveTypeCustomSpeedPb other)
	{
		if (other != null)
		{
			if (other.TotalTime != 0f)
			{
				TotalTime = other.TotalTime;
			}
			if (other.TimePathCurve.Length != 0)
			{
				TimePathCurve = other.TimePathCurve;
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
			case 13u:
				TotalTime = input.ReadFloat();
				break;
			case 18u:
				TimePathCurve = input.ReadString();
				break;
			}
		}
	}
}
