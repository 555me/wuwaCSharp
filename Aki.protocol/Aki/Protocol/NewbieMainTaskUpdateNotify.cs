using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewbieMainTaskUpdateNotify)]
public sealed class NewbieMainTaskUpdateNotify : IMessage<NewbieMainTaskUpdateNotify>, IMessage, IEquatable<NewbieMainTaskUpdateNotify>, IDeepCloneable<NewbieMainTaskUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 2;

	private int activityId_;

	public const int NewbieMainTabsFieldNumber = 15;

	private static readonly FieldCodec<NewbieMainTabPb> _repeated_newbieMainTabs_codec = FieldCodec.ForMessage<NewbieMainTabPb>(122u, NewbieMainTabPb.Parser);

	private readonly RepeatedField<NewbieMainTabPb> newbieMainTabs_ = new RepeatedField<NewbieMainTabPb>();

	public const int ProgressScoreFieldNumber = 8;

	private int progressScore_;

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
	public RepeatedField<NewbieMainTabPb> NewbieMainTabs => newbieMainTabs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ProgressScore
	{
		get
		{
			return progressScore_;
		}
		set
		{
			progressScore_ = value;
		}
	}

	public static NewbieMainTaskUpdateNotify Create()
	{
		return new NewbieMainTaskUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainTaskUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainTaskUpdateNotify(NewbieMainTaskUpdateNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		newbieMainTabs_ = other.newbieMainTabs_.Clone();
		progressScore_ = other.progressScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainTaskUpdateNotify Clone()
	{
		return new NewbieMainTaskUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewbieMainTaskUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewbieMainTaskUpdateNotify other)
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
		if (!newbieMainTabs_.Equals(other.newbieMainTabs_))
		{
			return false;
		}
		if (ProgressScore != other.ProgressScore)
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
		num ^= ((object)newbieMainTabs_).GetHashCode();
		if (ProgressScore != 0)
		{
			num ^= ProgressScore.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ActivityId);
		}
		if (ProgressScore != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ProgressScore);
		}
		newbieMainTabs_.WriteTo(ref output, _repeated_newbieMainTabs_codec);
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
		num += newbieMainTabs_.CalculateSize(_repeated_newbieMainTabs_codec);
		if (ProgressScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProgressScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewbieMainTaskUpdateNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			newbieMainTabs_.Add((IEnumerable<NewbieMainTabPb>)other.newbieMainTabs_);
			if (other.ProgressScore != 0)
			{
				ProgressScore = other.ProgressScore;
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
				ActivityId = input.ReadInt32();
				break;
			case 64u:
				ProgressScore = input.ReadInt32();
				break;
			case 122u:
				newbieMainTabs_.AddEntriesFrom(ref input, _repeated_newbieMainTabs_codec);
				break;
			}
		}
	}
}
