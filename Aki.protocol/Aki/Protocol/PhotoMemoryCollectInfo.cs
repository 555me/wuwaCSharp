using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhotoMemoryCollectInfo : IMessage<PhotoMemoryCollectInfo>, IMessage, IEquatable<PhotoMemoryCollectInfo>, IDeepCloneable<PhotoMemoryCollectInfo>, IBufferMessage
{
	private static readonly MessageParser<PhotoMemoryCollectInfo> _parser = new MessageParser<PhotoMemoryCollectInfo>((Func<PhotoMemoryCollectInfo>)(() => new PhotoMemoryCollectInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int FlagFieldNumber = 2;

	private int flag_;

	public const int CollectTimeFieldNumber = 3;

	private long collectTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhotoMemoryCollectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Flag
	{
		get
		{
			return flag_;
		}
		set
		{
			flag_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CollectTime
	{
		get
		{
			return collectTime_;
		}
		set
		{
			collectTime_ = value;
		}
	}

	public static PhotoMemoryCollectInfo Create()
	{
		return new PhotoMemoryCollectInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoMemoryCollectInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoMemoryCollectInfo(PhotoMemoryCollectInfo other)
		: this()
	{
		id_ = other.id_;
		flag_ = other.flag_;
		collectTime_ = other.collectTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhotoMemoryCollectInfo Clone()
	{
		return new PhotoMemoryCollectInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhotoMemoryCollectInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhotoMemoryCollectInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Flag != other.Flag)
		{
			return false;
		}
		if (CollectTime != other.CollectTime)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Flag != 0)
		{
			num ^= Flag.GetHashCode();
		}
		if (CollectTime != 0L)
		{
			num ^= CollectTime.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Flag != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Flag);
		}
		if (CollectTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(CollectTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Flag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Flag);
		}
		if (CollectTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CollectTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhotoMemoryCollectInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Flag != 0)
			{
				Flag = other.Flag;
			}
			if (other.CollectTime != 0L)
			{
				CollectTime = other.CollectTime;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				Flag = input.ReadInt32();
				break;
			case 24u:
				CollectTime = input.ReadInt64();
				break;
			}
		}
	}
}
