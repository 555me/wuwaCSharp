using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AchievementProgressNotify)]
public sealed class AchievementProgressNotify : IMessage<AchievementProgressNotify>, IMessage, IEquatable<AchievementProgressNotify>, IDeepCloneable<AchievementProgressNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AchievementEntryFieldNumber = 12;

	private AchievementEntry achievementEntry_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementEntry AchievementEntry
	{
		get
		{
			return achievementEntry_;
		}
		set
		{
			achievementEntry_ = value;
		}
	}

	public static AchievementProgressNotify Create()
	{
		return new AchievementProgressNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProgressNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProgressNotify(AchievementProgressNotify other)
		: this()
	{
		achievementEntry_ = ((other.achievementEntry_ != null) ? other.achievementEntry_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProgressNotify Clone()
	{
		return new AchievementProgressNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementProgressNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementProgressNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AchievementEntry, other.AchievementEntry))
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
		if (achievementEntry_ != null)
		{
			num ^= AchievementEntry.GetHashCode();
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
		if (achievementEntry_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)AchievementEntry);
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
		if (achievementEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AchievementEntry);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementProgressNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.achievementEntry_ != null)
		{
			if (achievementEntry_ == null)
			{
				AchievementEntry = new AchievementEntry();
			}
			AchievementEntry.MergeFrom(other.AchievementEntry);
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
			if (achievementEntry_ == null)
			{
				AchievementEntry = new AchievementEntry();
			}
			input.ReadMessage((IMessage)(object)AchievementEntry);
		}
	}
}
