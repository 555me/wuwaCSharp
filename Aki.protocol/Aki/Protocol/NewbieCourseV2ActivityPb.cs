using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewbieCourseV2ActivityPb : IMessage<NewbieCourseV2ActivityPb>, IMessage, IEquatable<NewbieCourseV2ActivityPb>, IDeepCloneable<NewbieCourseV2ActivityPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HadTakeRewardFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_hadTakeReward_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> hadTakeReward_ = new RepeatedField<int>();

	public const int BeginOpenTimeFieldNumber = 2;

	private long beginOpenTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> HadTakeReward => hadTakeReward_;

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

	public static NewbieCourseV2ActivityPb Create()
	{
		return new NewbieCourseV2ActivityPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCourseV2ActivityPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCourseV2ActivityPb(NewbieCourseV2ActivityPb other)
		: this()
	{
		hadTakeReward_ = other.hadTakeReward_.Clone();
		beginOpenTime_ = other.beginOpenTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieCourseV2ActivityPb Clone()
	{
		return new NewbieCourseV2ActivityPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewbieCourseV2ActivityPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewbieCourseV2ActivityPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!hadTakeReward_.Equals(other.hadTakeReward_))
		{
			return false;
		}
		if (BeginOpenTime != other.BeginOpenTime)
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
		num ^= ((object)hadTakeReward_).GetHashCode();
		if (BeginOpenTime != 0L)
		{
			num ^= BeginOpenTime.GetHashCode();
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
		hadTakeReward_.WriteTo(ref output, _repeated_hadTakeReward_codec);
		if (BeginOpenTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(BeginOpenTime);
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
		num += hadTakeReward_.CalculateSize(_repeated_hadTakeReward_codec);
		if (BeginOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginOpenTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewbieCourseV2ActivityPb other)
	{
		if (other != null)
		{
			hadTakeReward_.Add((IEnumerable<int>)other.hadTakeReward_);
			if (other.BeginOpenTime != 0L)
			{
				BeginOpenTime = other.BeginOpenTime;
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
			case 10u:
				hadTakeReward_.AddEntriesFrom(ref input, _repeated_hadTakeReward_codec);
				break;
			case 16u:
				BeginOpenTime = input.ReadInt64();
				break;
			}
		}
	}
}
