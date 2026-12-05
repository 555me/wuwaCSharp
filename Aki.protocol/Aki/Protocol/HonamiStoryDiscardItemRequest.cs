using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryDiscardItemRequest)]
public sealed class HonamiStoryDiscardItemRequest : IMessage<HonamiStoryDiscardItemRequest>, IMessage, IEquatable<HonamiStoryDiscardItemRequest>, IDeepCloneable<HonamiStoryDiscardItemRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryBagUpdateContextFieldNumber = 14;

	private HonamiStoryBagUpdateContext honamiStoryBagUpdateContext_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryBagUpdateContext HonamiStoryBagUpdateContext
	{
		get
		{
			return honamiStoryBagUpdateContext_;
		}
		set
		{
			honamiStoryBagUpdateContext_ = value;
		}
	}

	public static HonamiStoryDiscardItemRequest Create()
	{
		return new HonamiStoryDiscardItemRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryDiscardItemRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryDiscardItemRequest(HonamiStoryDiscardItemRequest other)
		: this()
	{
		honamiStoryBagUpdateContext_ = ((other.honamiStoryBagUpdateContext_ != null) ? other.honamiStoryBagUpdateContext_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryDiscardItemRequest Clone()
	{
		return new HonamiStoryDiscardItemRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryDiscardItemRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryDiscardItemRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(HonamiStoryBagUpdateContext, other.HonamiStoryBagUpdateContext))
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
		if (honamiStoryBagUpdateContext_ != null)
		{
			num ^= HonamiStoryBagUpdateContext.GetHashCode();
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
		if (honamiStoryBagUpdateContext_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)HonamiStoryBagUpdateContext);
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
		if (honamiStoryBagUpdateContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryBagUpdateContext);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryDiscardItemRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.honamiStoryBagUpdateContext_ != null)
		{
			if (honamiStoryBagUpdateContext_ == null)
			{
				HonamiStoryBagUpdateContext = new HonamiStoryBagUpdateContext();
			}
			HonamiStoryBagUpdateContext.MergeFrom(other.HonamiStoryBagUpdateContext);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (honamiStoryBagUpdateContext_ == null)
			{
				HonamiStoryBagUpdateContext = new HonamiStoryBagUpdateContext();
			}
			input.ReadMessage((IMessage)(object)HonamiStoryBagUpdateContext);
		}
	}
}
