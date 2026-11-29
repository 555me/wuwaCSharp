using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResBranchTaskTheme : IMessage<RogueResBranchTaskTheme>, IMessage, IEquatable<RogueResBranchTaskTheme>, IDeepCloneable<RogueResBranchTaskTheme>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BranchActivityTasksFieldNumber = 1;

	private static readonly FieldCodec<ActivityTask> _repeated_branchActivityTasks_codec = FieldCodec.ForMessage<ActivityTask>(10u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> branchActivityTasks_ = new RepeatedField<ActivityTask>();

	public const int RogueResTaskThemeIdFieldNumber = 2;

	private int rogueResTaskThemeId_;

	public const int EndTimeFieldNumber = 3;

	private long endTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> BranchActivityTasks => branchActivityTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RogueResTaskThemeId
	{
		get
		{
			return rogueResTaskThemeId_;
		}
		set
		{
			rogueResTaskThemeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	public static RogueResBranchTaskTheme Create()
	{
		return new RogueResBranchTaskTheme();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResBranchTaskTheme()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResBranchTaskTheme(RogueResBranchTaskTheme other)
		: this()
	{
		branchActivityTasks_ = other.branchActivityTasks_.Clone();
		rogueResTaskThemeId_ = other.rogueResTaskThemeId_;
		endTime_ = other.endTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResBranchTaskTheme Clone()
	{
		return new RogueResBranchTaskTheme(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResBranchTaskTheme);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResBranchTaskTheme other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!branchActivityTasks_.Equals(other.branchActivityTasks_))
		{
			return false;
		}
		if (RogueResTaskThemeId != other.RogueResTaskThemeId)
		{
			return false;
		}
		if (EndTime != other.EndTime)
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
		num ^= ((object)branchActivityTasks_).GetHashCode();
		if (RogueResTaskThemeId != 0)
		{
			num ^= RogueResTaskThemeId.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		branchActivityTasks_.WriteTo(ref output, _repeated_branchActivityTasks_codec);
		if (RogueResTaskThemeId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RogueResTaskThemeId);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EndTime);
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
		num += branchActivityTasks_.CalculateSize(_repeated_branchActivityTasks_codec);
		if (RogueResTaskThemeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RogueResTaskThemeId);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResBranchTaskTheme other)
	{
		if (other != null)
		{
			branchActivityTasks_.Add((IEnumerable<ActivityTask>)other.branchActivityTasks_);
			if (other.RogueResTaskThemeId != 0)
			{
				RogueResTaskThemeId = other.RogueResTaskThemeId;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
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
			case 10u:
				branchActivityTasks_.AddEntriesFrom(ref input, _repeated_branchActivityTasks_codec);
				break;
			case 16u:
				RogueResTaskThemeId = input.ReadInt32();
				break;
			case 24u:
				EndTime = input.ReadInt64();
				break;
			}
		}
	}
}
