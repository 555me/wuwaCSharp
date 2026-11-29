using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorFightBuffGatePb : IMessage<MotorFightBuffGatePb>, IMessage, IEquatable<MotorFightBuffGatePb>, IDeepCloneable<MotorFightBuffGatePb>, IBufferMessage
{
	private static readonly MessageParser<MotorFightBuffGatePb> _parser = new MessageParser<MotorFightBuffGatePb>((Func<MotorFightBuffGatePb>)(() => new MotorFightBuffGatePb()));

	private UnknownFieldSet _unknownFields;

	public const int BuffGateIdFieldNumber = 1;

	private int buffGateId_;

	public const int WaveIdFieldNumber = 2;

	private int waveId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorFightBuffGatePb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int WaveId
	{
		get
		{
			return waveId_;
		}
		set
		{
			waveId_ = value;
		}
	}

	public static MotorFightBuffGatePb Create()
	{
		return new MotorFightBuffGatePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightBuffGatePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightBuffGatePb(MotorFightBuffGatePb other)
		: this()
	{
		buffGateId_ = other.buffGateId_;
		waveId_ = other.waveId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightBuffGatePb Clone()
	{
		return new MotorFightBuffGatePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightBuffGatePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightBuffGatePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffGateId != other.BuffGateId)
		{
			return false;
		}
		if (WaveId != other.WaveId)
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
		if (BuffGateId != 0)
		{
			num ^= BuffGateId.GetHashCode();
		}
		if (WaveId != 0)
		{
			num ^= WaveId.GetHashCode();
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
		if (BuffGateId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BuffGateId);
		}
		if (WaveId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WaveId);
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
		if (BuffGateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffGateId);
		}
		if (WaveId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightBuffGatePb other)
	{
		if (other != null)
		{
			if (other.BuffGateId != 0)
			{
				BuffGateId = other.BuffGateId;
			}
			if (other.WaveId != 0)
			{
				WaveId = other.WaveId;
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
				BuffGateId = input.ReadInt32();
				break;
			case 16u:
				WaveId = input.ReadInt32();
				break;
			}
		}
	}
}
