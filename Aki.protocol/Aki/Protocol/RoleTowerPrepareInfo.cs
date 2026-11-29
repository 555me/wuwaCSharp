using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerPrepareInfo : IMessage<RoleTowerPrepareInfo>, IMessage, IEquatable<RoleTowerPrepareInfo>, IDeepCloneable<RoleTowerPrepareInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 2;

	private int challengeId_;

	public const int CurStageIdFieldNumber = 3;

	private int curStageId_;

	public const int RemainTimeMsFieldNumber = 4;

	private long remainTimeMs_;

	public const int RolesFieldNumber = 5;

	private static readonly FieldCodec<RoleTowerRoleBrief> _repeated_roles_codec = FieldCodec.ForMessage<RoleTowerRoleBrief>(42u, RoleTowerRoleBrief.Parser);

	private readonly RepeatedField<RoleTowerRoleBrief> roles_ = new RepeatedField<RoleTowerRoleBrief>();

	public const int RoleEnergyInfosFieldNumber = 7;

	private static readonly FieldCodec<RoleTowerRoleEnergyInfo> _repeated_roleEnergyInfos_codec = FieldCodec.ForMessage<RoleTowerRoleEnergyInfo>(58u, RoleTowerRoleEnergyInfo.Parser);

	private readonly RepeatedField<RoleTowerRoleEnergyInfo> roleEnergyInfos_ = new RepeatedField<RoleTowerRoleEnergyInfo>();

	public const int TokenPanelInfoFieldNumber = 8;

	private RoleTowerTokenPanelInfo tokenPanelInfo_;

	public const int EquipTokenIdFieldNumber = 9;

	private int equipTokenId_;

	public const int StageInfosFieldNumber = 10;

	private static readonly FieldCodec<RoleTowerStageInfo> _repeated_stageInfos_codec = FieldCodec.ForMessage<RoleTowerStageInfo>(82u, RoleTowerStageInfo.Parser);

	private readonly RepeatedField<RoleTowerStageInfo> stageInfos_ = new RepeatedField<RoleTowerStageInfo>();

	public const int NeedBranchSelectFieldNumber = 11;

	private bool needBranchSelect_;

	public const int BranchFloorInfoFieldNumber = 12;

	private RoleTowerFloorInfo branchFloorInfo_;

	public const int TeamStarInfoFieldNumber = 13;

	private static readonly Codec<int, int> _map_teamStarInfo_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 106u);

	private readonly MapField<int, int> teamStarInfo_ = new MapField<int, int>();

	public const int PhantomInfoFieldNumber = 14;

	private RoleTowerPhantomInfo phantomInfo_;

	public const int NeedOpenUiFieldNumber = 15;

	private bool needOpenUi_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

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
	public RepeatedField<RoleTowerRoleBrief> Roles => roles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRoleEnergyInfo> RoleEnergyInfos => roleEnergyInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTokenPanelInfo TokenPanelInfo
	{
		get
		{
			return tokenPanelInfo_;
		}
		set
		{
			tokenPanelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EquipTokenId
	{
		get
		{
			return equipTokenId_;
		}
		set
		{
			equipTokenId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerStageInfo> StageInfos => stageInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedBranchSelect
	{
		get
		{
			return needBranchSelect_;
		}
		set
		{
			needBranchSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorInfo BranchFloorInfo
	{
		get
		{
			return branchFloorInfo_;
		}
		set
		{
			branchFloorInfo_ = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedOpenUi
	{
		get
		{
			return needOpenUi_;
		}
		set
		{
			needOpenUi_ = value;
		}
	}

	public static RoleTowerPrepareInfo Create()
	{
		return new RoleTowerPrepareInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareInfo(RoleTowerPrepareInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		curStageId_ = other.curStageId_;
		remainTimeMs_ = other.remainTimeMs_;
		roles_ = other.roles_.Clone();
		roleEnergyInfos_ = other.roleEnergyInfos_.Clone();
		tokenPanelInfo_ = ((other.tokenPanelInfo_ != null) ? other.tokenPanelInfo_.Clone() : null);
		equipTokenId_ = other.equipTokenId_;
		stageInfos_ = other.stageInfos_.Clone();
		needBranchSelect_ = other.needBranchSelect_;
		branchFloorInfo_ = ((other.branchFloorInfo_ != null) ? other.branchFloorInfo_.Clone() : null);
		teamStarInfo_ = other.teamStarInfo_.Clone();
		phantomInfo_ = ((other.phantomInfo_ != null) ? other.phantomInfo_.Clone() : null);
		needOpenUi_ = other.needOpenUi_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPrepareInfo Clone()
	{
		return new RoleTowerPrepareInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerPrepareInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerPrepareInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (CurStageId != other.CurStageId)
		{
			return false;
		}
		if (RemainTimeMs != other.RemainTimeMs)
		{
			return false;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		if (!roleEnergyInfos_.Equals(other.roleEnergyInfos_))
		{
			return false;
		}
		if (!object.Equals(TokenPanelInfo, other.TokenPanelInfo))
		{
			return false;
		}
		if (EquipTokenId != other.EquipTokenId)
		{
			return false;
		}
		if (!stageInfos_.Equals(other.stageInfos_))
		{
			return false;
		}
		if (NeedBranchSelect != other.NeedBranchSelect)
		{
			return false;
		}
		if (!object.Equals(BranchFloorInfo, other.BranchFloorInfo))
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
		if (NeedOpenUi != other.NeedOpenUi)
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (CurStageId != 0)
		{
			num ^= CurStageId.GetHashCode();
		}
		if (RemainTimeMs != 0L)
		{
			num ^= RemainTimeMs.GetHashCode();
		}
		num ^= ((object)roles_).GetHashCode();
		num ^= ((object)roleEnergyInfos_).GetHashCode();
		if (tokenPanelInfo_ != null)
		{
			num ^= TokenPanelInfo.GetHashCode();
		}
		if (EquipTokenId != 0)
		{
			num ^= EquipTokenId.GetHashCode();
		}
		num ^= ((object)stageInfos_).GetHashCode();
		if (NeedBranchSelect)
		{
			num ^= NeedBranchSelect.GetHashCode();
		}
		if (branchFloorInfo_ != null)
		{
			num ^= BranchFloorInfo.GetHashCode();
		}
		num ^= ((object)TeamStarInfo).GetHashCode();
		if (phantomInfo_ != null)
		{
			num ^= PhantomInfo.GetHashCode();
		}
		if (NeedOpenUi)
		{
			num ^= NeedOpenUi.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ChallengeId);
		}
		if (CurStageId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurStageId);
		}
		if (RemainTimeMs != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(RemainTimeMs);
		}
		roles_.WriteTo(ref output, _repeated_roles_codec);
		roleEnergyInfos_.WriteTo(ref output, _repeated_roleEnergyInfos_codec);
		if (tokenPanelInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)TokenPanelInfo);
		}
		if (EquipTokenId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(EquipTokenId);
		}
		stageInfos_.WriteTo(ref output, _repeated_stageInfos_codec);
		if (NeedBranchSelect)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(NeedBranchSelect);
		}
		if (branchFloorInfo_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)BranchFloorInfo);
		}
		teamStarInfo_.WriteTo(ref output, _map_teamStarInfo_codec);
		if (phantomInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)PhantomInfo);
		}
		if (NeedOpenUi)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(NeedOpenUi);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (CurStageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurStageId);
		}
		if (RemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RemainTimeMs);
		}
		num += roles_.CalculateSize(_repeated_roles_codec);
		num += roleEnergyInfos_.CalculateSize(_repeated_roleEnergyInfos_codec);
		if (tokenPanelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TokenPanelInfo);
		}
		if (EquipTokenId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipTokenId);
		}
		num += stageInfos_.CalculateSize(_repeated_stageInfos_codec);
		if (NeedBranchSelect)
		{
			num += 2;
		}
		if (branchFloorInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BranchFloorInfo);
		}
		num += teamStarInfo_.CalculateSize(_map_teamStarInfo_codec);
		if (phantomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomInfo);
		}
		if (NeedOpenUi)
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
	public void MergeFrom(RoleTowerPrepareInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeId != 0)
		{
			ChallengeId = other.ChallengeId;
		}
		if (other.CurStageId != 0)
		{
			CurStageId = other.CurStageId;
		}
		if (other.RemainTimeMs != 0L)
		{
			RemainTimeMs = other.RemainTimeMs;
		}
		roles_.Add((IEnumerable<RoleTowerRoleBrief>)other.roles_);
		roleEnergyInfos_.Add((IEnumerable<RoleTowerRoleEnergyInfo>)other.roleEnergyInfos_);
		if (other.tokenPanelInfo_ != null)
		{
			if (tokenPanelInfo_ == null)
			{
				TokenPanelInfo = new RoleTowerTokenPanelInfo();
			}
			TokenPanelInfo.MergeFrom(other.TokenPanelInfo);
		}
		if (other.EquipTokenId != 0)
		{
			EquipTokenId = other.EquipTokenId;
		}
		stageInfos_.Add((IEnumerable<RoleTowerStageInfo>)other.stageInfos_);
		if (other.NeedBranchSelect)
		{
			NeedBranchSelect = other.NeedBranchSelect;
		}
		if (other.branchFloorInfo_ != null)
		{
			if (branchFloorInfo_ == null)
			{
				BranchFloorInfo = new RoleTowerFloorInfo();
			}
			BranchFloorInfo.MergeFrom(other.BranchFloorInfo);
		}
		teamStarInfo_.MergeFrom((IDictionary<int, int>)other.teamStarInfo_);
		if (other.phantomInfo_ != null)
		{
			if (phantomInfo_ == null)
			{
				PhantomInfo = new RoleTowerPhantomInfo();
			}
			PhantomInfo.MergeFrom(other.PhantomInfo);
		}
		if (other.NeedOpenUi)
		{
			NeedOpenUi = other.NeedOpenUi;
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
			case 16u:
				ChallengeId = input.ReadInt32();
				break;
			case 24u:
				CurStageId = input.ReadInt32();
				break;
			case 32u:
				RemainTimeMs = input.ReadInt64();
				break;
			case 42u:
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			case 58u:
				roleEnergyInfos_.AddEntriesFrom(ref input, _repeated_roleEnergyInfos_codec);
				break;
			case 66u:
				if (tokenPanelInfo_ == null)
				{
					TokenPanelInfo = new RoleTowerTokenPanelInfo();
				}
				input.ReadMessage((IMessage)(object)TokenPanelInfo);
				break;
			case 72u:
				EquipTokenId = input.ReadInt32();
				break;
			case 82u:
				stageInfos_.AddEntriesFrom(ref input, _repeated_stageInfos_codec);
				break;
			case 88u:
				NeedBranchSelect = input.ReadBool();
				break;
			case 98u:
				if (branchFloorInfo_ == null)
				{
					BranchFloorInfo = new RoleTowerFloorInfo();
				}
				input.ReadMessage((IMessage)(object)BranchFloorInfo);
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
			case 120u:
				NeedOpenUi = input.ReadBool();
				break;
			}
		}
	}
}
