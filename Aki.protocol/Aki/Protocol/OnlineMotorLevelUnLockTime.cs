using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OnlineMotorLevelUnLockTime : IMessage<OnlineMotorLevelUnLockTime>, IMessage, IEquatable<OnlineMotorLevelUnLockTime>, IDeepCloneable<OnlineMotorLevelUnLockTime>, IBufferMessage
{
	private static readonly MessageParser<OnlineMotorLevelUnLockTime> _parser = new MessageParser<OnlineMotorLevelUnLockTime>((Func<OnlineMotorLevelUnLockTime>)(() => new OnlineMotorLevelUnLockTime()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int UnLockTimeFieldNumber = 2;

	private long unLockTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OnlineMotorLevelUnLockTime> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnLockTime
	{
		get
		{
			return unLockTime_;
		}
		set
		{
			unLockTime_ = value;
		}
	}

	public static OnlineMotorLevelUnLockTime Create()
	{
		return new OnlineMotorLevelUnLockTime();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorLevelUnLockTime()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorLevelUnLockTime(OnlineMotorLevelUnLockTime other)
		: this()
	{
		levelId_ = other.levelId_;
		unLockTime_ = other.unLockTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorLevelUnLockTime Clone()
	{
		return new OnlineMotorLevelUnLockTime(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OnlineMotorLevelUnLockTime);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OnlineMotorLevelUnLockTime other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (UnLockTime != other.UnLockTime)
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (UnLockTime != 0L)
		{
			num ^= UnLockTime.GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (UnLockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnLockTime);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (UnLockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnLockTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OnlineMotorLevelUnLockTime other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.UnLockTime != 0L)
			{
				UnLockTime = other.UnLockTime;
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
				LevelId = input.ReadInt32();
				break;
			case 16u:
				UnLockTime = input.ReadInt64();
				break;
			}
		}
	}
}
