using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AchievementGroupProgressNotify)]
public sealed class AchievementGroupProgressNotify : IMessage<AchievementGroupProgressNotify>, IMessage, IEquatable<AchievementGroupProgressNotify>, IDeepCloneable<AchievementGroupProgressNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AchievementGroupEntryFieldNumber = 12;

	private AchievementGroupEntry achievementGroupEntry_;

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

	public static AchievementGroupProgressNotify Create()
	{
		return new AchievementGroupProgressNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementGroupProgressNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementGroupProgressNotify(AchievementGroupProgressNotify other)
		: this()
	{
		achievementGroupEntry_ = ((other.achievementGroupEntry_ != null) ? other.achievementGroupEntry_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementGroupProgressNotify Clone()
	{
		return new AchievementGroupProgressNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementGroupProgressNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementGroupProgressNotify other)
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
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)AchievementGroupEntry);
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
		if (achievementGroupEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AchievementGroupEntry);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementGroupProgressNotify other)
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (achievementGroupEntry_ == null)
			{
				AchievementGroupEntry = new AchievementGroupEntry();
			}
			input.ReadMessage((IMessage)(object)AchievementGroupEntry);
		}
	}
}
