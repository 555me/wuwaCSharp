using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AdventureManualResponse)]
public sealed class AdventureManualResponse : IMessage<AdventureManualResponse>, IMessage, IEquatable<AdventureManualResponse>, IDeepCloneable<AdventureManualResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 7;

	private ErrorCode code_;

	public const int AdventureManualDataFieldNumber = 14;

	private AdventureManualData adventureManualData_;

	public const int DetectionTargetFieldNumber = 15;

	private static readonly FieldCodec<DetectionTarget> _repeated_detectionTarget_codec = FieldCodec.ForMessage<DetectionTarget>(122u, Aki.Protocol.DetectionTarget.Parser);

	private readonly RepeatedField<DetectionTarget> detectionTarget_ = new RepeatedField<DetectionTarget>();

	public const int AdventureRewardDataFieldNumber = 4;

	private static readonly FieldCodec<AdventureRewardData> _repeated_adventureRewardData_codec = FieldCodec.ForMessage<AdventureRewardData>(34u, Aki.Protocol.AdventureRewardData.Parser);

	private readonly RepeatedField<AdventureRewardData> adventureRewardData_ = new RepeatedField<AdventureRewardData>();

	public const int DetectionUnlocksFieldNumber = 2;

	private DetectionUnlock detectionUnlocks_;

	public const int NowSelectDetectionTargetFieldNumber = 12;

	private SelectDetectionTarget nowSelectDetectionTarget_;

	public const int SlientFirstAwardMapFieldNumber = 8;

	private static readonly Codec<int, SlientFirstAwardState> _map_slientFirstAwardMap_codec = new Codec<int, SlientFirstAwardState>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<SlientFirstAwardState>(16u, (Func<SlientFirstAwardState, int>)((SlientFirstAwardState x) => (int)x), (Func<int, SlientFirstAwardState>)((int x) => (SlientFirstAwardState)x), SlientFirstAwardState.NotUnlock), 66u);

	private readonly MapField<int, SlientFirstAwardState> slientFirstAwardMap_ = new MapField<int, SlientFirstAwardState>();

	public const int SilenceAreaConfigsFieldNumber = 11;

	private static readonly FieldCodec<AdventureDetectionConfig> _repeated_silenceAreaConfigs_codec = FieldCodec.ForMessage<AdventureDetectionConfig>(90u, AdventureDetectionConfig.Parser);

	private readonly RepeatedField<AdventureDetectionConfig> silenceAreaConfigs_ = new RepeatedField<AdventureDetectionConfig>();

	public const int DungeonDetectionConfigsFieldNumber = 6;

	private static readonly FieldCodec<AdventureDetectionConfig> _repeated_dungeonDetectionConfigs_codec = FieldCodec.ForMessage<AdventureDetectionConfig>(50u, AdventureDetectionConfig.Parser);

	private readonly RepeatedField<AdventureDetectionConfig> dungeonDetectionConfigs_ = new RepeatedField<AdventureDetectionConfig>();

	public const int PreOpenDungeonDetectionsFieldNumber = 10;

	private static readonly FieldCodec<PreOpenDetections> _repeated_preOpenDungeonDetections_codec = FieldCodec.ForMessage<PreOpenDetections>(82u, PreOpenDetections.Parser);

	private readonly RepeatedField<PreOpenDetections> preOpenDungeonDetections_ = new RepeatedField<PreOpenDetections>();

	public const int PreOpenSilenceAreaDetectionsFieldNumber = 5;

	private static readonly FieldCodec<PreOpenDetections> _repeated_preOpenSilenceAreaDetections_codec = FieldCodec.ForMessage<PreOpenDetections>(42u, PreOpenDetections.Parser);

	private readonly RepeatedField<PreOpenDetections> preOpenSilenceAreaDetections_ = new RepeatedField<PreOpenDetections>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureManualData AdventureManualData
	{
		get
		{
			return adventureManualData_;
		}
		set
		{
			adventureManualData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DetectionTarget> DetectionTarget => detectionTarget_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AdventureRewardData> AdventureRewardData => adventureRewardData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionUnlock DetectionUnlocks
	{
		get
		{
			return detectionUnlocks_;
		}
		set
		{
			detectionUnlocks_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectDetectionTarget NowSelectDetectionTarget
	{
		get
		{
			return nowSelectDetectionTarget_;
		}
		set
		{
			nowSelectDetectionTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, SlientFirstAwardState> SlientFirstAwardMap => slientFirstAwardMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AdventureDetectionConfig> SilenceAreaConfigs => silenceAreaConfigs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AdventureDetectionConfig> DungeonDetectionConfigs => dungeonDetectionConfigs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PreOpenDetections> PreOpenDungeonDetections => preOpenDungeonDetections_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PreOpenDetections> PreOpenSilenceAreaDetections => preOpenSilenceAreaDetections_;

	public static AdventureManualResponse Create()
	{
		return new AdventureManualResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureManualResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureManualResponse(AdventureManualResponse other)
		: this()
	{
		code_ = other.code_;
		adventureManualData_ = ((other.adventureManualData_ != null) ? other.adventureManualData_.Clone() : null);
		detectionTarget_ = other.detectionTarget_.Clone();
		adventureRewardData_ = other.adventureRewardData_.Clone();
		detectionUnlocks_ = ((other.detectionUnlocks_ != null) ? other.detectionUnlocks_.Clone() : null);
		nowSelectDetectionTarget_ = ((other.nowSelectDetectionTarget_ != null) ? other.nowSelectDetectionTarget_.Clone() : null);
		slientFirstAwardMap_ = other.slientFirstAwardMap_.Clone();
		silenceAreaConfigs_ = other.silenceAreaConfigs_.Clone();
		dungeonDetectionConfigs_ = other.dungeonDetectionConfigs_.Clone();
		preOpenDungeonDetections_ = other.preOpenDungeonDetections_.Clone();
		preOpenSilenceAreaDetections_ = other.preOpenSilenceAreaDetections_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureManualResponse Clone()
	{
		return new AdventureManualResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AdventureManualResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AdventureManualResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (!object.Equals(AdventureManualData, other.AdventureManualData))
		{
			return false;
		}
		if (!detectionTarget_.Equals(other.detectionTarget_))
		{
			return false;
		}
		if (!adventureRewardData_.Equals(other.adventureRewardData_))
		{
			return false;
		}
		if (!object.Equals(DetectionUnlocks, other.DetectionUnlocks))
		{
			return false;
		}
		if (!object.Equals(NowSelectDetectionTarget, other.NowSelectDetectionTarget))
		{
			return false;
		}
		if (!SlientFirstAwardMap.Equals(other.SlientFirstAwardMap))
		{
			return false;
		}
		if (!silenceAreaConfigs_.Equals(other.silenceAreaConfigs_))
		{
			return false;
		}
		if (!dungeonDetectionConfigs_.Equals(other.dungeonDetectionConfigs_))
		{
			return false;
		}
		if (!preOpenDungeonDetections_.Equals(other.preOpenDungeonDetections_))
		{
			return false;
		}
		if (!preOpenSilenceAreaDetections_.Equals(other.preOpenSilenceAreaDetections_))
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (adventureManualData_ != null)
		{
			num ^= AdventureManualData.GetHashCode();
		}
		num ^= ((object)detectionTarget_).GetHashCode();
		num ^= ((object)adventureRewardData_).GetHashCode();
		if (detectionUnlocks_ != null)
		{
			num ^= DetectionUnlocks.GetHashCode();
		}
		if (nowSelectDetectionTarget_ != null)
		{
			num ^= NowSelectDetectionTarget.GetHashCode();
		}
		num ^= ((object)SlientFirstAwardMap).GetHashCode();
		num ^= ((object)silenceAreaConfigs_).GetHashCode();
		num ^= ((object)dungeonDetectionConfigs_).GetHashCode();
		num ^= ((object)preOpenDungeonDetections_).GetHashCode();
		num ^= ((object)preOpenSilenceAreaDetections_).GetHashCode();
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
		if (detectionUnlocks_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)DetectionUnlocks);
		}
		adventureRewardData_.WriteTo(ref output, _repeated_adventureRewardData_codec);
		preOpenSilenceAreaDetections_.WriteTo(ref output, _repeated_preOpenSilenceAreaDetections_codec);
		dungeonDetectionConfigs_.WriteTo(ref output, _repeated_dungeonDetectionConfigs_codec);
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)Code);
		}
		slientFirstAwardMap_.WriteTo(ref output, _map_slientFirstAwardMap_codec);
		preOpenDungeonDetections_.WriteTo(ref output, _repeated_preOpenDungeonDetections_codec);
		silenceAreaConfigs_.WriteTo(ref output, _repeated_silenceAreaConfigs_codec);
		if (nowSelectDetectionTarget_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)NowSelectDetectionTarget);
		}
		if (adventureManualData_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)AdventureManualData);
		}
		detectionTarget_.WriteTo(ref output, _repeated_detectionTarget_codec);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (adventureManualData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AdventureManualData);
		}
		num += detectionTarget_.CalculateSize(_repeated_detectionTarget_codec);
		num += adventureRewardData_.CalculateSize(_repeated_adventureRewardData_codec);
		if (detectionUnlocks_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DetectionUnlocks);
		}
		if (nowSelectDetectionTarget_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NowSelectDetectionTarget);
		}
		num += slientFirstAwardMap_.CalculateSize(_map_slientFirstAwardMap_codec);
		num += silenceAreaConfigs_.CalculateSize(_repeated_silenceAreaConfigs_codec);
		num += dungeonDetectionConfigs_.CalculateSize(_repeated_dungeonDetectionConfigs_codec);
		num += preOpenDungeonDetections_.CalculateSize(_repeated_preOpenDungeonDetections_codec);
		num += preOpenSilenceAreaDetections_.CalculateSize(_repeated_preOpenSilenceAreaDetections_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AdventureManualResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
		}
		if (other.adventureManualData_ != null)
		{
			if (adventureManualData_ == null)
			{
				AdventureManualData = new AdventureManualData();
			}
			AdventureManualData.MergeFrom(other.AdventureManualData);
		}
		detectionTarget_.Add((IEnumerable<DetectionTarget>)other.detectionTarget_);
		adventureRewardData_.Add((IEnumerable<AdventureRewardData>)other.adventureRewardData_);
		if (other.detectionUnlocks_ != null)
		{
			if (detectionUnlocks_ == null)
			{
				DetectionUnlocks = new DetectionUnlock();
			}
			DetectionUnlocks.MergeFrom(other.DetectionUnlocks);
		}
		if (other.nowSelectDetectionTarget_ != null)
		{
			if (nowSelectDetectionTarget_ == null)
			{
				NowSelectDetectionTarget = new SelectDetectionTarget();
			}
			NowSelectDetectionTarget.MergeFrom(other.NowSelectDetectionTarget);
		}
		slientFirstAwardMap_.MergeFrom((IDictionary<int, SlientFirstAwardState>)other.slientFirstAwardMap_);
		silenceAreaConfigs_.Add((IEnumerable<AdventureDetectionConfig>)other.silenceAreaConfigs_);
		dungeonDetectionConfigs_.Add((IEnumerable<AdventureDetectionConfig>)other.dungeonDetectionConfigs_);
		preOpenDungeonDetections_.Add((IEnumerable<PreOpenDetections>)other.preOpenDungeonDetections_);
		preOpenSilenceAreaDetections_.Add((IEnumerable<PreOpenDetections>)other.preOpenSilenceAreaDetections_);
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
			case 18u:
				if (detectionUnlocks_ == null)
				{
					DetectionUnlocks = new DetectionUnlock();
				}
				input.ReadMessage((IMessage)(object)DetectionUnlocks);
				break;
			case 34u:
				adventureRewardData_.AddEntriesFrom(ref input, _repeated_adventureRewardData_codec);
				break;
			case 42u:
				preOpenSilenceAreaDetections_.AddEntriesFrom(ref input, _repeated_preOpenSilenceAreaDetections_codec);
				break;
			case 50u:
				dungeonDetectionConfigs_.AddEntriesFrom(ref input, _repeated_dungeonDetectionConfigs_codec);
				break;
			case 56u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 66u:
				slientFirstAwardMap_.AddEntriesFrom(ref input, _map_slientFirstAwardMap_codec);
				break;
			case 82u:
				preOpenDungeonDetections_.AddEntriesFrom(ref input, _repeated_preOpenDungeonDetections_codec);
				break;
			case 90u:
				silenceAreaConfigs_.AddEntriesFrom(ref input, _repeated_silenceAreaConfigs_codec);
				break;
			case 98u:
				if (nowSelectDetectionTarget_ == null)
				{
					NowSelectDetectionTarget = new SelectDetectionTarget();
				}
				input.ReadMessage((IMessage)(object)NowSelectDetectionTarget);
				break;
			case 114u:
				if (adventureManualData_ == null)
				{
					AdventureManualData = new AdventureManualData();
				}
				input.ReadMessage((IMessage)(object)AdventureManualData);
				break;
			case 122u:
				detectionTarget_.AddEntriesFrom(ref input, _repeated_detectionTarget_codec);
				break;
			}
		}
	}
}
