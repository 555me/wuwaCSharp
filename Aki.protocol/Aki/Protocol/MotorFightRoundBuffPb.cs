using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightRoundBuffPb : IMessage<MotorFightRoundBuffPb>, IMessage, IEquatable<MotorFightRoundBuffPb>, IDeepCloneable<MotorFightRoundBuffPb>, IBufferMessage
{
	private static readonly MessageParser<MotorFightRoundBuffPb> _parser = new MessageParser<MotorFightRoundBuffPb>((Func<MotorFightRoundBuffPb>)(() => new MotorFightRoundBuffPb()));

	private UnknownFieldSet _unknownFields;

	public const int BuffIdFieldNumber = 1;

	private int buffId_;

	public const int SubLevelIndexFieldNumber = 2;

	private int subLevelIndex_;

	public const int WaveGroupIndexFieldNumber = 3;

	private int waveGroupIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorFightRoundBuffPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffId
	{
		get
		{
			return buffId_;
		}
		set
		{
			buffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubLevelIndex
	{
		get
		{
			return subLevelIndex_;
		}
		set
		{
			subLevelIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveGroupIndex
	{
		get
		{
			return waveGroupIndex_;
		}
		set
		{
			waveGroupIndex_ = value;
		}
	}

	public static MotorFightRoundBuffPb Create()
	{
		return new MotorFightRoundBuffPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRoundBuffPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRoundBuffPb(MotorFightRoundBuffPb other)
		: this()
	{
		buffId_ = other.buffId_;
		subLevelIndex_ = other.subLevelIndex_;
		waveGroupIndex_ = other.waveGroupIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRoundBuffPb Clone()
	{
		return new MotorFightRoundBuffPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightRoundBuffPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightRoundBuffPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffId != other.BuffId)
		{
			return false;
		}
		if (SubLevelIndex != other.SubLevelIndex)
		{
			return false;
		}
		if (WaveGroupIndex != other.WaveGroupIndex)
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
		if (BuffId != 0)
		{
			num ^= BuffId.GetHashCode();
		}
		if (SubLevelIndex != 0)
		{
			num ^= SubLevelIndex.GetHashCode();
		}
		if (WaveGroupIndex != 0)
		{
			num ^= WaveGroupIndex.GetHashCode();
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
		if (BuffId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BuffId);
		}
		if (SubLevelIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SubLevelIndex);
		}
		if (WaveGroupIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(WaveGroupIndex);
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
		if (BuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffId);
		}
		if (SubLevelIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelIndex);
		}
		if (WaveGroupIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveGroupIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightRoundBuffPb other)
	{
		if (other != null)
		{
			if (other.BuffId != 0)
			{
				BuffId = other.BuffId;
			}
			if (other.SubLevelIndex != 0)
			{
				SubLevelIndex = other.SubLevelIndex;
			}
			if (other.WaveGroupIndex != 0)
			{
				WaveGroupIndex = other.WaveGroupIndex;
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
				BuffId = input.ReadInt32();
				break;
			case 16u:
				SubLevelIndex = input.ReadInt32();
				break;
			case 24u:
				WaveGroupIndex = input.ReadInt32();
				break;
			}
		}
	}
}
