using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleNpcCardUpdateInfo : IMessage<PhantomBattleNpcCardUpdateInfo>, IMessage, IEquatable<PhantomBattleNpcCardUpdateInfo>, IDeepCloneable<PhantomBattleNpcCardUpdateInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CardUIdFieldNumber = 1;

	private int cardUId_;

	public const int FactorsFieldNumber = 2;

	private static readonly Codec<int, int> _map_factors_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> factors_ = new MapField<int, int>();

	public const int CanUnlimitedEvolveFieldNumber = 3;

	private bool canUnlimitedEvolve_;

	public const int LockFactorFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_lockFactor_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> lockFactor_ = new RepeatedField<int>();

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
	public RepeatedField<int> LockFactor => lockFactor_;

	public static PhantomBattleNpcCardUpdateInfo Create()
	{
		return new PhantomBattleNpcCardUpdateInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleNpcCardUpdateInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleNpcCardUpdateInfo(PhantomBattleNpcCardUpdateInfo other)
		: this()
	{
		cardUId_ = other.cardUId_;
		factors_ = other.factors_.Clone();
		canUnlimitedEvolve_ = other.canUnlimitedEvolve_;
		lockFactor_ = other.lockFactor_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleNpcCardUpdateInfo Clone()
	{
		return new PhantomBattleNpcCardUpdateInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleNpcCardUpdateInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleNpcCardUpdateInfo other)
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
		if (!lockFactor_.Equals(other.lockFactor_))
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
		num ^= ((object)lockFactor_).GetHashCode();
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
		if (CardUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CardUId);
		}
		factors_.WriteTo(ref output, _map_factors_codec);
		if (CanUnlimitedEvolve)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(CanUnlimitedEvolve);
		}
		lockFactor_.WriteTo(ref output, _repeated_lockFactor_codec);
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
		num += lockFactor_.CalculateSize(_repeated_lockFactor_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleNpcCardUpdateInfo other)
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
			lockFactor_.Add((IEnumerable<int>)other.lockFactor_);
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
				CardUId = input.ReadInt32();
				break;
			case 18u:
				factors_.AddEntriesFrom(ref input, _map_factors_codec);
				break;
			case 24u:
				CanUnlimitedEvolve = input.ReadBool();
				break;
			case 32u:
			case 34u:
				lockFactor_.AddEntriesFrom(ref input, _repeated_lockFactor_codec);
				break;
			}
		}
	}
}
