using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AdventureManualData : IMessage<AdventureManualData>, IMessage, IEquatable<AdventureManualData>, IDeepCloneable<AdventureManualData>, IBufferMessage
{
	private static readonly MessageParser<AdventureManualData> _parser = new MessageParser<AdventureManualData>((Func<AdventureManualData>)(() => new AdventureManualData()));

	private UnknownFieldSet _unknownFields;

	public const int AdventreTaskFieldNumber = 1;

	private static readonly FieldCodec<AdventreTask> _repeated_adventreTask_codec = FieldCodec.ForMessage<AdventreTask>(10u, Aki.Protocol.AdventreTask.Parser);

	private readonly RepeatedField<AdventreTask> adventreTask_ = new RepeatedField<AdventreTask>();

	public const int NowChapterFieldNumber = 2;

	private int nowChapter_;

	public const int ReceivedChapterFieldNumber = 3;

	private int receivedChapter_;

	public const int UnLockChaptersFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unLockChapters_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unLockChapters_ = new RepeatedField<int>();

	public const int RewardChaptersFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_rewardChapters_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> rewardChapters_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AdventureManualData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AdventreTask> AdventreTask => adventreTask_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NowChapter
	{
		get
		{
			return nowChapter_;
		}
		set
		{
			nowChapter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReceivedChapter
	{
		get
		{
			return receivedChapter_;
		}
		set
		{
			receivedChapter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnLockChapters => unLockChapters_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardChapters => rewardChapters_;

	public static AdventureManualData Create()
	{
		return new AdventureManualData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureManualData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureManualData(AdventureManualData other)
		: this()
	{
		adventreTask_ = other.adventreTask_.Clone();
		nowChapter_ = other.nowChapter_;
		receivedChapter_ = other.receivedChapter_;
		unLockChapters_ = other.unLockChapters_.Clone();
		rewardChapters_ = other.rewardChapters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdventureManualData Clone()
	{
		return new AdventureManualData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AdventureManualData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AdventureManualData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!adventreTask_.Equals(other.adventreTask_))
		{
			return false;
		}
		if (NowChapter != other.NowChapter)
		{
			return false;
		}
		if (ReceivedChapter != other.ReceivedChapter)
		{
			return false;
		}
		if (!unLockChapters_.Equals(other.unLockChapters_))
		{
			return false;
		}
		if (!rewardChapters_.Equals(other.rewardChapters_))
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
		num ^= ((object)adventreTask_).GetHashCode();
		if (NowChapter != 0)
		{
			num ^= NowChapter.GetHashCode();
		}
		if (ReceivedChapter != 0)
		{
			num ^= ReceivedChapter.GetHashCode();
		}
		num ^= ((object)unLockChapters_).GetHashCode();
		num ^= ((object)rewardChapters_).GetHashCode();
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
		adventreTask_.WriteTo(ref output, _repeated_adventreTask_codec);
		if (NowChapter != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(NowChapter);
		}
		if (ReceivedChapter != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ReceivedChapter);
		}
		unLockChapters_.WriteTo(ref output, _repeated_unLockChapters_codec);
		rewardChapters_.WriteTo(ref output, _repeated_rewardChapters_codec);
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
		num += adventreTask_.CalculateSize(_repeated_adventreTask_codec);
		if (NowChapter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NowChapter);
		}
		if (ReceivedChapter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReceivedChapter);
		}
		num += unLockChapters_.CalculateSize(_repeated_unLockChapters_codec);
		num += rewardChapters_.CalculateSize(_repeated_rewardChapters_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AdventureManualData other)
	{
		if (other != null)
		{
			adventreTask_.Add((IEnumerable<AdventreTask>)other.adventreTask_);
			if (other.NowChapter != 0)
			{
				NowChapter = other.NowChapter;
			}
			if (other.ReceivedChapter != 0)
			{
				ReceivedChapter = other.ReceivedChapter;
			}
			unLockChapters_.Add((IEnumerable<int>)other.unLockChapters_);
			rewardChapters_.Add((IEnumerable<int>)other.rewardChapters_);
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
			case 10u:
				adventreTask_.AddEntriesFrom(ref input, _repeated_adventreTask_codec);
				break;
			case 16u:
				NowChapter = input.ReadInt32();
				break;
			case 24u:
				ReceivedChapter = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				unLockChapters_.AddEntriesFrom(ref input, _repeated_unLockChapters_codec);
				break;
			case 40u:
			case 42u:
				rewardChapters_.AddEntriesFrom(ref input, _repeated_rewardChapters_codec);
				break;
			}
		}
	}
}
