using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DailyQuestStateNotify)]
public sealed class DailyQuestStateNotify : IMessage<DailyQuestStateNotify>, IMessage, IEquatable<DailyQuestStateNotify>, IDeepCloneable<DailyQuestStateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GetRewardFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_getReward_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> getReward_ = new RepeatedField<int>();

	public const int AllQuestFieldNumber = 12;

	private static readonly Codec<int, int> _map_allQuest_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 98u);

	private readonly MapField<int, int> allQuest_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GetReward => getReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> AllQuest => allQuest_;

	public static DailyQuestStateNotify Create()
	{
		return new DailyQuestStateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestStateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestStateNotify(DailyQuestStateNotify other)
		: this()
	{
		getReward_ = other.getReward_.Clone();
		allQuest_ = other.allQuest_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DailyQuestStateNotify Clone()
	{
		return new DailyQuestStateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DailyQuestStateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DailyQuestStateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!getReward_.Equals(other.getReward_))
		{
			return false;
		}
		if (!AllQuest.Equals(other.AllQuest))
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
		num ^= ((object)getReward_).GetHashCode();
		num ^= ((object)AllQuest).GetHashCode();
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
		getReward_.WriteTo(ref output, _repeated_getReward_codec);
		allQuest_.WriteTo(ref output, _map_allQuest_codec);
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
		num += getReward_.CalculateSize(_repeated_getReward_codec);
		num += allQuest_.CalculateSize(_map_allQuest_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DailyQuestStateNotify other)
	{
		if (other != null)
		{
			getReward_.Add((IEnumerable<int>)other.getReward_);
			allQuest_.MergeFrom((IDictionary<int, int>)other.allQuest_);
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
			case 24u:
			case 26u:
				getReward_.AddEntriesFrom(ref input, _repeated_getReward_codec);
				break;
			case 98u:
				allQuest_.AddEntriesFrom(ref input, _map_allQuest_codec);
				break;
			}
		}
	}
}
