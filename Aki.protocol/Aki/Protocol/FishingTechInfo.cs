using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FishingTechInfo : IMessage<FishingTechInfo>, IMessage, IEquatable<FishingTechInfo>, IDeepCloneable<FishingTechInfo>, IBufferMessage
{
	private static readonly MessageParser<FishingTechInfo> _parser = new MessageParser<FishingTechInfo>((Func<FishingTechInfo>)(() => new FishingTechInfo()));

	private UnknownFieldSet _unknownFields;

	public const int NodeIdFieldNumber = 1;

	private int nodeId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int UnlockFieldNumber = 3;

	private bool unlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FishingTechInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NodeId
	{
		get
		{
			return nodeId_;
		}
		set
		{
			nodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Unlock
	{
		get
		{
			return unlock_;
		}
		set
		{
			unlock_ = value;
		}
	}

	public static FishingTechInfo Create()
	{
		return new FishingTechInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingTechInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingTechInfo(FishingTechInfo other)
		: this()
	{
		nodeId_ = other.nodeId_;
		level_ = other.level_;
		unlock_ = other.unlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingTechInfo Clone()
	{
		return new FishingTechInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingTechInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingTechInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NodeId != other.NodeId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Unlock != other.Unlock)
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
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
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
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(NodeId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		if (Unlock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Unlock);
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
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Unlock)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingTechInfo other)
	{
		if (other != null)
		{
			if (other.NodeId != 0)
			{
				NodeId = other.NodeId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Unlock)
			{
				Unlock = other.Unlock;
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
				NodeId = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				Unlock = input.ReadBool();
				break;
			}
		}
	}
}
