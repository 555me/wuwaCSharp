using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerChallengeSaveBrief : IMessage<RoleTowerChallengeSaveBrief>, IMessage, IEquatable<RoleTowerChallengeSaveBrief>, IDeepCloneable<RoleTowerChallengeSaveBrief>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurStageIdFieldNumber = 1;

	private int curStageId_;

	public const int PassedFloorCountFieldNumber = 2;

	private int passedFloorCount_;

	public const int RemainTimeMsFieldNumber = 3;

	private long remainTimeMs_;

	public const int SaveTimeFieldNumber = 4;

	private long saveTime_;

	public const int InitialTokensFieldNumber = 5;

	private static readonly Codec<int, int> _map_initialTokens_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<int, int> initialTokens_ = new MapField<int, int>();

	public const int RoleListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_roleList_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> roleList_ = new RepeatedField<int>();

	public const int RoleEnergyInfosFieldNumber = 9;

	private RoleTowerRoleEnergyInfo roleEnergyInfos_;

	public const int PhantomAddAttrsFieldNumber = 10;

	private static readonly Codec<int, int> _map_phantomAddAttrs_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 82u);

	private readonly MapField<int, int> phantomAddAttrs_ = new MapField<int, int>();

	public const int PhantomAddAttrInfosFieldNumber = 11;

	private static readonly FieldCodec<RoleTowerPhantomAddAttr> _repeated_phantomAddAttrInfos_codec = FieldCodec.ForMessage<RoleTowerPhantomAddAttr>(90u, RoleTowerPhantomAddAttr.Parser);

	private readonly RepeatedField<RoleTowerPhantomAddAttr> phantomAddAttrInfos_ = new RepeatedField<RoleTowerPhantomAddAttr>();

	public const int RoleTowerRoleEnergyInfosFieldNumber = 12;

	private static readonly FieldCodec<RoleTowerRoleEnergyInfo> _repeated_roleTowerRoleEnergyInfos_codec = FieldCodec.ForMessage<RoleTowerRoleEnergyInfo>(98u, RoleTowerRoleEnergyInfo.Parser);

	private readonly RepeatedField<RoleTowerRoleEnergyInfo> roleTowerRoleEnergyInfos_ = new RepeatedField<RoleTowerRoleEnergyInfo>();

	public const int TeamStarInfoFieldNumber = 13;

	private static readonly Codec<int, int> _map_teamStarInfo_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 106u);

	private readonly MapField<int, int> teamStarInfo_ = new MapField<int, int>();

	public const int PhantomInfoFieldNumber = 14;

	private RoleTowerPhantomInfo phantomInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurStageId
	{
		get
		{
			return curStageId_;
		}
		set
		{
			curStageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassedFloorCount
	{
		get
		{
			return passedFloorCount_;
		}
		set
		{
			passedFloorCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RemainTimeMs
	{
		get
		{
			return remainTimeMs_;
		}
		set
		{
			remainTimeMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SaveTime
	{
		get
		{
			return saveTime_;
		}
		set
		{
			saveTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> InitialTokens => initialTokens_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleList => roleList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRoleEnergyInfo RoleEnergyInfos
	{
		get
		{
			return roleEnergyInfos_;
		}
		set
		{
			roleEnergyInfos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> PhantomAddAttrs => phantomAddAttrs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerPhantomAddAttr> PhantomAddAttrInfos => phantomAddAttrInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRoleEnergyInfo> RoleTowerRoleEnergyInfos => roleTowerRoleEnergyInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> TeamStarInfo => teamStarInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomInfo PhantomInfo
	{
		get
		{
			return phantomInfo_;
		}
		set
		{
			phantomInfo_ = value;
		}
	}

	public static RoleTowerChallengeSaveBrief Create()
	{
		return new RoleTowerChallengeSaveBrief();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSaveBrief()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSaveBrief(RoleTowerChallengeSaveBrief other)
		: this()
	{
		curStageId_ = other.curStageId_;
		passedFloorCount_ = other.passedFloorCount_;
		remainTimeMs_ = other.remainTimeMs_;
		saveTime_ = other.saveTime_;
		initialTokens_ = other.initialTokens_.Clone();
		roleList_ = other.roleList_.Clone();
		roleEnergyInfos_ = ((other.roleEnergyInfos_ != null) ? other.roleEnergyInfos_.Clone() : null);
		phantomAddAttrs_ = other.phantomAddAttrs_.Clone();
		phantomAddAttrInfos_ = other.phantomAddAttrInfos_.Clone();
		roleTowerRoleEnergyInfos_ = other.roleTowerRoleEnergyInfos_.Clone();
		teamStarInfo_ = other.teamStarInfo_.Clone();
		phantomInfo_ = ((other.phantomInfo_ != null) ? other.phantomInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSaveBrief Clone()
	{
		return new RoleTowerChallengeSaveBrief(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerChallengeSaveBrief);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerChallengeSaveBrief other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurStageId != other.CurStageId)
		{
			return false;
		}
		if (PassedFloorCount != other.PassedFloorCount)
		{
			return false;
		}
		if (RemainTimeMs != other.RemainTimeMs)
		{
			return false;
		}
		if (SaveTime != other.SaveTime)
		{
			return false;
		}
		if (!InitialTokens.Equals(other.InitialTokens))
		{
			return false;
		}
		if (!roleList_.Equals(other.roleList_))
		{
			return false;
		}
		if (!object.Equals(RoleEnergyInfos, other.RoleEnergyInfos))
		{
			return false;
		}
		if (!PhantomAddAttrs.Equals(other.PhantomAddAttrs))
		{
			return false;
		}
		if (!phantomAddAttrInfos_.Equals(other.phantomAddAttrInfos_))
		{
			return false;
		}
		if (!roleTowerRoleEnergyInfos_.Equals(other.roleTowerRoleEnergyInfos_))
		{
			return false;
		}
		if (!TeamStarInfo.Equals(other.TeamStarInfo))
		{
			return false;
		}
		if (!object.Equals(PhantomInfo, other.PhantomInfo))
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
		if (CurStageId != 0)
		{
			num ^= CurStageId.GetHashCode();
		}
		if (PassedFloorCount != 0)
		{
			num ^= PassedFloorCount.GetHashCode();
		}
		if (RemainTimeMs != 0L)
		{
			num ^= RemainTimeMs.GetHashCode();
		}
		if (SaveTime != 0L)
		{
			num ^= SaveTime.GetHashCode();
		}
		num ^= ((object)InitialTokens).GetHashCode();
		num ^= ((object)roleList_).GetHashCode();
		if (roleEnergyInfos_ != null)
		{
			num ^= RoleEnergyInfos.GetHashCode();
		}
		num ^= ((object)PhantomAddAttrs).GetHashCode();
		num ^= ((object)phantomAddAttrInfos_).GetHashCode();
		num ^= ((object)roleTowerRoleEnergyInfos_).GetHashCode();
		num ^= ((object)TeamStarInfo).GetHashCode();
		if (phantomInfo_ != null)
		{
			num ^= PhantomInfo.GetHashCode();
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
		if (CurStageId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurStageId);
		}
		if (PassedFloorCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PassedFloorCount);
		}
		if (RemainTimeMs != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(RemainTimeMs);
		}
		if (SaveTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(SaveTime);
		}
		initialTokens_.WriteTo(ref output, _map_initialTokens_codec);
		roleList_.WriteTo(ref output, _repeated_roleList_codec);
		if (roleEnergyInfos_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)RoleEnergyInfos);
		}
		phantomAddAttrs_.WriteTo(ref output, _map_phantomAddAttrs_codec);
		phantomAddAttrInfos_.WriteTo(ref output, _repeated_phantomAddAttrInfos_codec);
		roleTowerRoleEnergyInfos_.WriteTo(ref output, _repeated_roleTowerRoleEnergyInfos_codec);
		teamStarInfo_.WriteTo(ref output, _map_teamStarInfo_codec);
		if (phantomInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)PhantomInfo);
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
		if (CurStageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurStageId);
		}
		if (PassedFloorCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassedFloorCount);
		}
		if (RemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RemainTimeMs);
		}
		if (SaveTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SaveTime);
		}
		num += initialTokens_.CalculateSize(_map_initialTokens_codec);
		num += roleList_.CalculateSize(_repeated_roleList_codec);
		if (roleEnergyInfos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleEnergyInfos);
		}
		num += phantomAddAttrs_.CalculateSize(_map_phantomAddAttrs_codec);
		num += phantomAddAttrInfos_.CalculateSize(_repeated_phantomAddAttrInfos_codec);
		num += roleTowerRoleEnergyInfos_.CalculateSize(_repeated_roleTowerRoleEnergyInfos_codec);
		num += teamStarInfo_.CalculateSize(_map_teamStarInfo_codec);
		if (phantomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerChallengeSaveBrief other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CurStageId != 0)
		{
			CurStageId = other.CurStageId;
		}
		if (other.PassedFloorCount != 0)
		{
			PassedFloorCount = other.PassedFloorCount;
		}
		if (other.RemainTimeMs != 0L)
		{
			RemainTimeMs = other.RemainTimeMs;
		}
		if (other.SaveTime != 0L)
		{
			SaveTime = other.SaveTime;
		}
		initialTokens_.MergeFrom((IDictionary<int, int>)other.initialTokens_);
		roleList_.Add((IEnumerable<int>)other.roleList_);
		if (other.roleEnergyInfos_ != null)
		{
			if (roleEnergyInfos_ == null)
			{
				RoleEnergyInfos = new RoleTowerRoleEnergyInfo();
			}
			RoleEnergyInfos.MergeFrom(other.RoleEnergyInfos);
		}
		phantomAddAttrs_.MergeFrom((IDictionary<int, int>)other.phantomAddAttrs_);
		phantomAddAttrInfos_.Add((IEnumerable<RoleTowerPhantomAddAttr>)other.phantomAddAttrInfos_);
		roleTowerRoleEnergyInfos_.Add((IEnumerable<RoleTowerRoleEnergyInfo>)other.roleTowerRoleEnergyInfos_);
		teamStarInfo_.MergeFrom((IDictionary<int, int>)other.teamStarInfo_);
		if (other.phantomInfo_ != null)
		{
			if (phantomInfo_ == null)
			{
				PhantomInfo = new RoleTowerPhantomInfo();
			}
			PhantomInfo.MergeFrom(other.PhantomInfo);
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
			case 8u:
				CurStageId = input.ReadInt32();
				break;
			case 16u:
				PassedFloorCount = input.ReadInt32();
				break;
			case 24u:
				RemainTimeMs = input.ReadInt64();
				break;
			case 32u:
				SaveTime = input.ReadInt64();
				break;
			case 42u:
				initialTokens_.AddEntriesFrom(ref input, _map_initialTokens_codec);
				break;
			case 48u:
			case 50u:
				roleList_.AddEntriesFrom(ref input, _repeated_roleList_codec);
				break;
			case 74u:
				if (roleEnergyInfos_ == null)
				{
					RoleEnergyInfos = new RoleTowerRoleEnergyInfo();
				}
				input.ReadMessage((IMessage)(object)RoleEnergyInfos);
				break;
			case 82u:
				phantomAddAttrs_.AddEntriesFrom(ref input, _map_phantomAddAttrs_codec);
				break;
			case 90u:
				phantomAddAttrInfos_.AddEntriesFrom(ref input, _repeated_phantomAddAttrInfos_codec);
				break;
			case 98u:
				roleTowerRoleEnergyInfos_.AddEntriesFrom(ref input, _repeated_roleTowerRoleEnergyInfos_codec);
				break;
			case 106u:
				teamStarInfo_.AddEntriesFrom(ref input, _map_teamStarInfo_codec);
				break;
			case 114u:
				if (phantomInfo_ == null)
				{
					PhantomInfo = new RoleTowerPhantomInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomInfo);
				break;
			}
		}
	}
}
