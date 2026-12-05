using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LinkageCheckInActivityData : IMessage<LinkageCheckInActivityData>, IMessage, IEquatable<LinkageCheckInActivityData>, IDeepCloneable<LinkageCheckInActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CheckInDayFieldNumber = 1;

	private int checkInDay_;

	public const int NormalRewardFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_normalReward_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> normalReward_ = new RepeatedField<int>();

	public const int KeepRewardFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_keepReward_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> keepReward_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CheckInDay
	{
		get
		{
			return checkInDay_;
		}
		set
		{
			checkInDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> NormalReward => normalReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> KeepReward => keepReward_;

	public static LinkageCheckInActivityData Create()
	{
		return new LinkageCheckInActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinkageCheckInActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinkageCheckInActivityData(LinkageCheckInActivityData other)
		: this()
	{
		checkInDay_ = other.checkInDay_;
		normalReward_ = other.normalReward_.Clone();
		keepReward_ = other.keepReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinkageCheckInActivityData Clone()
	{
		return new LinkageCheckInActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LinkageCheckInActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LinkageCheckInActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CheckInDay != other.CheckInDay)
		{
			return false;
		}
		if (!normalReward_.Equals(other.normalReward_))
		{
			return false;
		}
		if (!keepReward_.Equals(other.keepReward_))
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
		if (CheckInDay != 0)
		{
			num ^= CheckInDay.GetHashCode();
		}
		num ^= ((object)normalReward_).GetHashCode();
		num ^= ((object)keepReward_).GetHashCode();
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
		if (CheckInDay != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CheckInDay);
		}
		normalReward_.WriteTo(ref output, _repeated_normalReward_codec);
		keepReward_.WriteTo(ref output, _repeated_keepReward_codec);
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
		if (CheckInDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CheckInDay);
		}
		num += normalReward_.CalculateSize(_repeated_normalReward_codec);
		num += keepReward_.CalculateSize(_repeated_keepReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LinkageCheckInActivityData other)
	{
		if (other != null)
		{
			if (other.CheckInDay != 0)
			{
				CheckInDay = other.CheckInDay;
			}
			normalReward_.Add((IEnumerable<int>)other.normalReward_);
			keepReward_.Add((IEnumerable<int>)other.keepReward_);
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
				CheckInDay = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				normalReward_.AddEntriesFrom(ref input, _repeated_normalReward_codec);
				break;
			case 24u:
			case 26u:
				keepReward_.AddEntriesFrom(ref input, _repeated_keepReward_codec);
				break;
			}
		}
	}
}
