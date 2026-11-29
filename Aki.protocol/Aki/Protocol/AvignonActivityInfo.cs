using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AvignonActivityInfo : IMessage<AvignonActivityInfo>, IMessage, IEquatable<AvignonActivityInfo>, IDeepCloneable<AvignonActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityTaskDatasFieldNumber = 1;

	private ActivityTaskData activityTaskDatas_;

	public const int UnLockStepIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_unLockStepId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> unLockStepId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTaskData ActivityTaskDatas
	{
		get
		{
			return activityTaskDatas_;
		}
		set
		{
			activityTaskDatas_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnLockStepId => unLockStepId_;

	public static AvignonActivityInfo Create()
	{
		return new AvignonActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvignonActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvignonActivityInfo(AvignonActivityInfo other)
		: this()
	{
		activityTaskDatas_ = ((other.activityTaskDatas_ != null) ? other.activityTaskDatas_.Clone() : null);
		unLockStepId_ = other.unLockStepId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AvignonActivityInfo Clone()
	{
		return new AvignonActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AvignonActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AvignonActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActivityTaskDatas, other.ActivityTaskDatas))
		{
			return false;
		}
		if (!unLockStepId_.Equals(other.unLockStepId_))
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
		if (activityTaskDatas_ != null)
		{
			num ^= ActivityTaskDatas.GetHashCode();
		}
		num ^= ((object)unLockStepId_).GetHashCode();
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
		if (activityTaskDatas_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ActivityTaskDatas);
		}
		unLockStepId_.WriteTo(ref output, _repeated_unLockStepId_codec);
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
		if (activityTaskDatas_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActivityTaskDatas);
		}
		num += unLockStepId_.CalculateSize(_repeated_unLockStepId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AvignonActivityInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.activityTaskDatas_ != null)
		{
			if (activityTaskDatas_ == null)
			{
				ActivityTaskDatas = new ActivityTaskData();
			}
			ActivityTaskDatas.MergeFrom(other.ActivityTaskDatas);
		}
		unLockStepId_.Add((IEnumerable<int>)other.unLockStepId_);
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
			case 10u:
				if (activityTaskDatas_ == null)
				{
					ActivityTaskDatas = new ActivityTaskData();
				}
				input.ReadMessage((IMessage)(object)ActivityTaskDatas);
				break;
			case 16u:
			case 18u:
				unLockStepId_.AddEntriesFrom(ref input, _repeated_unLockStepId_codec);
				break;
			}
		}
	}
}
