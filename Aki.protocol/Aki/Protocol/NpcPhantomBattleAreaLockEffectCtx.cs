using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleAreaLockEffectCtx : IMessage<NpcPhantomBattleAreaLockEffectCtx>, IMessage, IEquatable<NpcPhantomBattleAreaLockEffectCtx>, IDeepCloneable<NpcPhantomBattleAreaLockEffectCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AreaTypeFieldNumber = 1;

	private BattleAreaType areaType_;

	public const int SealFieldNumber = 2;

	private bool seal_;

	public const int UnLockRoundFieldNumber = 3;

	private int unLockRound_;

	public const int CampFieldNumber = 5;

	private PhantomBattleEffectCardCamp camp_;

	public const int PhantomBattleFighterInfoFieldNumber = 6;

	private PhantomBattleFighterInfo phantomBattleFighterInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleAreaType AreaType
	{
		get
		{
			return areaType_;
		}
		set
		{
			areaType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Seal
	{
		get
		{
			return seal_;
		}
		set
		{
			seal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnLockRound
	{
		get
		{
			return unLockRound_;
		}
		set
		{
			unLockRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEffectCardCamp Camp
	{
		get
		{
			return camp_;
		}
		set
		{
			camp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleFighterInfo PhantomBattleFighterInfo
	{
		get
		{
			return phantomBattleFighterInfo_;
		}
		set
		{
			phantomBattleFighterInfo_ = value;
		}
	}

	public static NpcPhantomBattleAreaLockEffectCtx Create()
	{
		return new NpcPhantomBattleAreaLockEffectCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleAreaLockEffectCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleAreaLockEffectCtx(NpcPhantomBattleAreaLockEffectCtx other)
		: this()
	{
		areaType_ = other.areaType_;
		seal_ = other.seal_;
		unLockRound_ = other.unLockRound_;
		camp_ = other.camp_;
		phantomBattleFighterInfo_ = ((other.phantomBattleFighterInfo_ != null) ? other.phantomBattleFighterInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleAreaLockEffectCtx Clone()
	{
		return new NpcPhantomBattleAreaLockEffectCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleAreaLockEffectCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleAreaLockEffectCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AreaType != other.AreaType)
		{
			return false;
		}
		if (Seal != other.Seal)
		{
			return false;
		}
		if (UnLockRound != other.UnLockRound)
		{
			return false;
		}
		if (Camp != other.Camp)
		{
			return false;
		}
		if (!object.Equals(PhantomBattleFighterInfo, other.PhantomBattleFighterInfo))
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
		if (AreaType != BattleAreaType.Retrieve)
		{
			num ^= AreaType.GetHashCode();
		}
		if (Seal)
		{
			num ^= Seal.GetHashCode();
		}
		if (UnLockRound != 0)
		{
			num ^= UnLockRound.GetHashCode();
		}
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num ^= Camp.GetHashCode();
		}
		if (phantomBattleFighterInfo_ != null)
		{
			num ^= PhantomBattleFighterInfo.GetHashCode();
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
		if (AreaType != BattleAreaType.Retrieve)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)AreaType);
		}
		if (Seal)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Seal);
		}
		if (UnLockRound != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(UnLockRound);
		}
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Camp);
		}
		if (phantomBattleFighterInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)PhantomBattleFighterInfo);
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
		if (AreaType != BattleAreaType.Retrieve)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AreaType);
		}
		if (Seal)
		{
			num += 2;
		}
		if (UnLockRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockRound);
		}
		if (Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Camp);
		}
		if (phantomBattleFighterInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleFighterInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomBattleAreaLockEffectCtx other)
	{
		if (other == null)
		{
			return;
		}
		if (other.AreaType != BattleAreaType.Retrieve)
		{
			AreaType = other.AreaType;
		}
		if (other.Seal)
		{
			Seal = other.Seal;
		}
		if (other.UnLockRound != 0)
		{
			UnLockRound = other.UnLockRound;
		}
		if (other.Camp != PhantomBattleEffectCardCamp.GamerFighterNpc)
		{
			Camp = other.Camp;
		}
		if (other.phantomBattleFighterInfo_ != null)
		{
			if (phantomBattleFighterInfo_ == null)
			{
				PhantomBattleFighterInfo = new PhantomBattleFighterInfo();
			}
			PhantomBattleFighterInfo.MergeFrom(other.PhantomBattleFighterInfo);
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
				AreaType = (BattleAreaType)input.ReadEnum();
				break;
			case 16u:
				Seal = input.ReadBool();
				break;
			case 24u:
				UnLockRound = input.ReadInt32();
				break;
			case 40u:
				Camp = (PhantomBattleEffectCardCamp)input.ReadEnum();
				break;
			case 50u:
				if (phantomBattleFighterInfo_ == null)
				{
					PhantomBattleFighterInfo = new PhantomBattleFighterInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleFighterInfo);
				break;
			}
		}
	}
}
