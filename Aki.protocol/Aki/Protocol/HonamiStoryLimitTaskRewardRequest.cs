using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryLimitTaskRewardRequest)]
public sealed class HonamiStoryLimitTaskRewardRequest : IMessage<HonamiStoryLimitTaskRewardRequest>, IMessage, IEquatable<HonamiStoryLimitTaskRewardRequest>, IDeepCloneable<HonamiStoryLimitTaskRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LimitTaskIdFieldNumber = 2;

	private int limitTaskId_;

	public const int LimitTaskIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_limitTaskIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> limitTaskIds_ = new RepeatedField<int>();

	public const int ActivityIdFieldNumber = 10;

	private int activityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LimitTaskId
	{
		get
		{
			return limitTaskId_;
		}
		set
		{
			limitTaskId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LimitTaskIds => limitTaskIds_;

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

	public static HonamiStoryLimitTaskRewardRequest Create()
	{
		return new HonamiStoryLimitTaskRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLimitTaskRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLimitTaskRewardRequest(HonamiStoryLimitTaskRewardRequest other)
		: this()
	{
		limitTaskId_ = other.limitTaskId_;
		limitTaskIds_ = other.limitTaskIds_.Clone();
		activityId_ = other.activityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLimitTaskRewardRequest Clone()
	{
		return new HonamiStoryLimitTaskRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryLimitTaskRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryLimitTaskRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LimitTaskId != other.LimitTaskId)
		{
			return false;
		}
		if (!limitTaskIds_.Equals(other.limitTaskIds_))
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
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
		if (LimitTaskId != 0)
		{
			num ^= LimitTaskId.GetHashCode();
		}
		num ^= ((object)limitTaskIds_).GetHashCode();
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (LimitTaskId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LimitTaskId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ActivityId);
		}
		limitTaskIds_.WriteTo(ref output, _repeated_limitTaskIds_codec);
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
		if (LimitTaskId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitTaskId);
		}
		num += limitTaskIds_.CalculateSize(_repeated_limitTaskIds_codec);
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryLimitTaskRewardRequest other)
	{
		if (other != null)
		{
			if (other.LimitTaskId != 0)
			{
				LimitTaskId = other.LimitTaskId;
			}
			limitTaskIds_.Add((IEnumerable<int>)other.limitTaskIds_);
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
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
			case 16u:
				LimitTaskId = input.ReadInt32();
				break;
			case 80u:
				ActivityId = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				limitTaskIds_.AddEntriesFrom(ref input, _repeated_limitTaskIds_codec);
				break;
			}
		}
	}
}
