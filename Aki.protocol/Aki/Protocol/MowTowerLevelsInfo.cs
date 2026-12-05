using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MowTowerLevelsInfo : IMessage<MowTowerLevelsInfo>, IMessage, IEquatable<MowTowerLevelsInfo>, IDeepCloneable<MowTowerLevelsInfo>, IBufferMessage
{
	private static readonly MessageParser<MowTowerLevelsInfo> _parser = new MessageParser<MowTowerLevelsInfo>((Func<MowTowerLevelsInfo>)(() => new MowTowerLevelsInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelsIdFieldNumber = 1;

	private int levelsId_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int IsUnlockFieldNumber = 3;

	private bool isUnlock_;

	public const int FirstScoreFieldNumber = 4;

	private int firstScore_;

	public const int SecondScoreFieldNumber = 9;

	private int secondScore_;

	public const int LevelRewardStatusFieldNumber = 5;

	private static readonly Codec<int, MowTowerRewardStatus> _map_levelRewardStatus_codec = new Codec<int, MowTowerRewardStatus>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<MowTowerRewardStatus>(16u, (Func<MowTowerRewardStatus, int>)((MowTowerRewardStatus x) => (int)x), (Func<int, MowTowerRewardStatus>)((int x) => (MowTowerRewardStatus)x), MowTowerRewardStatus.CanNoReward), 42u);

	private readonly MapField<int, MowTowerRewardStatus> levelRewardStatus_ = new MapField<int, MowTowerRewardStatus>();

	public const int BuffSelectionFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_buffSelection_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> buffSelection_ = new RepeatedField<int>();

	public const int FirstRoleSelectionFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_firstRoleSelection_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> firstRoleSelection_ = new RepeatedField<int>();

	public const int SecondRoleSelectionFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_secondRoleSelection_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> secondRoleSelection_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MowTowerLevelsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelsId
	{
		get
		{
			return levelsId_;
		}
		set
		{
			levelsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstScore
	{
		get
		{
			return firstScore_;
		}
		set
		{
			firstScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SecondScore
	{
		get
		{
			return secondScore_;
		}
		set
		{
			secondScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, MowTowerRewardStatus> LevelRewardStatus => levelRewardStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BuffSelection => buffSelection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FirstRoleSelection => firstRoleSelection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SecondRoleSelection => secondRoleSelection_;

	public static MowTowerLevelsInfo Create()
	{
		return new MowTowerLevelsInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerLevelsInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerLevelsInfo(MowTowerLevelsInfo other)
		: this()
	{
		levelsId_ = other.levelsId_;
		unlockTime_ = other.unlockTime_;
		isUnlock_ = other.isUnlock_;
		firstScore_ = other.firstScore_;
		secondScore_ = other.secondScore_;
		levelRewardStatus_ = other.levelRewardStatus_.Clone();
		buffSelection_ = other.buffSelection_.Clone();
		firstRoleSelection_ = other.firstRoleSelection_.Clone();
		secondRoleSelection_ = other.secondRoleSelection_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MowTowerLevelsInfo Clone()
	{
		return new MowTowerLevelsInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MowTowerLevelsInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MowTowerLevelsInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelsId != other.LevelsId)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (FirstScore != other.FirstScore)
		{
			return false;
		}
		if (SecondScore != other.SecondScore)
		{
			return false;
		}
		if (!LevelRewardStatus.Equals(other.LevelRewardStatus))
		{
			return false;
		}
		if (!buffSelection_.Equals(other.buffSelection_))
		{
			return false;
		}
		if (!firstRoleSelection_.Equals(other.firstRoleSelection_))
		{
			return false;
		}
		if (!secondRoleSelection_.Equals(other.secondRoleSelection_))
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
		if (LevelsId != 0)
		{
			num ^= LevelsId.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (FirstScore != 0)
		{
			num ^= FirstScore.GetHashCode();
		}
		if (SecondScore != 0)
		{
			num ^= SecondScore.GetHashCode();
		}
		num ^= ((object)LevelRewardStatus).GetHashCode();
		num ^= ((object)buffSelection_).GetHashCode();
		num ^= ((object)firstRoleSelection_).GetHashCode();
		num ^= ((object)secondRoleSelection_).GetHashCode();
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
		if (LevelsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelsId);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsUnlock);
		}
		if (FirstScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FirstScore);
		}
		levelRewardStatus_.WriteTo(ref output, _map_levelRewardStatus_codec);
		buffSelection_.WriteTo(ref output, _repeated_buffSelection_codec);
		firstRoleSelection_.WriteTo(ref output, _repeated_firstRoleSelection_codec);
		secondRoleSelection_.WriteTo(ref output, _repeated_secondRoleSelection_codec);
		if (SecondScore != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(SecondScore);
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
		if (LevelsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelsId);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (FirstScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstScore);
		}
		if (SecondScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SecondScore);
		}
		num += levelRewardStatus_.CalculateSize(_map_levelRewardStatus_codec);
		num += buffSelection_.CalculateSize(_repeated_buffSelection_codec);
		num += firstRoleSelection_.CalculateSize(_repeated_firstRoleSelection_codec);
		num += secondRoleSelection_.CalculateSize(_repeated_secondRoleSelection_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MowTowerLevelsInfo other)
	{
		if (other != null)
		{
			if (other.LevelsId != 0)
			{
				LevelsId = other.LevelsId;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
			}
			if (other.FirstScore != 0)
			{
				FirstScore = other.FirstScore;
			}
			if (other.SecondScore != 0)
			{
				SecondScore = other.SecondScore;
			}
			levelRewardStatus_.MergeFrom((IDictionary<int, MowTowerRewardStatus>)other.levelRewardStatus_);
			buffSelection_.Add((IEnumerable<int>)other.buffSelection_);
			firstRoleSelection_.Add((IEnumerable<int>)other.firstRoleSelection_);
			secondRoleSelection_.Add((IEnumerable<int>)other.secondRoleSelection_);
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
				LevelsId = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			case 24u:
				IsUnlock = input.ReadBool();
				break;
			case 32u:
				FirstScore = input.ReadInt32();
				break;
			case 42u:
				levelRewardStatus_.AddEntriesFrom(ref input, _map_levelRewardStatus_codec);
				break;
			case 48u:
			case 50u:
				buffSelection_.AddEntriesFrom(ref input, _repeated_buffSelection_codec);
				break;
			case 56u:
			case 58u:
				firstRoleSelection_.AddEntriesFrom(ref input, _repeated_firstRoleSelection_codec);
				break;
			case 64u:
			case 66u:
				secondRoleSelection_.AddEntriesFrom(ref input, _repeated_secondRoleSelection_codec);
				break;
			case 72u:
				SecondScore = input.ReadInt32();
				break;
			}
		}
	}
}
