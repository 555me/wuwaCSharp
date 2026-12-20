using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStorySellItemRequest)]
public sealed class HonamiStorySellItemRequest : IMessage<HonamiStorySellItemRequest>, IMessage, IEquatable<HonamiStorySellItemRequest>, IDeepCloneable<HonamiStorySellItemRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 14;

	private int activityId_;

	public const int HonamiStoryItemUidInfosFieldNumber = 13;

	private static readonly Codec<int, HonamiStoryItemUidInfo> _map_honamiStoryItemUidInfos_codec = new Codec<int, HonamiStoryItemUidInfo>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<HonamiStoryItemUidInfo>(18u, HonamiStoryItemUidInfo.Parser), 106u);

	private readonly MapField<int, HonamiStoryItemUidInfo> honamiStoryItemUidInfos_ = new MapField<int, HonamiStoryItemUidInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, HonamiStoryItemUidInfo> HonamiStoryItemUidInfos => honamiStoryItemUidInfos_;

	public static HonamiStorySellItemRequest Create()
	{
		return new HonamiStorySellItemRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStorySellItemRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStorySellItemRequest(HonamiStorySellItemRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		honamiStoryItemUidInfos_ = other.honamiStoryItemUidInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStorySellItemRequest Clone()
	{
		return new HonamiStorySellItemRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStorySellItemRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStorySellItemRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!HonamiStoryItemUidInfos.Equals(other.HonamiStoryItemUidInfos))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ((object)HonamiStoryItemUidInfos).GetHashCode();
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
		honamiStoryItemUidInfos_.WriteTo(ref output, _map_honamiStoryItemUidInfos_codec);
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += honamiStoryItemUidInfos_.CalculateSize(_map_honamiStoryItemUidInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStorySellItemRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			honamiStoryItemUidInfos_.MergeFrom((IDictionary<int, HonamiStoryItemUidInfo>)other.honamiStoryItemUidInfos_);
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
			case 106u:
				honamiStoryItemUidInfos_.AddEntriesFrom(ref input, _map_honamiStoryItemUidInfos_codec);
				break;
			case 112u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
