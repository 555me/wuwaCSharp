using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ThroughTrainSummaryActivityData : IMessage<ThroughTrainSummaryActivityData>, IMessage, IEquatable<ThroughTrainSummaryActivityData>, IDeepCloneable<ThroughTrainSummaryActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_activityIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> activityIds_ = new RepeatedField<int>();

	public const int CompletedActivityIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_completedActivityIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> completedActivityIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ActivityIds => activityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CompletedActivityIds => completedActivityIds_;

	public static ThroughTrainSummaryActivityData Create()
	{
		return new ThroughTrainSummaryActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThroughTrainSummaryActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThroughTrainSummaryActivityData(ThroughTrainSummaryActivityData other)
		: this()
	{
		activityIds_ = other.activityIds_.Clone();
		completedActivityIds_ = other.completedActivityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ThroughTrainSummaryActivityData Clone()
	{
		return new ThroughTrainSummaryActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ThroughTrainSummaryActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ThroughTrainSummaryActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activityIds_.Equals(other.activityIds_))
		{
			return false;
		}
		if (!completedActivityIds_.Equals(other.completedActivityIds_))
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
		num ^= ((object)activityIds_).GetHashCode();
		num ^= ((object)completedActivityIds_).GetHashCode();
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
		activityIds_.WriteTo(ref output, _repeated_activityIds_codec);
		completedActivityIds_.WriteTo(ref output, _repeated_completedActivityIds_codec);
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
		num += activityIds_.CalculateSize(_repeated_activityIds_codec);
		num += completedActivityIds_.CalculateSize(_repeated_completedActivityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ThroughTrainSummaryActivityData other)
	{
		if (other != null)
		{
			activityIds_.Add((IEnumerable<int>)other.activityIds_);
			completedActivityIds_.Add((IEnumerable<int>)other.completedActivityIds_);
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
			case 10u:
				activityIds_.AddEntriesFrom(ref input, _repeated_activityIds_codec);
				break;
			case 16u:
			case 18u:
				completedActivityIds_.AddEntriesFrom(ref input, _repeated_completedActivityIds_codec);
				break;
			}
		}
	}
}
