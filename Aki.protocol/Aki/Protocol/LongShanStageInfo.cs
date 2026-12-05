using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LongShanStageInfo : IMessage<LongShanStageInfo>, IMessage, IEquatable<LongShanStageInfo>, IDeepCloneable<LongShanStageInfo>, IBufferMessage
{
	private static readonly MessageParser<LongShanStageInfo> _parser = new MessageParser<LongShanStageInfo>((Func<LongShanStageInfo>)(() => new LongShanStageInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int TasksFieldNumber = 2;

	private static readonly FieldCodec<LongShanTaskInfo> _repeated_tasks_codec = FieldCodec.ForMessage<LongShanTaskInfo>(18u, LongShanTaskInfo.Parser);

	private readonly RepeatedField<LongShanTaskInfo> tasks_ = new RepeatedField<LongShanTaskInfo>();

	public const int UnlockFieldNumber = 3;

	private bool unlock_;

	public const int BeginOpenTimeFieldNumber = 4;

	private long beginOpenTime_;

	public const int EndOpenTimeFieldNumber = 5;

	private long endOpenTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LongShanStageInfo> Parser => _parser;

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
	public RepeatedField<LongShanTaskInfo> Tasks => tasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Unlock
	{
		get
		{
			return unlock_;
		}
		set
		{
			unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginOpenTime
	{
		get
		{
			return beginOpenTime_;
		}
		set
		{
			beginOpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndOpenTime
	{
		get
		{
			return endOpenTime_;
		}
		set
		{
			endOpenTime_ = value;
		}
	}

	public static LongShanStageInfo Create()
	{
		return new LongShanStageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanStageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanStageInfo(LongShanStageInfo other)
		: this()
	{
		id_ = other.id_;
		tasks_ = other.tasks_.Clone();
		unlock_ = other.unlock_;
		beginOpenTime_ = other.beginOpenTime_;
		endOpenTime_ = other.endOpenTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanStageInfo Clone()
	{
		return new LongShanStageInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LongShanStageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LongShanStageInfo other)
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
		if (!tasks_.Equals(other.tasks_))
		{
			return false;
		}
		if (Unlock != other.Unlock)
		{
			return false;
		}
		if (BeginOpenTime != other.BeginOpenTime)
		{
			return false;
		}
		if (EndOpenTime != other.EndOpenTime)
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
		num ^= ((object)tasks_).GetHashCode();
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
		}
		if (BeginOpenTime != 0L)
		{
			num ^= BeginOpenTime.GetHashCode();
		}
		if (EndOpenTime != 0L)
		{
			num ^= EndOpenTime.GetHashCode();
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
		tasks_.WriteTo(ref output, _repeated_tasks_codec);
		if (Unlock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Unlock);
		}
		if (BeginOpenTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(BeginOpenTime);
		}
		if (EndOpenTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EndOpenTime);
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
		num += tasks_.CalculateSize(_repeated_tasks_codec);
		if (Unlock)
		{
			num += 2;
		}
		if (BeginOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginOpenTime);
		}
		if (EndOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndOpenTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LongShanStageInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			tasks_.Add((IEnumerable<LongShanTaskInfo>)other.tasks_);
			if (other.Unlock)
			{
				Unlock = other.Unlock;
			}
			if (other.BeginOpenTime != 0L)
			{
				BeginOpenTime = other.BeginOpenTime;
			}
			if (other.EndOpenTime != 0L)
			{
				EndOpenTime = other.EndOpenTime;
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
			case 18u:
				tasks_.AddEntriesFrom(ref input, _repeated_tasks_codec);
				break;
			case 24u:
				Unlock = input.ReadBool();
				break;
			case 32u:
				BeginOpenTime = input.ReadInt64();
				break;
			case 40u:
				EndOpenTime = input.ReadInt64();
				break;
			}
		}
	}
}
