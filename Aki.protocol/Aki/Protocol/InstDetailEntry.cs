using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InstDetailEntry : IMessage<InstDetailEntry>, IMessage, IEquatable<InstDetailEntry>, IDeepCloneable<InstDetailEntry>, IBufferMessage
{
	private static readonly MessageParser<InstDetailEntry> _parser = new MessageParser<InstDetailEntry>((Func<InstDetailEntry>)(() => new InstDetailEntry()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int ResetTimeFieldNumber = 2;

	private long resetTime_;

	public const int CountFieldNumber = 3;

	private int count_;

	public const int ArchiveTypeFieldNumber = 4;

	private ArchiveType archiveType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InstDetailEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ResetTime
	{
		get
		{
			return resetTime_;
		}
		set
		{
			resetTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ArchiveType ArchiveType
	{
		get
		{
			return archiveType_;
		}
		set
		{
			archiveType_ = value;
		}
	}

	public static InstDetailEntry Create()
	{
		return new InstDetailEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstDetailEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstDetailEntry(InstDetailEntry other)
		: this()
	{
		instId_ = other.instId_;
		resetTime_ = other.resetTime_;
		count_ = other.count_;
		archiveType_ = other.archiveType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstDetailEntry Clone()
	{
		return new InstDetailEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InstDetailEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InstDetailEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (ResetTime != other.ResetTime)
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (ArchiveType != other.ArchiveType)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (ResetTime != 0L)
		{
			num ^= ResetTime.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (ArchiveType != ArchiveType.NoneArchive)
		{
			num ^= ArchiveType.GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		if (ResetTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(ResetTime);
		}
		if (Count != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Count);
		}
		if (ArchiveType != ArchiveType.NoneArchive)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ArchiveType);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (ResetTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ResetTime);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (ArchiveType != ArchiveType.NoneArchive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ArchiveType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InstDetailEntry other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.ResetTime != 0L)
			{
				ResetTime = other.ResetTime;
			}
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.ArchiveType != ArchiveType.NoneArchive)
			{
				ArchiveType = other.ArchiveType;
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
				InstId = input.ReadInt32();
				break;
			case 16u:
				ResetTime = input.ReadInt64();
				break;
			case 24u:
				Count = input.ReadInt32();
				break;
			case 32u:
				ArchiveType = (ArchiveType)input.ReadEnum();
				break;
			}
		}
	}
}
