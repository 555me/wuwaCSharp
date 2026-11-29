using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchActionMsg : IMessage<DiceGameMatchActionMsg>, IMessage, IEquatable<DiceGameMatchActionMsg>, IDeepCloneable<DiceGameMatchActionMsg>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		Roll = 6,
		Grab = 7,
		Farkle = 8,
		HotDice = 9,
		Effect = 10,
		Attack = 11,
		Emoji = 12,
		Continue = 13,
		Bank = 14,
		TurnSwitch = 15,
		LegalGrabChange = 16,
		DirectDamage = 17,
		UpdateBadgeMark = 18,
		MarkActivate = 19,
		MarkExpire = 20,
		UpdateScore = 21,
		SetDirectDamageDice = 22,
		DiceLessScore = 23,
		AddDice = 24,
		RefreshDice = 25,
		ChangeDiceFace = 26,
		RemoveDice = 27,
		TaskUpdate = 28,
		OneLineDice = 29,
		ShowDiceModelEffect = 30,
		EttleBounsChange = 31,
		HpRecover = 32,
		UnitActivate = 33,
		WeatherCountUpdate = 34,
		RefreshIllegalDice = 35,
		LockUnit = 36,
		WantedDamage = 37,
		PreActivate = 38,
		Guide = 39
	}

	private static readonly MessageParser<DiceGameMatchActionMsg> _parser = new MessageParser<DiceGameMatchActionMsg>((Func<DiceGameMatchActionMsg>)(() => new DiceGameMatchActionMsg()));

	private UnknownFieldSet _unknownFields;

	public const int OwnerUnitTypeFieldNumber = 1;

	private DiceGameMatchActionOwnerType ownerUnitType_;

	public const int OwnerUnitIncIdFieldNumber = 2;

	private int ownerUnitIncId_;

	public const int ActionTypeFieldNumber = 3;

	private DiceGameMatchActionType actionType_;

	public const int ReasonKeyFieldNumber = 4;

	private int reasonKey_;

	public const int ProducerIncIdFieldNumber = 5;

	private int producerIncId_;

	public const int RollFieldNumber = 6;

	public const int GrabFieldNumber = 7;

	public const int FarkleFieldNumber = 8;

	public const int HotDiceFieldNumber = 9;

	public const int EffectFieldNumber = 10;

	public const int AttackFieldNumber = 11;

	public const int EmojiFieldNumber = 12;

	public const int ContinueFieldNumber = 13;

	public const int BankFieldNumber = 14;

	public const int TurnSwitchFieldNumber = 15;

	public const int LegalGrabChangeFieldNumber = 16;

	public const int DirectDamageFieldNumber = 17;

	public const int UpdateBadgeMarkFieldNumber = 18;

	public const int MarkActivateFieldNumber = 19;

	public const int MarkExpireFieldNumber = 20;

	public const int UpdateScoreFieldNumber = 21;

	public const int SetDirectDamageDiceFieldNumber = 22;

	public const int DiceLessScoreFieldNumber = 23;

	public const int AddDiceFieldNumber = 24;

	public const int RefreshDiceFieldNumber = 25;

	public const int ChangeDiceFaceFieldNumber = 26;

	public const int RemoveDiceFieldNumber = 27;

	public const int TaskUpdateFieldNumber = 28;

	public const int OneLineDiceFieldNumber = 29;

	public const int ShowDiceModelEffectFieldNumber = 30;

	public const int EttleBounsChangeFieldNumber = 31;

	public const int HpRecoverFieldNumber = 32;

	public const int UnitActivateFieldNumber = 33;

	public const int WeatherCountUpdateFieldNumber = 34;

	public const int RefreshIllegalDiceFieldNumber = 35;

	public const int LockUnitFieldNumber = 36;

	public const int WantedDamageFieldNumber = 37;

	public const int PreActivateFieldNumber = 38;

	public const int GuideFieldNumber = 39;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchActionMsg> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchActionOwnerType OwnerUnitType
	{
		get
		{
			return ownerUnitType_;
		}
		set
		{
			ownerUnitType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerUnitIncId
	{
		get
		{
			return ownerUnitIncId_;
		}
		set
		{
			ownerUnitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchActionType ActionType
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
	public int ReasonKey
	{
		get
		{
			return reasonKey_;
		}
		set
		{
			reasonKey_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ProducerIncId
	{
		get
		{
			return producerIncId_;
		}
		set
		{
			producerIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRollAction Roll
	{
		get
		{
			if (dataCase_ != DataOneofCase.Roll)
			{
				return null;
			}
			return (DiceGameMatchRollAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Roll : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchGrabAction Grab
	{
		get
		{
			if (dataCase_ != DataOneofCase.Grab)
			{
				return null;
			}
			return (DiceGameMatchGrabAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Grab : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchFarkleAction Farkle
	{
		get
		{
			if (dataCase_ != DataOneofCase.Farkle)
			{
				return null;
			}
			return (DiceGameMatchFarkleAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Farkle : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchHotDiceAction HotDice
	{
		get
		{
			if (dataCase_ != DataOneofCase.HotDice)
			{
				return null;
			}
			return (DiceGameMatchHotDiceAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.HotDice : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEffectAction Effect
	{
		get
		{
			if (dataCase_ != DataOneofCase.Effect)
			{
				return null;
			}
			return (DiceGameMatchEffectAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Effect : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAttackAction Attack
	{
		get
		{
			if (dataCase_ != DataOneofCase.Attack)
			{
				return null;
			}
			return (DiceGameMatchAttackAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Attack : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchEmojiAction Emoji
	{
		get
		{
			if (dataCase_ != DataOneofCase.Emoji)
			{
				return null;
			}
			return (DiceGameMatchEmojiAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Emoji : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchContinueAction Continue
	{
		get
		{
			if (dataCase_ != DataOneofCase.Continue)
			{
				return null;
			}
			return (DiceGameMatchContinueAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Continue : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchBankAction Bank
	{
		get
		{
			if (dataCase_ != DataOneofCase.Bank)
			{
				return null;
			}
			return (DiceGameMatchBankAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Bank : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchTurnSwitchAction TurnSwitch
	{
		get
		{
			if (dataCase_ != DataOneofCase.TurnSwitch)
			{
				return null;
			}
			return (DiceGameMatchTurnSwitchAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TurnSwitch : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchLegalGrabChangeAction LegalGrabChange
	{
		get
		{
			if (dataCase_ != DataOneofCase.LegalGrabChange)
			{
				return null;
			}
			return (DiceGameMatchLegalGrabChangeAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LegalGrabChange : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDirectDamageAction DirectDamage
	{
		get
		{
			if (dataCase_ != DataOneofCase.DirectDamage)
			{
				return null;
			}
			return (DiceGameMatchDirectDamageAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DirectDamage : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUpdateBadgeMarkAction UpdateBadgeMark
	{
		get
		{
			if (dataCase_ != DataOneofCase.UpdateBadgeMark)
			{
				return null;
			}
			return (DiceGameMatchUpdateBadgeMarkAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UpdateBadgeMark : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchMarkActivateAction MarkActivate
	{
		get
		{
			if (dataCase_ != DataOneofCase.MarkActivate)
			{
				return null;
			}
			return (DiceGameMatchMarkActivateAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MarkActivate : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchMarkExpireAction MarkExpire
	{
		get
		{
			if (dataCase_ != DataOneofCase.MarkExpire)
			{
				return null;
			}
			return (DiceGameMatchMarkExpireAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MarkExpire : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUpdateScoreAction UpdateScore
	{
		get
		{
			if (dataCase_ != DataOneofCase.UpdateScore)
			{
				return null;
			}
			return (DiceGameMatchUpdateScoreAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UpdateScore : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSetDirectDamageDiceAction SetDirectDamageDice
	{
		get
		{
			if (dataCase_ != DataOneofCase.SetDirectDamageDice)
			{
				return null;
			}
			return (DiceGameMatchSetDirectDamageDiceAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SetDirectDamageDice : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDiceLessScoreAction DiceLessScore
	{
		get
		{
			if (dataCase_ != DataOneofCase.DiceLessScore)
			{
				return null;
			}
			return (DiceGameMatchDiceLessScoreAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.DiceLessScore : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchAddDiceUnitAction AddDice
	{
		get
		{
			if (dataCase_ != DataOneofCase.AddDice)
			{
				return null;
			}
			return (DiceGameMatchAddDiceUnitAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.AddDice : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRefreshDiceAction RefreshDice
	{
		get
		{
			if (dataCase_ != DataOneofCase.RefreshDice)
			{
				return null;
			}
			return (DiceGameMatchRefreshDiceAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RefreshDice : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchChangeDiceFaceAction ChangeDiceFace
	{
		get
		{
			if (dataCase_ != DataOneofCase.ChangeDiceFace)
			{
				return null;
			}
			return (DiceGameMatchChangeDiceFaceAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ChangeDiceFace : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchRemoveDiceUnitAction RemoveDice
	{
		get
		{
			if (dataCase_ != DataOneofCase.RemoveDice)
			{
				return null;
			}
			return (DiceGameMatchRemoveDiceUnitAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RemoveDice : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchBadgeTrialTaskUpdateAction TaskUpdate
	{
		get
		{
			if (dataCase_ != DataOneofCase.TaskUpdate)
			{
				return null;
			}
			return (DiceGameMatchBadgeTrialTaskUpdateAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.TaskUpdate : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameOneLineDiceAction OneLineDice
	{
		get
		{
			if (dataCase_ != DataOneofCase.OneLineDice)
			{
				return null;
			}
			return (DiceGameOneLineDiceAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.OneLineDice : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameShowDiceModelEffectAction ShowDiceModelEffect
	{
		get
		{
			if (dataCase_ != DataOneofCase.ShowDiceModelEffect)
			{
				return null;
			}
			return (DiceGameShowDiceModelEffectAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.ShowDiceModelEffect : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameSettleBounsChangeAction EttleBounsChange
	{
		get
		{
			if (dataCase_ != DataOneofCase.EttleBounsChange)
			{
				return null;
			}
			return (DiceGameSettleBounsChangeAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.EttleBounsChange : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameHpRecoverAction HpRecover
	{
		get
		{
			if (dataCase_ != DataOneofCase.HpRecover)
			{
				return null;
			}
			return (DiceGameHpRecoverAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.HpRecover : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameUnitActivateAction UnitActivate
	{
		get
		{
			if (dataCase_ != DataOneofCase.UnitActivate)
			{
				return null;
			}
			return (DiceGameUnitActivateAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.UnitActivate : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameWeatherCountUpdateAction WeatherCountUpdate
	{
		get
		{
			if (dataCase_ != DataOneofCase.WeatherCountUpdate)
			{
				return null;
			}
			return (DiceGameWeatherCountUpdateAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.WeatherCountUpdate : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameRefreshIllegalDiceAction RefreshIllegalDice
	{
		get
		{
			if (dataCase_ != DataOneofCase.RefreshIllegalDice)
			{
				return null;
			}
			return (DiceGameRefreshIllegalDiceAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RefreshIllegalDice : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLockUnitAction LockUnit
	{
		get
		{
			if (dataCase_ != DataOneofCase.LockUnit)
			{
				return null;
			}
			return (DiceGameLockUnitAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.LockUnit : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchWantedDamageAction WantedDamage
	{
		get
		{
			if (dataCase_ != DataOneofCase.WantedDamage)
			{
				return null;
			}
			return (DiceGameMatchWantedDamageAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.WantedDamage : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameUnitPreActivateAction PreActivate
	{
		get
		{
			if (dataCase_ != DataOneofCase.PreActivate)
			{
				return null;
			}
			return (DiceGameUnitPreActivateAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.PreActivate : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameGuideAction Guide
	{
		get
		{
			if (dataCase_ != DataOneofCase.Guide)
			{
				return null;
			}
			return (DiceGameGuideAction)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Guide : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static DiceGameMatchActionMsg Create()
	{
		return new DiceGameMatchActionMsg();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchActionMsg()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchActionMsg(DiceGameMatchActionMsg other)
		: this()
	{
		ownerUnitType_ = other.ownerUnitType_;
		ownerUnitIncId_ = other.ownerUnitIncId_;
		actionType_ = other.actionType_;
		reasonKey_ = other.reasonKey_;
		producerIncId_ = other.producerIncId_;
		switch (other.DataCase)
		{
		case DataOneofCase.Roll:
			Roll = other.Roll.Clone();
			break;
		case DataOneofCase.Grab:
			Grab = other.Grab.Clone();
			break;
		case DataOneofCase.Farkle:
			Farkle = other.Farkle.Clone();
			break;
		case DataOneofCase.HotDice:
			HotDice = other.HotDice.Clone();
			break;
		case DataOneofCase.Effect:
			Effect = other.Effect.Clone();
			break;
		case DataOneofCase.Attack:
			Attack = other.Attack.Clone();
			break;
		case DataOneofCase.Emoji:
			Emoji = other.Emoji.Clone();
			break;
		case DataOneofCase.Continue:
			Continue = other.Continue.Clone();
			break;
		case DataOneofCase.Bank:
			Bank = other.Bank.Clone();
			break;
		case DataOneofCase.TurnSwitch:
			TurnSwitch = other.TurnSwitch.Clone();
			break;
		case DataOneofCase.LegalGrabChange:
			LegalGrabChange = other.LegalGrabChange.Clone();
			break;
		case DataOneofCase.DirectDamage:
			DirectDamage = other.DirectDamage.Clone();
			break;
		case DataOneofCase.UpdateBadgeMark:
			UpdateBadgeMark = other.UpdateBadgeMark.Clone();
			break;
		case DataOneofCase.MarkActivate:
			MarkActivate = other.MarkActivate.Clone();
			break;
		case DataOneofCase.MarkExpire:
			MarkExpire = other.MarkExpire.Clone();
			break;
		case DataOneofCase.UpdateScore:
			UpdateScore = other.UpdateScore.Clone();
			break;
		case DataOneofCase.SetDirectDamageDice:
			SetDirectDamageDice = other.SetDirectDamageDice.Clone();
			break;
		case DataOneofCase.DiceLessScore:
			DiceLessScore = other.DiceLessScore.Clone();
			break;
		case DataOneofCase.AddDice:
			AddDice = other.AddDice.Clone();
			break;
		case DataOneofCase.RefreshDice:
			RefreshDice = other.RefreshDice.Clone();
			break;
		case DataOneofCase.ChangeDiceFace:
			ChangeDiceFace = other.ChangeDiceFace.Clone();
			break;
		case DataOneofCase.RemoveDice:
			RemoveDice = other.RemoveDice.Clone();
			break;
		case DataOneofCase.TaskUpdate:
			TaskUpdate = other.TaskUpdate.Clone();
			break;
		case DataOneofCase.OneLineDice:
			OneLineDice = other.OneLineDice.Clone();
			break;
		case DataOneofCase.ShowDiceModelEffect:
			ShowDiceModelEffect = other.ShowDiceModelEffect.Clone();
			break;
		case DataOneofCase.EttleBounsChange:
			EttleBounsChange = other.EttleBounsChange.Clone();
			break;
		case DataOneofCase.HpRecover:
			HpRecover = other.HpRecover.Clone();
			break;
		case DataOneofCase.UnitActivate:
			UnitActivate = other.UnitActivate.Clone();
			break;
		case DataOneofCase.WeatherCountUpdate:
			WeatherCountUpdate = other.WeatherCountUpdate.Clone();
			break;
		case DataOneofCase.RefreshIllegalDice:
			RefreshIllegalDice = other.RefreshIllegalDice.Clone();
			break;
		case DataOneofCase.LockUnit:
			LockUnit = other.LockUnit.Clone();
			break;
		case DataOneofCase.WantedDamage:
			WantedDamage = other.WantedDamage.Clone();
			break;
		case DataOneofCase.PreActivate:
			PreActivate = other.PreActivate.Clone();
			break;
		case DataOneofCase.Guide:
			Guide = other.Guide.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchActionMsg Clone()
	{
		return new DiceGameMatchActionMsg(this);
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
		return Equals(other as DiceGameMatchActionMsg);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchActionMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OwnerUnitType != other.OwnerUnitType)
		{
			return false;
		}
		if (OwnerUnitIncId != other.OwnerUnitIncId)
		{
			return false;
		}
		if (ActionType != other.ActionType)
		{
			return false;
		}
		if (ReasonKey != other.ReasonKey)
		{
			return false;
		}
		if (ProducerIncId != other.ProducerIncId)
		{
			return false;
		}
		if (!object.Equals(Roll, other.Roll))
		{
			return false;
		}
		if (!object.Equals(Grab, other.Grab))
		{
			return false;
		}
		if (!object.Equals(Farkle, other.Farkle))
		{
			return false;
		}
		if (!object.Equals(HotDice, other.HotDice))
		{
			return false;
		}
		if (!object.Equals(Effect, other.Effect))
		{
			return false;
		}
		if (!object.Equals(Attack, other.Attack))
		{
			return false;
		}
		if (!object.Equals(Emoji, other.Emoji))
		{
			return false;
		}
		if (!object.Equals(Continue, other.Continue))
		{
			return false;
		}
		if (!object.Equals(Bank, other.Bank))
		{
			return false;
		}
		if (!object.Equals(TurnSwitch, other.TurnSwitch))
		{
			return false;
		}
		if (!object.Equals(LegalGrabChange, other.LegalGrabChange))
		{
			return false;
		}
		if (!object.Equals(DirectDamage, other.DirectDamage))
		{
			return false;
		}
		if (!object.Equals(UpdateBadgeMark, other.UpdateBadgeMark))
		{
			return false;
		}
		if (!object.Equals(MarkActivate, other.MarkActivate))
		{
			return false;
		}
		if (!object.Equals(MarkExpire, other.MarkExpire))
		{
			return false;
		}
		if (!object.Equals(UpdateScore, other.UpdateScore))
		{
			return false;
		}
		if (!object.Equals(SetDirectDamageDice, other.SetDirectDamageDice))
		{
			return false;
		}
		if (!object.Equals(DiceLessScore, other.DiceLessScore))
		{
			return false;
		}
		if (!object.Equals(AddDice, other.AddDice))
		{
			return false;
		}
		if (!object.Equals(RefreshDice, other.RefreshDice))
		{
			return false;
		}
		if (!object.Equals(ChangeDiceFace, other.ChangeDiceFace))
		{
			return false;
		}
		if (!object.Equals(RemoveDice, other.RemoveDice))
		{
			return false;
		}
		if (!object.Equals(TaskUpdate, other.TaskUpdate))
		{
			return false;
		}
		if (!object.Equals(OneLineDice, other.OneLineDice))
		{
			return false;
		}
		if (!object.Equals(ShowDiceModelEffect, other.ShowDiceModelEffect))
		{
			return false;
		}
		if (!object.Equals(EttleBounsChange, other.EttleBounsChange))
		{
			return false;
		}
		if (!object.Equals(HpRecover, other.HpRecover))
		{
			return false;
		}
		if (!object.Equals(UnitActivate, other.UnitActivate))
		{
			return false;
		}
		if (!object.Equals(WeatherCountUpdate, other.WeatherCountUpdate))
		{
			return false;
		}
		if (!object.Equals(RefreshIllegalDice, other.RefreshIllegalDice))
		{
			return false;
		}
		if (!object.Equals(LockUnit, other.LockUnit))
		{
			return false;
		}
		if (!object.Equals(WantedDamage, other.WantedDamage))
		{
			return false;
		}
		if (!object.Equals(PreActivate, other.PreActivate))
		{
			return false;
		}
		if (!object.Equals(Guide, other.Guide))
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
		if (OwnerUnitType != DiceGameMatchActionOwnerType.DiceGamePlayer)
		{
			num ^= OwnerUnitType.GetHashCode();
		}
		if (OwnerUnitIncId != 0)
		{
			num ^= OwnerUnitIncId.GetHashCode();
		}
		if (ActionType != DiceGameMatchActionType.MatchActionRoll)
		{
			num ^= ActionType.GetHashCode();
		}
		if (ReasonKey != 0)
		{
			num ^= ReasonKey.GetHashCode();
		}
		if (ProducerIncId != 0)
		{
			num ^= ProducerIncId.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Roll)
		{
			num ^= Roll.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Grab)
		{
			num ^= Grab.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Farkle)
		{
			num ^= Farkle.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.HotDice)
		{
			num ^= HotDice.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Effect)
		{
			num ^= Effect.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Attack)
		{
			num ^= Attack.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Emoji)
		{
			num ^= Emoji.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Continue)
		{
			num ^= Continue.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Bank)
		{
			num ^= Bank.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TurnSwitch)
		{
			num ^= TurnSwitch.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LegalGrabChange)
		{
			num ^= LegalGrabChange.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DirectDamage)
		{
			num ^= DirectDamage.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UpdateBadgeMark)
		{
			num ^= UpdateBadgeMark.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MarkActivate)
		{
			num ^= MarkActivate.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MarkExpire)
		{
			num ^= MarkExpire.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UpdateScore)
		{
			num ^= UpdateScore.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SetDirectDamageDice)
		{
			num ^= SetDirectDamageDice.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.DiceLessScore)
		{
			num ^= DiceLessScore.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.AddDice)
		{
			num ^= AddDice.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RefreshDice)
		{
			num ^= RefreshDice.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ChangeDiceFace)
		{
			num ^= ChangeDiceFace.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RemoveDice)
		{
			num ^= RemoveDice.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.TaskUpdate)
		{
			num ^= TaskUpdate.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.OneLineDice)
		{
			num ^= OneLineDice.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.ShowDiceModelEffect)
		{
			num ^= ShowDiceModelEffect.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.EttleBounsChange)
		{
			num ^= EttleBounsChange.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.HpRecover)
		{
			num ^= HpRecover.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.UnitActivate)
		{
			num ^= UnitActivate.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.WeatherCountUpdate)
		{
			num ^= WeatherCountUpdate.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RefreshIllegalDice)
		{
			num ^= RefreshIllegalDice.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.LockUnit)
		{
			num ^= LockUnit.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.WantedDamage)
		{
			num ^= WantedDamage.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.PreActivate)
		{
			num ^= PreActivate.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Guide)
		{
			num ^= Guide.GetHashCode();
		}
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
		if (OwnerUnitType != DiceGameMatchActionOwnerType.DiceGamePlayer)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)OwnerUnitType);
		}
		if (OwnerUnitIncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(OwnerUnitIncId);
		}
		if (ActionType != DiceGameMatchActionType.MatchActionRoll)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ActionType);
		}
		if (ReasonKey != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ReasonKey);
		}
		if (ProducerIncId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ProducerIncId);
		}
		if (dataCase_ == DataOneofCase.Roll)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Roll);
		}
		if (dataCase_ == DataOneofCase.Grab)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)Grab);
		}
		if (dataCase_ == DataOneofCase.Farkle)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Farkle);
		}
		if (dataCase_ == DataOneofCase.HotDice)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)HotDice);
		}
		if (dataCase_ == DataOneofCase.Effect)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Effect);
		}
		if (dataCase_ == DataOneofCase.Attack)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Attack);
		}
		if (dataCase_ == DataOneofCase.Emoji)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)Emoji);
		}
		if (dataCase_ == DataOneofCase.Continue)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)Continue);
		}
		if (dataCase_ == DataOneofCase.Bank)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)Bank);
		}
		if (dataCase_ == DataOneofCase.TurnSwitch)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)TurnSwitch);
		}
		if (dataCase_ == DataOneofCase.LegalGrabChange)
		{
			output.WriteRawTag((byte)130, (byte)1);
			output.WriteMessage((IMessage)(object)LegalGrabChange);
		}
		if (dataCase_ == DataOneofCase.DirectDamage)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)DirectDamage);
		}
		if (dataCase_ == DataOneofCase.UpdateBadgeMark)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)UpdateBadgeMark);
		}
		if (dataCase_ == DataOneofCase.MarkActivate)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)MarkActivate);
		}
		if (dataCase_ == DataOneofCase.MarkExpire)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteMessage((IMessage)(object)MarkExpire);
		}
		if (dataCase_ == DataOneofCase.UpdateScore)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteMessage((IMessage)(object)UpdateScore);
		}
		if (dataCase_ == DataOneofCase.SetDirectDamageDice)
		{
			output.WriteRawTag((byte)178, (byte)1);
			output.WriteMessage((IMessage)(object)SetDirectDamageDice);
		}
		if (dataCase_ == DataOneofCase.DiceLessScore)
		{
			output.WriteRawTag((byte)186, (byte)1);
			output.WriteMessage((IMessage)(object)DiceLessScore);
		}
		if (dataCase_ == DataOneofCase.AddDice)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)AddDice);
		}
		if (dataCase_ == DataOneofCase.RefreshDice)
		{
			output.WriteRawTag((byte)202, (byte)1);
			output.WriteMessage((IMessage)(object)RefreshDice);
		}
		if (dataCase_ == DataOneofCase.ChangeDiceFace)
		{
			output.WriteRawTag((byte)210, (byte)1);
			output.WriteMessage((IMessage)(object)ChangeDiceFace);
		}
		if (dataCase_ == DataOneofCase.RemoveDice)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteMessage((IMessage)(object)RemoveDice);
		}
		if (dataCase_ == DataOneofCase.TaskUpdate)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteMessage((IMessage)(object)TaskUpdate);
		}
		if (dataCase_ == DataOneofCase.OneLineDice)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteMessage((IMessage)(object)OneLineDice);
		}
		if (dataCase_ == DataOneofCase.ShowDiceModelEffect)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)ShowDiceModelEffect);
		}
		if (dataCase_ == DataOneofCase.EttleBounsChange)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)EttleBounsChange);
		}
		if (dataCase_ == DataOneofCase.HpRecover)
		{
			output.WriteRawTag((byte)130, (byte)2);
			output.WriteMessage((IMessage)(object)HpRecover);
		}
		if (dataCase_ == DataOneofCase.UnitActivate)
		{
			output.WriteRawTag((byte)138, (byte)2);
			output.WriteMessage((IMessage)(object)UnitActivate);
		}
		if (dataCase_ == DataOneofCase.WeatherCountUpdate)
		{
			output.WriteRawTag((byte)146, (byte)2);
			output.WriteMessage((IMessage)(object)WeatherCountUpdate);
		}
		if (dataCase_ == DataOneofCase.RefreshIllegalDice)
		{
			output.WriteRawTag((byte)154, (byte)2);
			output.WriteMessage((IMessage)(object)RefreshIllegalDice);
		}
		if (dataCase_ == DataOneofCase.LockUnit)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteMessage((IMessage)(object)LockUnit);
		}
		if (dataCase_ == DataOneofCase.WantedDamage)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteMessage((IMessage)(object)WantedDamage);
		}
		if (dataCase_ == DataOneofCase.PreActivate)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteMessage((IMessage)(object)PreActivate);
		}
		if (dataCase_ == DataOneofCase.Guide)
		{
			output.WriteRawTag((byte)186, (byte)2);
			output.WriteMessage((IMessage)(object)Guide);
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
		if (OwnerUnitType != DiceGameMatchActionOwnerType.DiceGamePlayer)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OwnerUnitType);
		}
		if (OwnerUnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerUnitIncId);
		}
		if (ActionType != DiceGameMatchActionType.MatchActionRoll)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActionType);
		}
		if (ReasonKey != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReasonKey);
		}
		if (ProducerIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProducerIncId);
		}
		if (dataCase_ == DataOneofCase.Roll)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Roll);
		}
		if (dataCase_ == DataOneofCase.Grab)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Grab);
		}
		if (dataCase_ == DataOneofCase.Farkle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Farkle);
		}
		if (dataCase_ == DataOneofCase.HotDice)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HotDice);
		}
		if (dataCase_ == DataOneofCase.Effect)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Effect);
		}
		if (dataCase_ == DataOneofCase.Attack)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Attack);
		}
		if (dataCase_ == DataOneofCase.Emoji)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Emoji);
		}
		if (dataCase_ == DataOneofCase.Continue)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Continue);
		}
		if (dataCase_ == DataOneofCase.Bank)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Bank);
		}
		if (dataCase_ == DataOneofCase.TurnSwitch)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TurnSwitch);
		}
		if (dataCase_ == DataOneofCase.LegalGrabChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LegalGrabChange);
		}
		if (dataCase_ == DataOneofCase.DirectDamage)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DirectDamage);
		}
		if (dataCase_ == DataOneofCase.UpdateBadgeMark)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UpdateBadgeMark);
		}
		if (dataCase_ == DataOneofCase.MarkActivate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MarkActivate);
		}
		if (dataCase_ == DataOneofCase.MarkExpire)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MarkExpire);
		}
		if (dataCase_ == DataOneofCase.UpdateScore)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UpdateScore);
		}
		if (dataCase_ == DataOneofCase.SetDirectDamageDice)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SetDirectDamageDice);
		}
		if (dataCase_ == DataOneofCase.DiceLessScore)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DiceLessScore);
		}
		if (dataCase_ == DataOneofCase.AddDice)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AddDice);
		}
		if (dataCase_ == DataOneofCase.RefreshDice)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RefreshDice);
		}
		if (dataCase_ == DataOneofCase.ChangeDiceFace)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChangeDiceFace);
		}
		if (dataCase_ == DataOneofCase.RemoveDice)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RemoveDice);
		}
		if (dataCase_ == DataOneofCase.TaskUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TaskUpdate);
		}
		if (dataCase_ == DataOneofCase.OneLineDice)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OneLineDice);
		}
		if (dataCase_ == DataOneofCase.ShowDiceModelEffect)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShowDiceModelEffect);
		}
		if (dataCase_ == DataOneofCase.EttleBounsChange)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EttleBounsChange);
		}
		if (dataCase_ == DataOneofCase.HpRecover)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HpRecover);
		}
		if (dataCase_ == DataOneofCase.UnitActivate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnitActivate);
		}
		if (dataCase_ == DataOneofCase.WeatherCountUpdate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WeatherCountUpdate);
		}
		if (dataCase_ == DataOneofCase.RefreshIllegalDice)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RefreshIllegalDice);
		}
		if (dataCase_ == DataOneofCase.LockUnit)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LockUnit);
		}
		if (dataCase_ == DataOneofCase.WantedDamage)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)WantedDamage);
		}
		if (dataCase_ == DataOneofCase.PreActivate)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PreActivate);
		}
		if (dataCase_ == DataOneofCase.Guide)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Guide);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchActionMsg other)
	{
		if (other == null)
		{
			return;
		}
		if (other.OwnerUnitType != DiceGameMatchActionOwnerType.DiceGamePlayer)
		{
			OwnerUnitType = other.OwnerUnitType;
		}
		if (other.OwnerUnitIncId != 0)
		{
			OwnerUnitIncId = other.OwnerUnitIncId;
		}
		if (other.ActionType != DiceGameMatchActionType.MatchActionRoll)
		{
			ActionType = other.ActionType;
		}
		if (other.ReasonKey != 0)
		{
			ReasonKey = other.ReasonKey;
		}
		if (other.ProducerIncId != 0)
		{
			ProducerIncId = other.ProducerIncId;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.Roll:
			if (Roll == null)
			{
				Roll = new DiceGameMatchRollAction();
			}
			Roll.MergeFrom(other.Roll);
			break;
		case DataOneofCase.Grab:
			if (Grab == null)
			{
				Grab = new DiceGameMatchGrabAction();
			}
			Grab.MergeFrom(other.Grab);
			break;
		case DataOneofCase.Farkle:
			if (Farkle == null)
			{
				Farkle = new DiceGameMatchFarkleAction();
			}
			Farkle.MergeFrom(other.Farkle);
			break;
		case DataOneofCase.HotDice:
			if (HotDice == null)
			{
				HotDice = new DiceGameMatchHotDiceAction();
			}
			HotDice.MergeFrom(other.HotDice);
			break;
		case DataOneofCase.Effect:
			if (Effect == null)
			{
				Effect = new DiceGameMatchEffectAction();
			}
			Effect.MergeFrom(other.Effect);
			break;
		case DataOneofCase.Attack:
			if (Attack == null)
			{
				Attack = new DiceGameMatchAttackAction();
			}
			Attack.MergeFrom(other.Attack);
			break;
		case DataOneofCase.Emoji:
			if (Emoji == null)
			{
				Emoji = new DiceGameMatchEmojiAction();
			}
			Emoji.MergeFrom(other.Emoji);
			break;
		case DataOneofCase.Continue:
			if (Continue == null)
			{
				Continue = new DiceGameMatchContinueAction();
			}
			Continue.MergeFrom(other.Continue);
			break;
		case DataOneofCase.Bank:
			if (Bank == null)
			{
				Bank = new DiceGameMatchBankAction();
			}
			Bank.MergeFrom(other.Bank);
			break;
		case DataOneofCase.TurnSwitch:
			if (TurnSwitch == null)
			{
				TurnSwitch = new DiceGameMatchTurnSwitchAction();
			}
			TurnSwitch.MergeFrom(other.TurnSwitch);
			break;
		case DataOneofCase.LegalGrabChange:
			if (LegalGrabChange == null)
			{
				LegalGrabChange = new DiceGameMatchLegalGrabChangeAction();
			}
			LegalGrabChange.MergeFrom(other.LegalGrabChange);
			break;
		case DataOneofCase.DirectDamage:
			if (DirectDamage == null)
			{
				DirectDamage = new DiceGameMatchDirectDamageAction();
			}
			DirectDamage.MergeFrom(other.DirectDamage);
			break;
		case DataOneofCase.UpdateBadgeMark:
			if (UpdateBadgeMark == null)
			{
				UpdateBadgeMark = new DiceGameMatchUpdateBadgeMarkAction();
			}
			UpdateBadgeMark.MergeFrom(other.UpdateBadgeMark);
			break;
		case DataOneofCase.MarkActivate:
			if (MarkActivate == null)
			{
				MarkActivate = new DiceGameMatchMarkActivateAction();
			}
			MarkActivate.MergeFrom(other.MarkActivate);
			break;
		case DataOneofCase.MarkExpire:
			if (MarkExpire == null)
			{
				MarkExpire = new DiceGameMatchMarkExpireAction();
			}
			MarkExpire.MergeFrom(other.MarkExpire);
			break;
		case DataOneofCase.UpdateScore:
			if (UpdateScore == null)
			{
				UpdateScore = new DiceGameMatchUpdateScoreAction();
			}
			UpdateScore.MergeFrom(other.UpdateScore);
			break;
		case DataOneofCase.SetDirectDamageDice:
			if (SetDirectDamageDice == null)
			{
				SetDirectDamageDice = new DiceGameMatchSetDirectDamageDiceAction();
			}
			SetDirectDamageDice.MergeFrom(other.SetDirectDamageDice);
			break;
		case DataOneofCase.DiceLessScore:
			if (DiceLessScore == null)
			{
				DiceLessScore = new DiceGameMatchDiceLessScoreAction();
			}
			DiceLessScore.MergeFrom(other.DiceLessScore);
			break;
		case DataOneofCase.AddDice:
			if (AddDice == null)
			{
				AddDice = new DiceGameMatchAddDiceUnitAction();
			}
			AddDice.MergeFrom(other.AddDice);
			break;
		case DataOneofCase.RefreshDice:
			if (RefreshDice == null)
			{
				RefreshDice = new DiceGameMatchRefreshDiceAction();
			}
			RefreshDice.MergeFrom(other.RefreshDice);
			break;
		case DataOneofCase.ChangeDiceFace:
			if (ChangeDiceFace == null)
			{
				ChangeDiceFace = new DiceGameMatchChangeDiceFaceAction();
			}
			ChangeDiceFace.MergeFrom(other.ChangeDiceFace);
			break;
		case DataOneofCase.RemoveDice:
			if (RemoveDice == null)
			{
				RemoveDice = new DiceGameMatchRemoveDiceUnitAction();
			}
			RemoveDice.MergeFrom(other.RemoveDice);
			break;
		case DataOneofCase.TaskUpdate:
			if (TaskUpdate == null)
			{
				TaskUpdate = new DiceGameMatchBadgeTrialTaskUpdateAction();
			}
			TaskUpdate.MergeFrom(other.TaskUpdate);
			break;
		case DataOneofCase.OneLineDice:
			if (OneLineDice == null)
			{
				OneLineDice = new DiceGameOneLineDiceAction();
			}
			OneLineDice.MergeFrom(other.OneLineDice);
			break;
		case DataOneofCase.ShowDiceModelEffect:
			if (ShowDiceModelEffect == null)
			{
				ShowDiceModelEffect = new DiceGameShowDiceModelEffectAction();
			}
			ShowDiceModelEffect.MergeFrom(other.ShowDiceModelEffect);
			break;
		case DataOneofCase.EttleBounsChange:
			if (EttleBounsChange == null)
			{
				EttleBounsChange = new DiceGameSettleBounsChangeAction();
			}
			EttleBounsChange.MergeFrom(other.EttleBounsChange);
			break;
		case DataOneofCase.HpRecover:
			if (HpRecover == null)
			{
				HpRecover = new DiceGameHpRecoverAction();
			}
			HpRecover.MergeFrom(other.HpRecover);
			break;
		case DataOneofCase.UnitActivate:
			if (UnitActivate == null)
			{
				UnitActivate = new DiceGameUnitActivateAction();
			}
			UnitActivate.MergeFrom(other.UnitActivate);
			break;
		case DataOneofCase.WeatherCountUpdate:
			if (WeatherCountUpdate == null)
			{
				WeatherCountUpdate = new DiceGameWeatherCountUpdateAction();
			}
			WeatherCountUpdate.MergeFrom(other.WeatherCountUpdate);
			break;
		case DataOneofCase.RefreshIllegalDice:
			if (RefreshIllegalDice == null)
			{
				RefreshIllegalDice = new DiceGameRefreshIllegalDiceAction();
			}
			RefreshIllegalDice.MergeFrom(other.RefreshIllegalDice);
			break;
		case DataOneofCase.LockUnit:
			if (LockUnit == null)
			{
				LockUnit = new DiceGameLockUnitAction();
			}
			LockUnit.MergeFrom(other.LockUnit);
			break;
		case DataOneofCase.WantedDamage:
			if (WantedDamage == null)
			{
				WantedDamage = new DiceGameMatchWantedDamageAction();
			}
			WantedDamage.MergeFrom(other.WantedDamage);
			break;
		case DataOneofCase.PreActivate:
			if (PreActivate == null)
			{
				PreActivate = new DiceGameUnitPreActivateAction();
			}
			PreActivate.MergeFrom(other.PreActivate);
			break;
		case DataOneofCase.Guide:
			if (Guide == null)
			{
				Guide = new DiceGameGuideAction();
			}
			Guide.MergeFrom(other.Guide);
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
				OwnerUnitType = (DiceGameMatchActionOwnerType)input.ReadEnum();
				break;
			case 16u:
				OwnerUnitIncId = input.ReadInt32();
				break;
			case 24u:
				ActionType = (DiceGameMatchActionType)input.ReadEnum();
				break;
			case 32u:
				ReasonKey = input.ReadInt32();
				break;
			case 40u:
				ProducerIncId = input.ReadInt32();
				break;
			case 50u:
			{
				DiceGameMatchRollAction diceGameMatchRollAction = new DiceGameMatchRollAction();
				if (dataCase_ == DataOneofCase.Roll)
				{
					diceGameMatchRollAction.MergeFrom(Roll);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchRollAction);
				Roll = diceGameMatchRollAction;
				break;
			}
			case 58u:
			{
				DiceGameMatchGrabAction diceGameMatchGrabAction = new DiceGameMatchGrabAction();
				if (dataCase_ == DataOneofCase.Grab)
				{
					diceGameMatchGrabAction.MergeFrom(Grab);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchGrabAction);
				Grab = diceGameMatchGrabAction;
				break;
			}
			case 66u:
			{
				DiceGameMatchFarkleAction diceGameMatchFarkleAction = new DiceGameMatchFarkleAction();
				if (dataCase_ == DataOneofCase.Farkle)
				{
					diceGameMatchFarkleAction.MergeFrom(Farkle);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchFarkleAction);
				Farkle = diceGameMatchFarkleAction;
				break;
			}
			case 74u:
			{
				DiceGameMatchHotDiceAction diceGameMatchHotDiceAction = new DiceGameMatchHotDiceAction();
				if (dataCase_ == DataOneofCase.HotDice)
				{
					diceGameMatchHotDiceAction.MergeFrom(HotDice);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchHotDiceAction);
				HotDice = diceGameMatchHotDiceAction;
				break;
			}
			case 82u:
			{
				DiceGameMatchEffectAction diceGameMatchEffectAction = new DiceGameMatchEffectAction();
				if (dataCase_ == DataOneofCase.Effect)
				{
					diceGameMatchEffectAction.MergeFrom(Effect);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchEffectAction);
				Effect = diceGameMatchEffectAction;
				break;
			}
			case 90u:
			{
				DiceGameMatchAttackAction diceGameMatchAttackAction = new DiceGameMatchAttackAction();
				if (dataCase_ == DataOneofCase.Attack)
				{
					diceGameMatchAttackAction.MergeFrom(Attack);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchAttackAction);
				Attack = diceGameMatchAttackAction;
				break;
			}
			case 98u:
			{
				DiceGameMatchEmojiAction diceGameMatchEmojiAction = new DiceGameMatchEmojiAction();
				if (dataCase_ == DataOneofCase.Emoji)
				{
					diceGameMatchEmojiAction.MergeFrom(Emoji);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchEmojiAction);
				Emoji = diceGameMatchEmojiAction;
				break;
			}
			case 106u:
			{
				DiceGameMatchContinueAction diceGameMatchContinueAction = new DiceGameMatchContinueAction();
				if (dataCase_ == DataOneofCase.Continue)
				{
					diceGameMatchContinueAction.MergeFrom(Continue);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchContinueAction);
				Continue = diceGameMatchContinueAction;
				break;
			}
			case 114u:
			{
				DiceGameMatchBankAction diceGameMatchBankAction = new DiceGameMatchBankAction();
				if (dataCase_ == DataOneofCase.Bank)
				{
					diceGameMatchBankAction.MergeFrom(Bank);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchBankAction);
				Bank = diceGameMatchBankAction;
				break;
			}
			case 122u:
			{
				DiceGameMatchTurnSwitchAction diceGameMatchTurnSwitchAction = new DiceGameMatchTurnSwitchAction();
				if (dataCase_ == DataOneofCase.TurnSwitch)
				{
					diceGameMatchTurnSwitchAction.MergeFrom(TurnSwitch);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchTurnSwitchAction);
				TurnSwitch = diceGameMatchTurnSwitchAction;
				break;
			}
			case 130u:
			{
				DiceGameMatchLegalGrabChangeAction diceGameMatchLegalGrabChangeAction = new DiceGameMatchLegalGrabChangeAction();
				if (dataCase_ == DataOneofCase.LegalGrabChange)
				{
					diceGameMatchLegalGrabChangeAction.MergeFrom(LegalGrabChange);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchLegalGrabChangeAction);
				LegalGrabChange = diceGameMatchLegalGrabChangeAction;
				break;
			}
			case 138u:
			{
				DiceGameMatchDirectDamageAction diceGameMatchDirectDamageAction = new DiceGameMatchDirectDamageAction();
				if (dataCase_ == DataOneofCase.DirectDamage)
				{
					diceGameMatchDirectDamageAction.MergeFrom(DirectDamage);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchDirectDamageAction);
				DirectDamage = diceGameMatchDirectDamageAction;
				break;
			}
			case 146u:
			{
				DiceGameMatchUpdateBadgeMarkAction diceGameMatchUpdateBadgeMarkAction = new DiceGameMatchUpdateBadgeMarkAction();
				if (dataCase_ == DataOneofCase.UpdateBadgeMark)
				{
					diceGameMatchUpdateBadgeMarkAction.MergeFrom(UpdateBadgeMark);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchUpdateBadgeMarkAction);
				UpdateBadgeMark = diceGameMatchUpdateBadgeMarkAction;
				break;
			}
			case 154u:
			{
				DiceGameMatchMarkActivateAction diceGameMatchMarkActivateAction = new DiceGameMatchMarkActivateAction();
				if (dataCase_ == DataOneofCase.MarkActivate)
				{
					diceGameMatchMarkActivateAction.MergeFrom(MarkActivate);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchMarkActivateAction);
				MarkActivate = diceGameMatchMarkActivateAction;
				break;
			}
			case 162u:
			{
				DiceGameMatchMarkExpireAction diceGameMatchMarkExpireAction = new DiceGameMatchMarkExpireAction();
				if (dataCase_ == DataOneofCase.MarkExpire)
				{
					diceGameMatchMarkExpireAction.MergeFrom(MarkExpire);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchMarkExpireAction);
				MarkExpire = diceGameMatchMarkExpireAction;
				break;
			}
			case 170u:
			{
				DiceGameMatchUpdateScoreAction diceGameMatchUpdateScoreAction = new DiceGameMatchUpdateScoreAction();
				if (dataCase_ == DataOneofCase.UpdateScore)
				{
					diceGameMatchUpdateScoreAction.MergeFrom(UpdateScore);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchUpdateScoreAction);
				UpdateScore = diceGameMatchUpdateScoreAction;
				break;
			}
			case 178u:
			{
				DiceGameMatchSetDirectDamageDiceAction diceGameMatchSetDirectDamageDiceAction = new DiceGameMatchSetDirectDamageDiceAction();
				if (dataCase_ == DataOneofCase.SetDirectDamageDice)
				{
					diceGameMatchSetDirectDamageDiceAction.MergeFrom(SetDirectDamageDice);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchSetDirectDamageDiceAction);
				SetDirectDamageDice = diceGameMatchSetDirectDamageDiceAction;
				break;
			}
			case 186u:
			{
				DiceGameMatchDiceLessScoreAction diceGameMatchDiceLessScoreAction = new DiceGameMatchDiceLessScoreAction();
				if (dataCase_ == DataOneofCase.DiceLessScore)
				{
					diceGameMatchDiceLessScoreAction.MergeFrom(DiceLessScore);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchDiceLessScoreAction);
				DiceLessScore = diceGameMatchDiceLessScoreAction;
				break;
			}
			case 194u:
			{
				DiceGameMatchAddDiceUnitAction diceGameMatchAddDiceUnitAction = new DiceGameMatchAddDiceUnitAction();
				if (dataCase_ == DataOneofCase.AddDice)
				{
					diceGameMatchAddDiceUnitAction.MergeFrom(AddDice);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchAddDiceUnitAction);
				AddDice = diceGameMatchAddDiceUnitAction;
				break;
			}
			case 202u:
			{
				DiceGameMatchRefreshDiceAction diceGameMatchRefreshDiceAction = new DiceGameMatchRefreshDiceAction();
				if (dataCase_ == DataOneofCase.RefreshDice)
				{
					diceGameMatchRefreshDiceAction.MergeFrom(RefreshDice);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchRefreshDiceAction);
				RefreshDice = diceGameMatchRefreshDiceAction;
				break;
			}
			case 210u:
			{
				DiceGameMatchChangeDiceFaceAction diceGameMatchChangeDiceFaceAction = new DiceGameMatchChangeDiceFaceAction();
				if (dataCase_ == DataOneofCase.ChangeDiceFace)
				{
					diceGameMatchChangeDiceFaceAction.MergeFrom(ChangeDiceFace);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchChangeDiceFaceAction);
				ChangeDiceFace = diceGameMatchChangeDiceFaceAction;
				break;
			}
			case 218u:
			{
				DiceGameMatchRemoveDiceUnitAction diceGameMatchRemoveDiceUnitAction = new DiceGameMatchRemoveDiceUnitAction();
				if (dataCase_ == DataOneofCase.RemoveDice)
				{
					diceGameMatchRemoveDiceUnitAction.MergeFrom(RemoveDice);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchRemoveDiceUnitAction);
				RemoveDice = diceGameMatchRemoveDiceUnitAction;
				break;
			}
			case 226u:
			{
				DiceGameMatchBadgeTrialTaskUpdateAction diceGameMatchBadgeTrialTaskUpdateAction = new DiceGameMatchBadgeTrialTaskUpdateAction();
				if (dataCase_ == DataOneofCase.TaskUpdate)
				{
					diceGameMatchBadgeTrialTaskUpdateAction.MergeFrom(TaskUpdate);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchBadgeTrialTaskUpdateAction);
				TaskUpdate = diceGameMatchBadgeTrialTaskUpdateAction;
				break;
			}
			case 234u:
			{
				DiceGameOneLineDiceAction diceGameOneLineDiceAction = new DiceGameOneLineDiceAction();
				if (dataCase_ == DataOneofCase.OneLineDice)
				{
					diceGameOneLineDiceAction.MergeFrom(OneLineDice);
				}
				input.ReadMessage((IMessage)(object)diceGameOneLineDiceAction);
				OneLineDice = diceGameOneLineDiceAction;
				break;
			}
			case 242u:
			{
				DiceGameShowDiceModelEffectAction diceGameShowDiceModelEffectAction = new DiceGameShowDiceModelEffectAction();
				if (dataCase_ == DataOneofCase.ShowDiceModelEffect)
				{
					diceGameShowDiceModelEffectAction.MergeFrom(ShowDiceModelEffect);
				}
				input.ReadMessage((IMessage)(object)diceGameShowDiceModelEffectAction);
				ShowDiceModelEffect = diceGameShowDiceModelEffectAction;
				break;
			}
			case 250u:
			{
				DiceGameSettleBounsChangeAction diceGameSettleBounsChangeAction = new DiceGameSettleBounsChangeAction();
				if (dataCase_ == DataOneofCase.EttleBounsChange)
				{
					diceGameSettleBounsChangeAction.MergeFrom(EttleBounsChange);
				}
				input.ReadMessage((IMessage)(object)diceGameSettleBounsChangeAction);
				EttleBounsChange = diceGameSettleBounsChangeAction;
				break;
			}
			case 258u:
			{
				DiceGameHpRecoverAction diceGameHpRecoverAction = new DiceGameHpRecoverAction();
				if (dataCase_ == DataOneofCase.HpRecover)
				{
					diceGameHpRecoverAction.MergeFrom(HpRecover);
				}
				input.ReadMessage((IMessage)(object)diceGameHpRecoverAction);
				HpRecover = diceGameHpRecoverAction;
				break;
			}
			case 266u:
			{
				DiceGameUnitActivateAction diceGameUnitActivateAction = new DiceGameUnitActivateAction();
				if (dataCase_ == DataOneofCase.UnitActivate)
				{
					diceGameUnitActivateAction.MergeFrom(UnitActivate);
				}
				input.ReadMessage((IMessage)(object)diceGameUnitActivateAction);
				UnitActivate = diceGameUnitActivateAction;
				break;
			}
			case 274u:
			{
				DiceGameWeatherCountUpdateAction diceGameWeatherCountUpdateAction = new DiceGameWeatherCountUpdateAction();
				if (dataCase_ == DataOneofCase.WeatherCountUpdate)
				{
					diceGameWeatherCountUpdateAction.MergeFrom(WeatherCountUpdate);
				}
				input.ReadMessage((IMessage)(object)diceGameWeatherCountUpdateAction);
				WeatherCountUpdate = diceGameWeatherCountUpdateAction;
				break;
			}
			case 282u:
			{
				DiceGameRefreshIllegalDiceAction diceGameRefreshIllegalDiceAction = new DiceGameRefreshIllegalDiceAction();
				if (dataCase_ == DataOneofCase.RefreshIllegalDice)
				{
					diceGameRefreshIllegalDiceAction.MergeFrom(RefreshIllegalDice);
				}
				input.ReadMessage((IMessage)(object)diceGameRefreshIllegalDiceAction);
				RefreshIllegalDice = diceGameRefreshIllegalDiceAction;
				break;
			}
			case 290u:
			{
				DiceGameLockUnitAction diceGameLockUnitAction = new DiceGameLockUnitAction();
				if (dataCase_ == DataOneofCase.LockUnit)
				{
					diceGameLockUnitAction.MergeFrom(LockUnit);
				}
				input.ReadMessage((IMessage)(object)diceGameLockUnitAction);
				LockUnit = diceGameLockUnitAction;
				break;
			}
			case 298u:
			{
				DiceGameMatchWantedDamageAction diceGameMatchWantedDamageAction = new DiceGameMatchWantedDamageAction();
				if (dataCase_ == DataOneofCase.WantedDamage)
				{
					diceGameMatchWantedDamageAction.MergeFrom(WantedDamage);
				}
				input.ReadMessage((IMessage)(object)diceGameMatchWantedDamageAction);
				WantedDamage = diceGameMatchWantedDamageAction;
				break;
			}
			case 306u:
			{
				DiceGameUnitPreActivateAction diceGameUnitPreActivateAction = new DiceGameUnitPreActivateAction();
				if (dataCase_ == DataOneofCase.PreActivate)
				{
					diceGameUnitPreActivateAction.MergeFrom(PreActivate);
				}
				input.ReadMessage((IMessage)(object)diceGameUnitPreActivateAction);
				PreActivate = diceGameUnitPreActivateAction;
				break;
			}
			case 314u:
			{
				DiceGameGuideAction diceGameGuideAction = new DiceGameGuideAction();
				if (dataCase_ == DataOneofCase.Guide)
				{
					diceGameGuideAction.MergeFrom(Guide);
				}
				input.ReadMessage((IMessage)(object)diceGameGuideAction);
				Guide = diceGameGuideAction;
				break;
			}
			}
		}
	}
}
