using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MatchTeamInfo : IMessage<MatchTeamInfo>, IMessage, IEquatable<MatchTeamInfo>, IDeepCloneable<MatchTeamInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HostIdFieldNumber = 1;

	private int hostId_;

	public const int PlayerInfosFieldNumber = 2;

	private static readonly FieldCodec<MatchPlayerInfo> _repeated_playerInfos_codec = FieldCodec.ForMessage<MatchPlayerInfo>(18u, MatchPlayerInfo.Parser);

	private readonly RepeatedField<MatchPlayerInfo> playerInfos_ = new RepeatedField<MatchPlayerInfo>();

	public const int TeamStateFieldNumber = 3;

	private MatchTeamState teamState_;

	public const int LocationFieldNumber = 4;

	private Vector location_;

	public const int RotationFieldNumber = 5;

	private Rotator rotation_;

	public const int ReadyDeadlineTimeFieldNumber = 6;

	private long readyDeadlineTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HostId
	{
		get
		{
			return hostId_;
		}
		set
		{
			hostId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MatchPlayerInfo> PlayerInfos => playerInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchTeamState TeamState
	{
		get
		{
			return teamState_;
		}
		set
		{
			teamState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ReadyDeadlineTime
	{
		get
		{
			return readyDeadlineTime_;
		}
		set
		{
			readyDeadlineTime_ = value;
		}
	}

	public static MatchTeamInfo Create()
	{
		return new MatchTeamInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchTeamInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchTeamInfo(MatchTeamInfo other)
		: this()
	{
		hostId_ = other.hostId_;
		playerInfos_ = other.playerInfos_.Clone();
		teamState_ = other.teamState_;
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		readyDeadlineTime_ = other.readyDeadlineTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchTeamInfo Clone()
	{
		return new MatchTeamInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatchTeamInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatchTeamInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HostId != other.HostId)
		{
			return false;
		}
		if (!playerInfos_.Equals(other.playerInfos_))
		{
			return false;
		}
		if (TeamState != other.TeamState)
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (ReadyDeadlineTime != other.ReadyDeadlineTime)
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
		if (HostId != 0)
		{
			num ^= HostId.GetHashCode();
		}
		num ^= ((object)playerInfos_).GetHashCode();
		if (TeamState != MatchTeamState.WaiteConfirm)
		{
			num ^= TeamState.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (ReadyDeadlineTime != 0L)
		{
			num ^= ReadyDeadlineTime.GetHashCode();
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
		if (HostId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HostId);
		}
		playerInfos_.WriteTo(ref output, _repeated_playerInfos_codec);
		if (TeamState != MatchTeamState.WaiteConfirm)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)TeamState);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (ReadyDeadlineTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(ReadyDeadlineTime);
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
		if (HostId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostId);
		}
		num += playerInfos_.CalculateSize(_repeated_playerInfos_codec);
		if (TeamState != MatchTeamState.WaiteConfirm)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TeamState);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (ReadyDeadlineTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReadyDeadlineTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MatchTeamInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HostId != 0)
		{
			HostId = other.HostId;
		}
		playerInfos_.Add((IEnumerable<MatchPlayerInfo>)other.playerInfos_);
		if (other.TeamState != MatchTeamState.WaiteConfirm)
		{
			TeamState = other.TeamState;
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.ReadyDeadlineTime != 0L)
		{
			ReadyDeadlineTime = other.ReadyDeadlineTime;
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
				HostId = input.ReadInt32();
				break;
			case 18u:
				playerInfos_.AddEntriesFrom(ref input, _repeated_playerInfos_codec);
				break;
			case 24u:
				TeamState = (MatchTeamState)input.ReadEnum();
				break;
			case 34u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 42u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 48u:
				ReadyDeadlineTime = input.ReadInt64();
				break;
			}
		}
	}
}
