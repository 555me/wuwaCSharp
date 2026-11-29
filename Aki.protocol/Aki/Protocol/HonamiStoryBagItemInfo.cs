using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryBagItemInfo : IMessage<HonamiStoryBagItemInfo>, IMessage, IEquatable<HonamiStoryBagItemInfo>, IDeepCloneable<HonamiStoryBagItemInfo>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryBagItemInfo> _parser = new MessageParser<HonamiStoryBagItemInfo>((Func<HonamiStoryBagItemInfo>)(() => new HonamiStoryBagItemInfo()));

	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryItemInfoFieldNumber = 1;

	private HonamiStoryItemInfo honamiStoryItemInfo_;

	public const int HonamiStoryPosInfoFieldNumber = 2;

	private HonamiStoryPosInfo honamiStoryPosInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryBagItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemInfo HonamiStoryItemInfo
	{
		get
		{
			return honamiStoryItemInfo_;
		}
		set
		{
			honamiStoryItemInfo_ = value;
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

	public static HonamiStoryBagItemInfo Create()
	{
		return new HonamiStoryBagItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagItemInfo(HonamiStoryBagItemInfo other)
		: this()
	{
		honamiStoryItemInfo_ = ((other.honamiStoryItemInfo_ != null) ? other.honamiStoryItemInfo_.Clone() : null);
		honamiStoryPosInfo_ = ((other.honamiStoryPosInfo_ != null) ? other.honamiStoryPosInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagItemInfo Clone()
	{
		return new HonamiStoryBagItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryBagItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryBagItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(HonamiStoryItemInfo, other.HonamiStoryItemInfo))
		{
			return false;
		}
		if (!object.Equals(HonamiStoryPosInfo, other.HonamiStoryPosInfo))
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
		if (honamiStoryItemInfo_ != null)
		{
			num ^= HonamiStoryItemInfo.GetHashCode();
		}
		if (honamiStoryPosInfo_ != null)
		{
			num ^= HonamiStoryPosInfo.GetHashCode();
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
		if (honamiStoryItemInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)HonamiStoryItemInfo);
		}
		if (honamiStoryPosInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)HonamiStoryPosInfo);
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
		if (honamiStoryItemInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryItemInfo);
		}
		if (honamiStoryPosInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryPosInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryBagItemInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.honamiStoryItemInfo_ != null)
		{
			if (honamiStoryItemInfo_ == null)
			{
				HonamiStoryItemInfo = new HonamiStoryItemInfo();
			}
			HonamiStoryItemInfo.MergeFrom(other.HonamiStoryItemInfo);
		}
		if (other.honamiStoryPosInfo_ != null)
		{
			if (honamiStoryPosInfo_ == null)
			{
				HonamiStoryPosInfo = new HonamiStoryPosInfo();
			}
			HonamiStoryPosInfo.MergeFrom(other.HonamiStoryPosInfo);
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
			case 10u:
				if (honamiStoryItemInfo_ == null)
				{
					HonamiStoryItemInfo = new HonamiStoryItemInfo();
				}
				input.ReadMessage((IMessage)(object)HonamiStoryItemInfo);
				break;
			case 18u:
				if (honamiStoryPosInfo_ == null)
				{
					HonamiStoryPosInfo = new HonamiStoryPosInfo();
				}
				input.ReadMessage((IMessage)(object)HonamiStoryPosInfo);
				break;
			}
		}
	}
}
