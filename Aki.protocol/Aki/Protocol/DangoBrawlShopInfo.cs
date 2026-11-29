using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlShopInfo : IMessage<DangoBrawlShopInfo>, IMessage, IEquatable<DangoBrawlShopInfo>, IDeepCloneable<DangoBrawlShopInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SlotsFieldNumber = 1;

	private static readonly FieldCodec<DangoBrawlShopSlotInfo> _repeated_slots_codec = FieldCodec.ForMessage<DangoBrawlShopSlotInfo>(10u, DangoBrawlShopSlotInfo.Parser);

	private readonly RepeatedField<DangoBrawlShopSlotInfo> slots_ = new RepeatedField<DangoBrawlShopSlotInfo>();

	public const int NextRefreshCostFieldNumber = 2;

	private int nextRefreshCost_;

	public const int ManualRefreshCountFieldNumber = 3;

	private int manualRefreshCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlShopSlotInfo> Slots => slots_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NextRefreshCost
	{
		get
		{
			return nextRefreshCost_;
		}
		set
		{
			nextRefreshCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ManualRefreshCount
	{
		get
		{
			return manualRefreshCount_;
		}
		set
		{
			manualRefreshCount_ = value;
		}
	}

	public static DangoBrawlShopInfo Create()
	{
		return new DangoBrawlShopInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopInfo(DangoBrawlShopInfo other)
		: this()
	{
		slots_ = other.slots_.Clone();
		nextRefreshCost_ = other.nextRefreshCost_;
		manualRefreshCount_ = other.manualRefreshCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlShopInfo Clone()
	{
		return new DangoBrawlShopInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlShopInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlShopInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!slots_.Equals(other.slots_))
		{
			return false;
		}
		if (NextRefreshCost != other.NextRefreshCost)
		{
			return false;
		}
		if (ManualRefreshCount != other.ManualRefreshCount)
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
		num ^= ((object)slots_).GetHashCode();
		if (NextRefreshCost != 0)
		{
			num ^= NextRefreshCost.GetHashCode();
		}
		if (ManualRefreshCount != 0)
		{
			num ^= ManualRefreshCount.GetHashCode();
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
		slots_.WriteTo(ref output, _repeated_slots_codec);
		if (NextRefreshCost != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(NextRefreshCost);
		}
		if (ManualRefreshCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ManualRefreshCount);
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
		num += slots_.CalculateSize(_repeated_slots_codec);
		if (NextRefreshCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextRefreshCost);
		}
		if (ManualRefreshCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ManualRefreshCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlShopInfo other)
	{
		if (other != null)
		{
			slots_.Add((IEnumerable<DangoBrawlShopSlotInfo>)other.slots_);
			if (other.NextRefreshCost != 0)
			{
				NextRefreshCost = other.NextRefreshCost;
			}
			if (other.ManualRefreshCount != 0)
			{
				ManualRefreshCount = other.ManualRefreshCount;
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
				slots_.AddEntriesFrom(ref input, _repeated_slots_codec);
				break;
			case 16u:
				NextRefreshCost = input.ReadInt32();
				break;
			case 24u:
				ManualRefreshCount = input.ReadInt32();
				break;
			}
		}
	}
}
