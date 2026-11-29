using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneTimeInfo : IMessage<SceneTimeInfo>, IMessage, IEquatable<SceneTimeInfo>, IDeepCloneable<SceneTimeInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HourFieldNumber = 1;

	private int hour_;

	public const int MinuteFieldNumber = 2;

	private int minute_;

	public const int OwnerTimeClockTimeSpanFieldNumber = 3;

	private long ownerTimeClockTimeSpan_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Hour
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
	public int Minute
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OwnerTimeClockTimeSpan
	{
		get
		{
			return ownerTimeClockTimeSpan_;
		}
		set
		{
			ownerTimeClockTimeSpan_ = value;
		}
	}

	public static SceneTimeInfo Create()
	{
		return new SceneTimeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneTimeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneTimeInfo(SceneTimeInfo other)
		: this()
	{
		hour_ = other.hour_;
		minute_ = other.minute_;
		ownerTimeClockTimeSpan_ = other.ownerTimeClockTimeSpan_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneTimeInfo Clone()
	{
		return new SceneTimeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneTimeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneTimeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Hour != other.Hour)
		{
			return false;
		}
		if (Minute != other.Minute)
		{
			return false;
		}
		if (OwnerTimeClockTimeSpan != other.OwnerTimeClockTimeSpan)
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
		if (Hour != 0)
		{
			num ^= Hour.GetHashCode();
		}
		if (Minute != 0)
		{
			num ^= Minute.GetHashCode();
		}
		if (OwnerTimeClockTimeSpan != 0L)
		{
			num ^= OwnerTimeClockTimeSpan.GetHashCode();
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
		if (Hour != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Hour);
		}
		if (Minute != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Minute);
		}
		if (OwnerTimeClockTimeSpan != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(OwnerTimeClockTimeSpan);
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
		if (Hour != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hour);
		}
		if (Minute != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Minute);
		}
		if (OwnerTimeClockTimeSpan != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OwnerTimeClockTimeSpan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneTimeInfo other)
	{
		if (other != null)
		{
			if (other.Hour != 0)
			{
				Hour = other.Hour;
			}
			if (other.Minute != 0)
			{
				Minute = other.Minute;
			}
			if (other.OwnerTimeClockTimeSpan != 0L)
			{
				OwnerTimeClockTimeSpan = other.OwnerTimeClockTimeSpan;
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
				Hour = input.ReadInt32();
				break;
			case 16u:
				Minute = input.ReadInt32();
				break;
			case 24u:
				OwnerTimeClockTimeSpan = input.ReadInt64();
				break;
			}
		}
	}
}
