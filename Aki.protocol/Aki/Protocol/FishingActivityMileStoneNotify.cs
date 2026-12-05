using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingActivityMileStoneNotify)]
public sealed class FishingActivityMileStoneNotify : IMessage<FishingActivityMileStoneNotify>, IMessage, IEquatable<FishingActivityMileStoneNotify>, IDeepCloneable<FishingActivityMileStoneNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MilestoneRewardedFieldNumber = 15;

	private static readonly Codec<int, SignState> _map_milestoneRewarded_codec = new Codec<int, SignState>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<SignState>(16u, (Func<SignState, int>)((SignState x) => (int)x), (Func<int, SignState>)((int x) => (SignState)x), SignState.Lock), 122u);

	private readonly MapField<int, SignState> milestoneRewarded_ = new MapField<int, SignState>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, SignState> MilestoneRewarded => milestoneRewarded_;

	public static FishingActivityMileStoneNotify Create()
	{
		return new FishingActivityMileStoneNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityMileStoneNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityMileStoneNotify(FishingActivityMileStoneNotify other)
		: this()
	{
		milestoneRewarded_ = other.milestoneRewarded_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingActivityMileStoneNotify Clone()
	{
		return new FishingActivityMileStoneNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingActivityMileStoneNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingActivityMileStoneNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!MilestoneRewarded.Equals(other.MilestoneRewarded))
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
		num ^= ((object)MilestoneRewarded).GetHashCode();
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
		milestoneRewarded_.WriteTo(ref output, _map_milestoneRewarded_codec);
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
		num += milestoneRewarded_.CalculateSize(_map_milestoneRewarded_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingActivityMileStoneNotify other)
	{
		if (other != null)
		{
			milestoneRewarded_.MergeFrom((IDictionary<int, SignState>)other.milestoneRewarded_);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				milestoneRewarded_.AddEntriesFrom(ref input, _map_milestoneRewarded_codec);
			}
		}
	}
}
