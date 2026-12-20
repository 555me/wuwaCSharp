using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchWantedDamageAction : IMessage<DiceGameMatchWantedDamageAction>, IMessage, IEquatable<DiceGameMatchWantedDamageAction>, IDeepCloneable<DiceGameMatchWantedDamageAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RealDamageFieldNumber = 1;

	private int realDamage_;

	public const int SourceListFieldNumber = 2;

	private static readonly FieldCodec<DiceGameMatchWantedDamageSource> _repeated_sourceList_codec = FieldCodec.ForMessage<DiceGameMatchWantedDamageSource>(18u, DiceGameMatchWantedDamageSource.Parser);

	private readonly RepeatedField<DiceGameMatchWantedDamageSource> sourceList_ = new RepeatedField<DiceGameMatchWantedDamageSource>();

	public const int HpBarBrokenFieldNumber = 3;

	private bool hpBarBroken_;

	public const int TargetIncIdFieldNumber = 4;

	private int targetIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RealDamage
	{
		get
		{
			return realDamage_;
		}
		set
		{
			realDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchWantedDamageSource> SourceList => sourceList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HpBarBroken
	{
		get
		{
			return hpBarBroken_;
		}
		set
		{
			hpBarBroken_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetIncId
	{
		get
		{
			return targetIncId_;
		}
		set
		{
			targetIncId_ = value;
		}
	}

	public static DiceGameMatchWantedDamageAction Create()
	{
		return new DiceGameMatchWantedDamageAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchWantedDamageAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchWantedDamageAction(DiceGameMatchWantedDamageAction other)
		: this()
	{
		realDamage_ = other.realDamage_;
		sourceList_ = other.sourceList_.Clone();
		hpBarBroken_ = other.hpBarBroken_;
		targetIncId_ = other.targetIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchWantedDamageAction Clone()
	{
		return new DiceGameMatchWantedDamageAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchWantedDamageAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchWantedDamageAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RealDamage != other.RealDamage)
		{
			return false;
		}
		if (!sourceList_.Equals(other.sourceList_))
		{
			return false;
		}
		if (HpBarBroken != other.HpBarBroken)
		{
			return false;
		}
		if (TargetIncId != other.TargetIncId)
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
		if (RealDamage != 0)
		{
			num ^= RealDamage.GetHashCode();
		}
		num ^= ((object)sourceList_).GetHashCode();
		if (HpBarBroken)
		{
			num ^= HpBarBroken.GetHashCode();
		}
		if (TargetIncId != 0)
		{
			num ^= TargetIncId.GetHashCode();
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
		if (RealDamage != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RealDamage);
		}
		sourceList_.WriteTo(ref output, _repeated_sourceList_codec);
		if (HpBarBroken)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(HpBarBroken);
		}
		if (TargetIncId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TargetIncId);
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
		if (RealDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RealDamage);
		}
		num += sourceList_.CalculateSize(_repeated_sourceList_codec);
		if (HpBarBroken)
		{
			num += 2;
		}
		if (TargetIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchWantedDamageAction other)
	{
		if (other != null)
		{
			if (other.RealDamage != 0)
			{
				RealDamage = other.RealDamage;
			}
			sourceList_.Add((IEnumerable<DiceGameMatchWantedDamageSource>)other.sourceList_);
			if (other.HpBarBroken)
			{
				HpBarBroken = other.HpBarBroken;
			}
			if (other.TargetIncId != 0)
			{
				TargetIncId = other.TargetIncId;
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
				RealDamage = input.ReadInt32();
				break;
			case 18u:
				sourceList_.AddEntriesFrom(ref input, _repeated_sourceList_codec);
				break;
			case 24u:
				HpBarBroken = input.ReadBool();
				break;
			case 32u:
				TargetIncId = input.ReadInt32();
				break;
			}
		}
	}
}
