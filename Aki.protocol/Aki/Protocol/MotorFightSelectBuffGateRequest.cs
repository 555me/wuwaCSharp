using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightSelectBuffGateRequest)]
public sealed class MotorFightSelectBuffGateRequest : IMessage<MotorFightSelectBuffGateRequest>, IMessage, IEquatable<MotorFightSelectBuffGateRequest>, IDeepCloneable<MotorFightSelectBuffGateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubLevelIndexFieldNumber = 7;

	private int subLevelIndex_;

	public const int WaveGroupIndexFieldNumber = 4;

	private int waveGroupIndex_;

	public const int BuffGateIdFieldNumber = 6;

	private int buffGateId_;

	public const int BuffIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_buffIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> buffIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffGateId
	{
		get
		{
			return buffGateId_;
		}
		set
		{
			buffGateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BuffIds => buffIds_;

	public static MotorFightSelectBuffGateRequest Create()
	{
		return new MotorFightSelectBuffGateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightSelectBuffGateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightSelectBuffGateRequest(MotorFightSelectBuffGateRequest other)
		: this()
	{
		subLevelIndex_ = other.subLevelIndex_;
		waveGroupIndex_ = other.waveGroupIndex_;
		buffGateId_ = other.buffGateId_;
		buffIds_ = other.buffIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightSelectBuffGateRequest Clone()
	{
		return new MotorFightSelectBuffGateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightSelectBuffGateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightSelectBuffGateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubLevelIndex != other.SubLevelIndex)
		{
			return false;
		}
		if (WaveGroupIndex != other.WaveGroupIndex)
		{
			return false;
		}
		if (BuffGateId != other.BuffGateId)
		{
			return false;
		}
		if (!buffIds_.Equals(other.buffIds_))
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
		if (SubLevelIndex != 0)
		{
			num ^= SubLevelIndex.GetHashCode();
		}
		if (WaveGroupIndex != 0)
		{
			num ^= WaveGroupIndex.GetHashCode();
		}
		if (BuffGateId != 0)
		{
			num ^= BuffGateId.GetHashCode();
		}
		num ^= ((object)buffIds_).GetHashCode();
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
		if (WaveGroupIndex != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(WaveGroupIndex);
		}
		if (BuffGateId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(BuffGateId);
		}
		if (SubLevelIndex != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SubLevelIndex);
		}
		buffIds_.WriteTo(ref output, _repeated_buffIds_codec);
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
		if (SubLevelIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelIndex);
		}
		if (WaveGroupIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveGroupIndex);
		}
		if (BuffGateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffGateId);
		}
		num += buffIds_.CalculateSize(_repeated_buffIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightSelectBuffGateRequest other)
	{
		if (other != null)
		{
			if (other.SubLevelIndex != 0)
			{
				SubLevelIndex = other.SubLevelIndex;
			}
			if (other.WaveGroupIndex != 0)
			{
				WaveGroupIndex = other.WaveGroupIndex;
			}
			if (other.BuffGateId != 0)
			{
				BuffGateId = other.BuffGateId;
			}
			buffIds_.Add((IEnumerable<int>)other.buffIds_);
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
			case 32u:
				WaveGroupIndex = input.ReadInt32();
				break;
			case 48u:
				BuffGateId = input.ReadInt32();
				break;
			case 56u:
				SubLevelIndex = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				buffIds_.AddEntriesFrom(ref input, _repeated_buffIds_codec);
				break;
			}
		}
	}
}
