using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsInstanceDangoAction : IMessage<RacingBetsInstanceDangoAction>, IMessage, IEquatable<RacingBetsInstanceDangoAction>, IDeepCloneable<RacingBetsInstanceDangoAction>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		Move = 2,
		Dice = 3,
		Skill = 4,
		ChangeHigh = 5,
		Transmit = 8,
		OrganEffect = 9,
		BlackHoleTransmit = 10
	}

	private static readonly MessageParser<RacingBetsInstanceDangoAction> _parser = new MessageParser<RacingBetsInstanceDangoAction>((Func<RacingBetsInstanceDangoAction>)(() => new RacingBetsInstanceDangoAction()));

	private UnknownFieldSet _unknownFields;

	public const int ActionTypeFieldNumber = 1;

	private RacingBetsDangoActionType actionType_;

	public const int MoveFieldNumber = 2;

	public const int DiceFieldNumber = 3;

	public const int SkillFieldNumber = 4;

	public const int ChangeHighFieldNumber = 5;

	public const int TransmitFieldNumber = 8;

	public const int OrganEffectFieldNumber = 9;

	public const int BlackHoleTransmitFieldNumber = 10;

	public const int IndexFieldNumber = 6;

	private int index_;

	public const int BulletScreenTimesFieldNumber = 7;

	private static readonly FieldCodec<BulletScreenTimes> _repeated_bulletScreenTimes_codec = FieldCodec.ForMessage<BulletScreenTimes>(58u, Aki.Protocol.BulletScreenTimes.Parser);

	private readonly RepeatedField<BulletScreenTimes> bulletScreenTimes_ = new RepeatedField<BulletScreenTimes>();

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsInstanceDangoAction> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionType ActionType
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
	public RacingBetsDangoActionDice Dice
	{
		get
		{
			if (dataCase_ != DataOneofCase.Dice)
			{
				return null;
			}
			return (RacingBetsDangoActionDice)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Dice : DataOneofCase.None);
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
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BulletScreenTimes> BulletScreenTimes => bulletScreenTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static RacingBetsInstanceDangoAction Create()
	{
		return new RacingBetsInstanceDangoAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsInstanceDangoAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsInstanceDangoAction(RacingBetsInstanceDangoAction other)
		: this()
	{
		actionType_ = other.actionType_;
		index_ = other.index_;
		bulletScreenTimes_ = other.bulletScreenTimes_.Clone();
		switch (other.DataCase)
		{
		case DataOneofCase.Move:
			Move = other.Move.Clone();
			break;
		case DataOneofCase.Dice:
			Dice = other.Dice.Clone();
			break;
		case DataOneofCase.Skill:
			Skill = other.Skill.Clone();
			break;
		case DataOneofCase.ChangeHigh:
			ChangeHigh = other.ChangeHigh.Clone();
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
	public RacingBetsInstanceDangoAction Clone()
	{
		return new RacingBetsInstanceDangoAction(this);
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
		return Equals(other as RacingBetsInstanceDangoAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsInstanceDangoAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActionType != other.ActionType)
		{
			return false;
		}
		if (!object.Equals(Move, other.Move))
		{
			return false;
		}
		if (!object.Equals(Dice, other.Dice))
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
		if (Index != other.Index)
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
		if (ActionType != RacingBetsDangoActionType.Move)
		{
			num ^= ActionType.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Move)
		{
			num ^= Move.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Dice)
		{
			num ^= Dice.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Skill)
		{
			num ^= Skill.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ChangeHigh)
		{
			num ^= ChangeHigh.GetHashCode();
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (ActionType != RacingBetsDangoActionType.Move)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ActionType);
		}
		if (dataCase_ == DataOneofCase.Move)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Move);
		}
		if (dataCase_ == DataOneofCase.Dice)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Dice);
		}
		if (dataCase_ == DataOneofCase.Skill)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Skill);
		}
		if (dataCase_ == DataOneofCase.ChangeHigh)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)ChangeHigh);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Index);
		}
		bulletScreenTimes_.WriteTo(ref output, _repeated_bulletScreenTimes_codec);
		if (dataCase_ == DataOneofCase.Transmit)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Transmit);
		}
		if (dataCase_ == DataOneofCase.OrganEffect)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)OrganEffect);
		}
		if (dataCase_ == DataOneofCase.BlackHoleTransmit)
		{
			output.WriteRawTag((byte)82);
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
		if (ActionType != RacingBetsDangoActionType.Move)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActionType);
		}
		if (dataCase_ == DataOneofCase.Move)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Move);
		}
		if (dataCase_ == DataOneofCase.Dice)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Dice);
		}
		if (dataCase_ == DataOneofCase.Skill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Skill);
		}
		if (dataCase_ == DataOneofCase.ChangeHigh)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeHigh);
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
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BlackHoleTransmit);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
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
	public void MergeFrom(RacingBetsInstanceDangoAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActionType != RacingBetsDangoActionType.Move)
		{
			ActionType = other.ActionType;
		}
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		bulletScreenTimes_.Add((IEnumerable<BulletScreenTimes>)other.bulletScreenTimes_);
		switch (other.DataCase)
		{
		case DataOneofCase.Move:
			if (Move == null)
			{
				Move = new RacingBetsDangoActionMove();
			}
			Move.MergeFrom(other.Move);
			break;
		case DataOneofCase.Dice:
			if (Dice == null)
			{
				Dice = new RacingBetsDangoActionDice();
			}
			Dice.MergeFrom(other.Dice);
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
				ActionType = (RacingBetsDangoActionType)input.ReadEnum();
				break;
			case 18u:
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
			case 26u:
			{
				RacingBetsDangoActionDice racingBetsDangoActionDice = new RacingBetsDangoActionDice();
				if (dataCase_ == DataOneofCase.Dice)
				{
					racingBetsDangoActionDice.MergeFrom(Dice);
				}
				input.ReadMessage((IMessage)(object)racingBetsDangoActionDice);
				Dice = racingBetsDangoActionDice;
				break;
			}
			case 34u:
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
			case 42u:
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
			case 48u:
				Index = input.ReadInt32();
				break;
			case 58u:
				bulletScreenTimes_.AddEntriesFrom(ref input, _repeated_bulletScreenTimes_codec);
				break;
			case 66u:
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
			case 74u:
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
			case 82u:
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
