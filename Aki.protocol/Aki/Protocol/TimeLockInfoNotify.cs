using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TimeLockInfoNotify)]
public sealed class TimeLockInfoNotify : IMessage<TimeLockInfoNotify>, IMessage, IEquatable<TimeLockInfoNotify>, IDeepCloneable<TimeLockInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsLockFieldNumber = 1;

	private bool isLock_;

	public const int HourFieldNumber = 14;

	private long hour_;

	public const int MinuteFieldNumber = 9;

	private long minute_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLock
	{
		get
		{
			return isLock_;
		}
		set
		{
			isLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Hour
	{
		get
		{
			return hour_;
		}
		set
		{
			hour_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Minute
	{
		get
		{
			return minute_;
		}
		set
		{
			minute_ = value;
		}
	}

	public static TimeLockInfoNotify Create()
	{
		return new TimeLockInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeLockInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeLockInfoNotify(TimeLockInfoNotify other)
		: this()
	{
		isLock_ = other.isLock_;
		hour_ = other.hour_;
		minute_ = other.minute_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeLockInfoNotify Clone()
	{
		return new TimeLockInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimeLockInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimeLockInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsLock != other.IsLock)
		{
			return false;
		}
		if (Hour != other.Hour)
		{
			return false;
		}
		if (Minute != other.Minute)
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
		if (IsLock)
		{
			num ^= IsLock.GetHashCode();
		}
		if (Hour != 0L)
		{
			num ^= Hour.GetHashCode();
		}
		if (Minute != 0L)
		{
			num ^= Minute.GetHashCode();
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
		if (IsLock)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsLock);
		}
		if (Minute != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(Minute);
		}
		if (Hour != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(Hour);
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
		if (IsLock)
		{
			num += 2;
		}
		if (Hour != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Hour);
		}
		if (Minute != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Minute);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimeLockInfoNotify other)
	{
		if (other != null)
		{
			if (other.IsLock)
			{
				IsLock = other.IsLock;
			}
			if (other.Hour != 0L)
			{
				Hour = other.Hour;
			}
			if (other.Minute != 0L)
			{
				Minute = other.Minute;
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
			case 8u:
				IsLock = input.ReadBool();
				break;
			case 72u:
				Minute = input.ReadInt64();
				break;
			case 112u:
				Hour = input.ReadInt64();
				break;
			}
		}
	}
}
