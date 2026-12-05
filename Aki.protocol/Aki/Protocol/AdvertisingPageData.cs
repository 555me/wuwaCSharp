using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AdvertisingPageData : IMessage<AdvertisingPageData>, IMessage, IEquatable<AdvertisingPageData>, IDeepCloneable<AdvertisingPageData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ShowFieldNumber = 1;

	private bool show_;

	public const int PointTimeFieldNumber = 2;

	private long pointTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Show
	{
		get
		{
			return show_;
		}
		set
		{
			show_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PointTime
	{
		get
		{
			return pointTime_;
		}
		set
		{
			pointTime_ = value;
		}
	}

	public static AdvertisingPageData Create()
	{
		return new AdvertisingPageData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdvertisingPageData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdvertisingPageData(AdvertisingPageData other)
		: this()
	{
		show_ = other.show_;
		pointTime_ = other.pointTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdvertisingPageData Clone()
	{
		return new AdvertisingPageData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AdvertisingPageData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AdvertisingPageData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Show != other.Show)
		{
			return false;
		}
		if (PointTime != other.PointTime)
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
		if (Show)
		{
			num ^= Show.GetHashCode();
		}
		if (PointTime != 0L)
		{
			num ^= PointTime.GetHashCode();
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
		if (Show)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(Show);
		}
		if (PointTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(PointTime);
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
		if (Show)
		{
			num += 2;
		}
		if (PointTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PointTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AdvertisingPageData other)
	{
		if (other != null)
		{
			if (other.Show)
			{
				Show = other.Show;
			}
			if (other.PointTime != 0L)
			{
				PointTime = other.PointTime;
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
				Show = input.ReadBool();
				break;
			case 16u:
				PointTime = input.ReadInt64();
				break;
			}
		}
	}
}
