using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoBrawlSettleNotify)]
public sealed class DangoBrawlSettleNotify : IMessage<DangoBrawlSettleNotify>, IMessage, IEquatable<DangoBrawlSettleNotify>, IDeepCloneable<DangoBrawlSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsWinFieldNumber = 14;

	private bool isWin_;

	public const int WinCountFieldNumber = 8;

	private int winCount_;

	public const int LoseCountFieldNumber = 5;

	private int loseCount_;

	public const int FirstPassFieldNumber = 9;

	private bool firstPass_;

	public const int RewardedItemsFieldNumber = 7;

	private static readonly Codec<int, int> _map_rewardedItems_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 58u);

	private readonly MapField<int, int> rewardedItems_ = new MapField<int, int>();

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
	public bool FirstPass
	{
		get
		{
			return firstPass_;
		}
		set
		{
			firstPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> RewardedItems => rewardedItems_;

	public static DangoBrawlSettleNotify Create()
	{
		return new DangoBrawlSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlSettleNotify(DangoBrawlSettleNotify other)
		: this()
	{
		isWin_ = other.isWin_;
		winCount_ = other.winCount_;
		loseCount_ = other.loseCount_;
		firstPass_ = other.firstPass_;
		rewardedItems_ = other.rewardedItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlSettleNotify Clone()
	{
		return new DangoBrawlSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlSettleNotify other)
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
		if (WinCount != other.WinCount)
		{
			return false;
		}
		if (LoseCount != other.LoseCount)
		{
			return false;
		}
		if (FirstPass != other.FirstPass)
		{
			return false;
		}
		if (!RewardedItems.Equals(other.RewardedItems))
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
		if (WinCount != 0)
		{
			num ^= WinCount.GetHashCode();
		}
		if (LoseCount != 0)
		{
			num ^= LoseCount.GetHashCode();
		}
		if (FirstPass)
		{
			num ^= FirstPass.GetHashCode();
		}
		num ^= ((object)RewardedItems).GetHashCode();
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
		if (LoseCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LoseCount);
		}
		rewardedItems_.WriteTo(ref output, _map_rewardedItems_codec);
		if (WinCount != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(WinCount);
		}
		if (FirstPass)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(FirstPass);
		}
		if (IsWin)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsWin);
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
		if (WinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinCount);
		}
		if (LoseCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoseCount);
		}
		if (FirstPass)
		{
			num += 2;
		}
		num += rewardedItems_.CalculateSize(_map_rewardedItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlSettleNotify other)
	{
		if (other != null)
		{
			if (other.IsWin)
			{
				IsWin = other.IsWin;
			}
			if (other.WinCount != 0)
			{
				WinCount = other.WinCount;
			}
			if (other.LoseCount != 0)
			{
				LoseCount = other.LoseCount;
			}
			if (other.FirstPass)
			{
				FirstPass = other.FirstPass;
			}
			rewardedItems_.MergeFrom((IDictionary<int, int>)other.rewardedItems_);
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
			case 40u:
				LoseCount = input.ReadInt32();
				break;
			case 58u:
				rewardedItems_.AddEntriesFrom(ref input, _map_rewardedItems_codec);
				break;
			case 64u:
				WinCount = input.ReadInt32();
				break;
			case 72u:
				FirstPass = input.ReadBool();
				break;
			case 112u:
				IsWin = input.ReadBool();
				break;
			}
		}
	}
}
