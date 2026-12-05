using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryMascotRewardRequest)]
public sealed class HonamiStoryMascotRewardRequest : IMessage<HonamiStoryMascotRewardRequest>, IMessage, IEquatable<HonamiStoryMascotRewardRequest>, IDeepCloneable<HonamiStoryMascotRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HonamiStoryMascotIdFieldNumber = 14;

	private int honamiStoryMascotId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HonamiStoryMascotId
	{
		get
		{
			return honamiStoryMascotId_;
		}
		set
		{
			honamiStoryMascotId_ = value;
		}
	}

	public static HonamiStoryMascotRewardRequest Create()
	{
		return new HonamiStoryMascotRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryMascotRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryMascotRewardRequest(HonamiStoryMascotRewardRequest other)
		: this()
	{
		honamiStoryMascotId_ = other.honamiStoryMascotId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryMascotRewardRequest Clone()
	{
		return new HonamiStoryMascotRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryMascotRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryMascotRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HonamiStoryMascotId != other.HonamiStoryMascotId)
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
		if (HonamiStoryMascotId != 0)
		{
			num ^= HonamiStoryMascotId.GetHashCode();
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
		if (HonamiStoryMascotId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(HonamiStoryMascotId);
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
		if (HonamiStoryMascotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HonamiStoryMascotId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryMascotRewardRequest other)
	{
		if (other != null)
		{
			if (other.HonamiStoryMascotId != 0)
			{
				HonamiStoryMascotId = other.HonamiStoryMascotId;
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
			if (num != 112)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				HonamiStoryMascotId = input.ReadInt32();
			}
		}
	}
}
