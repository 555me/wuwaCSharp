using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrapDefenseSpawnMonsterWaveEndNotify)]
public sealed class TrapDefenseSpawnMonsterWaveEndNotify : IMessage<TrapDefenseSpawnMonsterWaveEndNotify>, IMessage, IEquatable<TrapDefenseSpawnMonsterWaveEndNotify>, IDeepCloneable<TrapDefenseSpawnMonsterWaveEndNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CountdownSecondFieldNumber = 11;

	private int countdownSecond_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CountdownSecond
	{
		get
		{
			return countdownSecond_;
		}
		set
		{
			countdownSecond_ = value;
		}
	}

	public static TrapDefenseSpawnMonsterWaveEndNotify Create()
	{
		return new TrapDefenseSpawnMonsterWaveEndNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpawnMonsterWaveEndNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpawnMonsterWaveEndNotify(TrapDefenseSpawnMonsterWaveEndNotify other)
		: this()
	{
		countdownSecond_ = other.countdownSecond_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpawnMonsterWaveEndNotify Clone()
	{
		return new TrapDefenseSpawnMonsterWaveEndNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseSpawnMonsterWaveEndNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseSpawnMonsterWaveEndNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CountdownSecond != other.CountdownSecond)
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
		if (CountdownSecond != 0)
		{
			num ^= CountdownSecond.GetHashCode();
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
		if (CountdownSecond != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(CountdownSecond);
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
		if (CountdownSecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CountdownSecond);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseSpawnMonsterWaveEndNotify other)
	{
		if (other != null)
		{
			if (other.CountdownSecond != 0)
			{
				CountdownSecond = other.CountdownSecond;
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
			if (num != 88)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				CountdownSecond = input.ReadInt32();
			}
		}
	}
}
