using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FishingInfo : IMessage<FishingInfo>, IMessage, IEquatable<FishingInfo>, IDeepCloneable<FishingInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntrustsFieldNumber = 3;

	private static readonly Codec<int, FishingEntrustStatus> _map_entrusts_codec = new Codec<int, FishingEntrustStatus>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<FishingEntrustStatus>(16u, (Func<FishingEntrustStatus, int>)((FishingEntrustStatus x) => (int)x), (Func<int, FishingEntrustStatus>)((int x) => (FishingEntrustStatus)x), FishingEntrustStatus.Created), 26u);

	private readonly MapField<int, FishingEntrustStatus> entrusts_ = new MapField<int, FishingEntrustStatus>();

	public const int TraceEntrustsFieldNumber = 4;

	private int traceEntrusts_;

	public const int FishingTechFieldNumber = 5;

	private static readonly FieldCodec<FishingTechInfo> _repeated_fishingTech_codec = FieldCodec.ForMessage<FishingTechInfo>(42u, FishingTechInfo.Parser);

	private readonly RepeatedField<FishingTechInfo> fishingTech_ = new RepeatedField<FishingTechInfo>();

	public const int ShipInfoFieldNumber = 6;

	private FishingShipInfo shipInfo_;

	public const int IllustratedInfoFieldNumber = 7;

	private FishingIllustratedInfo illustratedInfo_;

	public const int SceneCagesFieldNumber = 8;

	private static readonly Codec<int, SceneFishCageInfo> _map_sceneCages_codec = new Codec<int, SceneFishCageInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<SceneFishCageInfo>(18u, SceneFishCageInfo.Parser), 66u);

	private readonly MapField<int, SceneFishCageInfo> sceneCages_ = new MapField<int, SceneFishCageInfo>();

	public const int SceneFishPointsFieldNumber = 9;

	private static readonly Codec<int, SceneFishPointInfo> _map_sceneFishPoints_codec = new Codec<int, SceneFishPointInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<SceneFishPointInfo>(18u, SceneFishPointInfo.Parser), 74u);

	private readonly MapField<int, SceneFishPointInfo> sceneFishPoints_ = new MapField<int, SceneFishPointInfo>();

	public const int NoticeIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_noticeIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> noticeIds_ = new RepeatedField<int>();

	public const int HandInInfoFieldNumber = 11;

	private static readonly FieldCodec<HandInInfo> _repeated_handInInfo_codec = FieldCodec.ForMessage<HandInInfo>(90u, Aki.Protocol.HandInInfo.Parser);

	private readonly RepeatedField<HandInInfo> handInInfo_ = new RepeatedField<HandInInfo>();

	public const int UnlockPortIdFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_unlockPortId_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> unlockPortId_ = new RepeatedField<int>();

	public const int UnlockSkinsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_unlockSkins_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> unlockSkins_ = new RepeatedField<int>();

	public const int EntrustRefreshRatioFieldNumber = 14;

	private int entrustRefreshRatio_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, FishingEntrustStatus> Entrusts => entrusts_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TraceEntrusts
	{
		get
		{
			return traceEntrusts_;
		}
		set
		{
			traceEntrusts_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingTechInfo> FishingTech => fishingTech_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingShipInfo ShipInfo
	{
		get
		{
			return shipInfo_;
		}
		set
		{
			shipInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingIllustratedInfo IllustratedInfo
	{
		get
		{
			return illustratedInfo_;
		}
		set
		{
			illustratedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, SceneFishCageInfo> SceneCages => sceneCages_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, SceneFishPointInfo> SceneFishPoints => sceneFishPoints_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> NoticeIds => noticeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HandInInfo> HandInInfo => handInInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockPortId => unlockPortId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockSkins => unlockSkins_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntrustRefreshRatio
	{
		get
		{
			return entrustRefreshRatio_;
		}
		set
		{
			entrustRefreshRatio_ = value;
		}
	}

	public static FishingInfo Create()
	{
		return new FishingInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingInfo(FishingInfo other)
		: this()
	{
		entrusts_ = other.entrusts_.Clone();
		traceEntrusts_ = other.traceEntrusts_;
		fishingTech_ = other.fishingTech_.Clone();
		shipInfo_ = ((other.shipInfo_ != null) ? other.shipInfo_.Clone() : null);
		illustratedInfo_ = ((other.illustratedInfo_ != null) ? other.illustratedInfo_.Clone() : null);
		sceneCages_ = other.sceneCages_.Clone();
		sceneFishPoints_ = other.sceneFishPoints_.Clone();
		noticeIds_ = other.noticeIds_.Clone();
		handInInfo_ = other.handInInfo_.Clone();
		unlockPortId_ = other.unlockPortId_.Clone();
		unlockSkins_ = other.unlockSkins_.Clone();
		entrustRefreshRatio_ = other.entrustRefreshRatio_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingInfo Clone()
	{
		return new FishingInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Entrusts.Equals(other.Entrusts))
		{
			return false;
		}
		if (TraceEntrusts != other.TraceEntrusts)
		{
			return false;
		}
		if (!fishingTech_.Equals(other.fishingTech_))
		{
			return false;
		}
		if (!object.Equals(ShipInfo, other.ShipInfo))
		{
			return false;
		}
		if (!object.Equals(IllustratedInfo, other.IllustratedInfo))
		{
			return false;
		}
		if (!SceneCages.Equals(other.SceneCages))
		{
			return false;
		}
		if (!SceneFishPoints.Equals(other.SceneFishPoints))
		{
			return false;
		}
		if (!noticeIds_.Equals(other.noticeIds_))
		{
			return false;
		}
		if (!handInInfo_.Equals(other.handInInfo_))
		{
			return false;
		}
		if (!unlockPortId_.Equals(other.unlockPortId_))
		{
			return false;
		}
		if (!unlockSkins_.Equals(other.unlockSkins_))
		{
			return false;
		}
		if (EntrustRefreshRatio != other.EntrustRefreshRatio)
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
		num ^= ((object)Entrusts).GetHashCode();
		if (TraceEntrusts != 0)
		{
			num ^= TraceEntrusts.GetHashCode();
		}
		num ^= ((object)fishingTech_).GetHashCode();
		if (shipInfo_ != null)
		{
			num ^= ShipInfo.GetHashCode();
		}
		if (illustratedInfo_ != null)
		{
			num ^= IllustratedInfo.GetHashCode();
		}
		num ^= ((object)SceneCages).GetHashCode();
		num ^= ((object)SceneFishPoints).GetHashCode();
		num ^= ((object)noticeIds_).GetHashCode();
		num ^= ((object)handInInfo_).GetHashCode();
		num ^= ((object)unlockPortId_).GetHashCode();
		num ^= ((object)unlockSkins_).GetHashCode();
		if (EntrustRefreshRatio != 0)
		{
			num ^= EntrustRefreshRatio.GetHashCode();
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
		entrusts_.WriteTo(ref output, _map_entrusts_codec);
		if (TraceEntrusts != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TraceEntrusts);
		}
		fishingTech_.WriteTo(ref output, _repeated_fishingTech_codec);
		if (shipInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)ShipInfo);
		}
		if (illustratedInfo_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)IllustratedInfo);
		}
		sceneCages_.WriteTo(ref output, _map_sceneCages_codec);
		sceneFishPoints_.WriteTo(ref output, _map_sceneFishPoints_codec);
		noticeIds_.WriteTo(ref output, _repeated_noticeIds_codec);
		handInInfo_.WriteTo(ref output, _repeated_handInInfo_codec);
		unlockPortId_.WriteTo(ref output, _repeated_unlockPortId_codec);
		unlockSkins_.WriteTo(ref output, _repeated_unlockSkins_codec);
		if (EntrustRefreshRatio != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(EntrustRefreshRatio);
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
		num += entrusts_.CalculateSize(_map_entrusts_codec);
		if (TraceEntrusts != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TraceEntrusts);
		}
		num += fishingTech_.CalculateSize(_repeated_fishingTech_codec);
		if (shipInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShipInfo);
		}
		if (illustratedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IllustratedInfo);
		}
		num += sceneCages_.CalculateSize(_map_sceneCages_codec);
		num += sceneFishPoints_.CalculateSize(_map_sceneFishPoints_codec);
		num += noticeIds_.CalculateSize(_repeated_noticeIds_codec);
		num += handInInfo_.CalculateSize(_repeated_handInInfo_codec);
		num += unlockPortId_.CalculateSize(_repeated_unlockPortId_codec);
		num += unlockSkins_.CalculateSize(_repeated_unlockSkins_codec);
		if (EntrustRefreshRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntrustRefreshRatio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingInfo other)
	{
		if (other == null)
		{
			return;
		}
		entrusts_.MergeFrom((IDictionary<int, FishingEntrustStatus>)other.entrusts_);
		if (other.TraceEntrusts != 0)
		{
			TraceEntrusts = other.TraceEntrusts;
		}
		fishingTech_.Add((IEnumerable<FishingTechInfo>)other.fishingTech_);
		if (other.shipInfo_ != null)
		{
			if (shipInfo_ == null)
			{
				ShipInfo = new FishingShipInfo();
			}
			ShipInfo.MergeFrom(other.ShipInfo);
		}
		if (other.illustratedInfo_ != null)
		{
			if (illustratedInfo_ == null)
			{
				IllustratedInfo = new FishingIllustratedInfo();
			}
			IllustratedInfo.MergeFrom(other.IllustratedInfo);
		}
		sceneCages_.MergeFrom((IDictionary<int, SceneFishCageInfo>)other.sceneCages_);
		sceneFishPoints_.MergeFrom((IDictionary<int, SceneFishPointInfo>)other.sceneFishPoints_);
		noticeIds_.Add((IEnumerable<int>)other.noticeIds_);
		handInInfo_.Add((IEnumerable<HandInInfo>)other.handInInfo_);
		unlockPortId_.Add((IEnumerable<int>)other.unlockPortId_);
		unlockSkins_.Add((IEnumerable<int>)other.unlockSkins_);
		if (other.EntrustRefreshRatio != 0)
		{
			EntrustRefreshRatio = other.EntrustRefreshRatio;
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
			case 26u:
				entrusts_.AddEntriesFrom(ref input, _map_entrusts_codec);
				break;
			case 32u:
				TraceEntrusts = input.ReadInt32();
				break;
			case 42u:
				fishingTech_.AddEntriesFrom(ref input, _repeated_fishingTech_codec);
				break;
			case 50u:
				if (shipInfo_ == null)
				{
					ShipInfo = new FishingShipInfo();
				}
				input.ReadMessage((IMessage)(object)ShipInfo);
				break;
			case 58u:
				if (illustratedInfo_ == null)
				{
					IllustratedInfo = new FishingIllustratedInfo();
				}
				input.ReadMessage((IMessage)(object)IllustratedInfo);
				break;
			case 66u:
				sceneCages_.AddEntriesFrom(ref input, _map_sceneCages_codec);
				break;
			case 74u:
				sceneFishPoints_.AddEntriesFrom(ref input, _map_sceneFishPoints_codec);
				break;
			case 80u:
			case 82u:
				noticeIds_.AddEntriesFrom(ref input, _repeated_noticeIds_codec);
				break;
			case 90u:
				handInInfo_.AddEntriesFrom(ref input, _repeated_handInInfo_codec);
				break;
			case 96u:
			case 98u:
				unlockPortId_.AddEntriesFrom(ref input, _repeated_unlockPortId_codec);
				break;
			case 104u:
			case 106u:
				unlockSkins_.AddEntriesFrom(ref input, _repeated_unlockSkins_codec);
				break;
			case 112u:
				EntrustRefreshRatio = input.ReadInt32();
				break;
			}
		}
	}
}
