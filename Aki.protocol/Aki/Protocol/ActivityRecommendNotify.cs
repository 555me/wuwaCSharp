using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ActivityRecommendNotify)]
public sealed class ActivityRecommendNotify : IMessage<ActivityRecommendNotify>, IMessage, IEquatable<ActivityRecommendNotify>, IDeepCloneable<ActivityRecommendNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecommendsFieldNumber = 11;

	private static readonly FieldCodec<ActivityRecommendOnePb> _repeated_recommends_codec = FieldCodec.ForMessage<ActivityRecommendOnePb>(90u, ActivityRecommendOnePb.Parser);

	private readonly RepeatedField<ActivityRecommendOnePb> recommends_ = new RepeatedField<ActivityRecommendOnePb>();

	public const int RedDotStartTimeLatestFieldNumber = 15;

	private long redDotStartTimeLatest_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityRecommendOnePb> Recommends => recommends_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RedDotStartTimeLatest
	{
		get
		{
			return redDotStartTimeLatest_;
		}
		set
		{
			redDotStartTimeLatest_ = value;
		}
	}

	public static ActivityRecommendNotify Create()
	{
		return new ActivityRecommendNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityRecommendNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityRecommendNotify(ActivityRecommendNotify other)
		: this()
	{
		recommends_ = other.recommends_.Clone();
		redDotStartTimeLatest_ = other.redDotStartTimeLatest_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityRecommendNotify Clone()
	{
		return new ActivityRecommendNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityRecommendNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActivityRecommendNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!recommends_.Equals(other.recommends_))
		{
			return false;
		}
		if (RedDotStartTimeLatest != other.RedDotStartTimeLatest)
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
		num ^= ((object)recommends_).GetHashCode();
		if (RedDotStartTimeLatest != 0L)
		{
			num ^= RedDotStartTimeLatest.GetHashCode();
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
		recommends_.WriteTo(ref output, _repeated_recommends_codec);
		if (RedDotStartTimeLatest != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(RedDotStartTimeLatest);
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
		num += recommends_.CalculateSize(_repeated_recommends_codec);
		if (RedDotStartTimeLatest != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RedDotStartTimeLatest);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActivityRecommendNotify other)
	{
		if (other != null)
		{
			recommends_.Add((IEnumerable<ActivityRecommendOnePb>)other.recommends_);
			if (other.RedDotStartTimeLatest != 0L)
			{
				RedDotStartTimeLatest = other.RedDotStartTimeLatest;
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
			case 90u:
				recommends_.AddEntriesFrom(ref input, _repeated_recommends_codec);
				break;
			case 120u:
				RedDotStartTimeLatest = input.ReadInt64();
				break;
			}
		}
	}
}
