using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCardUpdateNotify)]
public sealed class PhantomBattleCardUpdateNotify : IMessage<PhantomBattleCardUpdateNotify>, IMessage, IEquatable<PhantomBattleCardUpdateNotify>, IDeepCloneable<PhantomBattleCardUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CardUIdFieldNumber = 7;

	private int cardUId_;

	public const int FactorsFieldNumber = 13;

	private static readonly Codec<int, int> _map_factors_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 106u);

	private readonly MapField<int, int> factors_ = new MapField<int, int>();

	public const int CanUnlimitedEvolveFieldNumber = 6;

	private bool canUnlimitedEvolve_;

	public const int LockFactorsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_lockFactors_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> lockFactors_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardUId
	{
		get
		{
			return cardUId_;
		}
		set
		{
			cardUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> Factors => factors_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanUnlimitedEvolve
	{
		get
		{
			return canUnlimitedEvolve_;
		}
		set
		{
			canUnlimitedEvolve_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LockFactors => lockFactors_;

	public static PhantomBattleCardUpdateNotify Create()
	{
		return new PhantomBattleCardUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardUpdateNotify(PhantomBattleCardUpdateNotify other)
		: this()
	{
		cardUId_ = other.cardUId_;
		factors_ = other.factors_.Clone();
		canUnlimitedEvolve_ = other.canUnlimitedEvolve_;
		lockFactors_ = other.lockFactors_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardUpdateNotify Clone()
	{
		return new PhantomBattleCardUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CardUId != other.CardUId)
		{
			return false;
		}
		if (!Factors.Equals(other.Factors))
		{
			return false;
		}
		if (CanUnlimitedEvolve != other.CanUnlimitedEvolve)
		{
			return false;
		}
		if (!lockFactors_.Equals(other.lockFactors_))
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
		if (CardUId != 0)
		{
			num ^= CardUId.GetHashCode();
		}
		num ^= ((object)Factors).GetHashCode();
		if (CanUnlimitedEvolve)
		{
			num ^= CanUnlimitedEvolve.GetHashCode();
		}
		num ^= ((object)lockFactors_).GetHashCode();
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
		if (CanUnlimitedEvolve)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(CanUnlimitedEvolve);
		}
		if (CardUId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(CardUId);
		}
		lockFactors_.WriteTo(ref output, _repeated_lockFactors_codec);
		factors_.WriteTo(ref output, _map_factors_codec);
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
		if (CardUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUId);
		}
		num += factors_.CalculateSize(_map_factors_codec);
		if (CanUnlimitedEvolve)
		{
			num += 2;
		}
		num += lockFactors_.CalculateSize(_repeated_lockFactors_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardUpdateNotify other)
	{
		if (other != null)
		{
			if (other.CardUId != 0)
			{
				CardUId = other.CardUId;
			}
			factors_.MergeFrom((IDictionary<int, int>)other.factors_);
			if (other.CanUnlimitedEvolve)
			{
				CanUnlimitedEvolve = other.CanUnlimitedEvolve;
			}
			lockFactors_.Add((IEnumerable<int>)other.lockFactors_);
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
			case 48u:
				CanUnlimitedEvolve = input.ReadBool();
				break;
			case 56u:
				CardUId = input.ReadInt32();
				break;
			case 64u:
			case 66u:
				lockFactors_.AddEntriesFrom(ref input, _repeated_lockFactors_codec);
				break;
			case 106u:
				factors_.AddEntriesFrom(ref input, _map_factors_codec);
				break;
			}
		}
	}
}
