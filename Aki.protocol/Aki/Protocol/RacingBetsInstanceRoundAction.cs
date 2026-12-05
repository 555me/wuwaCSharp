using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsInstanceRoundAction : IMessage<RacingBetsInstanceRoundAction>, IMessage, IEquatable<RacingBetsInstanceRoundAction>, IDeepCloneable<RacingBetsInstanceRoundAction>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		DungeonStart = 3,
		RoundStart = 4,
		DangoStart = 5,
		DiceInfo = 6,
		Move = 7,
		Skill = 8,
		ChangeHigh = 9,
		CameraMove = 10,
		Destination = 11,
		UpdateRank = 12,
		Transmit = 14,
		OrganEffect = 15,
		BlackHoleTransmit = 16
	}

	private static readonly MessageParser<RacingBetsInstanceRoundAction> _parser = new MessageParser<RacingBetsInstanceRoundAction>((Func<RacingBetsInstanceRoundAction>)(() => new RacingBetsInstanceRoundAction()));

	private UnknownFieldSet _unknownFields;

	public const int ActionIndexFieldNumber = 1;

	private int actionIndex_;

	public const int ActionTypeFieldNumber = 2;

	private RacingBetsRoundActionType actionType_;

	public const int DungeonStartFieldNumber = 3;

	public const int RoundStartFieldNumber = 4;

	public const int DangoStartFieldNumber = 5;

	public const int DiceInfoFieldNumber = 6;

	public const int MoveFieldNumber = 7;

	public const int SkillFieldNumber = 8;

	public const int ChangeHighFieldNumber = 9;

	public const int CameraMoveFieldNumber = 10;

	public const int DestinationFieldNumber = 11;

	public const int UpdateRankFieldNumber = 12;

	public const int TransmitFieldNumber = 14;

	public const int OrganEffectFieldNumber = 15;

	public const int BlackHoleTransmitFieldNumber = 16;

	public const int BulletScreenTimesFieldNumber = 13;

	private static readonly FieldCodec<BulletScreenTimes> _repeated_bulletScreenTimes_codec = FieldCodec.ForMessage<BulletScreenTimes>(106u, Aki.Protocol.BulletScreenTimes.Parser);

	private readonly RepeatedField<BulletScreenTimes> bulletScreenTimes_ = new RepeatedField<BulletScreenTimes>();

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsInstanceRoundAction> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActionIndex
	{
		get
		{
			return actionIndex_;
		}
		set
		{
			actionIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRoundActionType ActionType
	{
		get
		{
			return actionType_;
		}
		set
		{
			actionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDungeonStart DungeonStart
	{
		get
		{
			if (dataCase_ != DataOneofCase.DungeonStart)
			{
				return null;
			}
			return (RacingBetsDungeonStart)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DungeonStart : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsRoundStart RoundStart
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoundStart)
			{
				return null;
			}
			return (RacingBetsRoundStart)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoundStart : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoRoundStart DangoStart
	{
		get
		{
			if (dataCase_ != DataOneofCase.DangoStart)
			{
				return null;
			}
			return (RacingBetsDangoRoundStart)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DangoStart : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDiceInfo DiceInfo
	{
		get
		{
			if (dataCase_ != DataOneofCase.DiceInfo)
			{
				return null;
			}
			return (RacingBetsDiceInfo)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DiceInfo : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionMove Move
	{
		get
		{
			if (dataCase_ != DataOneofCase.Move)
			{
				return null;
			}
			return (RacingBetsDangoActionMove)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Move : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionSkill Skill
	{
		get
		{
			if (dataCase_ != DataOneofCase.Skill)
			{
				return null;
			}
			return (RacingBetsDangoActionSkill)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Skill : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionChangeHigh ChangeHigh
	{
		get
		{
			if (dataCase_ != DataOneofCase.ChangeHigh)
			{
				return null;
			}
			return (RacingBetsDangoActionChangeHigh)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ChangeHigh : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoCameraMove CameraMove
	{
		get
		{
			if (dataCase_ != DataOneofCase.CameraMove)
			{
				return null;
			}
			return (RacingBetsDangoCameraMove)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.CameraMove : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDestination Destination
	{
		get
		{
			if (dataCase_ != DataOneofCase.Destination)
			{
				return null;
			}
			return (RacingBetsDestination)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Destination : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsUpdateRank UpdateRank
	{
		get
		{
			if (dataCase_ != DataOneofCase.UpdateRank)
			{
				return null;
			}
			return (RacingBetsUpdateRank)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UpdateRank : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionTransmit Transmit
	{
		get
		{
			if (dataCase_ != DataOneofCase.Transmit)
			{
				return null;
			}
			return (RacingBetsDangoActionTransmit)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Transmit : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsOrganEffect OrganEffect
	{
		get
		{
			if (dataCase_ != DataOneofCase.OrganEffect)
			{
				return null;
			}
			return (RacingBetsOrganEffect)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.OrganEffect : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionBlackHoleTransmit BlackHoleTransmit
	{
		get
		{
			if (dataCase_ != DataOneofCase.BlackHoleTransmit)
			{
				return null;
			}
			return (RacingBetsDangoActionBlackHoleTransmit)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BlackHoleTransmit : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BulletScreenTimes> BulletScreenTimes => bulletScreenTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static RacingBetsInstanceRoundAction Create()
	{
		return new RacingBetsInstanceRoundAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsInstanceRoundAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsInstanceRoundAction(RacingBetsInstanceRoundAction other)
		: this()
	{
		actionIndex_ = other.actionIndex_;
		actionType_ = other.actionType_;
		bulletScreenTimes_ = other.bulletScreenTimes_.Clone();
		switch (other.DataCase)
		{
		case DataOneofCase.DungeonStart:
			DungeonStart = other.DungeonStart.Clone();
			break;
		case DataOneofCase.RoundStart:
			RoundStart = other.RoundStart.Clone();
			break;
		case DataOneofCase.DangoStart:
			DangoStart = other.DangoStart.Clone();
			break;
		case DataOneofCase.DiceInfo:
			DiceInfo = other.DiceInfo.Clone();
			break;
		case DataOneofCase.Move:
			Move = other.Move.Clone();
			break;
		case DataOneofCase.Skill:
			Skill = other.Skill.Clone();
			break;
		case DataOneofCase.ChangeHigh:
			ChangeHigh = other.ChangeHigh.Clone();
			break;
		case DataOneofCase.CameraMove:
			CameraMove = other.CameraMove.Clone();
			break;
		case DataOneofCase.Destination:
			Destination = other.Destination.Clone();
			break;
		case DataOneofCase.UpdateRank:
			UpdateRank = other.UpdateRank.Clone();
			break;
		case DataOneofCase.Transmit:
			Transmit = other.Transmit.Clone();
			break;
		case DataOneofCase.OrganEffect:
			OrganEffect = other.OrganEffect.Clone();
			break;
		case DataOneofCase.BlackHoleTransmit:
			BlackHoleTransmit = other.BlackHoleTransmit.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsInstanceRoundAction Clone()
	{
		return new RacingBetsInstanceRoundAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsInstanceRoundAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsInstanceRoundAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActionIndex != other.ActionIndex)
		{
			return false;
		}
		if (ActionType != other.ActionType)
		{
			return false;
		}
		if (!object.Equals(DungeonStart, other.DungeonStart))
		{
			return false;
		}
		if (!object.Equals(RoundStart, other.RoundStart))
		{
			return false;
		}
		if (!object.Equals(DangoStart, other.DangoStart))
		{
			return false;
		}
		if (!object.Equals(DiceInfo, other.DiceInfo))
		{
			return false;
		}
		if (!object.Equals(Move, other.Move))
		{
			return false;
		}
		if (!object.Equals(Skill, other.Skill))
		{
			return false;
		}
		if (!object.Equals(ChangeHigh, other.ChangeHigh))
		{
			return false;
		}
		if (!object.Equals(CameraMove, other.CameraMove))
		{
			return false;
		}
		if (!object.Equals(Destination, other.Destination))
		{
			return false;
		}
		if (!object.Equals(UpdateRank, other.UpdateRank))
		{
			return false;
		}
		if (!object.Equals(Transmit, other.Transmit))
		{
			return false;
		}
		if (!object.Equals(OrganEffect, other.OrganEffect))
		{
			return false;
		}
		if (!object.Equals(BlackHoleTransmit, other.BlackHoleTransmit))
		{
			return false;
		}
		if (!bulletScreenTimes_.Equals(other.bulletScreenTimes_))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (ActionIndex != 0)
		{
			num ^= ActionIndex.GetHashCode();
		}
		if (ActionType != RacingBetsRoundActionType.MatchStart)
		{
			num ^= ActionType.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DungeonStart)
		{
			num ^= DungeonStart.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoundStart)
		{
			num ^= RoundStart.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DangoStart)
		{
			num ^= DangoStart.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DiceInfo)
		{
			num ^= DiceInfo.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Move)
		{
			num ^= Move.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Skill)
		{
			num ^= Skill.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ChangeHigh)
		{
			num ^= ChangeHigh.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.CameraMove)
		{
			num ^= CameraMove.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Destination)
		{
			num ^= Destination.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UpdateRank)
		{
			num ^= UpdateRank.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Transmit)
		{
			num ^= Transmit.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.OrganEffect)
		{
			num ^= OrganEffect.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.BlackHoleTransmit)
		{
			num ^= BlackHoleTransmit.GetHashCode();
		}
		num ^= ((object)bulletScreenTimes_).GetHashCode();
		num ^= (int)dataCase_;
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
		if (ActionIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActionIndex);
		}
		if (ActionType != RacingBetsRoundActionType.MatchStart)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ActionType);
		}
		if (dataCase_ == DataOneofCase.DungeonStart)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)DungeonStart);
		}
		if (dataCase_ == DataOneofCase.RoundStart)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)RoundStart);
		}
		if (dataCase_ == DataOneofCase.DangoStart)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)DangoStart);
		}
		if (dataCase_ == DataOneofCase.DiceInfo)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)DiceInfo);
		}
		if (dataCase_ == DataOneofCase.Move)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Move);
		}
		if (dataCase_ == DataOneofCase.Skill)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Skill);
		}
		if (dataCase_ == DataOneofCase.ChangeHigh)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)ChangeHigh);
		}
		if (dataCase_ == DataOneofCase.CameraMove)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)CameraMove);
		}
		if (dataCase_ == DataOneofCase.Destination)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Destination);
		}
		if (dataCase_ == DataOneofCase.UpdateRank)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)UpdateRank);
		}
		bulletScreenTimes_.WriteTo(ref output, _repeated_bulletScreenTimes_codec);
		if (dataCase_ == DataOneofCase.Transmit)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)Transmit);
		}
		if (dataCase_ == DataOneofCase.OrganEffect)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)OrganEffect);
		}
		if (dataCase_ == DataOneofCase.BlackHoleTransmit)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)BlackHoleTransmit);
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
		if (ActionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionIndex);
		}
		if (ActionType != RacingBetsRoundActionType.MatchStart)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActionType);
		}
		if (dataCase_ == DataOneofCase.DungeonStart)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DungeonStart);
		}
		if (dataCase_ == DataOneofCase.RoundStart)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoundStart);
		}
		if (dataCase_ == DataOneofCase.DangoStart)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DangoStart);
		}
		if (dataCase_ == DataOneofCase.DiceInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DiceInfo);
		}
		if (dataCase_ == DataOneofCase.Move)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Move);
		}
		if (dataCase_ == DataOneofCase.Skill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Skill);
		}
		if (dataCase_ == DataOneofCase.ChangeHigh)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeHigh);
		}
		if (dataCase_ == DataOneofCase.CameraMove)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CameraMove);
		}
		if (dataCase_ == DataOneofCase.Destination)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Destination);
		}
		if (dataCase_ == DataOneofCase.UpdateRank)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UpdateRank);
		}
		if (dataCase_ == DataOneofCase.Transmit)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Transmit);
		}
		if (dataCase_ == DataOneofCase.OrganEffect)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrganEffect);
		}
		if (dataCase_ == DataOneofCase.BlackHoleTransmit)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BlackHoleTransmit);
		}
		num += bulletScreenTimes_.CalculateSize(_repeated_bulletScreenTimes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsInstanceRoundAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActionIndex != 0)
		{
			ActionIndex = other.ActionIndex;
		}
		if (other.ActionType != RacingBetsRoundActionType.MatchStart)
		{
			ActionType = other.ActionType;
		}
		bulletScreenTimes_.Add((IEnumerable<BulletScreenTimes>)other.bulletScreenTimes_);
		switch (other.DataCase)
		{
		case DataOneofCase.DungeonStart:
			if (DungeonStart == null)
			{
				DungeonStart = new RacingBetsDungeonStart();
			}
			DungeonStart.MergeFrom(other.DungeonStart);
			break;
		case DataOneofCase.RoundStart:
			if (RoundStart == null)
			{
				RoundStart = new RacingBetsRoundStart();
			}
			RoundStart.MergeFrom(other.RoundStart);
			break;
		case DataOneofCase.DangoStart:
			if (DangoStart == null)
			{
				DangoStart = new RacingBetsDangoRoundStart();
			}
			DangoStart.MergeFrom(other.DangoStart);
			break;
		case DataOneofCase.DiceInfo:
			if (DiceInfo == null)
			{
				DiceInfo = new RacingBetsDiceInfo();
			}
			DiceInfo.MergeFrom(other.DiceInfo);
			break;
		case DataOneofCase.Move:
			if (Move == null)
			{
				Move = new RacingBetsDangoActionMove();
			}
			Move.MergeFrom(other.Move);
			break;
		case DataOneofCase.Skill:
			if (Skill == null)
			{
				Skill = new RacingBetsDangoActionSkill();
			}
			Skill.MergeFrom(other.Skill);
			break;
		case DataOneofCase.ChangeHigh:
			if (ChangeHigh == null)
			{
				ChangeHigh = new RacingBetsDangoActionChangeHigh();
			}
			ChangeHigh.MergeFrom(other.ChangeHigh);
			break;
		case DataOneofCase.CameraMove:
			if (CameraMove == null)
			{
				CameraMove = new RacingBetsDangoCameraMove();
			}
			CameraMove.MergeFrom(other.CameraMove);
			break;
		case DataOneofCase.Destination:
			if (Destination == null)
			{
				Destination = new RacingBetsDestination();
			}
			Destination.MergeFrom(other.Destination);
			break;
		case DataOneofCase.UpdateRank:
			if (UpdateRank == null)
			{
				UpdateRank = new RacingBetsUpdateRank();
			}
			UpdateRank.MergeFrom(other.UpdateRank);
			break;
		case DataOneofCase.Transmit:
			if (Transmit == null)
			{
				Transmit = new RacingBetsDangoActionTransmit();
			}
			Transmit.MergeFrom(other.Transmit);
			break;
		case DataOneofCase.OrganEffect:
			if (OrganEffect == null)
			{
				OrganEffect = new RacingBetsOrganEffect();
			}
			OrganEffect.MergeFrom(other.OrganEffect);
			break;
		case DataOneofCase.BlackHoleTransmit:
			if (BlackHoleTransmit == null)
			{
				BlackHoleTransmit = new RacingBetsDangoActionBlackHoleTransmit();
			}
			BlackHoleTransmit.MergeFrom(other.BlackHoleTransmit);
			break;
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
				ActionIndex = input.ReadInt32();
				break;
			case 16u:
				ActionType = (RacingBetsRoundActionType)input.ReadEnum();
				break;
			case 26u:
			{
				RacingBetsDungeonStart racingBetsDungeonStart = new RacingBetsDungeonStart();
				if (dataCase_ == DataOneofCase.DungeonStart)
				{
					racingBetsDungeonStart.MergeFrom(DungeonStart);
				}
				input.ReadMessage((IMessage)(object)racingBetsDungeonStart);
				DungeonStart = racingBetsDungeonStart;
				break;
			}
			case 34u:
			{
				RacingBetsRoundStart racingBetsRoundStart = new RacingBetsRoundStart();
				if (dataCase_ == DataOneofCase.RoundStart)
				{
					racingBetsRoundStart.MergeFrom(RoundStart);
				}
				input.ReadMessage((IMessage)(object)racingBetsRoundStart);
				RoundStart = racingBetsRoundStart;
				break;
			}
			case 42u:
			{
				RacingBetsDangoRoundStart racingBetsDangoRoundStart = new RacingBetsDangoRoundStart();
				if (dataCase_ == DataOneofCase.DangoStart)
				{
					racingBetsDangoRoundStart.MergeFrom(DangoStart);
				}
				input.ReadMessage((IMessage)(object)racingBetsDangoRoundStart);
				DangoStart = racingBetsDangoRoundStart;
				break;
			}
			case 50u:
			{
				RacingBetsDiceInfo racingBetsDiceInfo = new RacingBetsDiceInfo();
				if (dataCase_ == DataOneofCase.DiceInfo)
				{
					racingBetsDiceInfo.MergeFrom(DiceInfo);
				}
				input.ReadMessage((IMessage)(object)racingBetsDiceInfo);
				DiceInfo = racingBetsDiceInfo;
				break;
			}
			case 58u:
			{
				RacingBetsDangoActionMove racingBetsDangoActionMove = new RacingBetsDangoActionMove();
				if (dataCase_ == DataOneofCase.Move)
				{
					racingBetsDangoActionMove.MergeFrom(Move);
				}
				input.ReadMessage((IMessage)(object)racingBetsDangoActionMove);
				Move = racingBetsDangoActionMove;
				break;
			}
			case 66u:
			{
				RacingBetsDangoActionSkill racingBetsDangoActionSkill = new RacingBetsDangoActionSkill();
				if (dataCase_ == DataOneofCase.Skill)
				{
					racingBetsDangoActionSkill.MergeFrom(Skill);
				}
				input.ReadMessage((IMessage)(object)racingBetsDangoActionSkill);
				Skill = racingBetsDangoActionSkill;
				break;
			}
			case 74u:
			{
				RacingBetsDangoActionChangeHigh racingBetsDangoActionChangeHigh = new RacingBetsDangoActionChangeHigh();
				if (dataCase_ == DataOneofCase.ChangeHigh)
				{
					racingBetsDangoActionChangeHigh.MergeFrom(ChangeHigh);
				}
				input.ReadMessage((IMessage)(object)racingBetsDangoActionChangeHigh);
				ChangeHigh = racingBetsDangoActionChangeHigh;
				break;
			}
			case 82u:
			{
				RacingBetsDangoCameraMove racingBetsDangoCameraMove = new RacingBetsDangoCameraMove();
				if (dataCase_ == DataOneofCase.CameraMove)
				{
					racingBetsDangoCameraMove.MergeFrom(CameraMove);
				}
				input.ReadMessage((IMessage)(object)racingBetsDangoCameraMove);
				CameraMove = racingBetsDangoCameraMove;
				break;
			}
			case 90u:
			{
				RacingBetsDestination racingBetsDestination = new RacingBetsDestination();
				if (dataCase_ == DataOneofCase.Destination)
				{
					racingBetsDestination.MergeFrom(Destination);
				}
				input.ReadMessage((IMessage)(object)racingBetsDestination);
				Destination = racingBetsDestination;
				break;
			}
			case 98u:
			{
				RacingBetsUpdateRank racingBetsUpdateRank = new RacingBetsUpdateRank();
				if (dataCase_ == DataOneofCase.UpdateRank)
				{
					racingBetsUpdateRank.MergeFrom(UpdateRank);
				}
				input.ReadMessage((IMessage)(object)racingBetsUpdateRank);
				UpdateRank = racingBetsUpdateRank;
				break;
			}
			case 106u:
				bulletScreenTimes_.AddEntriesFrom(ref input, _repeated_bulletScreenTimes_codec);
				break;
			case 114u:
			{
				RacingBetsDangoActionTransmit racingBetsDangoActionTransmit = new RacingBetsDangoActionTransmit();
				if (dataCase_ == DataOneofCase.Transmit)
				{
					racingBetsDangoActionTransmit.MergeFrom(Transmit);
				}
				input.ReadMessage((IMessage)(object)racingBetsDangoActionTransmit);
				Transmit = racingBetsDangoActionTransmit;
				break;
			}
			case 122u:
			{
				RacingBetsOrganEffect racingBetsOrganEffect = new RacingBetsOrganEffect();
				if (dataCase_ == DataOneofCase.OrganEffect)
				{
					racingBetsOrganEffect.MergeFrom(OrganEffect);
				}
				input.ReadMessage((IMessage)(object)racingBetsOrganEffect);
				OrganEffect = racingBetsOrganEffect;
				break;
			}
			case 130u:
			{
				RacingBetsDangoActionBlackHoleTransmit racingBetsDangoActionBlackHoleTransmit = new RacingBetsDangoActionBlackHoleTransmit();
				if (dataCase_ == DataOneofCase.BlackHoleTransmit)
				{
					racingBetsDangoActionBlackHoleTransmit.MergeFrom(BlackHoleTransmit);
				}
				input.ReadMessage((IMessage)(object)racingBetsDangoActionBlackHoleTransmit);
				BlackHoleTransmit = racingBetsDangoActionBlackHoleTransmit;
				break;
			}
			}
		}
	}
}
