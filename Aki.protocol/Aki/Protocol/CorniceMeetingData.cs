using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CorniceMeetingData : IMessage<CorniceMeetingData>, IMessage, IEquatable<CorniceMeetingData>, IDeepCloneable<CorniceMeetingData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int QuestUnlockTimeFieldNumber = 1;

	private long questUnlockTime_;

	public const int CorninceDataListFieldNumber = 2;

	private static readonly Codec<int, CorniceLevelPlayEnrty> _map_corninceDataList_codec = new Codec<int, CorniceLevelPlayEnrty>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<CorniceLevelPlayEnrty>(18u, CorniceLevelPlayEnrty.Parser), 18u);

	private readonly MapField<int, CorniceLevelPlayEnrty> corninceDataList_ = new MapField<int, CorniceLevelPlayEnrty>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long QuestUnlockTime
	{
		get
		{
			return questUnlockTime_;
		}
		set
		{
			questUnlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, CorniceLevelPlayEnrty> CorninceDataList => corninceDataList_;

	public static CorniceMeetingData Create()
	{
		return new CorniceMeetingData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingData(CorniceMeetingData other)
		: this()
	{
		questUnlockTime_ = other.questUnlockTime_;
		corninceDataList_ = other.corninceDataList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CorniceMeetingData Clone()
	{
		return new CorniceMeetingData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CorniceMeetingData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CorniceMeetingData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (QuestUnlockTime != other.QuestUnlockTime)
		{
			return false;
		}
		if (!CorninceDataList.Equals(other.CorninceDataList))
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
		if (QuestUnlockTime != 0L)
		{
			num ^= QuestUnlockTime.GetHashCode();
		}
		num ^= ((object)CorninceDataList).GetHashCode();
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
		if (QuestUnlockTime != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(QuestUnlockTime);
		}
		corninceDataList_.WriteTo(ref output, _map_corninceDataList_codec);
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
		if (QuestUnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(QuestUnlockTime);
		}
		num += corninceDataList_.CalculateSize(_map_corninceDataList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CorniceMeetingData other)
	{
		if (other != null)
		{
			if (other.QuestUnlockTime != 0L)
			{
				QuestUnlockTime = other.QuestUnlockTime;
			}
			corninceDataList_.MergeFrom((IDictionary<int, CorniceLevelPlayEnrty>)other.corninceDataList_);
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
				QuestUnlockTime = input.ReadInt64();
				break;
			case 18u:
				corninceDataList_.AddEntriesFrom(ref input, _map_corninceDataList_codec);
				break;
			}
		}
	}
}
