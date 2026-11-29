using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CoopTaskCompleteInfo : IMessage<CoopTaskCompleteInfo>, IMessage, IEquatable<CoopTaskCompleteInfo>, IDeepCloneable<CoopTaskCompleteInfo>, IBufferMessage
{
	private static readonly MessageParser<CoopTaskCompleteInfo> _parser = new MessageParser<CoopTaskCompleteInfo>((Func<CoopTaskCompleteInfo>)(() => new CoopTaskCompleteInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CoopTaskIdFieldNumber = 1;

	private int coopTaskId_;

	public const int TaskFieldNumber = 2;

	private ConditionTask task_;

	public const int UnLockTimeFieldNumber = 3;

	private long unLockTime_;

	public const int LevelPlay1DoneFieldNumber = 4;

	private bool levelPlay1Done_;

	public const int LevelPlay2DoneFieldNumber = 5;

	private bool levelPlay2Done_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CoopTaskCompleteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CoopTaskId
	{
		get
		{
			return coopTaskId_;
		}
		set
		{
			coopTaskId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask Task
	{
		get
		{
			return task_;
		}
		set
		{
			task_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LevelPlay1Done
	{
		get
		{
			return levelPlay1Done_;
		}
		set
		{
			levelPlay1Done_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LevelPlay2Done
	{
		get
		{
			return levelPlay2Done_;
		}
		set
		{
			levelPlay2Done_ = value;
		}
	}

	public static CoopTaskCompleteInfo Create()
	{
		return new CoopTaskCompleteInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopTaskCompleteInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopTaskCompleteInfo(CoopTaskCompleteInfo other)
		: this()
	{
		coopTaskId_ = other.coopTaskId_;
		task_ = ((other.task_ != null) ? other.task_.Clone() : null);
		unLockTime_ = other.unLockTime_;
		levelPlay1Done_ = other.levelPlay1Done_;
		levelPlay2Done_ = other.levelPlay2Done_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CoopTaskCompleteInfo Clone()
	{
		return new CoopTaskCompleteInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CoopTaskCompleteInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CoopTaskCompleteInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CoopTaskId != other.CoopTaskId)
		{
			return false;
		}
		if (!object.Equals(Task, other.Task))
		{
			return false;
		}
		if (UnLockTime != other.UnLockTime)
		{
			return false;
		}
		if (LevelPlay1Done != other.LevelPlay1Done)
		{
			return false;
		}
		if (LevelPlay2Done != other.LevelPlay2Done)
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
		if (CoopTaskId != 0)
		{
			num ^= CoopTaskId.GetHashCode();
		}
		if (task_ != null)
		{
			num ^= Task.GetHashCode();
		}
		if (UnLockTime != 0L)
		{
			num ^= UnLockTime.GetHashCode();
		}
		if (LevelPlay1Done)
		{
			num ^= LevelPlay1Done.GetHashCode();
		}
		if (LevelPlay2Done)
		{
			num ^= LevelPlay2Done.GetHashCode();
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
		if (CoopTaskId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CoopTaskId);
		}
		if (task_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Task);
		}
		if (UnLockTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(UnLockTime);
		}
		if (LevelPlay1Done)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(LevelPlay1Done);
		}
		if (LevelPlay2Done)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(LevelPlay2Done);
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
		if (CoopTaskId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoopTaskId);
		}
		if (task_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Task);
		}
		if (UnLockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnLockTime);
		}
		if (LevelPlay1Done)
		{
			num += 2;
		}
		if (LevelPlay2Done)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CoopTaskCompleteInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CoopTaskId != 0)
		{
			CoopTaskId = other.CoopTaskId;
		}
		if (other.task_ != null)
		{
			if (task_ == null)
			{
				Task = new ConditionTask();
			}
			Task.MergeFrom(other.Task);
		}
		if (other.UnLockTime != 0L)
		{
			UnLockTime = other.UnLockTime;
		}
		if (other.LevelPlay1Done)
		{
			LevelPlay1Done = other.LevelPlay1Done;
		}
		if (other.LevelPlay2Done)
		{
			LevelPlay2Done = other.LevelPlay2Done;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				CoopTaskId = input.ReadInt32();
				break;
			case 18u:
				if (task_ == null)
				{
					Task = new ConditionTask();
				}
				input.ReadMessage((IMessage)(object)Task);
				break;
			case 24u:
				UnLockTime = input.ReadInt64();
				break;
			case 32u:
				LevelPlay1Done = input.ReadBool();
				break;
			case 40u:
				LevelPlay2Done = input.ReadBool();
				break;
			}
		}
	}
}
