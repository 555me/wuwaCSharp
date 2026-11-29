using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleDirectDamage : IMessage<PhantomBattleDirectDamage>, IMessage, IEquatable<PhantomBattleDirectDamage>, IDeepCloneable<PhantomBattleDirectDamage>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetIsPlayerFieldNumber = 1;

	private bool targetIsPlayer_;

	public const int DamageFieldNumber = 2;

	private int damage_;

	public const int CardFighterUidFieldNumber = 3;

	private int cardFighterUid_;

	public const int FinalHpFieldNumber = 4;

	private int finalHp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TargetIsPlayer
	{
		get
		{
			return targetIsPlayer_;
		}
		set
		{
			targetIsPlayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Damage
	{
		get
		{
			return damage_;
		}
		set
		{
			damage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardFighterUid
	{
		get
		{
			return cardFighterUid_;
		}
		set
		{
			cardFighterUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FinalHp
	{
		get
		{
			return finalHp_;
		}
		set
		{
			finalHp_ = value;
		}
	}

	public static PhantomBattleDirectDamage Create()
	{
		return new PhantomBattleDirectDamage();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDirectDamage()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDirectDamage(PhantomBattleDirectDamage other)
		: this()
	{
		targetIsPlayer_ = other.targetIsPlayer_;
		damage_ = other.damage_;
		cardFighterUid_ = other.cardFighterUid_;
		finalHp_ = other.finalHp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDirectDamage Clone()
	{
		return new PhantomBattleDirectDamage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDirectDamage);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDirectDamage other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetIsPlayer != other.TargetIsPlayer)
		{
			return false;
		}
		if (Damage != other.Damage)
		{
			return false;
		}
		if (CardFighterUid != other.CardFighterUid)
		{
			return false;
		}
		if (FinalHp != other.FinalHp)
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
		if (TargetIsPlayer)
		{
			num ^= TargetIsPlayer.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (CardFighterUid != 0)
		{
			num ^= CardFighterUid.GetHashCode();
		}
		if (FinalHp != 0)
		{
			num ^= FinalHp.GetHashCode();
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
		if (TargetIsPlayer)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(TargetIsPlayer);
		}
		if (Damage != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Damage);
		}
		if (CardFighterUid != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CardFighterUid);
		}
		if (FinalHp != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FinalHp);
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
		if (TargetIsPlayer)
		{
			num += 2;
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (CardFighterUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardFighterUid);
		}
		if (FinalHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinalHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDirectDamage other)
	{
		if (other != null)
		{
			if (other.TargetIsPlayer)
			{
				TargetIsPlayer = other.TargetIsPlayer;
			}
			if (other.Damage != 0)
			{
				Damage = other.Damage;
			}
			if (other.CardFighterUid != 0)
			{
				CardFighterUid = other.CardFighterUid;
			}
			if (other.FinalHp != 0)
			{
				FinalHp = other.FinalHp;
			}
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
				TargetIsPlayer = input.ReadBool();
				break;
			case 16u:
				Damage = input.ReadInt32();
				break;
			case 24u:
				CardFighterUid = input.ReadInt32();
				break;
			case 32u:
				FinalHp = input.ReadInt32();
				break;
			}
		}
	}
}
