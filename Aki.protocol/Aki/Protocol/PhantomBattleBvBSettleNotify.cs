using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleBvBSettleNotify)]
public sealed class PhantomBattleBvBSettleNotify : IMessage<PhantomBattleBvBSettleNotify>, IMessage, IEquatable<PhantomBattleBvBSettleNotify>, IDeepCloneable<PhantomBattleBvBSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsWinFieldNumber = 6;

	private bool isWin_;

	public const int PlayerDeductLifeFieldNumber = 11;

	private int playerDeductLife_;

	public const int PlayerCurLifeFieldNumber = 15;

	private int playerCurLife_;

	public const int NpcDeductLifeFieldNumber = 13;

	private int npcDeductLife_;

	public const int NpcCurLifeFieldNumber = 2;

	private int npcCurLife_;

	public const int IsFinalSettleFieldNumber = 3;

	private bool isFinalSettle_;

	public const int PlayerOriginalDamageFieldNumber = 12;

	private int playerOriginalDamage_;

	public const int NpcOriginalDamageFieldNumber = 1;

	private int npcOriginalDamage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsWin
	{
		get
		{
			return isWin_;
		}
		set
		{
			isWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerDeductLife
	{
		get
		{
			return playerDeductLife_;
		}
		set
		{
			playerDeductLife_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerCurLife
	{
		get
		{
			return playerCurLife_;
		}
		set
		{
			playerCurLife_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NpcDeductLife
	{
		get
		{
			return npcDeductLife_;
		}
		set
		{
			npcDeductLife_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NpcCurLife
	{
		get
		{
			return npcCurLife_;
		}
		set
		{
			npcCurLife_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinalSettle
	{
		get
		{
			return isFinalSettle_;
		}
		set
		{
			isFinalSettle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerOriginalDamage
	{
		get
		{
			return playerOriginalDamage_;
		}
		set
		{
			playerOriginalDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NpcOriginalDamage
	{
		get
		{
			return npcOriginalDamage_;
		}
		set
		{
			npcOriginalDamage_ = value;
		}
	}

	public static PhantomBattleBvBSettleNotify Create()
	{
		return new PhantomBattleBvBSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBvBSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBvBSettleNotify(PhantomBattleBvBSettleNotify other)
		: this()
	{
		isWin_ = other.isWin_;
		playerDeductLife_ = other.playerDeductLife_;
		playerCurLife_ = other.playerCurLife_;
		npcDeductLife_ = other.npcDeductLife_;
		npcCurLife_ = other.npcCurLife_;
		isFinalSettle_ = other.isFinalSettle_;
		playerOriginalDamage_ = other.playerOriginalDamage_;
		npcOriginalDamage_ = other.npcOriginalDamage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBvBSettleNotify Clone()
	{
		return new PhantomBattleBvBSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleBvBSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleBvBSettleNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsWin != other.IsWin)
		{
			return false;
		}
		if (PlayerDeductLife != other.PlayerDeductLife)
		{
			return false;
		}
		if (PlayerCurLife != other.PlayerCurLife)
		{
			return false;
		}
		if (NpcDeductLife != other.NpcDeductLife)
		{
			return false;
		}
		if (NpcCurLife != other.NpcCurLife)
		{
			return false;
		}
		if (IsFinalSettle != other.IsFinalSettle)
		{
			return false;
		}
		if (PlayerOriginalDamage != other.PlayerOriginalDamage)
		{
			return false;
		}
		if (NpcOriginalDamage != other.NpcOriginalDamage)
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
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (PlayerDeductLife != 0)
		{
			num ^= PlayerDeductLife.GetHashCode();
		}
		if (PlayerCurLife != 0)
		{
			num ^= PlayerCurLife.GetHashCode();
		}
		if (NpcDeductLife != 0)
		{
			num ^= NpcDeductLife.GetHashCode();
		}
		if (NpcCurLife != 0)
		{
			num ^= NpcCurLife.GetHashCode();
		}
		if (IsFinalSettle)
		{
			num ^= IsFinalSettle.GetHashCode();
		}
		if (PlayerOriginalDamage != 0)
		{
			num ^= PlayerOriginalDamage.GetHashCode();
		}
		if (NpcOriginalDamage != 0)
		{
			num ^= NpcOriginalDamage.GetHashCode();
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
		if (NpcOriginalDamage != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(NpcOriginalDamage);
		}
		if (NpcCurLife != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(NpcCurLife);
		}
		if (IsFinalSettle)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsFinalSettle);
		}
		if (IsWin)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsWin);
		}
		if (PlayerDeductLife != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(PlayerDeductLife);
		}
		if (PlayerOriginalDamage != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(PlayerOriginalDamage);
		}
		if (NpcDeductLife != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(NpcDeductLife);
		}
		if (PlayerCurLife != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(PlayerCurLife);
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
		if (IsWin)
		{
			num += 2;
		}
		if (PlayerDeductLife != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerDeductLife);
		}
		if (PlayerCurLife != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerCurLife);
		}
		if (NpcDeductLife != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NpcDeductLife);
		}
		if (NpcCurLife != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NpcCurLife);
		}
		if (IsFinalSettle)
		{
			num += 2;
		}
		if (PlayerOriginalDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerOriginalDamage);
		}
		if (NpcOriginalDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NpcOriginalDamage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleBvBSettleNotify other)
	{
		if (other != null)
		{
			if (other.IsWin)
			{
				IsWin = other.IsWin;
			}
			if (other.PlayerDeductLife != 0)
			{
				PlayerDeductLife = other.PlayerDeductLife;
			}
			if (other.PlayerCurLife != 0)
			{
				PlayerCurLife = other.PlayerCurLife;
			}
			if (other.NpcDeductLife != 0)
			{
				NpcDeductLife = other.NpcDeductLife;
			}
			if (other.NpcCurLife != 0)
			{
				NpcCurLife = other.NpcCurLife;
			}
			if (other.IsFinalSettle)
			{
				IsFinalSettle = other.IsFinalSettle;
			}
			if (other.PlayerOriginalDamage != 0)
			{
				PlayerOriginalDamage = other.PlayerOriginalDamage;
			}
			if (other.NpcOriginalDamage != 0)
			{
				NpcOriginalDamage = other.NpcOriginalDamage;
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
				NpcOriginalDamage = input.ReadInt32();
				break;
			case 16u:
				NpcCurLife = input.ReadInt32();
				break;
			case 24u:
				IsFinalSettle = input.ReadBool();
				break;
			case 48u:
				IsWin = input.ReadBool();
				break;
			case 88u:
				PlayerDeductLife = input.ReadInt32();
				break;
			case 96u:
				PlayerOriginalDamage = input.ReadInt32();
				break;
			case 104u:
				NpcDeductLife = input.ReadInt32();
				break;
			case 120u:
				PlayerCurLife = input.ReadInt32();
				break;
			}
		}
	}
}
