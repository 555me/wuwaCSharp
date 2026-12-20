using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AchievementCountChangeNotify)]
public sealed class AchievementCountChangeNotify : IMessage<AchievementCountChangeNotify>, IMessage, IEquatable<AchievementCountChangeNotify>, IDeepCloneable<AchievementCountChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StarCountFieldNumber = 8;

	private int starCount_;

	public const int FinishCountFieldNumber = 12;

	private int finishCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StarCount
	{
		get
		{
			return starCount_;
		}
		set
		{
			starCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FinishCount
	{
		get
		{
			return finishCount_;
		}
		set
		{
			finishCount_ = value;
		}
	}

	public static AchievementCountChangeNotify Create()
	{
		return new AchievementCountChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementCountChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementCountChangeNotify(AchievementCountChangeNotify other)
		: this()
	{
		starCount_ = other.starCount_;
		finishCount_ = other.finishCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementCountChangeNotify Clone()
	{
		return new AchievementCountChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementCountChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementCountChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StarCount != other.StarCount)
		{
			return false;
		}
		if (FinishCount != other.FinishCount)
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
		if (StarCount != 0)
		{
			num ^= StarCount.GetHashCode();
		}
		if (FinishCount != 0)
		{
			num ^= FinishCount.GetHashCode();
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
		if (StarCount != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(StarCount);
		}
		if (FinishCount != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(FinishCount);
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
		if (StarCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCount);
		}
		if (FinishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementCountChangeNotify other)
	{
		if (other != null)
		{
			if (other.StarCount != 0)
			{
				StarCount = other.StarCount;
			}
			if (other.FinishCount != 0)
			{
				FinishCount = other.FinishCount;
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
			case 64u:
				StarCount = input.ReadInt32();
				break;
			case 96u:
				FinishCount = input.ReadInt32();
				break;
			}
		}
	}
}
