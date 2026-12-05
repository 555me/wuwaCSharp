using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SpringFestivalActivityInfo : IMessage<SpringFestivalActivityInfo>, IMessage, IEquatable<SpringFestivalActivityInfo>, IDeepCloneable<SpringFestivalActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AreaInfosFieldNumber = 1;

	private static readonly FieldCodec<AreaInfo> _repeated_areaInfos_codec = FieldCodec.ForMessage<AreaInfo>(10u, AreaInfo.Parser);

	private readonly RepeatedField<AreaInfo> areaInfos_ = new RepeatedField<AreaInfo>();

	public const int UnlockFurnituresFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_unlockFurnitures_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> unlockFurnitures_ = new RepeatedField<int>();

	public const int DrinkMixDataFieldNumber = 3;

	private DrinkMixData drinkMixData_;

	public const int OneBrochureInfosFieldNumber = 4;

	private static readonly FieldCodec<OneBrochureInfo> _repeated_oneBrochureInfos_codec = FieldCodec.ForMessage<OneBrochureInfo>(34u, OneBrochureInfo.Parser);

	private readonly RepeatedField<OneBrochureInfo> oneBrochureInfos_ = new RepeatedField<OneBrochureInfo>();

	public const int JokerLevelInfosFieldNumber = 5;

	private static readonly FieldCodec<GuessJokerLevelInfo> _repeated_jokerLevelInfos_codec = FieldCodec.ForMessage<GuessJokerLevelInfo>(42u, GuessJokerLevelInfo.Parser);

	private readonly RepeatedField<GuessJokerLevelInfo> jokerLevelInfos_ = new RepeatedField<GuessJokerLevelInfo>();

	public const int ConditionTasksFieldNumber = 6;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(50u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int SpringFunctionIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_springFunctionIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> springFunctionIds_ = new RepeatedField<int>();

	public const int RewardScoreIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_rewardScoreIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> rewardScoreIds_ = new RepeatedField<int>();

	public const int RewardLevelIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_rewardLevelIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> rewardLevelIds_ = new RepeatedField<int>();

	public const int AtmosphereFieldNumber = 10;

	private int atmosphere_;

	public const int AtmosphereLevelFieldNumber = 11;

	private int atmosphereLevel_;

	public const int SpringSkipEntriesFieldNumber = 12;

	private static readonly FieldCodec<SpringSkipEntry> _repeated_springSkipEntries_codec = FieldCodec.ForMessage<SpringSkipEntry>(98u, SpringSkipEntry.Parser);

	private readonly RepeatedField<SpringSkipEntry> springSkipEntries_ = new RepeatedField<SpringSkipEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AreaInfo> AreaInfos => areaInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockFurnitures => unlockFurnitures_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DrinkMixData DrinkMixData
	{
		get
		{
			return drinkMixData_;
		}
		set
		{
			drinkMixData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneBrochureInfo> OneBrochureInfos => oneBrochureInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GuessJokerLevelInfo> JokerLevelInfos => jokerLevelInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SpringFunctionIds => springFunctionIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardScoreIds => rewardScoreIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardLevelIds => rewardLevelIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Atmosphere
	{
		get
		{
			return atmosphere_;
		}
		set
		{
			atmosphere_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AtmosphereLevel
	{
		get
		{
			return atmosphereLevel_;
		}
		set
		{
			atmosphereLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SpringSkipEntry> SpringSkipEntries => springSkipEntries_;

	public static SpringFestivalActivityInfo Create()
	{
		return new SpringFestivalActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalActivityInfo(SpringFestivalActivityInfo other)
		: this()
	{
		areaInfos_ = other.areaInfos_.Clone();
		unlockFurnitures_ = other.unlockFurnitures_.Clone();
		drinkMixData_ = ((other.drinkMixData_ != null) ? other.drinkMixData_.Clone() : null);
		oneBrochureInfos_ = other.oneBrochureInfos_.Clone();
		jokerLevelInfos_ = other.jokerLevelInfos_.Clone();
		conditionTasks_ = other.conditionTasks_.Clone();
		springFunctionIds_ = other.springFunctionIds_.Clone();
		rewardScoreIds_ = other.rewardScoreIds_.Clone();
		rewardLevelIds_ = other.rewardLevelIds_.Clone();
		atmosphere_ = other.atmosphere_;
		atmosphereLevel_ = other.atmosphereLevel_;
		springSkipEntries_ = other.springSkipEntries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpringFestivalActivityInfo Clone()
	{
		return new SpringFestivalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SpringFestivalActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SpringFestivalActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!areaInfos_.Equals(other.areaInfos_))
		{
			return false;
		}
		if (!unlockFurnitures_.Equals(other.unlockFurnitures_))
		{
			return false;
		}
		if (!object.Equals(DrinkMixData, other.DrinkMixData))
		{
			return false;
		}
		if (!oneBrochureInfos_.Equals(other.oneBrochureInfos_))
		{
			return false;
		}
		if (!jokerLevelInfos_.Equals(other.jokerLevelInfos_))
		{
			return false;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (!springFunctionIds_.Equals(other.springFunctionIds_))
		{
			return false;
		}
		if (!rewardScoreIds_.Equals(other.rewardScoreIds_))
		{
			return false;
		}
		if (!rewardLevelIds_.Equals(other.rewardLevelIds_))
		{
			return false;
		}
		if (Atmosphere != other.Atmosphere)
		{
			return false;
		}
		if (AtmosphereLevel != other.AtmosphereLevel)
		{
			return false;
		}
		if (!springSkipEntries_.Equals(other.springSkipEntries_))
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
		num ^= ((object)areaInfos_).GetHashCode();
		num ^= ((object)unlockFurnitures_).GetHashCode();
		if (drinkMixData_ != null)
		{
			num ^= DrinkMixData.GetHashCode();
		}
		num ^= ((object)oneBrochureInfos_).GetHashCode();
		num ^= ((object)jokerLevelInfos_).GetHashCode();
		num ^= ((object)conditionTasks_).GetHashCode();
		num ^= ((object)springFunctionIds_).GetHashCode();
		num ^= ((object)rewardScoreIds_).GetHashCode();
		num ^= ((object)rewardLevelIds_).GetHashCode();
		if (Atmosphere != 0)
		{
			num ^= Atmosphere.GetHashCode();
		}
		if (AtmosphereLevel != 0)
		{
			num ^= AtmosphereLevel.GetHashCode();
		}
		num ^= ((object)springSkipEntries_).GetHashCode();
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
		areaInfos_.WriteTo(ref output, _repeated_areaInfos_codec);
		unlockFurnitures_.WriteTo(ref output, _repeated_unlockFurnitures_codec);
		if (drinkMixData_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)DrinkMixData);
		}
		oneBrochureInfos_.WriteTo(ref output, _repeated_oneBrochureInfos_codec);
		jokerLevelInfos_.WriteTo(ref output, _repeated_jokerLevelInfos_codec);
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		springFunctionIds_.WriteTo(ref output, _repeated_springFunctionIds_codec);
		rewardScoreIds_.WriteTo(ref output, _repeated_rewardScoreIds_codec);
		rewardLevelIds_.WriteTo(ref output, _repeated_rewardLevelIds_codec);
		if (Atmosphere != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Atmosphere);
		}
		if (AtmosphereLevel != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(AtmosphereLevel);
		}
		springSkipEntries_.WriteTo(ref output, _repeated_springSkipEntries_codec);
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
		num += areaInfos_.CalculateSize(_repeated_areaInfos_codec);
		num += unlockFurnitures_.CalculateSize(_repeated_unlockFurnitures_codec);
		if (drinkMixData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DrinkMixData);
		}
		num += oneBrochureInfos_.CalculateSize(_repeated_oneBrochureInfos_codec);
		num += jokerLevelInfos_.CalculateSize(_repeated_jokerLevelInfos_codec);
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		num += springFunctionIds_.CalculateSize(_repeated_springFunctionIds_codec);
		num += rewardScoreIds_.CalculateSize(_repeated_rewardScoreIds_codec);
		num += rewardLevelIds_.CalculateSize(_repeated_rewardLevelIds_codec);
		if (Atmosphere != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Atmosphere);
		}
		if (AtmosphereLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AtmosphereLevel);
		}
		num += springSkipEntries_.CalculateSize(_repeated_springSkipEntries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SpringFestivalActivityInfo other)
	{
		if (other == null)
		{
			return;
		}
		areaInfos_.Add((IEnumerable<AreaInfo>)other.areaInfos_);
		unlockFurnitures_.Add((IEnumerable<int>)other.unlockFurnitures_);
		if (other.drinkMixData_ != null)
		{
			if (drinkMixData_ == null)
			{
				DrinkMixData = new DrinkMixData();
			}
			DrinkMixData.MergeFrom(other.DrinkMixData);
		}
		oneBrochureInfos_.Add((IEnumerable<OneBrochureInfo>)other.oneBrochureInfos_);
		jokerLevelInfos_.Add((IEnumerable<GuessJokerLevelInfo>)other.jokerLevelInfos_);
		conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
		springFunctionIds_.Add((IEnumerable<int>)other.springFunctionIds_);
		rewardScoreIds_.Add((IEnumerable<int>)other.rewardScoreIds_);
		rewardLevelIds_.Add((IEnumerable<int>)other.rewardLevelIds_);
		if (other.Atmosphere != 0)
		{
			Atmosphere = other.Atmosphere;
		}
		if (other.AtmosphereLevel != 0)
		{
			AtmosphereLevel = other.AtmosphereLevel;
		}
		springSkipEntries_.Add((IEnumerable<SpringSkipEntry>)other.springSkipEntries_);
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
				areaInfos_.AddEntriesFrom(ref input, _repeated_areaInfos_codec);
				break;
			case 16u:
			case 18u:
				unlockFurnitures_.AddEntriesFrom(ref input, _repeated_unlockFurnitures_codec);
				break;
			case 26u:
				if (drinkMixData_ == null)
				{
					DrinkMixData = new DrinkMixData();
				}
				input.ReadMessage((IMessage)(object)DrinkMixData);
				break;
			case 34u:
				oneBrochureInfos_.AddEntriesFrom(ref input, _repeated_oneBrochureInfos_codec);
				break;
			case 42u:
				jokerLevelInfos_.AddEntriesFrom(ref input, _repeated_jokerLevelInfos_codec);
				break;
			case 50u:
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 56u:
			case 58u:
				springFunctionIds_.AddEntriesFrom(ref input, _repeated_springFunctionIds_codec);
				break;
			case 64u:
			case 66u:
				rewardScoreIds_.AddEntriesFrom(ref input, _repeated_rewardScoreIds_codec);
				break;
			case 72u:
			case 74u:
				rewardLevelIds_.AddEntriesFrom(ref input, _repeated_rewardLevelIds_codec);
				break;
			case 80u:
				Atmosphere = input.ReadInt32();
				break;
			case 88u:
				AtmosphereLevel = input.ReadInt32();
				break;
			case 98u:
				springSkipEntries_.AddEntriesFrom(ref input, _repeated_springSkipEntries_codec);
				break;
			}
		}
	}
}
