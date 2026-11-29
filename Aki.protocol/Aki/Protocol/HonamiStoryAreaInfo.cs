using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryAreaInfo : IMessage<HonamiStoryAreaInfo>, IMessage, IEquatable<HonamiStoryAreaInfo>, IDeepCloneable<HonamiStoryAreaInfo>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryAreaInfo> _parser = new MessageParser<HonamiStoryAreaInfo>((Func<HonamiStoryAreaInfo>)(() => new HonamiStoryAreaInfo()));

	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryAreaIdFieldNumber = 1;

	private int honamiStoryAreaId_;

	public const int StatusFieldNumber = 2;

	private int status_;

	public const int SecreteStatusFieldNumber = 3;

	private int secreteStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryAreaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HonamiStoryAreaId
	{
		get
		{
			return honamiStoryAreaId_;
		}
		set
		{
			honamiStoryAreaId_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SecreteStatus
	{
		get
		{
			return secreteStatus_;
		}
		set
		{
			secreteStatus_ = value;
		}
	}

	public static HonamiStoryAreaInfo Create()
	{
		return new HonamiStoryAreaInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaInfo(HonamiStoryAreaInfo other)
		: this()
	{
		honamiStoryAreaId_ = other.honamiStoryAreaId_;
		status_ = other.status_;
		secreteStatus_ = other.secreteStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryAreaInfo Clone()
	{
		return new HonamiStoryAreaInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryAreaInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryAreaInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HonamiStoryAreaId != other.HonamiStoryAreaId)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (SecreteStatus != other.SecreteStatus)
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
		if (HonamiStoryAreaId != 0)
		{
			num ^= HonamiStoryAreaId.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (SecreteStatus != 0)
		{
			num ^= SecreteStatus.GetHashCode();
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
		if (HonamiStoryAreaId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HonamiStoryAreaId);
		}
		if (Status != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Status);
		}
		if (SecreteStatus != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SecreteStatus);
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
		if (HonamiStoryAreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HonamiStoryAreaId);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (SecreteStatus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecreteStatus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryAreaInfo other)
	{
		if (other != null)
		{
			if (other.HonamiStoryAreaId != 0)
			{
				HonamiStoryAreaId = other.HonamiStoryAreaId;
			}
			if (other.Status != 0)
			{
				Status = other.Status;
			}
			if (other.SecreteStatus != 0)
			{
				SecreteStatus = other.SecreteStatus;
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
				HonamiStoryAreaId = input.ReadInt32();
				break;
			case 16u:
				Status = input.ReadInt32();
				break;
			case 24u:
				SecreteStatus = input.ReadInt32();
				break;
			}
		}
	}
}
