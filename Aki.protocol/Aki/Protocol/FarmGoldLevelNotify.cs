using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FarmGoldLevelNotify)]
public sealed class FarmGoldLevelNotify : IMessage<FarmGoldLevelNotify>, IMessage, IEquatable<FarmGoldLevelNotify>, IDeepCloneable<FarmGoldLevelNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 13;

	private int activityId_;

	public const int LevelPlayTasksFieldNumber = 7;

	private FarmGoldLevelPlayInfo levelPlayTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldLevelPlayInfo LevelPlayTasks
	{
		get
		{
			return levelPlayTasks_;
		}
		set
		{
			levelPlayTasks_ = value;
		}
	}

	public static FarmGoldLevelNotify Create()
	{
		return new FarmGoldLevelNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldLevelNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldLevelNotify(FarmGoldLevelNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		levelPlayTasks_ = ((other.levelPlayTasks_ != null) ? other.levelPlayTasks_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldLevelNotify Clone()
	{
		return new FarmGoldLevelNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FarmGoldLevelNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FarmGoldLevelNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!object.Equals(LevelPlayTasks, other.LevelPlayTasks))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (levelPlayTasks_ != null)
		{
			num ^= LevelPlayTasks.GetHashCode();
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
		if (levelPlayTasks_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)LevelPlayTasks);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (levelPlayTasks_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LevelPlayTasks);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FarmGoldLevelNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.levelPlayTasks_ != null)
		{
			if (levelPlayTasks_ == null)
			{
				LevelPlayTasks = new FarmGoldLevelPlayInfo();
			}
			LevelPlayTasks.MergeFrom(other.LevelPlayTasks);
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
			case 58u:
				if (levelPlayTasks_ == null)
				{
					LevelPlayTasks = new FarmGoldLevelPlayInfo();
				}
				input.ReadMessage((IMessage)(object)LevelPlayTasks);
				break;
			case 104u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
