using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerStageInfo : IMessage<RoleTowerStageInfo>, IMessage, IEquatable<RoleTowerStageInfo>, IDeepCloneable<RoleTowerStageInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerStageInfo> _parser = new MessageParser<RoleTowerStageInfo>((Func<RoleTowerStageInfo>)(() => new RoleTowerStageInfo()));

	private UnknownFieldSet _unknownFields;

	public const int StageIdFieldNumber = 1;

	private int stageId_;

	public const int StateFieldNumber = 2;

	private RoleTowerStageState state_;

	public const int EnergyCostFieldNumber = 3;

	private int energyCost_;

	public const int PassRemainTimeMsFieldNumber = 4;

	private long passRemainTimeMs_;

	public const int PassRolesFieldNumber = 5;

	private static readonly FieldCodec<RoleTowerRoleBrief> _repeated_passRoles_codec = FieldCodec.ForMessage<RoleTowerRoleBrief>(42u, RoleTowerRoleBrief.Parser);

	private readonly RepeatedField<RoleTowerRoleBrief> passRoles_ = new RepeatedField<RoleTowerRoleBrief>();

	public const int FloorInfosFieldNumber = 6;

	private static readonly FieldCodec<RoleTowerFloorInfo> _repeated_floorInfos_codec = FieldCodec.ForMessage<RoleTowerFloorInfo>(50u, RoleTowerFloorInfo.Parser);

	private readonly RepeatedField<RoleTowerFloorInfo> floorInfos_ = new RepeatedField<RoleTowerFloorInfo>();

	public const int RoleSnapshotsFieldNumber = 7;

	private static readonly FieldCodec<RoleTowerRoleSnapshot> _repeated_roleSnapshots_codec = FieldCodec.ForMessage<RoleTowerRoleSnapshot>(58u, RoleTowerRoleSnapshot.Parser);

	private readonly RepeatedField<RoleTowerRoleSnapshot> roleSnapshots_ = new RepeatedField<RoleTowerRoleSnapshot>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerStageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StageId
	{
		get
		{
			return stageId_;
		}
		set
		{
			stageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EnergyCost
	{
		get
		{
			return energyCost_;
		}
		set
		{
			energyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PassRemainTimeMs
	{
		get
		{
			return passRemainTimeMs_;
		}
		set
		{
			passRemainTimeMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRoleBrief> PassRoles => passRoles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerFloorInfo> FloorInfos => floorInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRoleSnapshot> RoleSnapshots => roleSnapshots_;

	public static RoleTowerStageInfo Create()
	{
		return new RoleTowerStageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageInfo(RoleTowerStageInfo other)
		: this()
	{
		stageId_ = other.stageId_;
		state_ = other.state_;
		energyCost_ = other.energyCost_;
		passRemainTimeMs_ = other.passRemainTimeMs_;
		passRoles_ = other.passRoles_.Clone();
		floorInfos_ = other.floorInfos_.Clone();
		roleSnapshots_ = other.roleSnapshots_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageInfo Clone()
	{
		return new RoleTowerStageInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerStageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerStageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StageId != other.StageId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (EnergyCost != other.EnergyCost)
		{
			return false;
		}
		if (PassRemainTimeMs != other.PassRemainTimeMs)
		{
			return false;
		}
		if (!passRoles_.Equals(other.passRoles_))
		{
			return false;
		}
		if (!floorInfos_.Equals(other.floorInfos_))
		{
			return false;
		}
		if (!roleSnapshots_.Equals(other.roleSnapshots_))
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
		if (StageId != 0)
		{
			num ^= StageId.GetHashCode();
		}
		if (State != RoleTowerStageState.NotPass)
		{
			num ^= State.GetHashCode();
		}
		if (EnergyCost != 0)
		{
			num ^= EnergyCost.GetHashCode();
		}
		if (PassRemainTimeMs != 0L)
		{
			num ^= PassRemainTimeMs.GetHashCode();
		}
		num ^= ((object)passRoles_).GetHashCode();
		num ^= ((object)floorInfos_).GetHashCode();
		num ^= ((object)roleSnapshots_).GetHashCode();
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
		if (StageId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(StageId);
		}
		if (State != RoleTowerStageState.NotPass)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)State);
		}
		if (EnergyCost != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(EnergyCost);
		}
		if (PassRemainTimeMs != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(PassRemainTimeMs);
		}
		passRoles_.WriteTo(ref output, _repeated_passRoles_codec);
		floorInfos_.WriteTo(ref output, _repeated_floorInfos_codec);
		roleSnapshots_.WriteTo(ref output, _repeated_roleSnapshots_codec);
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
		if (StageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageId);
		}
		if (State != RoleTowerStageState.NotPass)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (EnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCost);
		}
		if (PassRemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PassRemainTimeMs);
		}
		num += passRoles_.CalculateSize(_repeated_passRoles_codec);
		num += floorInfos_.CalculateSize(_repeated_floorInfos_codec);
		num += roleSnapshots_.CalculateSize(_repeated_roleSnapshots_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerStageInfo other)
	{
		if (other != null)
		{
			if (other.StageId != 0)
			{
				StageId = other.StageId;
			}
			if (other.State != RoleTowerStageState.NotPass)
			{
				State = other.State;
			}
			if (other.EnergyCost != 0)
			{
				EnergyCost = other.EnergyCost;
			}
			if (other.PassRemainTimeMs != 0L)
			{
				PassRemainTimeMs = other.PassRemainTimeMs;
			}
			passRoles_.Add((IEnumerable<RoleTowerRoleBrief>)other.passRoles_);
			floorInfos_.Add((IEnumerable<RoleTowerFloorInfo>)other.floorInfos_);
			roleSnapshots_.Add((IEnumerable<RoleTowerRoleSnapshot>)other.roleSnapshots_);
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
				StageId = input.ReadInt32();
				break;
			case 16u:
				State = (RoleTowerStageState)input.ReadEnum();
				break;
			case 24u:
				EnergyCost = input.ReadInt32();
				break;
			case 32u:
				PassRemainTimeMs = input.ReadInt64();
				break;
			case 42u:
				passRoles_.AddEntriesFrom(ref input, _repeated_passRoles_codec);
				break;
			case 50u:
				floorInfos_.AddEntriesFrom(ref input, _repeated_floorInfos_codec);
				break;
			case 58u:
				roleSnapshots_.AddEntriesFrom(ref input, _repeated_roleSnapshots_codec);
				break;
			}
		}
	}
}
