using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsInstGlobalDataNotify)]
public sealed class SurvivorsInstGlobalDataNotify : IMessage<SurvivorsInstGlobalDataNotify>, IMessage, IEquatable<SurvivorsInstGlobalDataNotify>, IDeepCloneable<SurvivorsInstGlobalDataNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ForceIncIdFieldNumber = 2;

	private int forceIncId_;

	public const int SurvivorsOpDatasFieldNumber = 12;

	private static readonly FieldCodec<SurvivorsOpData> _repeated_survivorsOpDatas_codec = FieldCodec.ForMessage<SurvivorsOpData>(98u, SurvivorsOpData.Parser);

	private readonly RepeatedField<SurvivorsOpData> survivorsOpDatas_ = new RepeatedField<SurvivorsOpData>();

	public const int SurvivorsGainDatasFieldNumber = 1;

	private static readonly FieldCodec<SurvivorsGainData> _repeated_survivorsGainDatas_codec = FieldCodec.ForMessage<SurvivorsGainData>(10u, SurvivorsGainData.Parser);

	private readonly RepeatedField<SurvivorsGainData> survivorsGainDatas_ = new RepeatedField<SurvivorsGainData>();

	public const int GlobalParamsFieldNumber = 8;

	private static readonly Codec<int, int> _map_globalParams_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 66u);

	private readonly MapField<int, int> globalParams_ = new MapField<int, int>();

	public const int LevelIdFieldNumber = 5;

	private int levelId_;

	public const int WeaponMaxCountFieldNumber = 7;

	private int weaponMaxCount_;

	public const int UnlockWeaponWaveFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_unlockWeaponWave_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> unlockWeaponWave_ = new RepeatedField<int>();

	public const int ComboParamInfosFieldNumber = 6;

	private static readonly FieldCodec<ComboParamInfo> _repeated_comboParamInfos_codec = FieldCodec.ForMessage<ComboParamInfo>(50u, ComboParamInfo.Parser);

	private readonly RepeatedField<ComboParamInfo> comboParamInfos_ = new RepeatedField<ComboParamInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ForceIncId
	{
		get
		{
			return forceIncId_;
		}
		set
		{
			forceIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsOpData> SurvivorsOpDatas => survivorsOpDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsGainData> SurvivorsGainDatas => survivorsGainDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> GlobalParams => globalParams_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponMaxCount
	{
		get
		{
			return weaponMaxCount_;
		}
		set
		{
			weaponMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockWeaponWave => unlockWeaponWave_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ComboParamInfo> ComboParamInfos => comboParamInfos_;

	public static SurvivorsInstGlobalDataNotify Create()
	{
		return new SurvivorsInstGlobalDataNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsInstGlobalDataNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsInstGlobalDataNotify(SurvivorsInstGlobalDataNotify other)
		: this()
	{
		forceIncId_ = other.forceIncId_;
		survivorsOpDatas_ = other.survivorsOpDatas_.Clone();
		survivorsGainDatas_ = other.survivorsGainDatas_.Clone();
		globalParams_ = other.globalParams_.Clone();
		levelId_ = other.levelId_;
		weaponMaxCount_ = other.weaponMaxCount_;
		unlockWeaponWave_ = other.unlockWeaponWave_.Clone();
		comboParamInfos_ = other.comboParamInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsInstGlobalDataNotify Clone()
	{
		return new SurvivorsInstGlobalDataNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsInstGlobalDataNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsInstGlobalDataNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ForceIncId != other.ForceIncId)
		{
			return false;
		}
		if (!survivorsOpDatas_.Equals(other.survivorsOpDatas_))
		{
			return false;
		}
		if (!survivorsGainDatas_.Equals(other.survivorsGainDatas_))
		{
			return false;
		}
		if (!GlobalParams.Equals(other.GlobalParams))
		{
			return false;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (WeaponMaxCount != other.WeaponMaxCount)
		{
			return false;
		}
		if (!unlockWeaponWave_.Equals(other.unlockWeaponWave_))
		{
			return false;
		}
		if (!comboParamInfos_.Equals(other.comboParamInfos_))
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
		if (ForceIncId != 0)
		{
			num ^= ForceIncId.GetHashCode();
		}
		num ^= ((object)survivorsOpDatas_).GetHashCode();
		num ^= ((object)survivorsGainDatas_).GetHashCode();
		num ^= ((object)GlobalParams).GetHashCode();
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (WeaponMaxCount != 0)
		{
			num ^= WeaponMaxCount.GetHashCode();
		}
		num ^= ((object)unlockWeaponWave_).GetHashCode();
		num ^= ((object)comboParamInfos_).GetHashCode();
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
		survivorsGainDatas_.WriteTo(ref output, _repeated_survivorsGainDatas_codec);
		if (ForceIncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ForceIncId);
		}
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LevelId);
		}
		comboParamInfos_.WriteTo(ref output, _repeated_comboParamInfos_codec);
		if (WeaponMaxCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(WeaponMaxCount);
		}
		globalParams_.WriteTo(ref output, _map_globalParams_codec);
		survivorsOpDatas_.WriteTo(ref output, _repeated_survivorsOpDatas_codec);
		unlockWeaponWave_.WriteTo(ref output, _repeated_unlockWeaponWave_codec);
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
		if (ForceIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ForceIncId);
		}
		num += survivorsOpDatas_.CalculateSize(_repeated_survivorsOpDatas_codec);
		num += survivorsGainDatas_.CalculateSize(_repeated_survivorsGainDatas_codec);
		num += globalParams_.CalculateSize(_map_globalParams_codec);
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (WeaponMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponMaxCount);
		}
		num += unlockWeaponWave_.CalculateSize(_repeated_unlockWeaponWave_codec);
		num += comboParamInfos_.CalculateSize(_repeated_comboParamInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsInstGlobalDataNotify other)
	{
		if (other != null)
		{
			if (other.ForceIncId != 0)
			{
				ForceIncId = other.ForceIncId;
			}
			survivorsOpDatas_.Add((IEnumerable<SurvivorsOpData>)other.survivorsOpDatas_);
			survivorsGainDatas_.Add((IEnumerable<SurvivorsGainData>)other.survivorsGainDatas_);
			globalParams_.MergeFrom((IDictionary<int, int>)other.globalParams_);
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.WeaponMaxCount != 0)
			{
				WeaponMaxCount = other.WeaponMaxCount;
			}
			unlockWeaponWave_.Add((IEnumerable<int>)other.unlockWeaponWave_);
			comboParamInfos_.Add((IEnumerable<ComboParamInfo>)other.comboParamInfos_);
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
				survivorsGainDatas_.AddEntriesFrom(ref input, _repeated_survivorsGainDatas_codec);
				break;
			case 16u:
				ForceIncId = input.ReadInt32();
				break;
			case 40u:
				LevelId = input.ReadInt32();
				break;
			case 50u:
				comboParamInfos_.AddEntriesFrom(ref input, _repeated_comboParamInfos_codec);
				break;
			case 56u:
				WeaponMaxCount = input.ReadInt32();
				break;
			case 66u:
				globalParams_.AddEntriesFrom(ref input, _map_globalParams_codec);
				break;
			case 98u:
				survivorsOpDatas_.AddEntriesFrom(ref input, _repeated_survivorsOpDatas_codec);
				break;
			case 112u:
			case 114u:
				unlockWeaponWave_.AddEntriesFrom(ref input, _repeated_unlockWeaponWave_codec);
				break;
			}
		}
	}
}
