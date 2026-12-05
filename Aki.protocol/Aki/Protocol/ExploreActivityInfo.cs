using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ExploreActivityInfo : IMessage<ExploreActivityInfo>, IMessage, IEquatable<ExploreActivityInfo>, IDeepCloneable<ExploreActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityTasksFieldNumber = 1;

	private static readonly Codec<int, ActivityTaskState> _map_activityTasks_codec = new Codec<int, ActivityTaskState>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<ActivityTaskState>(16u, (Func<ActivityTaskState, int>)((ActivityTaskState x) => (int)x), (Func<int, ActivityTaskState>)((int x) => (ActivityTaskState)x), ActivityTaskState.ActivityTaskRunning), 10u);

	private readonly MapField<int, ActivityTaskState> activityTasks_ = new MapField<int, ActivityTaskState>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, ActivityTaskState> ActivityTasks => activityTasks_;

	public static ExploreActivityInfo Create()
	{
		return new ExploreActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreActivityInfo(ExploreActivityInfo other)
		: this()
	{
		activityTasks_ = other.activityTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreActivityInfo Clone()
	{
		return new ExploreActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ActivityTasks.Equals(other.ActivityTasks))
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
		num ^= ((object)ActivityTasks).GetHashCode();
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
		activityTasks_.WriteTo(ref output, _map_activityTasks_codec);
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
		num += activityTasks_.CalculateSize(_map_activityTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExploreActivityInfo other)
	{
		if (other != null)
		{
			activityTasks_.MergeFrom((IDictionary<int, ActivityTaskState>)other.activityTasks_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				activityTasks_.AddEntriesFrom(ref input, _map_activityTasks_codec);
			}
		}
	}
}
