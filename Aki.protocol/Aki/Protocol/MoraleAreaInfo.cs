using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MoraleAreaInfo : IMessage<MoraleAreaInfo>, IMessage, IEquatable<MoraleAreaInfo>, IDeepCloneable<MoraleAreaInfo>, IBufferMessage
{
	private static readonly MessageParser<MoraleAreaInfo> _parser = new MessageParser<MoraleAreaInfo>((Func<MoraleAreaInfo>)(() => new MoraleAreaInfo()));

	private UnknownFieldSet _unknownFields;

	public const int MoraleAreaFieldNumber = 1;

	private int moraleArea_;

	public const int ExploreBoxGetCountFieldNumber = 2;

	private int exploreBoxGetCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MoraleAreaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoraleArea
	{
		get
		{
			return moraleArea_;
		}
		set
		{
			moraleArea_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExploreBoxGetCount
	{
		get
		{
			return exploreBoxGetCount_;
		}
		set
		{
			exploreBoxGetCount_ = value;
		}
	}

	public static MoraleAreaInfo Create()
	{
		return new MoraleAreaInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleAreaInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleAreaInfo(MoraleAreaInfo other)
		: this()
	{
		moraleArea_ = other.moraleArea_;
		exploreBoxGetCount_ = other.exploreBoxGetCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoraleAreaInfo Clone()
	{
		return new MoraleAreaInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoraleAreaInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoraleAreaInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MoraleArea != other.MoraleArea)
		{
			return false;
		}
		if (ExploreBoxGetCount != other.ExploreBoxGetCount)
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
		if (MoraleArea != 0)
		{
			num ^= MoraleArea.GetHashCode();
		}
		if (ExploreBoxGetCount != 0)
		{
			num ^= ExploreBoxGetCount.GetHashCode();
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
		if (MoraleArea != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MoraleArea);
		}
		if (ExploreBoxGetCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ExploreBoxGetCount);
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
		if (MoraleArea != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoraleArea);
		}
		if (ExploreBoxGetCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExploreBoxGetCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoraleAreaInfo other)
	{
		if (other != null)
		{
			if (other.MoraleArea != 0)
			{
				MoraleArea = other.MoraleArea;
			}
			if (other.ExploreBoxGetCount != 0)
			{
				ExploreBoxGetCount = other.ExploreBoxGetCount;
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
			case 8u:
				MoraleArea = input.ReadInt32();
				break;
			case 16u:
				ExploreBoxGetCount = input.ReadInt32();
				break;
			}
		}
	}
}
