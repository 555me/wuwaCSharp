using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AreaExploreInfo : IMessage<AreaExploreInfo>, IMessage, IEquatable<AreaExploreInfo>, IDeepCloneable<AreaExploreInfo>, IBufferMessage
{
	private static readonly MessageParser<AreaExploreInfo> _parser = new MessageParser<AreaExploreInfo>((Func<AreaExploreInfo>)(() => new AreaExploreInfo()));

	private UnknownFieldSet _unknownFields;

	public const int AreaIdFieldNumber = 1;

	private int areaId_;

	public const int ExploreProgressFieldNumber = 2;

	private static readonly FieldCodec<OneExploreItem> _repeated_exploreProgress_codec = FieldCodec.ForMessage<OneExploreItem>(18u, OneExploreItem.Parser);

	private readonly RepeatedField<OneExploreItem> exploreProgress_ = new RepeatedField<OneExploreItem>();

	public const int ExplorePercentFieldNumber = 3;

	private int explorePercent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AreaExploreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AreaId
	{
		get
		{
			return areaId_;
		}
		set
		{
			areaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneExploreItem> ExploreProgress => exploreProgress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExplorePercent
	{
		get
		{
			return explorePercent_;
		}
		set
		{
			explorePercent_ = value;
		}
	}

	public static AreaExploreInfo Create()
	{
		return new AreaExploreInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaExploreInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaExploreInfo(AreaExploreInfo other)
		: this()
	{
		areaId_ = other.areaId_;
		exploreProgress_ = other.exploreProgress_.Clone();
		explorePercent_ = other.explorePercent_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaExploreInfo Clone()
	{
		return new AreaExploreInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AreaExploreInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AreaExploreInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AreaId != other.AreaId)
		{
			return false;
		}
		if (!exploreProgress_.Equals(other.exploreProgress_))
		{
			return false;
		}
		if (ExplorePercent != other.ExplorePercent)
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
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
		}
		num ^= ((object)exploreProgress_).GetHashCode();
		if (ExplorePercent != 0)
		{
			num ^= ExplorePercent.GetHashCode();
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
		if (AreaId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AreaId);
		}
		exploreProgress_.WriteTo(ref output, _repeated_exploreProgress_codec);
		if (ExplorePercent != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ExplorePercent);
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
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		num += exploreProgress_.CalculateSize(_repeated_exploreProgress_codec);
		if (ExplorePercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExplorePercent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AreaExploreInfo other)
	{
		if (other != null)
		{
			if (other.AreaId != 0)
			{
				AreaId = other.AreaId;
			}
			exploreProgress_.Add((IEnumerable<OneExploreItem>)other.exploreProgress_);
			if (other.ExplorePercent != 0)
			{
				ExplorePercent = other.ExplorePercent;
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
				AreaId = input.ReadInt32();
				break;
			case 18u:
				exploreProgress_.AddEntriesFrom(ref input, _repeated_exploreProgress_codec);
				break;
			case 24u:
				ExplorePercent = input.ReadInt32();
				break;
			}
		}
	}
}
