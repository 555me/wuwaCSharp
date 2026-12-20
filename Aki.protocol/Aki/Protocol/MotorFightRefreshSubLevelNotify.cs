using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightRefreshSubLevelNotify)]
public sealed class MotorFightRefreshSubLevelNotify : IMessage<MotorFightRefreshSubLevelNotify>, IMessage, IEquatable<MotorFightRefreshSubLevelNotify>, IDeepCloneable<MotorFightRefreshSubLevelNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubLevelIndexFieldNumber = 5;

	private int subLevelIndex_;

	public const int WaveGroupsFieldNumber = 14;

	private static readonly FieldCodec<MotorFightWaveGroupPb> _repeated_waveGroups_codec = FieldCodec.ForMessage<MotorFightWaveGroupPb>(114u, MotorFightWaveGroupPb.Parser);

	private readonly RepeatedField<MotorFightWaveGroupPb> waveGroups_ = new RepeatedField<MotorFightWaveGroupPb>();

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
	public RepeatedField<MotorFightWaveGroupPb> WaveGroups => waveGroups_;

	public static MotorFightRefreshSubLevelNotify Create()
	{
		return new MotorFightRefreshSubLevelNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshSubLevelNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshSubLevelNotify(MotorFightRefreshSubLevelNotify other)
		: this()
	{
		subLevelIndex_ = other.subLevelIndex_;
		waveGroups_ = other.waveGroups_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshSubLevelNotify Clone()
	{
		return new MotorFightRefreshSubLevelNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightRefreshSubLevelNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightRefreshSubLevelNotify other)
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
		if (!waveGroups_.Equals(other.waveGroups_))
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
		num ^= ((object)waveGroups_).GetHashCode();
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
		if (SubLevelIndex != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SubLevelIndex);
		}
		waveGroups_.WriteTo(ref output, _repeated_waveGroups_codec);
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
		num += waveGroups_.CalculateSize(_repeated_waveGroups_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightRefreshSubLevelNotify other)
	{
		if (other != null)
		{
			if (other.SubLevelIndex != 0)
			{
				SubLevelIndex = other.SubLevelIndex;
			}
			waveGroups_.Add((IEnumerable<MotorFightWaveGroupPb>)other.waveGroups_);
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
			case 40u:
				SubLevelIndex = input.ReadInt32();
				break;
			case 114u:
				waveGroups_.AddEntriesFrom(ref input, _repeated_waveGroups_codec);
				break;
			}
		}
	}
}
