using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryDropItemComponentPb : IMessage<HonamiStoryDropItemComponentPb>, IMessage, IEquatable<HonamiStoryDropItemComponentPb>, IDeepCloneable<HonamiStoryDropItemComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryItemInfoFieldNumber = 1;

	private HonamiStoryItemInfo honamiStoryItemInfo_;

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

	public static HonamiStoryDropItemComponentPb Create()
	{
		return new HonamiStoryDropItemComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryDropItemComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryDropItemComponentPb(HonamiStoryDropItemComponentPb other)
		: this()
	{
		honamiStoryItemInfo_ = ((other.honamiStoryItemInfo_ != null) ? other.honamiStoryItemInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryDropItemComponentPb Clone()
	{
		return new HonamiStoryDropItemComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryDropItemComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryDropItemComponentPb other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryDropItemComponentPb other)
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (honamiStoryItemInfo_ == null)
			{
				HonamiStoryItemInfo = new HonamiStoryItemInfo();
			}
			input.ReadMessage((IMessage)(object)HonamiStoryItemInfo);
		}
	}
}
