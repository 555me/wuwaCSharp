using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueWeeklyLastInfo : IMessage<RogueWeeklyLastInfo>, IMessage, IEquatable<RogueWeeklyLastInfo>, IDeepCloneable<RogueWeeklyLastInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int CurLayerFieldNumber = 2;

	private int curLayer_;

	public const int MaxLayerFieldNumber = 3;

	private int maxLayer_;

	public const int WorldLevelFieldNumber = 4;

	private int worldLevel_;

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
	public int CurLayer
	{
		get
		{
			return curLayer_;
		}
		set
		{
			curLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLayer
	{
		get
		{
			return maxLayer_;
		}
		set
		{
			maxLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WorldLevel
	{
		get
		{
			return worldLevel_;
		}
		set
		{
			worldLevel_ = value;
		}
	}

	public static RogueWeeklyLastInfo Create()
	{
		return new RogueWeeklyLastInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyLastInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyLastInfo(RogueWeeklyLastInfo other)
		: this()
	{
		instId_ = other.instId_;
		curLayer_ = other.curLayer_;
		maxLayer_ = other.maxLayer_;
		worldLevel_ = other.worldLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyLastInfo Clone()
	{
		return new RogueWeeklyLastInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyLastInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyLastInfo other)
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
		if (CurLayer != other.CurLayer)
		{
			return false;
		}
		if (MaxLayer != other.MaxLayer)
		{
			return false;
		}
		if (WorldLevel != other.WorldLevel)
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
		if (CurLayer != 0)
		{
			num ^= CurLayer.GetHashCode();
		}
		if (MaxLayer != 0)
		{
			num ^= MaxLayer.GetHashCode();
		}
		if (WorldLevel != 0)
		{
			num ^= WorldLevel.GetHashCode();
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
		if (CurLayer != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurLayer);
		}
		if (MaxLayer != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxLayer);
		}
		if (WorldLevel != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(WorldLevel);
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
		if (CurLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLayer);
		}
		if (MaxLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLayer);
		}
		if (WorldLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyLastInfo other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.CurLayer != 0)
			{
				CurLayer = other.CurLayer;
			}
			if (other.MaxLayer != 0)
			{
				MaxLayer = other.MaxLayer;
			}
			if (other.WorldLevel != 0)
			{
				WorldLevel = other.WorldLevel;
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
				CurLayer = input.ReadInt32();
				break;
			case 24u:
				MaxLayer = input.ReadInt32();
				break;
			case 32u:
				WorldLevel = input.ReadInt32();
				break;
			}
		}
	}
}
