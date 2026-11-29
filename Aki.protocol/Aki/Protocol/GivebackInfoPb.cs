using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GivebackInfoPb : IMessage<GivebackInfoPb>, IMessage, IEquatable<GivebackInfoPb>, IDeepCloneable<GivebackInfoPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TaskFieldNumber = 1;

	private static readonly FieldCodec<GivebackTaskPb> _repeated_task_codec = FieldCodec.ForMessage<GivebackTaskPb>(10u, GivebackTaskPb.Parser);

	private readonly RepeatedField<GivebackTaskPb> task_ = new RepeatedField<GivebackTaskPb>();

	public const int TotalScoreFieldNumber = 2;

	private int totalScore_;

	public const int RewardedIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_rewardedIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> rewardedIds_ = new RepeatedField<int>();

	public const int ActiveDayFieldNumber = 4;

	private int activeDay_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GivebackTaskPb> Task => task_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalScore
	{
		get
		{
			return totalScore_;
		}
		set
		{
			totalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardedIds => rewardedIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActiveDay
	{
		get
		{
			return activeDay_;
		}
		set
		{
			activeDay_ = value;
		}
	}

	public static GivebackInfoPb Create()
	{
		return new GivebackInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackInfoPb(GivebackInfoPb other)
		: this()
	{
		task_ = other.task_.Clone();
		totalScore_ = other.totalScore_;
		rewardedIds_ = other.rewardedIds_.Clone();
		activeDay_ = other.activeDay_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackInfoPb Clone()
	{
		return new GivebackInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GivebackInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GivebackInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!task_.Equals(other.task_))
		{
			return false;
		}
		if (TotalScore != other.TotalScore)
		{
			return false;
		}
		if (!rewardedIds_.Equals(other.rewardedIds_))
		{
			return false;
		}
		if (ActiveDay != other.ActiveDay)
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
		num ^= ((object)task_).GetHashCode();
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
		}
		num ^= ((object)rewardedIds_).GetHashCode();
		if (ActiveDay != 0)
		{
			num ^= ActiveDay.GetHashCode();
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
		task_.WriteTo(ref output, _repeated_task_codec);
		if (TotalScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalScore);
		}
		rewardedIds_.WriteTo(ref output, _repeated_rewardedIds_codec);
		if (ActiveDay != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ActiveDay);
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
		num += task_.CalculateSize(_repeated_task_codec);
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		num += rewardedIds_.CalculateSize(_repeated_rewardedIds_codec);
		if (ActiveDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveDay);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GivebackInfoPb other)
	{
		if (other != null)
		{
			task_.Add((IEnumerable<GivebackTaskPb>)other.task_);
			if (other.TotalScore != 0)
			{
				TotalScore = other.TotalScore;
			}
			rewardedIds_.Add((IEnumerable<int>)other.rewardedIds_);
			if (other.ActiveDay != 0)
			{
				ActiveDay = other.ActiveDay;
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
				task_.AddEntriesFrom(ref input, _repeated_task_codec);
				break;
			case 16u:
				TotalScore = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				rewardedIds_.AddEntriesFrom(ref input, _repeated_rewardedIds_codec);
				break;
			case 32u:
				ActiveDay = input.ReadInt32();
				break;
			}
		}
	}
}
