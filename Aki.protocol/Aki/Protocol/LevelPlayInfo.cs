using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LevelPlayInfo : IMessage<LevelPlayInfo>, IMessage, IEquatable<LevelPlayInfo>, IDeepCloneable<LevelPlayInfo>, IBufferMessage
{
	private static readonly MessageParser<LevelPlayInfo> _parser = new MessageParser<LevelPlayInfo>((Func<LevelPlayInfo>)(() => new LevelPlayInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int IsFirstFieldNumber = 2;

	private bool isFirst_;

	public const int StateFieldNumber = 3;

	private int state_;

	public const int UpdateTimeFieldNumber = 4;

	private long updateTime_;

	public const int GetRewardCountFieldNumber = 5;

	private int getRewardCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LevelPlayInfo> Parser => _parser;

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
	public bool IsFirst
	{
		get
		{
			return isFirst_;
		}
		set
		{
			isFirst_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UpdateTime
	{
		get
		{
			return updateTime_;
		}
		set
		{
			updateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GetRewardCount
	{
		get
		{
			return getRewardCount_;
		}
		set
		{
			getRewardCount_ = value;
		}
	}

	public static LevelPlayInfo Create()
	{
		return new LevelPlayInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayInfo(LevelPlayInfo other)
		: this()
	{
		id_ = other.id_;
		isFirst_ = other.isFirst_;
		state_ = other.state_;
		updateTime_ = other.updateTime_;
		getRewardCount_ = other.getRewardCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LevelPlayInfo Clone()
	{
		return new LevelPlayInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LevelPlayInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LevelPlayInfo other)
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
		if (IsFirst != other.IsFirst)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (UpdateTime != other.UpdateTime)
		{
			return false;
		}
		if (GetRewardCount != other.GetRewardCount)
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
		if (IsFirst)
		{
			num ^= IsFirst.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (UpdateTime != 0L)
		{
			num ^= UpdateTime.GetHashCode();
		}
		if (GetRewardCount != 0)
		{
			num ^= GetRewardCount.GetHashCode();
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
		if (IsFirst)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsFirst);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(State);
		}
		if (UpdateTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(UpdateTime);
		}
		if (GetRewardCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(GetRewardCount);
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
		if (IsFirst)
		{
			num += 2;
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (UpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UpdateTime);
		}
		if (GetRewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetRewardCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LevelPlayInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.IsFirst)
			{
				IsFirst = other.IsFirst;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.UpdateTime != 0L)
			{
				UpdateTime = other.UpdateTime;
			}
			if (other.GetRewardCount != 0)
			{
				GetRewardCount = other.GetRewardCount;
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
				IsFirst = input.ReadBool();
				break;
			case 24u:
				State = input.ReadInt32();
				break;
			case 32u:
				UpdateTime = input.ReadInt64();
				break;
			case 40u:
				GetRewardCount = input.ReadInt32();
				break;
			}
		}
	}
}
