using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameSettleDamageInfo : IMessage<DiceGameSettleDamageInfo>, IMessage, IEquatable<DiceGameSettleDamageInfo>, IDeepCloneable<DiceGameSettleDamageInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ScoreInfoFieldNumber = 1;

	private static readonly FieldCodec<DiceGameMatchScoreInfo> _repeated_scoreInfo_codec = FieldCodec.ForMessage<DiceGameMatchScoreInfo>(10u, DiceGameMatchScoreInfo.Parser);

	private readonly RepeatedField<DiceGameMatchScoreInfo> scoreInfo_ = new RepeatedField<DiceGameMatchScoreInfo>();

	public const int MaxHitDamageFieldNumber = 2;

	private int maxHitDamage_;

	public const int ExDamageFieldNumber = 3;

	private int exDamage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchScoreInfo> ScoreInfo => scoreInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxHitDamage
	{
		get
		{
			return maxHitDamage_;
		}
		set
		{
			maxHitDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExDamage
	{
		get
		{
			return exDamage_;
		}
		set
		{
			exDamage_ = value;
		}
	}

	public static DiceGameSettleDamageInfo Create()
	{
		return new DiceGameSettleDamageInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameSettleDamageInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameSettleDamageInfo(DiceGameSettleDamageInfo other)
		: this()
	{
		scoreInfo_ = other.scoreInfo_.Clone();
		maxHitDamage_ = other.maxHitDamage_;
		exDamage_ = other.exDamage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameSettleDamageInfo Clone()
	{
		return new DiceGameSettleDamageInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameSettleDamageInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameSettleDamageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!scoreInfo_.Equals(other.scoreInfo_))
		{
			return false;
		}
		if (MaxHitDamage != other.MaxHitDamage)
		{
			return false;
		}
		if (ExDamage != other.ExDamage)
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
		num ^= ((object)scoreInfo_).GetHashCode();
		if (MaxHitDamage != 0)
		{
			num ^= MaxHitDamage.GetHashCode();
		}
		if (ExDamage != 0)
		{
			num ^= ExDamage.GetHashCode();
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
		scoreInfo_.WriteTo(ref output, _repeated_scoreInfo_codec);
		if (MaxHitDamage != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MaxHitDamage);
		}
		if (ExDamage != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ExDamage);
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
		num += scoreInfo_.CalculateSize(_repeated_scoreInfo_codec);
		if (MaxHitDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxHitDamage);
		}
		if (ExDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExDamage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameSettleDamageInfo other)
	{
		if (other != null)
		{
			scoreInfo_.Add((IEnumerable<DiceGameMatchScoreInfo>)other.scoreInfo_);
			if (other.MaxHitDamage != 0)
			{
				MaxHitDamage = other.MaxHitDamage;
			}
			if (other.ExDamage != 0)
			{
				ExDamage = other.ExDamage;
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
			case 10u:
				scoreInfo_.AddEntriesFrom(ref input, _repeated_scoreInfo_codec);
				break;
			case 16u:
				MaxHitDamage = input.ReadInt32();
				break;
			case 24u:
				ExDamage = input.ReadInt32();
				break;
			}
		}
	}
}
