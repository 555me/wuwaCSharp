using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryBagUpdateInfo : IMessage<HonamiStoryBagUpdateInfo>, IMessage, IEquatable<HonamiStoryBagUpdateInfo>, IDeepCloneable<HonamiStoryBagUpdateInfo>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryBagUpdateInfo> _parser = new MessageParser<HonamiStoryBagUpdateInfo>((Func<HonamiStoryBagUpdateInfo>)(() => new HonamiStoryBagUpdateInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ItemIncrIdFieldNumber = 1;

	private int itemIncrId_;

	public const int TypeFieldNumber = 2;

	private int type_;

	public const int HonamiStoryPosInfoFieldNumber = 3;

	private HonamiStoryPosInfo honamiStoryPosInfo_;

	public const int OriHonamiStoryPosInfoFieldNumber = 4;

	private HonamiStoryPosInfo oriHonamiStoryPosInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryBagUpdateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemIncrId
	{
		get
		{
			return itemIncrId_;
		}
		set
		{
			itemIncrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPosInfo HonamiStoryPosInfo
	{
		get
		{
			return honamiStoryPosInfo_;
		}
		set
		{
			honamiStoryPosInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPosInfo OriHonamiStoryPosInfo
	{
		get
		{
			return oriHonamiStoryPosInfo_;
		}
		set
		{
			oriHonamiStoryPosInfo_ = value;
		}
	}

	public static HonamiStoryBagUpdateInfo Create()
	{
		return new HonamiStoryBagUpdateInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagUpdateInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagUpdateInfo(HonamiStoryBagUpdateInfo other)
		: this()
	{
		itemIncrId_ = other.itemIncrId_;
		type_ = other.type_;
		honamiStoryPosInfo_ = ((other.honamiStoryPosInfo_ != null) ? other.honamiStoryPosInfo_.Clone() : null);
		oriHonamiStoryPosInfo_ = ((other.oriHonamiStoryPosInfo_ != null) ? other.oriHonamiStoryPosInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagUpdateInfo Clone()
	{
		return new HonamiStoryBagUpdateInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryBagUpdateInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryBagUpdateInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemIncrId != other.ItemIncrId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!object.Equals(HonamiStoryPosInfo, other.HonamiStoryPosInfo))
		{
			return false;
		}
		if (!object.Equals(OriHonamiStoryPosInfo, other.OriHonamiStoryPosInfo))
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
		if (ItemIncrId != 0)
		{
			num ^= ItemIncrId.GetHashCode();
		}
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (honamiStoryPosInfo_ != null)
		{
			num ^= HonamiStoryPosInfo.GetHashCode();
		}
		if (oriHonamiStoryPosInfo_ != null)
		{
			num ^= OriHonamiStoryPosInfo.GetHashCode();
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
		if (ItemIncrId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ItemIncrId);
		}
		if (Type != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Type);
		}
		if (honamiStoryPosInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)HonamiStoryPosInfo);
		}
		if (oriHonamiStoryPosInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)OriHonamiStoryPosInfo);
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
		if (ItemIncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemIncrId);
		}
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (honamiStoryPosInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryPosInfo);
		}
		if (oriHonamiStoryPosInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OriHonamiStoryPosInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryBagUpdateInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ItemIncrId != 0)
		{
			ItemIncrId = other.ItemIncrId;
		}
		if (other.Type != 0)
		{
			Type = other.Type;
		}
		if (other.honamiStoryPosInfo_ != null)
		{
			if (honamiStoryPosInfo_ == null)
			{
				HonamiStoryPosInfo = new HonamiStoryPosInfo();
			}
			HonamiStoryPosInfo.MergeFrom(other.HonamiStoryPosInfo);
		}
		if (other.oriHonamiStoryPosInfo_ != null)
		{
			if (oriHonamiStoryPosInfo_ == null)
			{
				OriHonamiStoryPosInfo = new HonamiStoryPosInfo();
			}
			OriHonamiStoryPosInfo.MergeFrom(other.OriHonamiStoryPosInfo);
		}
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
				ItemIncrId = input.ReadInt32();
				break;
			case 16u:
				Type = input.ReadInt32();
				break;
			case 26u:
				if (honamiStoryPosInfo_ == null)
				{
					HonamiStoryPosInfo = new HonamiStoryPosInfo();
				}
				input.ReadMessage((IMessage)(object)HonamiStoryPosInfo);
				break;
			case 34u:
				if (oriHonamiStoryPosInfo_ == null)
				{
					OriHonamiStoryPosInfo = new HonamiStoryPosInfo();
				}
				input.ReadMessage((IMessage)(object)OriHonamiStoryPosInfo);
				break;
			}
		}
	}
}
