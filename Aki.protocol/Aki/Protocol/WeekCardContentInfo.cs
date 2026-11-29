using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WeekCardContentInfo : IMessage<WeekCardContentInfo>, IMessage, IEquatable<WeekCardContentInfo>, IDeepCloneable<WeekCardContentInfo>, IBufferMessage
{
	private static readonly MessageParser<WeekCardContentInfo> _parser = new MessageParser<WeekCardContentInfo>((Func<WeekCardContentInfo>)(() => new WeekCardContentInfo()));

	private UnknownFieldSet _unknownFields;

	public const int WeekCardContentIdFieldNumber = 1;

	private int weekCardContentId_;

	public const int UnlockDayFieldNumber = 2;

	private int unlockDay_;

	public const int RewardContentFieldNumber = 3;

	private static readonly Codec<int, int> _map_rewardContent_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> rewardContent_ = new MapField<int, int>();

	public const int UnlockTimeStampFieldNumber = 4;

	private long unlockTimeStamp_;

	public const int StatusFieldNumber = 5;

	private int status_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WeekCardContentInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeekCardContentId
	{
		get
		{
			return weekCardContentId_;
		}
		set
		{
			weekCardContentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnlockDay
	{
		get
		{
			return unlockDay_;
		}
		set
		{
			unlockDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RewardContent => rewardContent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTimeStamp
	{
		get
		{
			return unlockTimeStamp_;
		}
		set
		{
			unlockTimeStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	public static WeekCardContentInfo Create()
	{
		return new WeekCardContentInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardContentInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardContentInfo(WeekCardContentInfo other)
		: this()
	{
		weekCardContentId_ = other.weekCardContentId_;
		unlockDay_ = other.unlockDay_;
		rewardContent_ = other.rewardContent_.Clone();
		unlockTimeStamp_ = other.unlockTimeStamp_;
		status_ = other.status_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeekCardContentInfo Clone()
	{
		return new WeekCardContentInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeekCardContentInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeekCardContentInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WeekCardContentId != other.WeekCardContentId)
		{
			return false;
		}
		if (UnlockDay != other.UnlockDay)
		{
			return false;
		}
		if (!RewardContent.Equals(other.RewardContent))
		{
			return false;
		}
		if (UnlockTimeStamp != other.UnlockTimeStamp)
		{
			return false;
		}
		if (Status != other.Status)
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
		if (WeekCardContentId != 0)
		{
			num ^= WeekCardContentId.GetHashCode();
		}
		if (UnlockDay != 0)
		{
			num ^= UnlockDay.GetHashCode();
		}
		num ^= ((object)RewardContent).GetHashCode();
		if (UnlockTimeStamp != 0L)
		{
			num ^= UnlockTimeStamp.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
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
		if (WeekCardContentId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WeekCardContentId);
		}
		if (UnlockDay != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(UnlockDay);
		}
		rewardContent_.WriteTo(ref output, _map_rewardContent_codec);
		if (UnlockTimeStamp != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(UnlockTimeStamp);
		}
		if (Status != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Status);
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
		if (WeekCardContentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekCardContentId);
		}
		if (UnlockDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockDay);
		}
		num += rewardContent_.CalculateSize(_map_rewardContent_codec);
		if (UnlockTimeStamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTimeStamp);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeekCardContentInfo other)
	{
		if (other != null)
		{
			if (other.WeekCardContentId != 0)
			{
				WeekCardContentId = other.WeekCardContentId;
			}
			if (other.UnlockDay != 0)
			{
				UnlockDay = other.UnlockDay;
			}
			rewardContent_.MergeFrom((IDictionary<int, int>)other.rewardContent_);
			if (other.UnlockTimeStamp != 0L)
			{
				UnlockTimeStamp = other.UnlockTimeStamp;
			}
			if (other.Status != 0)
			{
				Status = other.Status;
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
				WeekCardContentId = input.ReadInt32();
				break;
			case 16u:
				UnlockDay = input.ReadInt32();
				break;
			case 26u:
				rewardContent_.AddEntriesFrom(ref input, _map_rewardContent_codec);
				break;
			case 32u:
				UnlockTimeStamp = input.ReadInt64();
				break;
			case 40u:
				Status = input.ReadInt32();
				break;
			}
		}
	}
}
