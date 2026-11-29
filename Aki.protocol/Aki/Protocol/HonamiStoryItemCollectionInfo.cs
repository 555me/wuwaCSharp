using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryItemCollectionInfo : IMessage<HonamiStoryItemCollectionInfo>, IMessage, IEquatable<HonamiStoryItemCollectionInfo>, IDeepCloneable<HonamiStoryItemCollectionInfo>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryItemCollectionInfo> _parser = new MessageParser<HonamiStoryItemCollectionInfo>((Func<HonamiStoryItemCollectionInfo>)(() => new HonamiStoryItemCollectionInfo()));

	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryItemIdFieldNumber = 1;

	private int honamiStoryItemId_;

	public const int StatusFieldNumber = 2;

	private int status_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryItemCollectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HonamiStoryItemId
	{
		get
		{
			return honamiStoryItemId_;
		}
		set
		{
			honamiStoryItemId_ = value;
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

	public static HonamiStoryItemCollectionInfo Create()
	{
		return new HonamiStoryItemCollectionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemCollectionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemCollectionInfo(HonamiStoryItemCollectionInfo other)
		: this()
	{
		honamiStoryItemId_ = other.honamiStoryItemId_;
		status_ = other.status_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemCollectionInfo Clone()
	{
		return new HonamiStoryItemCollectionInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryItemCollectionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryItemCollectionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HonamiStoryItemId != other.HonamiStoryItemId)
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
		if (HonamiStoryItemId != 0)
		{
			num ^= HonamiStoryItemId.GetHashCode();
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
		if (HonamiStoryItemId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HonamiStoryItemId);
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
		if (HonamiStoryItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HonamiStoryItemId);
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
	public void MergeFrom(HonamiStoryItemCollectionInfo other)
	{
		if (other != null)
		{
			if (other.HonamiStoryItemId != 0)
			{
				HonamiStoryItemId = other.HonamiStoryItemId;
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
				HonamiStoryItemId = input.ReadInt32();
				break;
			case 16u:
				Status = input.ReadInt32();
				break;
			}
		}
	}
}
