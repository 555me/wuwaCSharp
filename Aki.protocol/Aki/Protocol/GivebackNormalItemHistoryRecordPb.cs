using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GivebackNormalItemHistoryRecordPb : IMessage<GivebackNormalItemHistoryRecordPb>, IMessage, IEquatable<GivebackNormalItemHistoryRecordPb>, IDeepCloneable<GivebackNormalItemHistoryRecordPb>, IBufferMessage
{
	private static readonly MessageParser<GivebackNormalItemHistoryRecordPb> _parser = new MessageParser<GivebackNormalItemHistoryRecordPb>((Func<GivebackNormalItemHistoryRecordPb>)(() => new GivebackNormalItemHistoryRecordPb()));

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int HistoryAddFieldNumber = 2;

	private long historyAdd_;

	public const int HistoryCostFieldNumber = 3;

	private long historyCost_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GivebackNormalItemHistoryRecordPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HistoryAdd
	{
		get
		{
			return historyAdd_;
		}
		set
		{
			historyAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HistoryCost
	{
		get
		{
			return historyCost_;
		}
		set
		{
			historyCost_ = value;
		}
	}

	public static GivebackNormalItemHistoryRecordPb Create()
	{
		return new GivebackNormalItemHistoryRecordPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackNormalItemHistoryRecordPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackNormalItemHistoryRecordPb(GivebackNormalItemHistoryRecordPb other)
		: this()
	{
		itemId_ = other.itemId_;
		historyAdd_ = other.historyAdd_;
		historyCost_ = other.historyCost_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GivebackNormalItemHistoryRecordPb Clone()
	{
		return new GivebackNormalItemHistoryRecordPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GivebackNormalItemHistoryRecordPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GivebackNormalItemHistoryRecordPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (HistoryAdd != other.HistoryAdd)
		{
			return false;
		}
		if (HistoryCost != other.HistoryCost)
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
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (HistoryAdd != 0L)
		{
			num ^= HistoryAdd.GetHashCode();
		}
		if (HistoryCost != 0L)
		{
			num ^= HistoryCost.GetHashCode();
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
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ItemId);
		}
		if (HistoryAdd != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(HistoryAdd);
		}
		if (HistoryCost != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(HistoryCost);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (HistoryAdd != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HistoryAdd);
		}
		if (HistoryCost != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HistoryCost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GivebackNormalItemHistoryRecordPb other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.HistoryAdd != 0L)
			{
				HistoryAdd = other.HistoryAdd;
			}
			if (other.HistoryCost != 0L)
			{
				HistoryCost = other.HistoryCost;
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
				ItemId = input.ReadInt32();
				break;
			case 16u:
				HistoryAdd = input.ReadInt64();
				break;
			case 24u:
				HistoryCost = input.ReadInt64();
				break;
			}
		}
	}
}
