using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchShop : IMessage<FloroRanchShop>, IMessage, IEquatable<FloroRanchShop>, IDeepCloneable<FloroRanchShop>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemsFieldNumber = 1;

	private static readonly FieldCodec<FloroRanchShopItem> _repeated_items_codec = FieldCodec.ForMessage<FloroRanchShopItem>(10u, FloroRanchShopItem.Parser);

	private readonly RepeatedField<FloroRanchShopItem> items_ = new RepeatedField<FloroRanchShopItem>();

	public const int AllowedRefreshFieldNumber = 2;

	private bool allowedRefresh_;

	public const int CostFieldNumber = 3;

	private static readonly FieldCodec<FloroRanchRefreshCost> _repeated_cost_codec = FieldCodec.ForMessage<FloroRanchRefreshCost>(26u, FloroRanchRefreshCost.Parser);

	private readonly RepeatedField<FloroRanchRefreshCost> cost_ = new RepeatedField<FloroRanchRefreshCost>();

	public const int IncIdFieldNumber = 4;

	private int incId_;

	public const int FreeTimesFieldNumber = 5;

	private int freeTimes_;

	public const int JustCardFieldNumber = 6;

	private bool justCard_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchShopItem> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllowedRefresh
	{
		get
		{
			return allowedRefresh_;
		}
		set
		{
			allowedRefresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchRefreshCost> Cost => cost_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FreeTimes
	{
		get
		{
			return freeTimes_;
		}
		set
		{
			freeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JustCard
	{
		get
		{
			return justCard_;
		}
		set
		{
			justCard_ = value;
		}
	}

	public static FloroRanchShop Create()
	{
		return new FloroRanchShop();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchShop()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchShop(FloroRanchShop other)
		: this()
	{
		items_ = other.items_.Clone();
		allowedRefresh_ = other.allowedRefresh_;
		cost_ = other.cost_.Clone();
		incId_ = other.incId_;
		freeTimes_ = other.freeTimes_;
		justCard_ = other.justCard_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchShop Clone()
	{
		return new FloroRanchShop(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchShop);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchShop other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (AllowedRefresh != other.AllowedRefresh)
		{
			return false;
		}
		if (!cost_.Equals(other.cost_))
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (FreeTimes != other.FreeTimes)
		{
			return false;
		}
		if (JustCard != other.JustCard)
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
		num ^= ((object)items_).GetHashCode();
		if (AllowedRefresh)
		{
			num ^= AllowedRefresh.GetHashCode();
		}
		num ^= ((object)cost_).GetHashCode();
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (FreeTimes != 0)
		{
			num ^= FreeTimes.GetHashCode();
		}
		if (JustCard)
		{
			num ^= JustCard.GetHashCode();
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
		items_.WriteTo(ref output, _repeated_items_codec);
		if (AllowedRefresh)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(AllowedRefresh);
		}
		cost_.WriteTo(ref output, _repeated_cost_codec);
		if (IncId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(IncId);
		}
		if (FreeTimes != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(FreeTimes);
		}
		if (JustCard)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(JustCard);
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
		num += items_.CalculateSize(_repeated_items_codec);
		if (AllowedRefresh)
		{
			num += 2;
		}
		num += cost_.CalculateSize(_repeated_cost_codec);
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (FreeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FreeTimes);
		}
		if (JustCard)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchShop other)
	{
		if (other != null)
		{
			items_.Add((IEnumerable<FloroRanchShopItem>)other.items_);
			if (other.AllowedRefresh)
			{
				AllowedRefresh = other.AllowedRefresh;
			}
			cost_.Add((IEnumerable<FloroRanchRefreshCost>)other.cost_);
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.FreeTimes != 0)
			{
				FreeTimes = other.FreeTimes;
			}
			if (other.JustCard)
			{
				JustCard = other.JustCard;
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
			case 10u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 16u:
				AllowedRefresh = input.ReadBool();
				break;
			case 26u:
				cost_.AddEntriesFrom(ref input, _repeated_cost_codec);
				break;
			case 32u:
				IncId = input.ReadInt32();
				break;
			case 40u:
				FreeTimes = input.ReadInt32();
				break;
			case 48u:
				JustCard = input.ReadBool();
				break;
			}
		}
	}
}
