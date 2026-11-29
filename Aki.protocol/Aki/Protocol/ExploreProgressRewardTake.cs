using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ExploreProgressRewardTake : IMessage<ExploreProgressRewardTake>, IMessage, IEquatable<ExploreProgressRewardTake>, IDeepCloneable<ExploreProgressRewardTake>, IBufferMessage
{
	private static readonly MessageParser<ExploreProgressRewardTake> _parser = new MessageParser<ExploreProgressRewardTake>((Func<ExploreProgressRewardTake>)(() => new ExploreProgressRewardTake()));

	private UnknownFieldSet _unknownFields;

	public const int AreaIdFieldNumber = 1;

	private int areaId_;

	public const int ExploreProgressFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_exploreProgress_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> exploreProgress_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ExploreProgressRewardTake> Parser => _parser;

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
	public RepeatedField<int> ExploreProgress => exploreProgress_;

	public static ExploreProgressRewardTake Create()
	{
		return new ExploreProgressRewardTake();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreProgressRewardTake()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreProgressRewardTake(ExploreProgressRewardTake other)
		: this()
	{
		areaId_ = other.areaId_;
		exploreProgress_ = other.exploreProgress_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExploreProgressRewardTake Clone()
	{
		return new ExploreProgressRewardTake(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ExploreProgressRewardTake);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ExploreProgressRewardTake other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ExploreProgressRewardTake other)
	{
		if (other != null)
		{
			if (other.AreaId != 0)
			{
				AreaId = other.AreaId;
			}
			exploreProgress_.Add((IEnumerable<int>)other.exploreProgress_);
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
			case 16u:
			case 18u:
				exploreProgress_.AddEntriesFrom(ref input, _repeated_exploreProgress_codec);
				break;
			}
		}
	}
}
