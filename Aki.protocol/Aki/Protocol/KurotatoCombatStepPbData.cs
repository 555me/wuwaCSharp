using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoCombatStepPbData : IMessage<KurotatoCombatStepPbData>, IMessage, IEquatable<KurotatoCombatStepPbData>, IDeepCloneable<KurotatoCombatStepPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WaveDurationFieldNumber = 1;

	private int waveDuration_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveDuration
	{
		get
		{
			return waveDuration_;
		}
		set
		{
			waveDuration_ = value;
		}
	}

	public static KurotatoCombatStepPbData Create()
	{
		return new KurotatoCombatStepPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoCombatStepPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoCombatStepPbData(KurotatoCombatStepPbData other)
		: this()
	{
		waveDuration_ = other.waveDuration_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoCombatStepPbData Clone()
	{
		return new KurotatoCombatStepPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoCombatStepPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoCombatStepPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WaveDuration != other.WaveDuration)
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
		if (WaveDuration != 0)
		{
			num ^= WaveDuration.GetHashCode();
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
		if (WaveDuration != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WaveDuration);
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
		if (WaveDuration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveDuration);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoCombatStepPbData other)
	{
		if (other != null)
		{
			if (other.WaveDuration != 0)
			{
				WaveDuration = other.WaveDuration;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				WaveDuration = input.ReadInt32();
			}
		}
	}
}
