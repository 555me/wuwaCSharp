using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryMascotInfo : IMessage<HonamiStoryMascotInfo>, IMessage, IEquatable<HonamiStoryMascotInfo>, IDeepCloneable<HonamiStoryMascotInfo>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryMascotInfo> _parser = new MessageParser<HonamiStoryMascotInfo>((Func<HonamiStoryMascotInfo>)(() => new HonamiStoryMascotInfo()));

	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryMascotIdFieldNumber = 1;

	private int honamiStoryMascotId_;

	public const int StatusFieldNumber = 2;

	private int status_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryMascotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HonamiStoryMascotId
	{
		get
		{
			return honamiStoryMascotId_;
		}
		set
		{
			honamiStoryMascotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	public static HonamiStoryMascotInfo Create()
	{
		return new HonamiStoryMascotInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryMascotInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryMascotInfo(HonamiStoryMascotInfo other)
		: this()
	{
		honamiStoryMascotId_ = other.honamiStoryMascotId_;
		status_ = other.status_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryMascotInfo Clone()
	{
		return new HonamiStoryMascotInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryMascotInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryMascotInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HonamiStoryMascotId != other.HonamiStoryMascotId)
		{
			return false;
		}
		if (Status != other.Status)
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
		if (HonamiStoryMascotId != 0)
		{
			num ^= HonamiStoryMascotId.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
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
		if (HonamiStoryMascotId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HonamiStoryMascotId);
		}
		if (Status != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Status);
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
		if (HonamiStoryMascotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HonamiStoryMascotId);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryMascotInfo other)
	{
		if (other != null)
		{
			if (other.HonamiStoryMascotId != 0)
			{
				HonamiStoryMascotId = other.HonamiStoryMascotId;
			}
			if (other.Status != 0)
			{
				Status = other.Status;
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
				HonamiStoryMascotId = input.ReadInt32();
				break;
			case 16u:
				Status = input.ReadInt32();
				break;
			}
		}
	}
}
