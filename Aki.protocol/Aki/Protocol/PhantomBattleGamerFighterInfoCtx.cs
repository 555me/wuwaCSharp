using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleGamerFighterInfoCtx : IMessage<PhantomBattleGamerFighterInfoCtx>, IMessage, IEquatable<PhantomBattleGamerFighterInfoCtx>, IDeepCloneable<PhantomBattleGamerFighterInfoCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GamerIndexFieldNumber = 1;

	private int gamerIndex_;

	public const int CardRoleIdFieldNumber = 2;

	private int cardRoleId_;

	public const int BattleStatusFieldNumber = 3;

	private static readonly Codec<int, int> _map_battleStatus_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> battleStatus_ = new MapField<int, int>();

	public const int CardLibraryNumFieldNumber = 4;

	private int cardLibraryNum_;

	public const int HandCardNumFieldNumber = 5;

	private int handCardNum_;

	public const int CanEvolveNumFieldNumber = 6;

	private int canEvolveNum_;

	public const int BattleAttrFieldNumber = 7;

	private static readonly Codec<int, int> _map_battleAttr_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 58u);

	private readonly MapField<int, int> battleAttr_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GamerIndex
	{
		get
		{
			return gamerIndex_;
		}
		set
		{
			gamerIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardRoleId
	{
		get
		{
			return cardRoleId_;
		}
		set
		{
			cardRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> BattleStatus => battleStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardLibraryNum
	{
		get
		{
			return cardLibraryNum_;
		}
		set
		{
			cardLibraryNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandCardNum
	{
		get
		{
			return handCardNum_;
		}
		set
		{
			handCardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CanEvolveNum
	{
		get
		{
			return canEvolveNum_;
		}
		set
		{
			canEvolveNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> BattleAttr => battleAttr_;

	public static PhantomBattleGamerFighterInfoCtx Create()
	{
		return new PhantomBattleGamerFighterInfoCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGamerFighterInfoCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGamerFighterInfoCtx(PhantomBattleGamerFighterInfoCtx other)
		: this()
	{
		gamerIndex_ = other.gamerIndex_;
		cardRoleId_ = other.cardRoleId_;
		battleStatus_ = other.battleStatus_.Clone();
		cardLibraryNum_ = other.cardLibraryNum_;
		handCardNum_ = other.handCardNum_;
		canEvolveNum_ = other.canEvolveNum_;
		battleAttr_ = other.battleAttr_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGamerFighterInfoCtx Clone()
	{
		return new PhantomBattleGamerFighterInfoCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleGamerFighterInfoCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleGamerFighterInfoCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GamerIndex != other.GamerIndex)
		{
			return false;
		}
		if (CardRoleId != other.CardRoleId)
		{
			return false;
		}
		if (!BattleStatus.Equals(other.BattleStatus))
		{
			return false;
		}
		if (CardLibraryNum != other.CardLibraryNum)
		{
			return false;
		}
		if (HandCardNum != other.HandCardNum)
		{
			return false;
		}
		if (CanEvolveNum != other.CanEvolveNum)
		{
			return false;
		}
		if (!BattleAttr.Equals(other.BattleAttr))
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
		if (GamerIndex != 0)
		{
			num ^= GamerIndex.GetHashCode();
		}
		if (CardRoleId != 0)
		{
			num ^= CardRoleId.GetHashCode();
		}
		num ^= ((object)BattleStatus).GetHashCode();
		if (CardLibraryNum != 0)
		{
			num ^= CardLibraryNum.GetHashCode();
		}
		if (HandCardNum != 0)
		{
			num ^= HandCardNum.GetHashCode();
		}
		if (CanEvolveNum != 0)
		{
			num ^= CanEvolveNum.GetHashCode();
		}
		num ^= ((object)BattleAttr).GetHashCode();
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
		if (GamerIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GamerIndex);
		}
		if (CardRoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CardRoleId);
		}
		battleStatus_.WriteTo(ref output, _map_battleStatus_codec);
		if (CardLibraryNum != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CardLibraryNum);
		}
		if (HandCardNum != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(HandCardNum);
		}
		if (CanEvolveNum != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CanEvolveNum);
		}
		battleAttr_.WriteTo(ref output, _map_battleAttr_codec);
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
		if (GamerIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamerIndex);
		}
		if (CardRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardRoleId);
		}
		num += battleStatus_.CalculateSize(_map_battleStatus_codec);
		if (CardLibraryNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardLibraryNum);
		}
		if (HandCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandCardNum);
		}
		if (CanEvolveNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanEvolveNum);
		}
		num += battleAttr_.CalculateSize(_map_battleAttr_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleGamerFighterInfoCtx other)
	{
		if (other != null)
		{
			if (other.GamerIndex != 0)
			{
				GamerIndex = other.GamerIndex;
			}
			if (other.CardRoleId != 0)
			{
				CardRoleId = other.CardRoleId;
			}
			battleStatus_.MergeFrom((IDictionary<int, int>)other.battleStatus_);
			if (other.CardLibraryNum != 0)
			{
				CardLibraryNum = other.CardLibraryNum;
			}
			if (other.HandCardNum != 0)
			{
				HandCardNum = other.HandCardNum;
			}
			if (other.CanEvolveNum != 0)
			{
				CanEvolveNum = other.CanEvolveNum;
			}
			battleAttr_.MergeFrom((IDictionary<int, int>)other.battleAttr_);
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
				GamerIndex = input.ReadInt32();
				break;
			case 16u:
				CardRoleId = input.ReadInt32();
				break;
			case 26u:
				battleStatus_.AddEntriesFrom(ref input, _map_battleStatus_codec);
				break;
			case 32u:
				CardLibraryNum = input.ReadInt32();
				break;
			case 40u:
				HandCardNum = input.ReadInt32();
				break;
			case 48u:
				CanEvolveNum = input.ReadInt32();
				break;
			case 58u:
				battleAttr_.AddEntriesFrom(ref input, _map_battleAttr_codec);
				break;
			}
		}
	}
}
