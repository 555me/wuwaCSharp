using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryPickUpItemRequest)]
public sealed class HonamiStoryPickUpItemRequest : IMessage<HonamiStoryPickUpItemRequest>, IMessage, IEquatable<HonamiStoryPickUpItemRequest>, IDeepCloneable<HonamiStoryPickUpItemRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryBagUpdateInfoFieldNumber = 8;

	private HonamiStoryBagUpdateInfo honamiStoryBagUpdateInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagUpdateInfo HonamiStoryBagUpdateInfo
	{
		get
		{
			return honamiStoryBagUpdateInfo_;
		}
		set
		{
			honamiStoryBagUpdateInfo_ = value;
		}
	}

	public static HonamiStoryPickUpItemRequest Create()
	{
		return new HonamiStoryPickUpItemRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPickUpItemRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPickUpItemRequest(HonamiStoryPickUpItemRequest other)
		: this()
	{
		honamiStoryBagUpdateInfo_ = ((other.honamiStoryBagUpdateInfo_ != null) ? other.honamiStoryBagUpdateInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPickUpItemRequest Clone()
	{
		return new HonamiStoryPickUpItemRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryPickUpItemRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryPickUpItemRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(HonamiStoryBagUpdateInfo, other.HonamiStoryBagUpdateInfo))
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
		if (honamiStoryBagUpdateInfo_ != null)
		{
			num ^= HonamiStoryBagUpdateInfo.GetHashCode();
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
		if (honamiStoryBagUpdateInfo_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)HonamiStoryBagUpdateInfo);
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
		if (honamiStoryBagUpdateInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryBagUpdateInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryPickUpItemRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.honamiStoryBagUpdateInfo_ != null)
		{
			if (honamiStoryBagUpdateInfo_ == null)
			{
				HonamiStoryBagUpdateInfo = new HonamiStoryBagUpdateInfo();
			}
			HonamiStoryBagUpdateInfo.MergeFrom(other.HonamiStoryBagUpdateInfo);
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
			if (num != 66)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (honamiStoryBagUpdateInfo_ == null)
			{
				HonamiStoryBagUpdateInfo = new HonamiStoryBagUpdateInfo();
			}
			input.ReadMessage((IMessage)(object)HonamiStoryBagUpdateInfo);
		}
	}
}
