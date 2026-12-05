using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorParkourResultNotify)]
public sealed class MotorParkourResultNotify : IMessage<MotorParkourResultNotify>, IMessage, IEquatable<MotorParkourResultNotify>, IDeepCloneable<MotorParkourResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorParkourIdFieldNumber = 9;

	private int motorParkourId_;

	public const int IsSuccessFieldNumber = 11;

	private bool isSuccess_;

	public const int TimeRecordFieldNumber = 4;

	private int timeRecord_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MotorParkourId
	{
		get
		{
			return motorParkourId_;
		}
		set
		{
			motorParkourId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSuccess
	{
		get
		{
			return isSuccess_;
		}
		set
		{
			isSuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TimeRecord
	{
		get
		{
			return timeRecord_;
		}
		set
		{
			timeRecord_ = value;
		}
	}

	public static MotorParkourResultNotify Create()
	{
		return new MotorParkourResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourResultNotify(MotorParkourResultNotify other)
		: this()
	{
		motorParkourId_ = other.motorParkourId_;
		isSuccess_ = other.isSuccess_;
		timeRecord_ = other.timeRecord_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorParkourResultNotify Clone()
	{
		return new MotorParkourResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorParkourResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorParkourResultNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MotorParkourId != other.MotorParkourId)
		{
			return false;
		}
		if (IsSuccess != other.IsSuccess)
		{
			return false;
		}
		if (TimeRecord != other.TimeRecord)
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
		if (MotorParkourId != 0)
		{
			num ^= MotorParkourId.GetHashCode();
		}
		if (IsSuccess)
		{
			num ^= IsSuccess.GetHashCode();
		}
		if (TimeRecord != 0)
		{
			num ^= TimeRecord.GetHashCode();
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
		if (TimeRecord != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TimeRecord);
		}
		if (MotorParkourId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(MotorParkourId);
		}
		if (IsSuccess)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsSuccess);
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
		if (MotorParkourId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MotorParkourId);
		}
		if (IsSuccess)
		{
			num += 2;
		}
		if (TimeRecord != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeRecord);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorParkourResultNotify other)
	{
		if (other != null)
		{
			if (other.MotorParkourId != 0)
			{
				MotorParkourId = other.MotorParkourId;
			}
			if (other.IsSuccess)
			{
				IsSuccess = other.IsSuccess;
			}
			if (other.TimeRecord != 0)
			{
				TimeRecord = other.TimeRecord;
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
			case 32u:
				TimeRecord = input.ReadInt32();
				break;
			case 72u:
				MotorParkourId = input.ReadInt32();
				break;
			case 88u:
				IsSuccess = input.ReadBool();
				break;
			}
		}
	}
}
