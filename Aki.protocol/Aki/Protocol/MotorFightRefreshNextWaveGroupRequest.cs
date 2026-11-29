using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightRefreshNextWaveGroupRequest)]
public sealed class MotorFightRefreshNextWaveGroupRequest : IMessage<MotorFightRefreshNextWaveGroupRequest>, IMessage, IEquatable<MotorFightRefreshNextWaveGroupRequest>, IDeepCloneable<MotorFightRefreshNextWaveGroupRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WaveGroupIndexFieldNumber = 13;

	private int waveGroupIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static MotorFightRefreshNextWaveGroupRequest Create()
	{
		return new MotorFightRefreshNextWaveGroupRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshNextWaveGroupRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshNextWaveGroupRequest(MotorFightRefreshNextWaveGroupRequest other)
		: this()
	{
		waveGroupIndex_ = other.waveGroupIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshNextWaveGroupRequest Clone()
	{
		return new MotorFightRefreshNextWaveGroupRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightRefreshNextWaveGroupRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightRefreshNextWaveGroupRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (WaveGroupIndex != 0)
		{
			output.WriteRawTag((byte)104);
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
	public void MergeFrom(MotorFightRefreshNextWaveGroupRequest other)
	{
		if (other != null)
		{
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
			if (num != 104)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				WaveGroupIndex = input.ReadInt32();
			}
		}
	}
}
