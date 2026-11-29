using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoEndlessLevelInfo : IMessage<KurotatoEndlessLevelInfo>, IMessage, IEquatable<KurotatoEndlessLevelInfo>, IDeepCloneable<KurotatoEndlessLevelInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FinishWaveFieldNumber = 1;

	private int finishWave_;

	public const int TotalKillCountFieldNumber = 2;

	private int totalKillCount_;

	public const int PassRoleIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_passRoleIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> passRoleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FinishWave
	{
		get
		{
			return finishWave_;
		}
		set
		{
			finishWave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalKillCount
	{
		get
		{
			return totalKillCount_;
		}
		set
		{
			totalKillCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PassRoleIds => passRoleIds_;

	public static KurotatoEndlessLevelInfo Create()
	{
		return new KurotatoEndlessLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoEndlessLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoEndlessLevelInfo(KurotatoEndlessLevelInfo other)
		: this()
	{
		finishWave_ = other.finishWave_;
		totalKillCount_ = other.totalKillCount_;
		passRoleIds_ = other.passRoleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoEndlessLevelInfo Clone()
	{
		return new KurotatoEndlessLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoEndlessLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoEndlessLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FinishWave != other.FinishWave)
		{
			return false;
		}
		if (TotalKillCount != other.TotalKillCount)
		{
			return false;
		}
		if (!passRoleIds_.Equals(other.passRoleIds_))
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
		if (FinishWave != 0)
		{
			num ^= FinishWave.GetHashCode();
		}
		if (TotalKillCount != 0)
		{
			num ^= TotalKillCount.GetHashCode();
		}
		num ^= ((object)passRoleIds_).GetHashCode();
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
		if (FinishWave != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FinishWave);
		}
		if (TotalKillCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalKillCount);
		}
		passRoleIds_.WriteTo(ref output, _repeated_passRoleIds_codec);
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
		if (FinishWave != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishWave);
		}
		if (TotalKillCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalKillCount);
		}
		num += passRoleIds_.CalculateSize(_repeated_passRoleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoEndlessLevelInfo other)
	{
		if (other != null)
		{
			if (other.FinishWave != 0)
			{
				FinishWave = other.FinishWave;
			}
			if (other.TotalKillCount != 0)
			{
				TotalKillCount = other.TotalKillCount;
			}
			passRoleIds_.Add((IEnumerable<int>)other.passRoleIds_);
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
				FinishWave = input.ReadInt32();
				break;
			case 16u:
				TotalKillCount = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				passRoleIds_.AddEntriesFrom(ref input, _repeated_passRoleIds_codec);
				break;
			}
		}
	}
}
