using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerInfo : IMessage<TowerInfo>, IMessage, IEquatable<TowerInfo>, IDeepCloneable<TowerInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurrentSeasonFieldNumber = 1;

	private int currentSeason_;

	public const int DataSeasonFieldNumber = 2;

	private int dataSeason_;

	public const int TowerDifficultiesFieldNumber = 3;

	private static readonly FieldCodec<TowerDifficultyPb> _repeated_towerDifficulties_codec = FieldCodec.ForMessage<TowerDifficultyPb>(26u, TowerDifficultyPb.Parser);

	private readonly RepeatedField<TowerDifficultyPb> towerDifficulties_ = new RepeatedField<TowerDifficultyPb>();

	public const int BeginTimeFieldNumber = 4;

	private long beginTime_;

	public const int EndTimeFieldNumber = 5;

	private long endTime_;

	public const int MaxUnlockDifficultyFieldNumber = 6;

	private int maxUnlockDifficulty_;

	public const int QuickPassIdFieldNumber = 7;

	private int quickPassId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentSeason
	{
		get
		{
			return currentSeason_;
		}
		set
		{
			currentSeason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DataSeason
	{
		get
		{
			return dataSeason_;
		}
		set
		{
			dataSeason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerDifficultyPb> TowerDifficulties => towerDifficulties_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginTime
	{
		get
		{
			return beginTime_;
		}
		set
		{
			beginTime_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxUnlockDifficulty
	{
		get
		{
			return maxUnlockDifficulty_;
		}
		set
		{
			maxUnlockDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuickPassId
	{
		get
		{
			return quickPassId_;
		}
		set
		{
			quickPassId_ = value;
		}
	}

	public static TowerInfo Create()
	{
		return new TowerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerInfo(TowerInfo other)
		: this()
	{
		currentSeason_ = other.currentSeason_;
		dataSeason_ = other.dataSeason_;
		towerDifficulties_ = other.towerDifficulties_.Clone();
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		maxUnlockDifficulty_ = other.maxUnlockDifficulty_;
		quickPassId_ = other.quickPassId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerInfo Clone()
	{
		return new TowerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurrentSeason != other.CurrentSeason)
		{
			return false;
		}
		if (DataSeason != other.DataSeason)
		{
			return false;
		}
		if (!towerDifficulties_.Equals(other.towerDifficulties_))
		{
			return false;
		}
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (MaxUnlockDifficulty != other.MaxUnlockDifficulty)
		{
			return false;
		}
		if (QuickPassId != other.QuickPassId)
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
		if (CurrentSeason != 0)
		{
			num ^= CurrentSeason.GetHashCode();
		}
		if (DataSeason != 0)
		{
			num ^= DataSeason.GetHashCode();
		}
		num ^= ((object)towerDifficulties_).GetHashCode();
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (MaxUnlockDifficulty != 0)
		{
			num ^= MaxUnlockDifficulty.GetHashCode();
		}
		if (QuickPassId != 0)
		{
			num ^= QuickPassId.GetHashCode();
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
		if (CurrentSeason != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurrentSeason);
		}
		if (DataSeason != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DataSeason);
		}
		towerDifficulties_.WriteTo(ref output, _repeated_towerDifficulties_codec);
		if (BeginTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EndTime);
		}
		if (MaxUnlockDifficulty != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MaxUnlockDifficulty);
		}
		if (QuickPassId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(QuickPassId);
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
		if (CurrentSeason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentSeason);
		}
		if (DataSeason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DataSeason);
		}
		num += towerDifficulties_.CalculateSize(_repeated_towerDifficulties_codec);
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (MaxUnlockDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxUnlockDifficulty);
		}
		if (QuickPassId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuickPassId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerInfo other)
	{
		if (other != null)
		{
			if (other.CurrentSeason != 0)
			{
				CurrentSeason = other.CurrentSeason;
			}
			if (other.DataSeason != 0)
			{
				DataSeason = other.DataSeason;
			}
			towerDifficulties_.Add((IEnumerable<TowerDifficultyPb>)other.towerDifficulties_);
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.MaxUnlockDifficulty != 0)
			{
				MaxUnlockDifficulty = other.MaxUnlockDifficulty;
			}
			if (other.QuickPassId != 0)
			{
				QuickPassId = other.QuickPassId;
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
				CurrentSeason = input.ReadInt32();
				break;
			case 16u:
				DataSeason = input.ReadInt32();
				break;
			case 26u:
				towerDifficulties_.AddEntriesFrom(ref input, _repeated_towerDifficulties_codec);
				break;
			case 32u:
				BeginTime = input.ReadInt64();
				break;
			case 40u:
				EndTime = input.ReadInt64();
				break;
			case 48u:
				MaxUnlockDifficulty = input.ReadInt32();
				break;
			case 56u:
				QuickPassId = input.ReadInt32();
				break;
			}
		}
	}
}
