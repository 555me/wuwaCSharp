using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlRoundSwitchNotify)]
public sealed class DangoBrawlRoundSwitchNotify : IMessage<DangoBrawlRoundSwitchNotify>, IMessage, IEquatable<DangoBrawlRoundSwitchNotify>, IDeepCloneable<DangoBrawlRoundSwitchNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoundNumFieldNumber = 14;

	private int roundNum_;

	public const int OpponentIdFieldNumber = 11;

	private int opponentId_;

	public const int LoseCountFieldNumber = 7;

	private int loseCount_;

	public const int WinCountFieldNumber = 1;

	private int winCount_;

	public const int CoinFieldNumber = 15;

	private int coin_;

	public const int ActiveEventIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_activeEventIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> activeEventIds_ = new RepeatedField<int>();

	public const int EventFieldNumber = 4;

	private DangoBrawlEventInfo event_;

	public const int ShopFieldNumber = 13;

	private DangoBrawlShopInfo shop_;

	public const int FightersFieldNumber = 10;

	private static readonly FieldCodec<DangoBrawlFighterInfo> _repeated_fighters_codec = FieldCodec.ForMessage<DangoBrawlFighterInfo>(82u, DangoBrawlFighterInfo.Parser);

	private readonly RepeatedField<DangoBrawlFighterInfo> fighters_ = new RepeatedField<DangoBrawlFighterInfo>();

	public const int OpponentBagItemsFieldNumber = 3;

	private static readonly FieldCodec<DangoBrawlNormalBagItemInfo> _repeated_opponentBagItems_codec = FieldCodec.ForMessage<DangoBrawlNormalBagItemInfo>(26u, DangoBrawlNormalBagItemInfo.Parser);

	private readonly RepeatedField<DangoBrawlNormalBagItemInfo> opponentBagItems_ = new RepeatedField<DangoBrawlNormalBagItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundNum
	{
		get
		{
			return roundNum_;
		}
		set
		{
			roundNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OpponentId
	{
		get
		{
			return opponentId_;
		}
		set
		{
			opponentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LoseCount
	{
		get
		{
			return loseCount_;
		}
		set
		{
			loseCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WinCount
	{
		get
		{
			return winCount_;
		}
		set
		{
			winCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Coin
	{
		get
		{
			return coin_;
		}
		set
		{
			coin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ActiveEventIds => activeEventIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlEventInfo Event
	{
		get
		{
			return event_;
		}
		set
		{
			event_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopInfo Shop
	{
		get
		{
			return shop_;
		}
		set
		{
			shop_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlFighterInfo> Fighters => fighters_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlNormalBagItemInfo> OpponentBagItems => opponentBagItems_;

	public static DangoBrawlRoundSwitchNotify Create()
	{
		return new DangoBrawlRoundSwitchNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlRoundSwitchNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlRoundSwitchNotify(DangoBrawlRoundSwitchNotify other)
		: this()
	{
		roundNum_ = other.roundNum_;
		opponentId_ = other.opponentId_;
		loseCount_ = other.loseCount_;
		winCount_ = other.winCount_;
		coin_ = other.coin_;
		activeEventIds_ = other.activeEventIds_.Clone();
		event_ = ((other.event_ != null) ? other.event_.Clone() : null);
		shop_ = ((other.shop_ != null) ? other.shop_.Clone() : null);
		fighters_ = other.fighters_.Clone();
		opponentBagItems_ = other.opponentBagItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlRoundSwitchNotify Clone()
	{
		return new DangoBrawlRoundSwitchNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlRoundSwitchNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlRoundSwitchNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoundNum != other.RoundNum)
		{
			return false;
		}
		if (OpponentId != other.OpponentId)
		{
			return false;
		}
		if (LoseCount != other.LoseCount)
		{
			return false;
		}
		if (WinCount != other.WinCount)
		{
			return false;
		}
		if (Coin != other.Coin)
		{
			return false;
		}
		if (!activeEventIds_.Equals(other.activeEventIds_))
		{
			return false;
		}
		if (!object.Equals(Event, other.Event))
		{
			return false;
		}
		if (!object.Equals(Shop, other.Shop))
		{
			return false;
		}
		if (!fighters_.Equals(other.fighters_))
		{
			return false;
		}
		if (!opponentBagItems_.Equals(other.opponentBagItems_))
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
		if (RoundNum != 0)
		{
			num ^= RoundNum.GetHashCode();
		}
		if (OpponentId != 0)
		{
			num ^= OpponentId.GetHashCode();
		}
		if (LoseCount != 0)
		{
			num ^= LoseCount.GetHashCode();
		}
		if (WinCount != 0)
		{
			num ^= WinCount.GetHashCode();
		}
		if (Coin != 0)
		{
			num ^= Coin.GetHashCode();
		}
		num ^= ((object)activeEventIds_).GetHashCode();
		if (event_ != null)
		{
			num ^= Event.GetHashCode();
		}
		if (shop_ != null)
		{
			num ^= Shop.GetHashCode();
		}
		num ^= ((object)fighters_).GetHashCode();
		num ^= ((object)opponentBagItems_).GetHashCode();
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
		if (WinCount != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WinCount);
		}
		opponentBagItems_.WriteTo(ref output, _repeated_opponentBagItems_codec);
		if (event_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Event);
		}
		if (LoseCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(LoseCount);
		}
		activeEventIds_.WriteTo(ref output, _repeated_activeEventIds_codec);
		fighters_.WriteTo(ref output, _repeated_fighters_codec);
		if (OpponentId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(OpponentId);
		}
		if (shop_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)Shop);
		}
		if (RoundNum != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(RoundNum);
		}
		if (Coin != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(Coin);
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
		if (RoundNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundNum);
		}
		if (OpponentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpponentId);
		}
		if (LoseCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoseCount);
		}
		if (WinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinCount);
		}
		if (Coin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Coin);
		}
		num += activeEventIds_.CalculateSize(_repeated_activeEventIds_codec);
		if (event_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Event);
		}
		if (shop_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Shop);
		}
		num += fighters_.CalculateSize(_repeated_fighters_codec);
		num += opponentBagItems_.CalculateSize(_repeated_opponentBagItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlRoundSwitchNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RoundNum != 0)
		{
			RoundNum = other.RoundNum;
		}
		if (other.OpponentId != 0)
		{
			OpponentId = other.OpponentId;
		}
		if (other.LoseCount != 0)
		{
			LoseCount = other.LoseCount;
		}
		if (other.WinCount != 0)
		{
			WinCount = other.WinCount;
		}
		if (other.Coin != 0)
		{
			Coin = other.Coin;
		}
		activeEventIds_.Add((IEnumerable<int>)other.activeEventIds_);
		if (other.event_ != null)
		{
			if (event_ == null)
			{
				Event = new DangoBrawlEventInfo();
			}
			Event.MergeFrom(other.Event);
		}
		if (other.shop_ != null)
		{
			if (shop_ == null)
			{
				Shop = new DangoBrawlShopInfo();
			}
			Shop.MergeFrom(other.Shop);
		}
		fighters_.Add((IEnumerable<DangoBrawlFighterInfo>)other.fighters_);
		opponentBagItems_.Add((IEnumerable<DangoBrawlNormalBagItemInfo>)other.opponentBagItems_);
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
				WinCount = input.ReadInt32();
				break;
			case 26u:
				opponentBagItems_.AddEntriesFrom(ref input, _repeated_opponentBagItems_codec);
				break;
			case 34u:
				if (event_ == null)
				{
					Event = new DangoBrawlEventInfo();
				}
				input.ReadMessage((IMessage)(object)Event);
				break;
			case 56u:
				LoseCount = input.ReadInt32();
				break;
			case 64u:
			case 66u:
				activeEventIds_.AddEntriesFrom(ref input, _repeated_activeEventIds_codec);
				break;
			case 82u:
				fighters_.AddEntriesFrom(ref input, _repeated_fighters_codec);
				break;
			case 88u:
				OpponentId = input.ReadInt32();
				break;
			case 106u:
				if (shop_ == null)
				{
					Shop = new DangoBrawlShopInfo();
				}
				input.ReadMessage((IMessage)(object)Shop);
				break;
			case 112u:
				RoundNum = input.ReadInt32();
				break;
			case 120u:
				Coin = input.ReadInt32();
				break;
			}
		}
	}
}
