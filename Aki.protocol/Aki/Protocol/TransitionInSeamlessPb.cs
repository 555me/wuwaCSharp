using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TransitionInSeamlessPb : IMessage<TransitionInSeamlessPb>, IMessage, IEquatable<TransitionInSeamlessPb>, IDeepCloneable<TransitionInSeamlessPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int EffectDaPathFieldNumber = 1;

	private string effectDaPath_ = "";

	public const int LeastTimeFieldNumber = 2;

	private float leastTime_;

	public const int EffectExpandTimeFieldNumber = 3;

	private float effectExpandTime_;

	public const int EffectCollapseTimeFieldNumber = 4;

	private float effectCollapseTime_;

	public const int HasFloorSettingsFieldNumber = 5;

	private bool hasFloorSettings_;

	public const int FloorSettingsFieldNumber = 6;

	private FloorSettingsPb floorSettings_;

	public const int IsTeleportInPlaceFieldNumber = 7;

	private bool isTeleportInPlace_;

	public const int TransitionWeatherDaPathFieldNumber = 8;

	private static readonly string TransitionWeatherDaPathDefaultValue = "";

	private string transitionWeatherDaPath_;

	public const int KeepStatesFieldNumber = 9;

	private static readonly FieldCodec<KeepMovementState> _repeated_keepStates_codec = FieldCodec.ForEnum<KeepMovementState>(74u, (Func<KeepMovementState, int>)((KeepMovementState x) => (int)x), (Func<int, KeepMovementState>)((int x) => (KeepMovementState)x));

	private readonly RepeatedField<KeepMovementState> keepStates_ = new RepeatedField<KeepMovementState>();

	public const int SceneEffectDaPathFieldNumber = 10;

	private static readonly string SceneEffectDaPathDefaultValue = "";

	private string sceneEffectDaPath_;

	public const int SeamlessTeleportFinishConfigFieldNumber = 11;

	private SeamlessTeleportFinishConfigPb seamlessTeleportFinishConfig_;

	public const int NormalStreamingLoadFieldNumber = 12;

	private static readonly bool NormalStreamingLoadDefaultValue = false;

	private bool normalStreamingLoad_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EffectDaPath
	{
		get
		{
			return effectDaPath_;
		}
		set
		{
			effectDaPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LeastTime
	{
		get
		{
			return leastTime_;
		}
		set
		{
			leastTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float EffectExpandTime
	{
		get
		{
			return effectExpandTime_;
		}
		set
		{
			effectExpandTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float EffectCollapseTime
	{
		get
		{
			return effectCollapseTime_;
		}
		set
		{
			effectCollapseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFloorSettings
	{
		get
		{
			return hasFloorSettings_;
		}
		set
		{
			hasFloorSettings_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloorSettingsPb FloorSettings
	{
		get
		{
			return floorSettings_;
		}
		set
		{
			floorSettings_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsTeleportInPlace
	{
		get
		{
			return isTeleportInPlace_;
		}
		set
		{
			isTeleportInPlace_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TransitionWeatherDaPath
	{
		get
		{
			return transitionWeatherDaPath_ ?? TransitionWeatherDaPathDefaultValue;
		}
		set
		{
			transitionWeatherDaPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTransitionWeatherDaPath => transitionWeatherDaPath_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KeepMovementState> KeepStates => keepStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SceneEffectDaPath
	{
		get
		{
			return sceneEffectDaPath_ ?? SceneEffectDaPathDefaultValue;
		}
		set
		{
			sceneEffectDaPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSceneEffectDaPath => sceneEffectDaPath_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportFinishConfigPb SeamlessTeleportFinishConfig
	{
		get
		{
			return seamlessTeleportFinishConfig_;
		}
		set
		{
			seamlessTeleportFinishConfig_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NormalStreamingLoad
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return normalStreamingLoad_;
			}
			return NormalStreamingLoadDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			normalStreamingLoad_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormalStreamingLoad => (_hasBits0 & 1) != 0;

	public static TransitionInSeamlessPb Create()
	{
		return new TransitionInSeamlessPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionInSeamlessPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionInSeamlessPb(TransitionInSeamlessPb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		effectDaPath_ = other.effectDaPath_;
		leastTime_ = other.leastTime_;
		effectExpandTime_ = other.effectExpandTime_;
		effectCollapseTime_ = other.effectCollapseTime_;
		hasFloorSettings_ = other.hasFloorSettings_;
		floorSettings_ = ((other.floorSettings_ != null) ? other.floorSettings_.Clone() : null);
		isTeleportInPlace_ = other.isTeleportInPlace_;
		transitionWeatherDaPath_ = other.transitionWeatherDaPath_;
		keepStates_ = other.keepStates_.Clone();
		sceneEffectDaPath_ = other.sceneEffectDaPath_;
		seamlessTeleportFinishConfig_ = ((other.seamlessTeleportFinishConfig_ != null) ? other.seamlessTeleportFinishConfig_.Clone() : null);
		normalStreamingLoad_ = other.normalStreamingLoad_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionInSeamlessPb Clone()
	{
		return new TransitionInSeamlessPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTransitionWeatherDaPath()
	{
		transitionWeatherDaPath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSceneEffectDaPath()
	{
		sceneEffectDaPath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormalStreamingLoad()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TransitionInSeamlessPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TransitionInSeamlessPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EffectDaPath != other.EffectDaPath)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LeastTime, other.LeastTime))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(EffectExpandTime, other.EffectExpandTime))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(EffectCollapseTime, other.EffectCollapseTime))
		{
			return false;
		}
		if (HasFloorSettings != other.HasFloorSettings)
		{
			return false;
		}
		if (!object.Equals(FloorSettings, other.FloorSettings))
		{
			return false;
		}
		if (IsTeleportInPlace != other.IsTeleportInPlace)
		{
			return false;
		}
		if (TransitionWeatherDaPath != other.TransitionWeatherDaPath)
		{
			return false;
		}
		if (!keepStates_.Equals(other.keepStates_))
		{
			return false;
		}
		if (SceneEffectDaPath != other.SceneEffectDaPath)
		{
			return false;
		}
		if (!object.Equals(SeamlessTeleportFinishConfig, other.SeamlessTeleportFinishConfig))
		{
			return false;
		}
		if (NormalStreamingLoad != other.NormalStreamingLoad)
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
		if (EffectDaPath.Length != 0)
		{
			num ^= EffectDaPath.GetHashCode();
		}
		if (LeastTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LeastTime);
		}
		if (EffectExpandTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(EffectExpandTime);
		}
		if (EffectCollapseTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(EffectCollapseTime);
		}
		if (HasFloorSettings)
		{
			num ^= HasFloorSettings.GetHashCode();
		}
		if (floorSettings_ != null)
		{
			num ^= FloorSettings.GetHashCode();
		}
		if (IsTeleportInPlace)
		{
			num ^= IsTeleportInPlace.GetHashCode();
		}
		if (HasTransitionWeatherDaPath)
		{
			num ^= TransitionWeatherDaPath.GetHashCode();
		}
		num ^= ((object)keepStates_).GetHashCode();
		if (HasSceneEffectDaPath)
		{
			num ^= SceneEffectDaPath.GetHashCode();
		}
		if (seamlessTeleportFinishConfig_ != null)
		{
			num ^= SeamlessTeleportFinishConfig.GetHashCode();
		}
		if (HasNormalStreamingLoad)
		{
			num ^= NormalStreamingLoad.GetHashCode();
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
		if (EffectDaPath.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(EffectDaPath);
		}
		if (LeastTime != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(LeastTime);
		}
		if (EffectExpandTime != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(EffectExpandTime);
		}
		if (EffectCollapseTime != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(EffectCollapseTime);
		}
		if (HasFloorSettings)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(HasFloorSettings);
		}
		if (floorSettings_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)FloorSettings);
		}
		if (IsTeleportInPlace)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsTeleportInPlace);
		}
		if (HasTransitionWeatherDaPath)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(TransitionWeatherDaPath);
		}
		keepStates_.WriteTo(ref output, _repeated_keepStates_codec);
		if (HasSceneEffectDaPath)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(SceneEffectDaPath);
		}
		if (seamlessTeleportFinishConfig_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SeamlessTeleportFinishConfig);
		}
		if (HasNormalStreamingLoad)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(NormalStreamingLoad);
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
		if (EffectDaPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDaPath);
		}
		if (LeastTime != 0f)
		{
			num += 5;
		}
		if (EffectExpandTime != 0f)
		{
			num += 5;
		}
		if (EffectCollapseTime != 0f)
		{
			num += 5;
		}
		if (HasFloorSettings)
		{
			num += 2;
		}
		if (floorSettings_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FloorSettings);
		}
		if (IsTeleportInPlace)
		{
			num += 2;
		}
		if (HasTransitionWeatherDaPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TransitionWeatherDaPath);
		}
		num += keepStates_.CalculateSize(_repeated_keepStates_codec);
		if (HasSceneEffectDaPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneEffectDaPath);
		}
		if (seamlessTeleportFinishConfig_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SeamlessTeleportFinishConfig);
		}
		if (HasNormalStreamingLoad)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TransitionInSeamlessPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EffectDaPath.Length != 0)
		{
			EffectDaPath = other.EffectDaPath;
		}
		if (other.LeastTime != 0f)
		{
			LeastTime = other.LeastTime;
		}
		if (other.EffectExpandTime != 0f)
		{
			EffectExpandTime = other.EffectExpandTime;
		}
		if (other.EffectCollapseTime != 0f)
		{
			EffectCollapseTime = other.EffectCollapseTime;
		}
		if (other.HasFloorSettings)
		{
			HasFloorSettings = other.HasFloorSettings;
		}
		if (other.floorSettings_ != null)
		{
			if (floorSettings_ == null)
			{
				FloorSettings = new FloorSettingsPb();
			}
			FloorSettings.MergeFrom(other.FloorSettings);
		}
		if (other.IsTeleportInPlace)
		{
			IsTeleportInPlace = other.IsTeleportInPlace;
		}
		if (other.HasTransitionWeatherDaPath)
		{
			TransitionWeatherDaPath = other.TransitionWeatherDaPath;
		}
		keepStates_.Add((IEnumerable<KeepMovementState>)other.keepStates_);
		if (other.HasSceneEffectDaPath)
		{
			SceneEffectDaPath = other.SceneEffectDaPath;
		}
		if (other.seamlessTeleportFinishConfig_ != null)
		{
			if (seamlessTeleportFinishConfig_ == null)
			{
				SeamlessTeleportFinishConfig = new SeamlessTeleportFinishConfigPb();
			}
			SeamlessTeleportFinishConfig.MergeFrom(other.SeamlessTeleportFinishConfig);
		}
		if (other.HasNormalStreamingLoad)
		{
			NormalStreamingLoad = other.NormalStreamingLoad;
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
				EffectDaPath = input.ReadString();
				break;
			case 21u:
				LeastTime = input.ReadFloat();
				break;
			case 29u:
				EffectExpandTime = input.ReadFloat();
				break;
			case 37u:
				EffectCollapseTime = input.ReadFloat();
				break;
			case 40u:
				HasFloorSettings = input.ReadBool();
				break;
			case 50u:
				if (floorSettings_ == null)
				{
					FloorSettings = new FloorSettingsPb();
				}
				input.ReadMessage((IMessage)(object)FloorSettings);
				break;
			case 56u:
				IsTeleportInPlace = input.ReadBool();
				break;
			case 66u:
				TransitionWeatherDaPath = input.ReadString();
				break;
			case 72u:
			case 74u:
				keepStates_.AddEntriesFrom(ref input, _repeated_keepStates_codec);
				break;
			case 82u:
				SceneEffectDaPath = input.ReadString();
				break;
			case 90u:
				if (seamlessTeleportFinishConfig_ == null)
				{
					SeamlessTeleportFinishConfig = new SeamlessTeleportFinishConfigPb();
				}
				input.ReadMessage((IMessage)(object)SeamlessTeleportFinishConfig);
				break;
			case 96u:
				NormalStreamingLoad = input.ReadBool();
				break;
			}
		}
	}
}
