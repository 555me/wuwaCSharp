using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SimpleTrackReportMsg : IMessage<SimpleTrackReportMsg>, IMessage, IEquatable<SimpleTrackReportMsg>, IDeepCloneable<SimpleTrackReportMsg>, IBufferMessage
{
	private static readonly MessageParser<SimpleTrackReportMsg> _parser = new MessageParser<SimpleTrackReportMsg>((Func<SimpleTrackReportMsg>)(() => new SimpleTrackReportMsg()));

	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int LevelPlayIdFieldNumber = 2;

	private int levelPlayId_;

	public const int GainTreasureCountFieldNumber = 3;

	private int gainTreasureCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SimpleTrackReportMsg> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelPlayId
	{
		get
		{
			return levelPlayId_;
		}
		set
		{
			levelPlayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GainTreasureCount
	{
		get
		{
			return gainTreasureCount_;
		}
		set
		{
			gainTreasureCount_ = value;
		}
	}

	public static SimpleTrackReportMsg Create()
	{
		return new SimpleTrackReportMsg();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleTrackReportMsg()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleTrackReportMsg(SimpleTrackReportMsg other)
		: this()
	{
		instId_ = other.instId_;
		levelPlayId_ = other.levelPlayId_;
		gainTreasureCount_ = other.gainTreasureCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimpleTrackReportMsg Clone()
	{
		return new SimpleTrackReportMsg(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimpleTrackReportMsg);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimpleTrackReportMsg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (LevelPlayId != other.LevelPlayId)
		{
			return false;
		}
		if (GainTreasureCount != other.GainTreasureCount)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (LevelPlayId != 0)
		{
			num ^= LevelPlayId.GetHashCode();
		}
		if (GainTreasureCount != 0)
		{
			num ^= GainTreasureCount.GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		if (LevelPlayId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LevelPlayId);
		}
		if (GainTreasureCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GainTreasureCount);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (LevelPlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelPlayId);
		}
		if (GainTreasureCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GainTreasureCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimpleTrackReportMsg other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.LevelPlayId != 0)
			{
				LevelPlayId = other.LevelPlayId;
			}
			if (other.GainTreasureCount != 0)
			{
				GainTreasureCount = other.GainTreasureCount;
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
			case 8u:
				InstId = input.ReadInt32();
				break;
			case 16u:
				LevelPlayId = input.ReadInt32();
				break;
			case 24u:
				GainTreasureCount = input.ReadInt32();
				break;
			}
		}
	}
}
