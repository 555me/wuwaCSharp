using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryLimitShopConsumeNumNotify)]
public sealed class HonamiStoryLimitShopConsumeNumNotify : IMessage<HonamiStoryLimitShopConsumeNumNotify>, IMessage, IEquatable<HonamiStoryLimitShopConsumeNumNotify>, IDeepCloneable<HonamiStoryLimitShopConsumeNumNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LimitItemConsumeNumFieldNumber = 15;

	private int limitItemConsumeNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LimitItemConsumeNum
	{
		get
		{
			return limitItemConsumeNum_;
		}
		set
		{
			limitItemConsumeNum_ = value;
		}
	}

	public static HonamiStoryLimitShopConsumeNumNotify Create()
	{
		return new HonamiStoryLimitShopConsumeNumNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLimitShopConsumeNumNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLimitShopConsumeNumNotify(HonamiStoryLimitShopConsumeNumNotify other)
		: this()
	{
		limitItemConsumeNum_ = other.limitItemConsumeNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryLimitShopConsumeNumNotify Clone()
	{
		return new HonamiStoryLimitShopConsumeNumNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryLimitShopConsumeNumNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryLimitShopConsumeNumNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LimitItemConsumeNum != other.LimitItemConsumeNum)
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
		if (LimitItemConsumeNum != 0)
		{
			num ^= LimitItemConsumeNum.GetHashCode();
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
		if (LimitItemConsumeNum != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(LimitItemConsumeNum);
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
		if (LimitItemConsumeNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitItemConsumeNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryLimitShopConsumeNumNotify other)
	{
		if (other != null)
		{
			if (other.LimitItemConsumeNum != 0)
			{
				LimitItemConsumeNum = other.LimitItemConsumeNum;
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
			if (num != 120)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				LimitItemConsumeNum = input.ReadInt32();
			}
		}
	}
}
