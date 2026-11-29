using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueHistoryInsInfo : IMessage<RoverRogueHistoryInsInfo>, IMessage, IEquatable<RoverRogueHistoryInsInfo>, IDeepCloneable<RoverRogueHistoryInsInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurInsIdFieldNumber = 1;

	private int curInsId_;

	public const int CurLayerFieldNumber = 2;

	private int curLayer_;

	public const int TotalLayerFieldNumber = 3;

	private int totalLayer_;

	public const int LootIdFieldNumber = 4;

	private int lootId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurInsId
	{
		get
		{
			return curInsId_;
		}
		set
		{
			curInsId_ = value;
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
	public int TotalLayer
	{
		get
		{
			return totalLayer_;
		}
		set
		{
			totalLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LootId
	{
		get
		{
			return lootId_;
		}
		set
		{
			lootId_ = value;
		}
	}

	public static RoverRogueHistoryInsInfo Create()
	{
		return new RoverRogueHistoryInsInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueHistoryInsInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueHistoryInsInfo(RoverRogueHistoryInsInfo other)
		: this()
	{
		curInsId_ = other.curInsId_;
		curLayer_ = other.curLayer_;
		totalLayer_ = other.totalLayer_;
		lootId_ = other.lootId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueHistoryInsInfo Clone()
	{
		return new RoverRogueHistoryInsInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueHistoryInsInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueHistoryInsInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurInsId != other.CurInsId)
		{
			return false;
		}
		if (CurLayer != other.CurLayer)
		{
			return false;
		}
		if (TotalLayer != other.TotalLayer)
		{
			return false;
		}
		if (LootId != other.LootId)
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
		if (CurInsId != 0)
		{
			num ^= CurInsId.GetHashCode();
		}
		if (CurLayer != 0)
		{
			num ^= CurLayer.GetHashCode();
		}
		if (TotalLayer != 0)
		{
			num ^= TotalLayer.GetHashCode();
		}
		if (LootId != 0)
		{
			num ^= LootId.GetHashCode();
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
		if (CurInsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurInsId);
		}
		if (CurLayer != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurLayer);
		}
		if (TotalLayer != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TotalLayer);
		}
		if (LootId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(LootId);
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
		if (CurInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurInsId);
		}
		if (CurLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLayer);
		}
		if (TotalLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalLayer);
		}
		if (LootId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LootId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueHistoryInsInfo other)
	{
		if (other != null)
		{
			if (other.CurInsId != 0)
			{
				CurInsId = other.CurInsId;
			}
			if (other.CurLayer != 0)
			{
				CurLayer = other.CurLayer;
			}
			if (other.TotalLayer != 0)
			{
				TotalLayer = other.TotalLayer;
			}
			if (other.LootId != 0)
			{
				LootId = other.LootId;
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
				CurInsId = input.ReadInt32();
				break;
			case 16u:
				CurLayer = input.ReadInt32();
				break;
			case 24u:
				TotalLayer = input.ReadInt32();
				break;
			case 32u:
				LootId = input.ReadInt32();
				break;
			}
		}
	}
}
