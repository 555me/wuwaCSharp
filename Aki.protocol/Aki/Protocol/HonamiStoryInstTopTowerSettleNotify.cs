using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryInstTopTowerSettleNotify)]
public sealed class HonamiStoryInstTopTowerSettleNotify : IMessage<HonamiStoryInstTopTowerSettleNotify>, IMessage, IEquatable<HonamiStoryInstTopTowerSettleNotify>, IDeepCloneable<HonamiStoryInstTopTowerSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UseTimeFieldNumber = 4;

	private int useTime_;

	public const int DangerLevelFieldNumber = 13;

	private int dangerLevel_;

	public const int PassFloorFieldNumber = 6;

	private int passFloor_;

	public const int RewardItemsFieldNumber = 7;

	private static readonly FieldCodec<RewardItem> _repeated_rewardItems_codec = FieldCodec.ForMessage<RewardItem>(58u, RewardItem.Parser);

	private readonly RepeatedField<RewardItem> rewardItems_ = new RepeatedField<RewardItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseTime
	{
		get
		{
			return useTime_;
		}
		set
		{
			useTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DangerLevel
	{
		get
		{
			return dangerLevel_;
		}
		set
		{
			dangerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassFloor
	{
		get
		{
			return passFloor_;
		}
		set
		{
			passFloor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RewardItem> RewardItems => rewardItems_;

	public static HonamiStoryInstTopTowerSettleNotify Create()
	{
		return new HonamiStoryInstTopTowerSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstTopTowerSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstTopTowerSettleNotify(HonamiStoryInstTopTowerSettleNotify other)
		: this()
	{
		useTime_ = other.useTime_;
		dangerLevel_ = other.dangerLevel_;
		passFloor_ = other.passFloor_;
		rewardItems_ = other.rewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryInstTopTowerSettleNotify Clone()
	{
		return new HonamiStoryInstTopTowerSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryInstTopTowerSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryInstTopTowerSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UseTime != other.UseTime)
		{
			return false;
		}
		if (DangerLevel != other.DangerLevel)
		{
			return false;
		}
		if (PassFloor != other.PassFloor)
		{
			return false;
		}
		if (!rewardItems_.Equals(other.rewardItems_))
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
		if (UseTime != 0)
		{
			num ^= UseTime.GetHashCode();
		}
		if (DangerLevel != 0)
		{
			num ^= DangerLevel.GetHashCode();
		}
		if (PassFloor != 0)
		{
			num ^= PassFloor.GetHashCode();
		}
		num ^= ((object)rewardItems_).GetHashCode();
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
		if (UseTime != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(UseTime);
		}
		if (PassFloor != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(PassFloor);
		}
		rewardItems_.WriteTo(ref output, _repeated_rewardItems_codec);
		if (DangerLevel != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(DangerLevel);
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
		if (UseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseTime);
		}
		if (DangerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangerLevel);
		}
		if (PassFloor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassFloor);
		}
		num += rewardItems_.CalculateSize(_repeated_rewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryInstTopTowerSettleNotify other)
	{
		if (other != null)
		{
			if (other.UseTime != 0)
			{
				UseTime = other.UseTime;
			}
			if (other.DangerLevel != 0)
			{
				DangerLevel = other.DangerLevel;
			}
			if (other.PassFloor != 0)
			{
				PassFloor = other.PassFloor;
			}
			rewardItems_.Add((IEnumerable<RewardItem>)other.rewardItems_);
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
			case 32u:
				UseTime = input.ReadInt32();
				break;
			case 48u:
				PassFloor = input.ReadInt32();
				break;
			case 58u:
				rewardItems_.AddEntriesFrom(ref input, _repeated_rewardItems_codec);
				break;
			case 104u:
				DangerLevel = input.ReadInt32();
				break;
			}
		}
	}
}
