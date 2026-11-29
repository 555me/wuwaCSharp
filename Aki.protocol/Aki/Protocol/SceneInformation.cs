using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneInformation : IMessage<SceneInformation>, IMessage, IEquatable<SceneInformation>, IDeepCloneable<SceneInformation>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SceneIdFieldNumber = 1;

	private string sceneId_ = "";

	public const int InstanceIdFieldNumber = 2;

	private int instanceId_;

	public const int OwnerIdFieldNumber = 3;

	private int ownerId_;

	public const int PlayerInfosFieldNumber = 4;

	private static readonly FieldCodec<ScenePlayerInformation> _repeated_playerInfos_codec = FieldCodec.ForMessage<ScenePlayerInformation>(34u, ScenePlayerInformation.Parser);

	private readonly RepeatedField<ScenePlayerInformation> playerInfos_ = new RepeatedField<ScenePlayerInformation>();

	public const int DynamicEntityListFieldNumber = 5;

	private static readonly FieldCodec<DynamicEntityInformation> _repeated_dynamicEntityList_codec = FieldCodec.ForMessage<DynamicEntityInformation>(42u, DynamicEntityInformation.Parser);

	private readonly RepeatedField<DynamicEntityInformation> dynamicEntityList_ = new RepeatedField<DynamicEntityInformation>();

	public const int BlackboardParamsFieldNumber = 6;

	private static readonly FieldCodec<BlackboardParam> _repeated_blackboardParams_codec = FieldCodec.ForMessage<BlackboardParam>(50u, BlackboardParam.Parser);

	private readonly RepeatedField<BlackboardParam> blackboardParams_ = new RepeatedField<BlackboardParam>();

	public const int EndTimeFieldNumber = 8;

	private long endTime_;

	public const int AoiDataFieldNumber = 11;

	private PlayerSceneAoiData aoiData_;

	public const int OwnerFinishMingSuGensFieldNumber = 12;

	private static readonly FieldCodec<long> _repeated_ownerFinishMingSuGens_codec = FieldCodec.ForInt64(98u);

	private readonly RepeatedField<long> ownerFinishMingSuGens_ = new RepeatedField<long>();

	public const int ModeFieldNumber = 13;

	private SceneMode mode_;

	public const int TimeInfoFieldNumber = 14;

	private SceneTimeInfo timeInfo_;

	public const int HostFogIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_hostFogIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> hostFogIds_ = new RepeatedField<int>();

	public const int LoadedSubLevelsFieldNumber = 16;

	private static readonly FieldCodec<string> _repeated_loadedSubLevels_codec = FieldCodec.ForString(130u);

	private readonly RepeatedField<string> loadedSubLevels_ = new RepeatedField<string>();

	public const int AreaStatesFieldNumber = 17;

	private static readonly FieldCodec<SceneAreaState> _repeated_areaStates_codec = FieldCodec.ForMessage<SceneAreaState>(138u, SceneAreaState.Parser);

	private readonly RepeatedField<SceneAreaState> areaStates_ = new RepeatedField<SceneAreaState>();

	public const int ResetPointEntityIdFieldNumber = 18;

	private int resetPointEntityId_;

	public const int DataLayersFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_dataLayers_codec = FieldCodec.ForInt32(154u);

	private readonly RepeatedField<int> dataLayers_ = new RepeatedField<int>();

	public const int AreaMpcFieldNumber = 20;

	private static readonly Codec<int, int> _map_areaMpc_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 162u);

	private readonly MapField<int, int> areaMpc_ = new MapField<int, int>();

	public const int CurContextIdFieldNumber = 21;

	private long curContextId_;

	public const int AudioStatesFieldNumber = 23;

	private static readonly FieldCodec<AudioStatePb> _repeated_audioStates_codec = FieldCodec.ForMessage<AudioStatePb>(186u, AudioStatePb.Parser);

	private readonly RepeatedField<AudioStatePb> audioStates_ = new RepeatedField<AudioStatePb>();

	public const int SceneEntityIdFieldNumber = 24;

	private long sceneEntityId_;

	public const int SceneTraceIdFieldNumber = 25;

	private long sceneTraceId_;

	public const int HideSubLevelsFieldNumber = 26;

	private static readonly FieldCodec<string> _repeated_hideSubLevels_codec = FieldCodec.ForString(210u);

	private readonly RepeatedField<string> hideSubLevels_ = new RepeatedField<string>();

	public const int LastHighLevelAreaFieldNumber = 27;

	private int lastHighLevelArea_;

	public const int EnableRoadsFieldNumber = 28;

	private static readonly FieldCodec<int> _repeated_enableRoads_codec = FieldCodec.ForInt32(226u);

	private readonly RepeatedField<int> enableRoads_ = new RepeatedField<int>();

	public const int SeasonIdFieldNumber = 29;

	private int seasonId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SceneId
	{
		get
		{
			return sceneId_;
		}
		set
		{
			sceneId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstanceId
	{
		get
		{
			return instanceId_;
		}
		set
		{
			instanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerId
	{
		get
		{
			return ownerId_;
		}
		set
		{
			ownerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ScenePlayerInformation> PlayerInfos => playerInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DynamicEntityInformation> DynamicEntityList => dynamicEntityList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BlackboardParam> BlackboardParams => blackboardParams_;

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
	public PlayerSceneAoiData AoiData
	{
		get
		{
			return aoiData_;
		}
		set
		{
			aoiData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> OwnerFinishMingSuGens => ownerFinishMingSuGens_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneMode Mode
	{
		get
		{
			return mode_;
		}
		set
		{
			mode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneTimeInfo TimeInfo
	{
		get
		{
			return timeInfo_;
		}
		set
		{
			timeInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> HostFogIds => hostFogIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> LoadedSubLevels => loadedSubLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneAreaState> AreaStates => areaStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ResetPointEntityId
	{
		get
		{
			return resetPointEntityId_;
		}
		set
		{
			resetPointEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DataLayers => dataLayers_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> AreaMpc => areaMpc_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurContextId
	{
		get
		{
			return curContextId_;
		}
		set
		{
			curContextId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AudioStatePb> AudioStates => audioStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SceneEntityId
	{
		get
		{
			return sceneEntityId_;
		}
		set
		{
			sceneEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SceneTraceId
	{
		get
		{
			return sceneTraceId_;
		}
		set
		{
			sceneTraceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> HideSubLevels => hideSubLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastHighLevelArea
	{
		get
		{
			return lastHighLevelArea_;
		}
		set
		{
			lastHighLevelArea_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EnableRoads => enableRoads_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	public static SceneInformation Create()
	{
		return new SceneInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneInformation(SceneInformation other)
		: this()
	{
		sceneId_ = other.sceneId_;
		instanceId_ = other.instanceId_;
		ownerId_ = other.ownerId_;
		playerInfos_ = other.playerInfos_.Clone();
		dynamicEntityList_ = other.dynamicEntityList_.Clone();
		blackboardParams_ = other.blackboardParams_.Clone();
		endTime_ = other.endTime_;
		aoiData_ = ((other.aoiData_ != null) ? other.aoiData_.Clone() : null);
		ownerFinishMingSuGens_ = other.ownerFinishMingSuGens_.Clone();
		mode_ = other.mode_;
		timeInfo_ = ((other.timeInfo_ != null) ? other.timeInfo_.Clone() : null);
		hostFogIds_ = other.hostFogIds_.Clone();
		loadedSubLevels_ = other.loadedSubLevels_.Clone();
		areaStates_ = other.areaStates_.Clone();
		resetPointEntityId_ = other.resetPointEntityId_;
		dataLayers_ = other.dataLayers_.Clone();
		areaMpc_ = other.areaMpc_.Clone();
		curContextId_ = other.curContextId_;
		audioStates_ = other.audioStates_.Clone();
		sceneEntityId_ = other.sceneEntityId_;
		sceneTraceId_ = other.sceneTraceId_;
		hideSubLevels_ = other.hideSubLevels_.Clone();
		lastHighLevelArea_ = other.lastHighLevelArea_;
		enableRoads_ = other.enableRoads_.Clone();
		seasonId_ = other.seasonId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneInformation Clone()
	{
		return new SceneInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneInformation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SceneId != other.SceneId)
		{
			return false;
		}
		if (InstanceId != other.InstanceId)
		{
			return false;
		}
		if (OwnerId != other.OwnerId)
		{
			return false;
		}
		if (!playerInfos_.Equals(other.playerInfos_))
		{
			return false;
		}
		if (!dynamicEntityList_.Equals(other.dynamicEntityList_))
		{
			return false;
		}
		if (!blackboardParams_.Equals(other.blackboardParams_))
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (!object.Equals(AoiData, other.AoiData))
		{
			return false;
		}
		if (!ownerFinishMingSuGens_.Equals(other.ownerFinishMingSuGens_))
		{
			return false;
		}
		if (Mode != other.Mode)
		{
			return false;
		}
		if (!object.Equals(TimeInfo, other.TimeInfo))
		{
			return false;
		}
		if (!hostFogIds_.Equals(other.hostFogIds_))
		{
			return false;
		}
		if (!loadedSubLevels_.Equals(other.loadedSubLevels_))
		{
			return false;
		}
		if (!areaStates_.Equals(other.areaStates_))
		{
			return false;
		}
		if (ResetPointEntityId != other.ResetPointEntityId)
		{
			return false;
		}
		if (!dataLayers_.Equals(other.dataLayers_))
		{
			return false;
		}
		if (!AreaMpc.Equals(other.AreaMpc))
		{
			return false;
		}
		if (CurContextId != other.CurContextId)
		{
			return false;
		}
		if (!audioStates_.Equals(other.audioStates_))
		{
			return false;
		}
		if (SceneEntityId != other.SceneEntityId)
		{
			return false;
		}
		if (SceneTraceId != other.SceneTraceId)
		{
			return false;
		}
		if (!hideSubLevels_.Equals(other.hideSubLevels_))
		{
			return false;
		}
		if (LastHighLevelArea != other.LastHighLevelArea)
		{
			return false;
		}
		if (!enableRoads_.Equals(other.enableRoads_))
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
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
		if (SceneId.Length != 0)
		{
			num ^= SceneId.GetHashCode();
		}
		if (InstanceId != 0)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (OwnerId != 0)
		{
			num ^= OwnerId.GetHashCode();
		}
		num ^= ((object)playerInfos_).GetHashCode();
		num ^= ((object)dynamicEntityList_).GetHashCode();
		num ^= ((object)blackboardParams_).GetHashCode();
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (aoiData_ != null)
		{
			num ^= AoiData.GetHashCode();
		}
		num ^= ((object)ownerFinishMingSuGens_).GetHashCode();
		if (Mode != SceneMode.Single)
		{
			num ^= Mode.GetHashCode();
		}
		if (timeInfo_ != null)
		{
			num ^= TimeInfo.GetHashCode();
		}
		num ^= ((object)hostFogIds_).GetHashCode();
		num ^= ((object)loadedSubLevels_).GetHashCode();
		num ^= ((object)areaStates_).GetHashCode();
		if (ResetPointEntityId != 0)
		{
			num ^= ResetPointEntityId.GetHashCode();
		}
		num ^= ((object)dataLayers_).GetHashCode();
		num ^= ((object)AreaMpc).GetHashCode();
		if (CurContextId != 0L)
		{
			num ^= CurContextId.GetHashCode();
		}
		num ^= ((object)audioStates_).GetHashCode();
		if (SceneEntityId != 0L)
		{
			num ^= SceneEntityId.GetHashCode();
		}
		if (SceneTraceId != 0L)
		{
			num ^= SceneTraceId.GetHashCode();
		}
		num ^= ((object)hideSubLevels_).GetHashCode();
		if (LastHighLevelArea != 0)
		{
			num ^= LastHighLevelArea.GetHashCode();
		}
		num ^= ((object)enableRoads_).GetHashCode();
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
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
		if (SceneId.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(SceneId);
		}
		if (InstanceId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(InstanceId);
		}
		if (OwnerId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(OwnerId);
		}
		playerInfos_.WriteTo(ref output, _repeated_playerInfos_codec);
		dynamicEntityList_.WriteTo(ref output, _repeated_dynamicEntityList_codec);
		blackboardParams_.WriteTo(ref output, _repeated_blackboardParams_codec);
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(EndTime);
		}
		if (aoiData_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)AoiData);
		}
		ownerFinishMingSuGens_.WriteTo(ref output, _repeated_ownerFinishMingSuGens_codec);
		if (Mode != SceneMode.Single)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)Mode);
		}
		if (timeInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)TimeInfo);
		}
		hostFogIds_.WriteTo(ref output, _repeated_hostFogIds_codec);
		loadedSubLevels_.WriteTo(ref output, _repeated_loadedSubLevels_codec);
		areaStates_.WriteTo(ref output, _repeated_areaStates_codec);
		if (ResetPointEntityId != 0)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt32(ResetPointEntityId);
		}
		dataLayers_.WriteTo(ref output, _repeated_dataLayers_codec);
		areaMpc_.WriteTo(ref output, _map_areaMpc_codec);
		if (CurContextId != 0L)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteInt64(CurContextId);
		}
		audioStates_.WriteTo(ref output, _repeated_audioStates_codec);
		if (SceneEntityId != 0L)
		{
			output.WriteRawTag((byte)192, (byte)1);
			output.WriteInt64(SceneEntityId);
		}
		if (SceneTraceId != 0L)
		{
			output.WriteRawTag((byte)200, (byte)1);
			output.WriteInt64(SceneTraceId);
		}
		hideSubLevels_.WriteTo(ref output, _repeated_hideSubLevels_codec);
		if (LastHighLevelArea != 0)
		{
			output.WriteRawTag((byte)216, (byte)1);
			output.WriteInt32(LastHighLevelArea);
		}
		enableRoads_.WriteTo(ref output, _repeated_enableRoads_codec);
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)232, (byte)1);
			output.WriteInt32(SeasonId);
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
		if (SceneId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneId);
		}
		if (InstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceId);
		}
		if (OwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerId);
		}
		num += playerInfos_.CalculateSize(_repeated_playerInfos_codec);
		num += dynamicEntityList_.CalculateSize(_repeated_dynamicEntityList_codec);
		num += blackboardParams_.CalculateSize(_repeated_blackboardParams_codec);
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (aoiData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AoiData);
		}
		num += ownerFinishMingSuGens_.CalculateSize(_repeated_ownerFinishMingSuGens_codec);
		if (Mode != SceneMode.Single)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Mode);
		}
		if (timeInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TimeInfo);
		}
		num += hostFogIds_.CalculateSize(_repeated_hostFogIds_codec);
		num += loadedSubLevels_.CalculateSize(_repeated_loadedSubLevels_codec);
		num += areaStates_.CalculateSize(_repeated_areaStates_codec);
		if (ResetPointEntityId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ResetPointEntityId);
		}
		num += dataLayers_.CalculateSize(_repeated_dataLayers_codec);
		num += areaMpc_.CalculateSize(_map_areaMpc_codec);
		if (CurContextId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(CurContextId);
		}
		num += audioStates_.CalculateSize(_repeated_audioStates_codec);
		if (SceneEntityId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(SceneEntityId);
		}
		if (SceneTraceId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(SceneTraceId);
		}
		num += hideSubLevels_.CalculateSize(_repeated_hideSubLevels_codec);
		if (LastHighLevelArea != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LastHighLevelArea);
		}
		num += enableRoads_.CalculateSize(_repeated_enableRoads_codec);
		if (SeasonId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneInformation other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SceneId.Length != 0)
		{
			SceneId = other.SceneId;
		}
		if (other.InstanceId != 0)
		{
			InstanceId = other.InstanceId;
		}
		if (other.OwnerId != 0)
		{
			OwnerId = other.OwnerId;
		}
		playerInfos_.Add((IEnumerable<ScenePlayerInformation>)other.playerInfos_);
		dynamicEntityList_.Add((IEnumerable<DynamicEntityInformation>)other.dynamicEntityList_);
		blackboardParams_.Add((IEnumerable<BlackboardParam>)other.blackboardParams_);
		if (other.EndTime != 0L)
		{
			EndTime = other.EndTime;
		}
		if (other.aoiData_ != null)
		{
			if (aoiData_ == null)
			{
				AoiData = new PlayerSceneAoiData();
			}
			AoiData.MergeFrom(other.AoiData);
		}
		ownerFinishMingSuGens_.Add((IEnumerable<long>)other.ownerFinishMingSuGens_);
		if (other.Mode != SceneMode.Single)
		{
			Mode = other.Mode;
		}
		if (other.timeInfo_ != null)
		{
			if (timeInfo_ == null)
			{
				TimeInfo = new SceneTimeInfo();
			}
			TimeInfo.MergeFrom(other.TimeInfo);
		}
		hostFogIds_.Add((IEnumerable<int>)other.hostFogIds_);
		loadedSubLevels_.Add((IEnumerable<string>)other.loadedSubLevels_);
		areaStates_.Add((IEnumerable<SceneAreaState>)other.areaStates_);
		if (other.ResetPointEntityId != 0)
		{
			ResetPointEntityId = other.ResetPointEntityId;
		}
		dataLayers_.Add((IEnumerable<int>)other.dataLayers_);
		areaMpc_.MergeFrom((IDictionary<int, int>)other.areaMpc_);
		if (other.CurContextId != 0L)
		{
			CurContextId = other.CurContextId;
		}
		audioStates_.Add((IEnumerable<AudioStatePb>)other.audioStates_);
		if (other.SceneEntityId != 0L)
		{
			SceneEntityId = other.SceneEntityId;
		}
		if (other.SceneTraceId != 0L)
		{
			SceneTraceId = other.SceneTraceId;
		}
		hideSubLevels_.Add((IEnumerable<string>)other.hideSubLevels_);
		if (other.LastHighLevelArea != 0)
		{
			LastHighLevelArea = other.LastHighLevelArea;
		}
		enableRoads_.Add((IEnumerable<int>)other.enableRoads_);
		if (other.SeasonId != 0)
		{
			SeasonId = other.SeasonId;
		}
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
				SceneId = input.ReadString();
				break;
			case 16u:
				InstanceId = input.ReadInt32();
				break;
			case 24u:
				OwnerId = input.ReadInt32();
				break;
			case 34u:
				playerInfos_.AddEntriesFrom(ref input, _repeated_playerInfos_codec);
				break;
			case 42u:
				dynamicEntityList_.AddEntriesFrom(ref input, _repeated_dynamicEntityList_codec);
				break;
			case 50u:
				blackboardParams_.AddEntriesFrom(ref input, _repeated_blackboardParams_codec);
				break;
			case 64u:
				EndTime = input.ReadInt64();
				break;
			case 90u:
				if (aoiData_ == null)
				{
					AoiData = new PlayerSceneAoiData();
				}
				input.ReadMessage((IMessage)(object)AoiData);
				break;
			case 96u:
			case 98u:
				ownerFinishMingSuGens_.AddEntriesFrom(ref input, _repeated_ownerFinishMingSuGens_codec);
				break;
			case 104u:
				Mode = (SceneMode)input.ReadEnum();
				break;
			case 114u:
				if (timeInfo_ == null)
				{
					TimeInfo = new SceneTimeInfo();
				}
				input.ReadMessage((IMessage)(object)TimeInfo);
				break;
			case 120u:
			case 122u:
				hostFogIds_.AddEntriesFrom(ref input, _repeated_hostFogIds_codec);
				break;
			case 130u:
				loadedSubLevels_.AddEntriesFrom(ref input, _repeated_loadedSubLevels_codec);
				break;
			case 138u:
				areaStates_.AddEntriesFrom(ref input, _repeated_areaStates_codec);
				break;
			case 144u:
				ResetPointEntityId = input.ReadInt32();
				break;
			case 152u:
			case 154u:
				dataLayers_.AddEntriesFrom(ref input, _repeated_dataLayers_codec);
				break;
			case 162u:
				areaMpc_.AddEntriesFrom(ref input, _map_areaMpc_codec);
				break;
			case 168u:
				CurContextId = input.ReadInt64();
				break;
			case 186u:
				audioStates_.AddEntriesFrom(ref input, _repeated_audioStates_codec);
				break;
			case 192u:
				SceneEntityId = input.ReadInt64();
				break;
			case 200u:
				SceneTraceId = input.ReadInt64();
				break;
			case 210u:
				hideSubLevels_.AddEntriesFrom(ref input, _repeated_hideSubLevels_codec);
				break;
			case 216u:
				LastHighLevelArea = input.ReadInt32();
				break;
			case 224u:
			case 226u:
				enableRoads_.AddEntriesFrom(ref input, _repeated_enableRoads_codec);
				break;
			case 232u:
				SeasonId = input.ReadInt32();
				break;
			}
		}
	}
}
