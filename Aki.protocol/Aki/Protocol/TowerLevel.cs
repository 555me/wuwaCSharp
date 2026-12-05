using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerLevel : IMessage<TowerLevel>, IMessage, IEquatable<TowerLevel>, IDeepCloneable<TowerLevel>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StarByteFieldNumber = 1;

	private int starByte_;

	public const int CostTimeFieldNumber = 2;

	private int costTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StarByte
	{
		get
		{
			return starByte_;
		}
		set
		{
			starByte_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostTime
	{
		get
		{
			return costTime_;
		}
		set
		{
			costTime_ = value;
		}
	}

	public static TowerLevel Create()
	{
		return new TowerLevel();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerLevel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerLevel(TowerLevel other)
		: this()
	{
		starByte_ = other.starByte_;
		costTime_ = other.costTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerLevel Clone()
	{
		return new TowerLevel(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerLevel);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerLevel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StarByte != other.StarByte)
		{
			return false;
		}
		if (CostTime != other.CostTime)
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
		if (StarByte != 0)
		{
			num ^= StarByte.GetHashCode();
		}
		if (CostTime != 0)
		{
			num ^= CostTime.GetHashCode();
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
		if (StarByte != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(StarByte);
		}
		if (CostTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CostTime);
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
		if (StarByte != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarByte);
		}
		if (CostTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerLevel other)
	{
		if (other != null)
		{
			if (other.StarByte != 0)
			{
				StarByte = other.StarByte;
			}
			if (other.CostTime != 0)
			{
				CostTime = other.CostTime;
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
				StarByte = input.ReadInt32();
				break;
			case 16u:
				CostTime = input.ReadInt32();
				break;
			}
		}
	}
}
