using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MulCorniceMeetingRewardRequest)]
public sealed class MulCorniceMeetingRewardRequest : IMessage<MulCorniceMeetingRewardRequest>, IMessage, IEquatable<MulCorniceMeetingRewardRequest>, IDeepCloneable<MulCorniceMeetingRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 10;

	private int activityId_;

	public const int CorniceMeetingRewardScoreListsFieldNumber = 13;

	private static readonly Codec<int, CorniceMeetingRewardScoreList> _map_corniceMeetingRewardScoreLists_codec = new Codec<int, CorniceMeetingRewardScoreList>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<CorniceMeetingRewardScoreList>(18u, CorniceMeetingRewardScoreList.Parser), 106u);

	private readonly MapField<int, CorniceMeetingRewardScoreList> corniceMeetingRewardScoreLists_ = new MapField<int, CorniceMeetingRewardScoreList>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, CorniceMeetingRewardScoreList> CorniceMeetingRewardScoreLists => corniceMeetingRewardScoreLists_;

	public static MulCorniceMeetingRewardRequest Create()
	{
		return new MulCorniceMeetingRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulCorniceMeetingRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulCorniceMeetingRewardRequest(MulCorniceMeetingRewardRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		corniceMeetingRewardScoreLists_ = other.corniceMeetingRewardScoreLists_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulCorniceMeetingRewardRequest Clone()
	{
		return new MulCorniceMeetingRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MulCorniceMeetingRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MulCorniceMeetingRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!CorniceMeetingRewardScoreLists.Equals(other.CorniceMeetingRewardScoreLists))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ((object)CorniceMeetingRewardScoreLists).GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ActivityId);
		}
		corniceMeetingRewardScoreLists_.WriteTo(ref output, _map_corniceMeetingRewardScoreLists_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += corniceMeetingRewardScoreLists_.CalculateSize(_map_corniceMeetingRewardScoreLists_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MulCorniceMeetingRewardRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			corniceMeetingRewardScoreLists_.MergeFrom((IDictionary<int, CorniceMeetingRewardScoreList>)other.corniceMeetingRewardScoreLists_);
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
			case 80u:
				ActivityId = input.ReadInt32();
				break;
			case 106u:
				corniceMeetingRewardScoreLists_.AddEntriesFrom(ref input, _map_corniceMeetingRewardScoreLists_codec);
				break;
			}
		}
	}
}
