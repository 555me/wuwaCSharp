using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneForgeInfo : IMessage<OneForgeInfo>, IMessage, IEquatable<OneForgeInfo>, IDeepCloneable<OneForgeInfo>, IBufferMessage
{
	private static readonly MessageParser<OneForgeInfo> _parser = new MessageParser<OneForgeInfo>((Func<OneForgeInfo>)(() => new OneForgeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int LastRoleIdFieldNumber = 3;

	private int lastRoleId_;

	public const int LimitCountFieldNumber = 4;

	private int limitCount_;

	public const int LimitForgeCountFieldNumber = 5;

	private int limitForgeCount_;

	public const int LimitBeginTimeFieldNumber = 6;

	private long limitBeginTime_;

	public const int LimitEndTimeFieldNumber = 7;

	private long limitEndTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneForgeInfo> Parser => _parser;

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
	public int LastRoleId
	{
		get
		{
			return lastRoleId_;
		}
		set
		{
			lastRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LimitCount
	{
		get
		{
			return limitCount_;
		}
		set
		{
			limitCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LimitForgeCount
	{
		get
		{
			return limitForgeCount_;
		}
		set
		{
			limitForgeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitBeginTime
	{
		get
		{
			return limitBeginTime_;
		}
		set
		{
			limitBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitEndTime
	{
		get
		{
			return limitEndTime_;
		}
		set
		{
			limitEndTime_ = value;
		}
	}

	public static OneForgeInfo Create()
	{
		return new OneForgeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneForgeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneForgeInfo(OneForgeInfo other)
		: this()
	{
		id_ = other.id_;
		lastRoleId_ = other.lastRoleId_;
		limitCount_ = other.limitCount_;
		limitForgeCount_ = other.limitForgeCount_;
		limitBeginTime_ = other.limitBeginTime_;
		limitEndTime_ = other.limitEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneForgeInfo Clone()
	{
		return new OneForgeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneForgeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneForgeInfo other)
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
		if (LastRoleId != other.LastRoleId)
		{
			return false;
		}
		if (LimitCount != other.LimitCount)
		{
			return false;
		}
		if (LimitForgeCount != other.LimitForgeCount)
		{
			return false;
		}
		if (LimitBeginTime != other.LimitBeginTime)
		{
			return false;
		}
		if (LimitEndTime != other.LimitEndTime)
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
		if (LastRoleId != 0)
		{
			num ^= LastRoleId.GetHashCode();
		}
		if (LimitCount != 0)
		{
			num ^= LimitCount.GetHashCode();
		}
		if (LimitForgeCount != 0)
		{
			num ^= LimitForgeCount.GetHashCode();
		}
		if (LimitBeginTime != 0L)
		{
			num ^= LimitBeginTime.GetHashCode();
		}
		if (LimitEndTime != 0L)
		{
			num ^= LimitEndTime.GetHashCode();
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
		if (LastRoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(LastRoleId);
		}
		if (LimitCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(LimitCount);
		}
		if (LimitForgeCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LimitForgeCount);
		}
		if (LimitBeginTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(LimitEndTime);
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
		if (LastRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastRoleId);
		}
		if (LimitCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitCount);
		}
		if (LimitForgeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitForgeCount);
		}
		if (LimitBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneForgeInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.LastRoleId != 0)
			{
				LastRoleId = other.LastRoleId;
			}
			if (other.LimitCount != 0)
			{
				LimitCount = other.LimitCount;
			}
			if (other.LimitForgeCount != 0)
			{
				LimitForgeCount = other.LimitForgeCount;
			}
			if (other.LimitBeginTime != 0L)
			{
				LimitBeginTime = other.LimitBeginTime;
			}
			if (other.LimitEndTime != 0L)
			{
				LimitEndTime = other.LimitEndTime;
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
			case 24u:
				LastRoleId = input.ReadInt32();
				break;
			case 32u:
				LimitCount = input.ReadInt32();
				break;
			case 40u:
				LimitForgeCount = input.ReadInt32();
				break;
			case 48u:
				LimitBeginTime = input.ReadInt64();
				break;
			case 56u:
				LimitEndTime = input.ReadInt64();
				break;
			}
		}
	}
}
