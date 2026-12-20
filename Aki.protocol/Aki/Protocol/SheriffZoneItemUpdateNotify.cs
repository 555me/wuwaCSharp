using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SheriffZoneItemUpdateNotify)]
public sealed class SheriffZoneItemUpdateNotify : IMessage<SheriffZoneItemUpdateNotify>, IMessage, IEquatable<SheriffZoneItemUpdateNotify>, IDeepCloneable<SheriffZoneItemUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ZoneIdFieldNumber = 15;

	private int zoneId_;

	public const int ItemCountFieldNumber = 13;

	private long itemCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ZoneId
	{
		get
		{
			return zoneId_;
		}
		set
		{
			zoneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ItemCount
	{
		get
		{
			return itemCount_;
		}
		set
		{
			itemCount_ = value;
		}
	}

	public static SheriffZoneItemUpdateNotify Create()
	{
		return new SheriffZoneItemUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffZoneItemUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffZoneItemUpdateNotify(SheriffZoneItemUpdateNotify other)
		: this()
	{
		zoneId_ = other.zoneId_;
		itemCount_ = other.itemCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SheriffZoneItemUpdateNotify Clone()
	{
		return new SheriffZoneItemUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SheriffZoneItemUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SheriffZoneItemUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ZoneId != other.ZoneId)
		{
			return false;
		}
		if (ItemCount != other.ItemCount)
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
		if (ZoneId != 0)
		{
			num ^= ZoneId.GetHashCode();
		}
		if (ItemCount != 0L)
		{
			num ^= ItemCount.GetHashCode();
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
		if (ItemCount != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(ItemCount);
		}
		if (ZoneId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ZoneId);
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
		if (ZoneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ZoneId);
		}
		if (ItemCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ItemCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SheriffZoneItemUpdateNotify other)
	{
		if (other != null)
		{
			if (other.ZoneId != 0)
			{
				ZoneId = other.ZoneId;
			}
			if (other.ItemCount != 0L)
			{
				ItemCount = other.ItemCount;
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
			case 104u:
				ItemCount = input.ReadInt64();
				break;
			case 120u:
				ZoneId = input.ReadInt32();
				break;
			}
		}
	}
}
