using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AchievementGroupInfo : IMessage<AchievementGroupInfo>, IMessage, IEquatable<AchievementGroupInfo>, IDeepCloneable<AchievementGroupInfo>, IBufferMessage
{
	private static readonly MessageParser<AchievementGroupInfo> _parser = new MessageParser<AchievementGroupInfo>((Func<AchievementGroupInfo>)(() => new AchievementGroupInfo()));

	private UnknownFieldSet _unknownFields;

	public const int AchievementGroupEntryFieldNumber = 1;

	private AchievementGroupEntry achievementGroupEntry_;

	public const int AchievementEntryListFieldNumber = 2;

	private static readonly FieldCodec<AchievementEntry> _repeated_achievementEntryList_codec = FieldCodec.ForMessage<AchievementEntry>(18u, AchievementEntry.Parser);

	private readonly RepeatedField<AchievementEntry> achievementEntryList_ = new RepeatedField<AchievementEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AchievementGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementGroupEntry AchievementGroupEntry
	{
		get
		{
			return achievementGroupEntry_;
		}
		set
		{
			achievementGroupEntry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AchievementEntry> AchievementEntryList => achievementEntryList_;

	public static AchievementGroupInfo Create()
	{
		return new AchievementGroupInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementGroupInfo(AchievementGroupInfo other)
		: this()
	{
		achievementGroupEntry_ = ((other.achievementGroupEntry_ != null) ? other.achievementGroupEntry_.Clone() : null);
		achievementEntryList_ = other.achievementEntryList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementGroupInfo Clone()
	{
		return new AchievementGroupInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementGroupInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementGroupInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AchievementGroupEntry, other.AchievementGroupEntry))
		{
			return false;
		}
		if (!achievementEntryList_.Equals(other.achievementEntryList_))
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
		if (achievementGroupEntry_ != null)
		{
			num ^= AchievementGroupEntry.GetHashCode();
		}
		num ^= ((object)achievementEntryList_).GetHashCode();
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
		if (achievementGroupEntry_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)AchievementGroupEntry);
		}
		achievementEntryList_.WriteTo(ref output, _repeated_achievementEntryList_codec);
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
		if (achievementGroupEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AchievementGroupEntry);
		}
		num += achievementEntryList_.CalculateSize(_repeated_achievementEntryList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementGroupInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.achievementGroupEntry_ != null)
		{
			if (achievementGroupEntry_ == null)
			{
				AchievementGroupEntry = new AchievementGroupEntry();
			}
			AchievementGroupEntry.MergeFrom(other.AchievementGroupEntry);
		}
		achievementEntryList_.Add((IEnumerable<AchievementEntry>)other.achievementEntryList_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (achievementGroupEntry_ == null)
				{
					AchievementGroupEntry = new AchievementGroupEntry();
				}
				input.ReadMessage((IMessage)(object)AchievementGroupEntry);
				break;
			case 18u:
				achievementEntryList_.AddEntriesFrom(ref input, _repeated_achievementEntryList_codec);
				break;
			}
		}
	}
}
