using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameBadgeUnitInfo : IMessage<DiceGameBadgeUnitInfo>, IMessage, IEquatable<DiceGameBadgeUnitInfo>, IDeepCloneable<DiceGameBadgeUnitInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsCoreFieldNumber = 2;

	private bool isCore_;

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int MarkInfoListFieldNumber = 4;

	private static readonly FieldCodec<DiceGameBadgeMarkInfo> _repeated_markInfoList_codec = FieldCodec.ForMessage<DiceGameBadgeMarkInfo>(34u, DiceGameBadgeMarkInfo.Parser);

	private readonly RepeatedField<DiceGameBadgeMarkInfo> markInfoList_ = new RepeatedField<DiceGameBadgeMarkInfo>();

	public const int TaskInfoFieldNumber = 5;

	private DiceGameBadgeTrialTaskInfo taskInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCore
	{
		get
		{
			return isCore_;
		}
		set
		{
			isCore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameBadgeMarkInfo> MarkInfoList => markInfoList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeTrialTaskInfo TaskInfo
	{
		get
		{
			return taskInfo_;
		}
		set
		{
			taskInfo_ = value;
		}
	}

	public static DiceGameBadgeUnitInfo Create()
	{
		return new DiceGameBadgeUnitInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeUnitInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeUnitInfo(DiceGameBadgeUnitInfo other)
		: this()
	{
		isCore_ = other.isCore_;
		level_ = other.level_;
		markInfoList_ = other.markInfoList_.Clone();
		taskInfo_ = ((other.taskInfo_ != null) ? other.taskInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeUnitInfo Clone()
	{
		return new DiceGameBadgeUnitInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameBadgeUnitInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameBadgeUnitInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsCore != other.IsCore)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (!markInfoList_.Equals(other.markInfoList_))
		{
			return false;
		}
		if (!object.Equals(TaskInfo, other.TaskInfo))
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
		if (IsCore)
		{
			num ^= IsCore.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= ((object)markInfoList_).GetHashCode();
		if (taskInfo_ != null)
		{
			num ^= TaskInfo.GetHashCode();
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
		if (IsCore)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsCore);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		markInfoList_.WriteTo(ref output, _repeated_markInfoList_codec);
		if (taskInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)TaskInfo);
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
		if (IsCore)
		{
			num += 2;
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += markInfoList_.CalculateSize(_repeated_markInfoList_codec);
		if (taskInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TaskInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameBadgeUnitInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsCore)
		{
			IsCore = other.IsCore;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		markInfoList_.Add((IEnumerable<DiceGameBadgeMarkInfo>)other.markInfoList_);
		if (other.taskInfo_ != null)
		{
			if (taskInfo_ == null)
			{
				TaskInfo = new DiceGameBadgeTrialTaskInfo();
			}
			TaskInfo.MergeFrom(other.TaskInfo);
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
			case 16u:
				IsCore = input.ReadBool();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 34u:
				markInfoList_.AddEntriesFrom(ref input, _repeated_markInfoList_codec);
				break;
			case 42u:
				if (taskInfo_ == null)
				{
					TaskInfo = new DiceGameBadgeTrialTaskInfo();
				}
				input.ReadMessage((IMessage)(object)TaskInfo);
				break;
			}
		}
	}
}
