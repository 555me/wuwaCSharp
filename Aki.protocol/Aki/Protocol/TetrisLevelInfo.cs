using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TetrisLevelInfo : IMessage<TetrisLevelInfo>, IMessage, IEquatable<TetrisLevelInfo>, IDeepCloneable<TetrisLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<TetrisLevelInfo> _parser = new MessageParser<TetrisLevelInfo>((Func<TetrisLevelInfo>)(() => new TetrisLevelInfo()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int DifficultyIdxFieldNumber = 2;

	private static readonly int DifficultyIdxDefaultValue = 0;

	private int difficultyIdx_;

	public const int StateFieldNumber = 3;

	private static readonly TetrisState StateDefaultValue = TetrisState.TetrisLocked;

	private TetrisState state_;

	public const int UnlockTimeFieldNumber = 4;

	private static readonly long UnlockTimeDefaultValue = 0L;

	private long unlockTime_;

	public const int ResultsFieldNumber = 5;

	private static readonly Codec<int, int> _map_results_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<int, int> results_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TetrisLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DifficultyIdx
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return difficultyIdx_;
			}
			return DifficultyIdxDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			difficultyIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDifficultyIdx => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TetrisState State
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return state_;
			}
			return StateDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasState => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return unlockTime_;
			}
			return UnlockTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnlockTime => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> Results => results_;

	public static TetrisLevelInfo Create()
	{
		return new TetrisLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TetrisLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TetrisLevelInfo(TetrisLevelInfo other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = other.id_;
		difficultyIdx_ = other.difficultyIdx_;
		state_ = other.state_;
		unlockTime_ = other.unlockTime_;
		results_ = other.results_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TetrisLevelInfo Clone()
	{
		return new TetrisLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDifficultyIdx()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearState()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnlockTime()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TetrisLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TetrisLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (DifficultyIdx != other.DifficultyIdx)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (!Results.Equals(other.Results))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (HasDifficultyIdx)
		{
			num ^= DifficultyIdx.GetHashCode();
		}
		if (HasState)
		{
			num ^= State.GetHashCode();
		}
		if (HasUnlockTime)
		{
			num ^= UnlockTime.GetHashCode();
		}
		num ^= ((object)Results).GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (HasDifficultyIdx)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DifficultyIdx);
		}
		if (HasState)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)State);
		}
		if (HasUnlockTime)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(UnlockTime);
		}
		results_.WriteTo(ref output, _map_results_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (HasDifficultyIdx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyIdx);
		}
		if (HasState)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (HasUnlockTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		num += results_.CalculateSize(_map_results_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TetrisLevelInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.HasDifficultyIdx)
			{
				DifficultyIdx = other.DifficultyIdx;
			}
			if (other.HasState)
			{
				State = other.State;
			}
			if (other.HasUnlockTime)
			{
				UnlockTime = other.UnlockTime;
			}
			results_.MergeFrom((IDictionary<int, int>)other.results_);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				DifficultyIdx = input.ReadInt32();
				break;
			case 24u:
				State = (TetrisState)input.ReadEnum();
				break;
			case 32u:
				UnlockTime = input.ReadInt64();
				break;
			case 42u:
				results_.AddEntriesFrom(ref input, _map_results_codec);
				break;
			}
		}
	}
}
