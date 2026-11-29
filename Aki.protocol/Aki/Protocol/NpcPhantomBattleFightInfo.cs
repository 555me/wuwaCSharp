using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleFightInfo : IMessage<NpcPhantomBattleFightInfo>, IMessage, IEquatable<NpcPhantomBattleFightInfo>, IDeepCloneable<NpcPhantomBattleFightInfo>, IBufferMessage
{
	public enum NpcPhantomBattleFightInfoCtxOneofCase
	{
		None = 0,
		PhantomBattleEvolveInfo = 1,
		PhantomBattleSlotInsteadInfo = 2,
		PhantomBattleSkillTriggerInfo = 3,
		PhantomBattleBuffTriggerInfo = 4,
		NpcPhantomBattleCardSkillInfo = 5,
		NpcPhantomBattleCardRoleSkillInfo = 6,
		NpcPhantomBattleGamerStatusInfo = 7,
		NpcPhantomBattleCardAttrInfo = 8,
		NpcPhantomBattleEnterSlotInfo = 9,
		NpcPhantomBattleBackCardLibrary = 10,
		NpcPhantomBattleDiscardInfo = 11,
		NpcPhantomFourCTaskDealCardInfo = 12,
		NpcPhantomLeaveSlot = 13,
		NpcPhantomBattleBackSlotCardLibrary = 14,
		NpcPhantomBattleReserveCardInfo = 15,
		PhantomBattleNpcCardUpdateInfo = 17,
		NpcPhantomBattleDurableEmptyInfo = 18,
		NpcPhantomBattleCardDurableSkillInfo = 19
	}

	private static readonly MessageParser<NpcPhantomBattleFightInfo> _parser = new MessageParser<NpcPhantomBattleFightInfo>((Func<NpcPhantomBattleFightInfo>)(() => new NpcPhantomBattleFightInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleEvolveInfoFieldNumber = 1;

	public const int PhantomBattleSlotInsteadInfoFieldNumber = 2;

	public const int PhantomBattleSkillTriggerInfoFieldNumber = 3;

	public const int PhantomBattleBuffTriggerInfoFieldNumber = 4;

	public const int NpcPhantomBattleCardSkillInfoFieldNumber = 5;

	public const int NpcPhantomBattleCardRoleSkillInfoFieldNumber = 6;

	public const int NpcPhantomBattleGamerStatusInfoFieldNumber = 7;

	public const int NpcPhantomBattleCardAttrInfoFieldNumber = 8;

	public const int NpcPhantomBattleEnterSlotInfoFieldNumber = 9;

	public const int NpcPhantomBattleBackCardLibraryFieldNumber = 10;

	public const int NpcPhantomBattleDiscardInfoFieldNumber = 11;

	public const int NpcPhantomFourCTaskDealCardInfoFieldNumber = 12;

	public const int NpcPhantomLeaveSlotFieldNumber = 13;

	public const int NpcPhantomBattleBackSlotCardLibraryFieldNumber = 14;

	public const int NpcPhantomBattleReserveCardInfoFieldNumber = 15;

	public const int PhantomBattleNpcCardUpdateInfoFieldNumber = 17;

	public const int NpcPhantomBattleDurableEmptyInfoFieldNumber = 18;

	public const int NpcPhantomBattleCardDurableSkillInfoFieldNumber = 19;

	private object npcPhantomBattleFightInfoCtx_;

	private NpcPhantomBattleFightInfoCtxOneofCase npcPhantomBattleFightInfoCtxCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NpcPhantomBattleFightInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleEvolveInfo PhantomBattleEvolveInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleEvolveInfo)
			{
				return null;
			}
			return (NpcPhantomBattleEvolveInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleEvolveInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleSlotInsteadInfo PhantomBattleSlotInsteadInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSlotInsteadInfo)
			{
				return null;
			}
			return (NpcPhantomBattleSlotInsteadInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSlotInsteadInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillTriggerInfo PhantomBattleSkillTriggerInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSkillTriggerInfo)
			{
				return null;
			}
			return (PhantomBattleSkillTriggerInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSkillTriggerInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBuffTriggerInfo PhantomBattleBuffTriggerInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleBuffTriggerInfo)
			{
				return null;
			}
			return (PhantomBattleBuffTriggerInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleBuffTriggerInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardSkillInfo NpcPhantomBattleCardSkillInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardSkillInfo)
			{
				return null;
			}
			return (NpcPhantomBattleCardSkillInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardSkillInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardRoleSkillInfo NpcPhantomBattleCardRoleSkillInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardRoleSkillInfo)
			{
				return null;
			}
			return (NpcPhantomBattleCardRoleSkillInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardRoleSkillInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleGamerStatusInfo NpcPhantomBattleGamerStatusInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleGamerStatusInfo)
			{
				return null;
			}
			return (NpcPhantomBattleGamerStatusInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleGamerStatusInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardAttrInfo NpcPhantomBattleCardAttrInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardAttrInfo)
			{
				return null;
			}
			return (NpcPhantomBattleCardAttrInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardAttrInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleEnterSlotInfo NpcPhantomBattleEnterSlotInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleEnterSlotInfo)
			{
				return null;
			}
			return (NpcPhantomBattleEnterSlotInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleEnterSlotInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleBackCardLibrary NpcPhantomBattleBackCardLibrary
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackCardLibrary)
			{
				return null;
			}
			return (NpcPhantomBattleBackCardLibrary)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackCardLibrary : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleDiscardInfo NpcPhantomBattleDiscardInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDiscardInfo)
			{
				return null;
			}
			return (NpcPhantomBattleDiscardInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDiscardInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomFourCTaskDealCardInfo NpcPhantomFourCTaskDealCardInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomFourCTaskDealCardInfo)
			{
				return null;
			}
			return (NpcPhantomFourCTaskDealCardInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomFourCTaskDealCardInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomLeaveSlot NpcPhantomLeaveSlot
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomLeaveSlot)
			{
				return null;
			}
			return (NpcPhantomLeaveSlot)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomLeaveSlot : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleBackSlotCardLibrary NpcPhantomBattleBackSlotCardLibrary
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackSlotCardLibrary)
			{
				return null;
			}
			return (NpcPhantomBattleBackSlotCardLibrary)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackSlotCardLibrary : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleReserveCardInfo NpcPhantomBattleReserveCardInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleReserveCardInfo)
			{
				return null;
			}
			return (NpcPhantomBattleReserveCardInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleReserveCardInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleNpcCardUpdateInfo PhantomBattleNpcCardUpdateInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleNpcCardUpdateInfo)
			{
				return null;
			}
			return (PhantomBattleNpcCardUpdateInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleNpcCardUpdateInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleDurableEmptyInfo NpcPhantomBattleDurableEmptyInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDurableEmptyInfo)
			{
				return null;
			}
			return (NpcPhantomBattleDurableEmptyInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDurableEmptyInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardDurableSkillInfo NpcPhantomBattleCardDurableSkillInfo
	{
		get
		{
			if (npcPhantomBattleFightInfoCtxCase_ != NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardDurableSkillInfo)
			{
				return null;
			}
			return (NpcPhantomBattleCardDurableSkillInfo)npcPhantomBattleFightInfoCtx_;
		}
		set
		{
			npcPhantomBattleFightInfoCtx_ = value;
			npcPhantomBattleFightInfoCtxCase_ = ((value != null) ? NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardDurableSkillInfo : NpcPhantomBattleFightInfoCtxOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleFightInfoCtxOneofCase NpcPhantomBattleFightInfoCtxCase => npcPhantomBattleFightInfoCtxCase_;

	public static NpcPhantomBattleFightInfo Create()
	{
		return new NpcPhantomBattleFightInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleFightInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleFightInfo(NpcPhantomBattleFightInfo other)
		: this()
	{
		switch (other.NpcPhantomBattleFightInfoCtxCase)
		{
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleEvolveInfo:
			PhantomBattleEvolveInfo = other.PhantomBattleEvolveInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSlotInsteadInfo:
			PhantomBattleSlotInsteadInfo = other.PhantomBattleSlotInsteadInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSkillTriggerInfo:
			PhantomBattleSkillTriggerInfo = other.PhantomBattleSkillTriggerInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleBuffTriggerInfo:
			PhantomBattleBuffTriggerInfo = other.PhantomBattleBuffTriggerInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardSkillInfo:
			NpcPhantomBattleCardSkillInfo = other.NpcPhantomBattleCardSkillInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardRoleSkillInfo:
			NpcPhantomBattleCardRoleSkillInfo = other.NpcPhantomBattleCardRoleSkillInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleGamerStatusInfo:
			NpcPhantomBattleGamerStatusInfo = other.NpcPhantomBattleGamerStatusInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardAttrInfo:
			NpcPhantomBattleCardAttrInfo = other.NpcPhantomBattleCardAttrInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleEnterSlotInfo:
			NpcPhantomBattleEnterSlotInfo = other.NpcPhantomBattleEnterSlotInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackCardLibrary:
			NpcPhantomBattleBackCardLibrary = other.NpcPhantomBattleBackCardLibrary.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDiscardInfo:
			NpcPhantomBattleDiscardInfo = other.NpcPhantomBattleDiscardInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomFourCTaskDealCardInfo:
			NpcPhantomFourCTaskDealCardInfo = other.NpcPhantomFourCTaskDealCardInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomLeaveSlot:
			NpcPhantomLeaveSlot = other.NpcPhantomLeaveSlot.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackSlotCardLibrary:
			NpcPhantomBattleBackSlotCardLibrary = other.NpcPhantomBattleBackSlotCardLibrary.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleReserveCardInfo:
			NpcPhantomBattleReserveCardInfo = other.NpcPhantomBattleReserveCardInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleNpcCardUpdateInfo:
			PhantomBattleNpcCardUpdateInfo = other.PhantomBattleNpcCardUpdateInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDurableEmptyInfo:
			NpcPhantomBattleDurableEmptyInfo = other.NpcPhantomBattleDurableEmptyInfo.Clone();
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardDurableSkillInfo:
			NpcPhantomBattleCardDurableSkillInfo = other.NpcPhantomBattleCardDurableSkillInfo.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleFightInfo Clone()
	{
		return new NpcPhantomBattleFightInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNpcPhantomBattleFightInfoCtx()
	{
		npcPhantomBattleFightInfoCtxCase_ = NpcPhantomBattleFightInfoCtxOneofCase.None;
		npcPhantomBattleFightInfoCtx_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleFightInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleFightInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PhantomBattleEvolveInfo, other.PhantomBattleEvolveInfo))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleSlotInsteadInfo, other.PhantomBattleSlotInsteadInfo))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleSkillTriggerInfo, other.PhantomBattleSkillTriggerInfo))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleBuffTriggerInfo, other.PhantomBattleBuffTriggerInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleCardSkillInfo, other.NpcPhantomBattleCardSkillInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleCardRoleSkillInfo, other.NpcPhantomBattleCardRoleSkillInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleGamerStatusInfo, other.NpcPhantomBattleGamerStatusInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleCardAttrInfo, other.NpcPhantomBattleCardAttrInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleEnterSlotInfo, other.NpcPhantomBattleEnterSlotInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleBackCardLibrary, other.NpcPhantomBattleBackCardLibrary))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleDiscardInfo, other.NpcPhantomBattleDiscardInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomFourCTaskDealCardInfo, other.NpcPhantomFourCTaskDealCardInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomLeaveSlot, other.NpcPhantomLeaveSlot))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleBackSlotCardLibrary, other.NpcPhantomBattleBackSlotCardLibrary))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleReserveCardInfo, other.NpcPhantomBattleReserveCardInfo))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleNpcCardUpdateInfo, other.PhantomBattleNpcCardUpdateInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleDurableEmptyInfo, other.NpcPhantomBattleDurableEmptyInfo))
		{
			return false;
		}
		if (!object.Equals(NpcPhantomBattleCardDurableSkillInfo, other.NpcPhantomBattleCardDurableSkillInfo))
		{
			return false;
		}
		if (NpcPhantomBattleFightInfoCtxCase != other.NpcPhantomBattleFightInfoCtxCase)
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
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleEvolveInfo)
		{
			num ^= PhantomBattleEvolveInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSlotInsteadInfo)
		{
			num ^= PhantomBattleSlotInsteadInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSkillTriggerInfo)
		{
			num ^= PhantomBattleSkillTriggerInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleBuffTriggerInfo)
		{
			num ^= PhantomBattleBuffTriggerInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardSkillInfo)
		{
			num ^= NpcPhantomBattleCardSkillInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardRoleSkillInfo)
		{
			num ^= NpcPhantomBattleCardRoleSkillInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleGamerStatusInfo)
		{
			num ^= NpcPhantomBattleGamerStatusInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardAttrInfo)
		{
			num ^= NpcPhantomBattleCardAttrInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleEnterSlotInfo)
		{
			num ^= NpcPhantomBattleEnterSlotInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackCardLibrary)
		{
			num ^= NpcPhantomBattleBackCardLibrary.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDiscardInfo)
		{
			num ^= NpcPhantomBattleDiscardInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomFourCTaskDealCardInfo)
		{
			num ^= NpcPhantomFourCTaskDealCardInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomLeaveSlot)
		{
			num ^= NpcPhantomLeaveSlot.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackSlotCardLibrary)
		{
			num ^= NpcPhantomBattleBackSlotCardLibrary.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleReserveCardInfo)
		{
			num ^= NpcPhantomBattleReserveCardInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleNpcCardUpdateInfo)
		{
			num ^= PhantomBattleNpcCardUpdateInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDurableEmptyInfo)
		{
			num ^= NpcPhantomBattleDurableEmptyInfo.GetHashCode();
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardDurableSkillInfo)
		{
			num ^= NpcPhantomBattleCardDurableSkillInfo.GetHashCode();
		}
		num ^= (int)npcPhantomBattleFightInfoCtxCase_;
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
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleEvolveInfo)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)PhantomBattleEvolveInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSlotInsteadInfo)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)PhantomBattleSlotInsteadInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSkillTriggerInfo)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)PhantomBattleSkillTriggerInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleBuffTriggerInfo)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)PhantomBattleBuffTriggerInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardSkillInfo)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleCardSkillInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardRoleSkillInfo)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleCardRoleSkillInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleGamerStatusInfo)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleGamerStatusInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardAttrInfo)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleCardAttrInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleEnterSlotInfo)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleEnterSlotInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackCardLibrary)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleBackCardLibrary);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDiscardInfo)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleDiscardInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomFourCTaskDealCardInfo)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)NpcPhantomFourCTaskDealCardInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomLeaveSlot)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)NpcPhantomLeaveSlot);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackSlotCardLibrary)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleBackSlotCardLibrary);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleReserveCardInfo)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleReserveCardInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleNpcCardUpdateInfo)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)PhantomBattleNpcCardUpdateInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDurableEmptyInfo)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleDurableEmptyInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardDurableSkillInfo)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteMessage((IMessage)(object)NpcPhantomBattleCardDurableSkillInfo);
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
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleEvolveInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleEvolveInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSlotInsteadInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleSlotInsteadInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSkillTriggerInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleSkillTriggerInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleBuffTriggerInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleBuffTriggerInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardSkillInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleCardSkillInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardRoleSkillInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleCardRoleSkillInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleGamerStatusInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleGamerStatusInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardAttrInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleCardAttrInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleEnterSlotInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleEnterSlotInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackCardLibrary)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleBackCardLibrary);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDiscardInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleDiscardInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomFourCTaskDealCardInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomFourCTaskDealCardInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomLeaveSlot)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomLeaveSlot);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackSlotCardLibrary)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleBackSlotCardLibrary);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleReserveCardInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleReserveCardInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleNpcCardUpdateInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleNpcCardUpdateInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDurableEmptyInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleDurableEmptyInfo);
		}
		if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardDurableSkillInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NpcPhantomBattleCardDurableSkillInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomBattleFightInfo other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.NpcPhantomBattleFightInfoCtxCase)
		{
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleEvolveInfo:
			if (PhantomBattleEvolveInfo == null)
			{
				PhantomBattleEvolveInfo = new NpcPhantomBattleEvolveInfo();
			}
			PhantomBattleEvolveInfo.MergeFrom(other.PhantomBattleEvolveInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSlotInsteadInfo:
			if (PhantomBattleSlotInsteadInfo == null)
			{
				PhantomBattleSlotInsteadInfo = new NpcPhantomBattleSlotInsteadInfo();
			}
			PhantomBattleSlotInsteadInfo.MergeFrom(other.PhantomBattleSlotInsteadInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSkillTriggerInfo:
			if (PhantomBattleSkillTriggerInfo == null)
			{
				PhantomBattleSkillTriggerInfo = new PhantomBattleSkillTriggerInfo();
			}
			PhantomBattleSkillTriggerInfo.MergeFrom(other.PhantomBattleSkillTriggerInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleBuffTriggerInfo:
			if (PhantomBattleBuffTriggerInfo == null)
			{
				PhantomBattleBuffTriggerInfo = new PhantomBattleBuffTriggerInfo();
			}
			PhantomBattleBuffTriggerInfo.MergeFrom(other.PhantomBattleBuffTriggerInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardSkillInfo:
			if (NpcPhantomBattleCardSkillInfo == null)
			{
				NpcPhantomBattleCardSkillInfo = new NpcPhantomBattleCardSkillInfo();
			}
			NpcPhantomBattleCardSkillInfo.MergeFrom(other.NpcPhantomBattleCardSkillInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardRoleSkillInfo:
			if (NpcPhantomBattleCardRoleSkillInfo == null)
			{
				NpcPhantomBattleCardRoleSkillInfo = new NpcPhantomBattleCardRoleSkillInfo();
			}
			NpcPhantomBattleCardRoleSkillInfo.MergeFrom(other.NpcPhantomBattleCardRoleSkillInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleGamerStatusInfo:
			if (NpcPhantomBattleGamerStatusInfo == null)
			{
				NpcPhantomBattleGamerStatusInfo = new NpcPhantomBattleGamerStatusInfo();
			}
			NpcPhantomBattleGamerStatusInfo.MergeFrom(other.NpcPhantomBattleGamerStatusInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardAttrInfo:
			if (NpcPhantomBattleCardAttrInfo == null)
			{
				NpcPhantomBattleCardAttrInfo = new NpcPhantomBattleCardAttrInfo();
			}
			NpcPhantomBattleCardAttrInfo.MergeFrom(other.NpcPhantomBattleCardAttrInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleEnterSlotInfo:
			if (NpcPhantomBattleEnterSlotInfo == null)
			{
				NpcPhantomBattleEnterSlotInfo = new NpcPhantomBattleEnterSlotInfo();
			}
			NpcPhantomBattleEnterSlotInfo.MergeFrom(other.NpcPhantomBattleEnterSlotInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackCardLibrary:
			if (NpcPhantomBattleBackCardLibrary == null)
			{
				NpcPhantomBattleBackCardLibrary = new NpcPhantomBattleBackCardLibrary();
			}
			NpcPhantomBattleBackCardLibrary.MergeFrom(other.NpcPhantomBattleBackCardLibrary);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDiscardInfo:
			if (NpcPhantomBattleDiscardInfo == null)
			{
				NpcPhantomBattleDiscardInfo = new NpcPhantomBattleDiscardInfo();
			}
			NpcPhantomBattleDiscardInfo.MergeFrom(other.NpcPhantomBattleDiscardInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomFourCTaskDealCardInfo:
			if (NpcPhantomFourCTaskDealCardInfo == null)
			{
				NpcPhantomFourCTaskDealCardInfo = new NpcPhantomFourCTaskDealCardInfo();
			}
			NpcPhantomFourCTaskDealCardInfo.MergeFrom(other.NpcPhantomFourCTaskDealCardInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomLeaveSlot:
			if (NpcPhantomLeaveSlot == null)
			{
				NpcPhantomLeaveSlot = new NpcPhantomLeaveSlot();
			}
			NpcPhantomLeaveSlot.MergeFrom(other.NpcPhantomLeaveSlot);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackSlotCardLibrary:
			if (NpcPhantomBattleBackSlotCardLibrary == null)
			{
				NpcPhantomBattleBackSlotCardLibrary = new NpcPhantomBattleBackSlotCardLibrary();
			}
			NpcPhantomBattleBackSlotCardLibrary.MergeFrom(other.NpcPhantomBattleBackSlotCardLibrary);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleReserveCardInfo:
			if (NpcPhantomBattleReserveCardInfo == null)
			{
				NpcPhantomBattleReserveCardInfo = new NpcPhantomBattleReserveCardInfo();
			}
			NpcPhantomBattleReserveCardInfo.MergeFrom(other.NpcPhantomBattleReserveCardInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleNpcCardUpdateInfo:
			if (PhantomBattleNpcCardUpdateInfo == null)
			{
				PhantomBattleNpcCardUpdateInfo = new PhantomBattleNpcCardUpdateInfo();
			}
			PhantomBattleNpcCardUpdateInfo.MergeFrom(other.PhantomBattleNpcCardUpdateInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDurableEmptyInfo:
			if (NpcPhantomBattleDurableEmptyInfo == null)
			{
				NpcPhantomBattleDurableEmptyInfo = new NpcPhantomBattleDurableEmptyInfo();
			}
			NpcPhantomBattleDurableEmptyInfo.MergeFrom(other.NpcPhantomBattleDurableEmptyInfo);
			break;
		case NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardDurableSkillInfo:
			if (NpcPhantomBattleCardDurableSkillInfo == null)
			{
				NpcPhantomBattleCardDurableSkillInfo = new NpcPhantomBattleCardDurableSkillInfo();
			}
			NpcPhantomBattleCardDurableSkillInfo.MergeFrom(other.NpcPhantomBattleCardDurableSkillInfo);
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
			case 10u:
			{
				NpcPhantomBattleEvolveInfo npcPhantomBattleEvolveInfo = new NpcPhantomBattleEvolveInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleEvolveInfo)
				{
					npcPhantomBattleEvolveInfo.MergeFrom(PhantomBattleEvolveInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleEvolveInfo);
				PhantomBattleEvolveInfo = npcPhantomBattleEvolveInfo;
				break;
			}
			case 18u:
			{
				NpcPhantomBattleSlotInsteadInfo npcPhantomBattleSlotInsteadInfo = new NpcPhantomBattleSlotInsteadInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSlotInsteadInfo)
				{
					npcPhantomBattleSlotInsteadInfo.MergeFrom(PhantomBattleSlotInsteadInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleSlotInsteadInfo);
				PhantomBattleSlotInsteadInfo = npcPhantomBattleSlotInsteadInfo;
				break;
			}
			case 26u:
			{
				PhantomBattleSkillTriggerInfo phantomBattleSkillTriggerInfo = new PhantomBattleSkillTriggerInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleSkillTriggerInfo)
				{
					phantomBattleSkillTriggerInfo.MergeFrom(PhantomBattleSkillTriggerInfo);
				}
				input.ReadMessage((IMessage)(object)phantomBattleSkillTriggerInfo);
				PhantomBattleSkillTriggerInfo = phantomBattleSkillTriggerInfo;
				break;
			}
			case 34u:
			{
				PhantomBattleBuffTriggerInfo phantomBattleBuffTriggerInfo = new PhantomBattleBuffTriggerInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleBuffTriggerInfo)
				{
					phantomBattleBuffTriggerInfo.MergeFrom(PhantomBattleBuffTriggerInfo);
				}
				input.ReadMessage((IMessage)(object)phantomBattleBuffTriggerInfo);
				PhantomBattleBuffTriggerInfo = phantomBattleBuffTriggerInfo;
				break;
			}
			case 42u:
			{
				NpcPhantomBattleCardSkillInfo npcPhantomBattleCardSkillInfo = new NpcPhantomBattleCardSkillInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardSkillInfo)
				{
					npcPhantomBattleCardSkillInfo.MergeFrom(NpcPhantomBattleCardSkillInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleCardSkillInfo);
				NpcPhantomBattleCardSkillInfo = npcPhantomBattleCardSkillInfo;
				break;
			}
			case 50u:
			{
				NpcPhantomBattleCardRoleSkillInfo npcPhantomBattleCardRoleSkillInfo = new NpcPhantomBattleCardRoleSkillInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardRoleSkillInfo)
				{
					npcPhantomBattleCardRoleSkillInfo.MergeFrom(NpcPhantomBattleCardRoleSkillInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleCardRoleSkillInfo);
				NpcPhantomBattleCardRoleSkillInfo = npcPhantomBattleCardRoleSkillInfo;
				break;
			}
			case 58u:
			{
				NpcPhantomBattleGamerStatusInfo npcPhantomBattleGamerStatusInfo = new NpcPhantomBattleGamerStatusInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleGamerStatusInfo)
				{
					npcPhantomBattleGamerStatusInfo.MergeFrom(NpcPhantomBattleGamerStatusInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleGamerStatusInfo);
				NpcPhantomBattleGamerStatusInfo = npcPhantomBattleGamerStatusInfo;
				break;
			}
			case 66u:
			{
				NpcPhantomBattleCardAttrInfo npcPhantomBattleCardAttrInfo = new NpcPhantomBattleCardAttrInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardAttrInfo)
				{
					npcPhantomBattleCardAttrInfo.MergeFrom(NpcPhantomBattleCardAttrInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleCardAttrInfo);
				NpcPhantomBattleCardAttrInfo = npcPhantomBattleCardAttrInfo;
				break;
			}
			case 74u:
			{
				NpcPhantomBattleEnterSlotInfo npcPhantomBattleEnterSlotInfo = new NpcPhantomBattleEnterSlotInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleEnterSlotInfo)
				{
					npcPhantomBattleEnterSlotInfo.MergeFrom(NpcPhantomBattleEnterSlotInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleEnterSlotInfo);
				NpcPhantomBattleEnterSlotInfo = npcPhantomBattleEnterSlotInfo;
				break;
			}
			case 82u:
			{
				NpcPhantomBattleBackCardLibrary npcPhantomBattleBackCardLibrary = new NpcPhantomBattleBackCardLibrary();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackCardLibrary)
				{
					npcPhantomBattleBackCardLibrary.MergeFrom(NpcPhantomBattleBackCardLibrary);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleBackCardLibrary);
				NpcPhantomBattleBackCardLibrary = npcPhantomBattleBackCardLibrary;
				break;
			}
			case 90u:
			{
				NpcPhantomBattleDiscardInfo npcPhantomBattleDiscardInfo = new NpcPhantomBattleDiscardInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDiscardInfo)
				{
					npcPhantomBattleDiscardInfo.MergeFrom(NpcPhantomBattleDiscardInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleDiscardInfo);
				NpcPhantomBattleDiscardInfo = npcPhantomBattleDiscardInfo;
				break;
			}
			case 98u:
			{
				NpcPhantomFourCTaskDealCardInfo npcPhantomFourCTaskDealCardInfo = new NpcPhantomFourCTaskDealCardInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomFourCTaskDealCardInfo)
				{
					npcPhantomFourCTaskDealCardInfo.MergeFrom(NpcPhantomFourCTaskDealCardInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomFourCTaskDealCardInfo);
				NpcPhantomFourCTaskDealCardInfo = npcPhantomFourCTaskDealCardInfo;
				break;
			}
			case 106u:
			{
				NpcPhantomLeaveSlot npcPhantomLeaveSlot = new NpcPhantomLeaveSlot();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomLeaveSlot)
				{
					npcPhantomLeaveSlot.MergeFrom(NpcPhantomLeaveSlot);
				}
				input.ReadMessage((IMessage)(object)npcPhantomLeaveSlot);
				NpcPhantomLeaveSlot = npcPhantomLeaveSlot;
				break;
			}
			case 114u:
			{
				NpcPhantomBattleBackSlotCardLibrary npcPhantomBattleBackSlotCardLibrary = new NpcPhantomBattleBackSlotCardLibrary();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleBackSlotCardLibrary)
				{
					npcPhantomBattleBackSlotCardLibrary.MergeFrom(NpcPhantomBattleBackSlotCardLibrary);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleBackSlotCardLibrary);
				NpcPhantomBattleBackSlotCardLibrary = npcPhantomBattleBackSlotCardLibrary;
				break;
			}
			case 122u:
			{
				NpcPhantomBattleReserveCardInfo npcPhantomBattleReserveCardInfo = new NpcPhantomBattleReserveCardInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleReserveCardInfo)
				{
					npcPhantomBattleReserveCardInfo.MergeFrom(NpcPhantomBattleReserveCardInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleReserveCardInfo);
				NpcPhantomBattleReserveCardInfo = npcPhantomBattleReserveCardInfo;
				break;
			}
			case 138u:
			{
				PhantomBattleNpcCardUpdateInfo phantomBattleNpcCardUpdateInfo = new PhantomBattleNpcCardUpdateInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.PhantomBattleNpcCardUpdateInfo)
				{
					phantomBattleNpcCardUpdateInfo.MergeFrom(PhantomBattleNpcCardUpdateInfo);
				}
				input.ReadMessage((IMessage)(object)phantomBattleNpcCardUpdateInfo);
				PhantomBattleNpcCardUpdateInfo = phantomBattleNpcCardUpdateInfo;
				break;
			}
			case 146u:
			{
				NpcPhantomBattleDurableEmptyInfo npcPhantomBattleDurableEmptyInfo = new NpcPhantomBattleDurableEmptyInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleDurableEmptyInfo)
				{
					npcPhantomBattleDurableEmptyInfo.MergeFrom(NpcPhantomBattleDurableEmptyInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleDurableEmptyInfo);
				NpcPhantomBattleDurableEmptyInfo = npcPhantomBattleDurableEmptyInfo;
				break;
			}
			case 154u:
			{
				NpcPhantomBattleCardDurableSkillInfo npcPhantomBattleCardDurableSkillInfo = new NpcPhantomBattleCardDurableSkillInfo();
				if (npcPhantomBattleFightInfoCtxCase_ == NpcPhantomBattleFightInfoCtxOneofCase.NpcPhantomBattleCardDurableSkillInfo)
				{
					npcPhantomBattleCardDurableSkillInfo.MergeFrom(NpcPhantomBattleCardDurableSkillInfo);
				}
				input.ReadMessage((IMessage)(object)npcPhantomBattleCardDurableSkillInfo);
				NpcPhantomBattleCardDurableSkillInfo = npcPhantomBattleCardDurableSkillInfo;
				break;
			}
			}
		}
	}
}
