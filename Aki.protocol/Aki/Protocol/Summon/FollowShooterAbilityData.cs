using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Summon;

public sealed class FollowShooterAbilityData : IMessage<FollowShooterAbilityData>, IMessage, IEquatable<FollowShooterAbilityData>, IDeepCloneable<FollowShooterAbilityData>, IBufferMessage
{
	private static readonly MessageParser<FollowShooterAbilityData> _parser = new MessageParser<FollowShooterAbilityData>((Func<FollowShooterAbilityData>)(() => new FollowShooterAbilityData()));

	private UnknownFieldSet _unknownFields;

	public const int FollowShooterIdFieldNumber = 1;

	private int followShooterId_;

	public const int FollowShooterTypeFieldNumber = 2;

	private FollowShooterType followShooterType_;

	public const int AbilityValuesFieldNumber = 3;

	private static readonly FieldCodec<FollowShooterAbilityValue> _repeated_abilityValues_codec = FieldCodec.ForEnum<FollowShooterAbilityValue>(26u, (Func<FollowShooterAbilityValue, int>)((FollowShooterAbilityValue x) => (int)x), (Func<int, FollowShooterAbilityValue>)((int x) => (FollowShooterAbilityValue)x));

	private readonly RepeatedField<FollowShooterAbilityValue> abilityValues_ = new RepeatedField<FollowShooterAbilityValue>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FollowShooterAbilityData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FollowShooterId
	{
		get
		{
			return followShooterId_;
		}
		set
		{
			followShooterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterType FollowShooterType
	{
		get
		{
			return followShooterType_;
		}
		set
		{
			followShooterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FollowShooterAbilityValue> AbilityValues => abilityValues_;

	public static FollowShooterAbilityData Create()
	{
		return new FollowShooterAbilityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterAbilityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterAbilityData(FollowShooterAbilityData other)
		: this()
	{
		followShooterId_ = other.followShooterId_;
		followShooterType_ = other.followShooterType_;
		abilityValues_ = other.abilityValues_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterAbilityData Clone()
	{
		return new FollowShooterAbilityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FollowShooterAbilityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FollowShooterAbilityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FollowShooterId != other.FollowShooterId)
		{
			return false;
		}
		if (FollowShooterType != other.FollowShooterType)
		{
			return false;
		}
		if (!abilityValues_.Equals(other.abilityValues_))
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
		if (FollowShooterId != 0)
		{
			num ^= FollowShooterId.GetHashCode();
		}
		if (FollowShooterType != FollowShooterType.JellyFish)
		{
			num ^= FollowShooterType.GetHashCode();
		}
		num ^= ((object)abilityValues_).GetHashCode();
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
		if (FollowShooterId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FollowShooterId);
		}
		if (FollowShooterType != FollowShooterType.JellyFish)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)FollowShooterType);
		}
		abilityValues_.WriteTo(ref output, _repeated_abilityValues_codec);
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
		if (FollowShooterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FollowShooterId);
		}
		if (FollowShooterType != FollowShooterType.JellyFish)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FollowShooterType);
		}
		num += abilityValues_.CalculateSize(_repeated_abilityValues_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FollowShooterAbilityData other)
	{
		if (other != null)
		{
			if (other.FollowShooterId != 0)
			{
				FollowShooterId = other.FollowShooterId;
			}
			if (other.FollowShooterType != FollowShooterType.JellyFish)
			{
				FollowShooterType = other.FollowShooterType;
			}
			abilityValues_.Add((IEnumerable<FollowShooterAbilityValue>)other.abilityValues_);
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
				FollowShooterId = input.ReadInt32();
				break;
			case 16u:
				FollowShooterType = (FollowShooterType)input.ReadEnum();
				break;
			case 24u:
			case 26u:
				abilityValues_.AddEntriesFrom(ref input, _repeated_abilityValues_codec);
				break;
			}
		}
	}
}
