using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PinballFixSpawnFinishNotify)]
public sealed class PinballFixSpawnFinishNotify : IMessage<PinballFixSpawnFinishNotify>, IMessage, IEquatable<PinballFixSpawnFinishNotify>, IDeepCloneable<PinballFixSpawnFinishNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WaveIdFieldNumber = 14;

	private int waveId_;

	public const int SpawnIdFieldNumber = 12;

	private int spawnId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpawnId
	{
		get
		{
			return spawnId_;
		}
		set
		{
			spawnId_ = value;
		}
	}

	public static PinballFixSpawnFinishNotify Create()
	{
		return new PinballFixSpawnFinishNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFixSpawnFinishNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFixSpawnFinishNotify(PinballFixSpawnFinishNotify other)
		: this()
	{
		waveId_ = other.waveId_;
		spawnId_ = other.spawnId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballFixSpawnFinishNotify Clone()
	{
		return new PinballFixSpawnFinishNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballFixSpawnFinishNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballFixSpawnFinishNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WaveId != other.WaveId)
		{
			return false;
		}
		if (SpawnId != other.SpawnId)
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
		if (WaveId != 0)
		{
			num ^= WaveId.GetHashCode();
		}
		if (SpawnId != 0)
		{
			num ^= SpawnId.GetHashCode();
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
		if (SpawnId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(SpawnId);
		}
		if (WaveId != 0)
		{
			output.WriteRawTag((byte)112);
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
		if (WaveId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveId);
		}
		if (SpawnId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpawnId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballFixSpawnFinishNotify other)
	{
		if (other != null)
		{
			if (other.WaveId != 0)
			{
				WaveId = other.WaveId;
			}
			if (other.SpawnId != 0)
			{
				SpawnId = other.SpawnId;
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
			case 96u:
				SpawnId = input.ReadInt32();
				break;
			case 112u:
				WaveId = input.ReadInt32();
				break;
			}
		}
	}
}
