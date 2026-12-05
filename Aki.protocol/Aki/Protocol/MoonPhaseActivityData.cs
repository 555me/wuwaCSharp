using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MoonPhaseActivityData : IMessage<MoonPhaseActivityData>, IMessage, IEquatable<MoonPhaseActivityData>, IDeepCloneable<MoonPhaseActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MoonPhaseSelectsFieldNumber = 1;

	private static readonly FieldCodec<MoonPhaseSelect> _repeated_moonPhaseSelects_codec = FieldCodec.ForMessage<MoonPhaseSelect>(10u, MoonPhaseSelect.Parser);

	private readonly RepeatedField<MoonPhaseSelect> moonPhaseSelects_ = new RepeatedField<MoonPhaseSelect>();

	public const int MoonPhaseSpRewardFieldNumber = 2;

	private bool moonPhaseSpReward_;

	public const int NowMoonParseFieldNumber = 3;

	private int nowMoonParse_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MoonPhaseSelect> MoonPhaseSelects => moonPhaseSelects_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MoonPhaseSpReward
	{
		get
		{
			return moonPhaseSpReward_;
		}
		set
		{
			moonPhaseSpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NowMoonParse
	{
		get
		{
			return nowMoonParse_;
		}
		set
		{
			nowMoonParse_ = value;
		}
	}

	public static MoonPhaseActivityData Create()
	{
		return new MoonPhaseActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoonPhaseActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoonPhaseActivityData(MoonPhaseActivityData other)
		: this()
	{
		moonPhaseSelects_ = other.moonPhaseSelects_.Clone();
		moonPhaseSpReward_ = other.moonPhaseSpReward_;
		nowMoonParse_ = other.nowMoonParse_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoonPhaseActivityData Clone()
	{
		return new MoonPhaseActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoonPhaseActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoonPhaseActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!moonPhaseSelects_.Equals(other.moonPhaseSelects_))
		{
			return false;
		}
		if (MoonPhaseSpReward != other.MoonPhaseSpReward)
		{
			return false;
		}
		if (NowMoonParse != other.NowMoonParse)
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
		num ^= ((object)moonPhaseSelects_).GetHashCode();
		if (MoonPhaseSpReward)
		{
			num ^= MoonPhaseSpReward.GetHashCode();
		}
		if (NowMoonParse != 0)
		{
			num ^= NowMoonParse.GetHashCode();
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
		moonPhaseSelects_.WriteTo(ref output, _repeated_moonPhaseSelects_codec);
		if (MoonPhaseSpReward)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(MoonPhaseSpReward);
		}
		if (NowMoonParse != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(NowMoonParse);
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
		num += moonPhaseSelects_.CalculateSize(_repeated_moonPhaseSelects_codec);
		if (MoonPhaseSpReward)
		{
			num += 2;
		}
		if (NowMoonParse != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NowMoonParse);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoonPhaseActivityData other)
	{
		if (other != null)
		{
			moonPhaseSelects_.Add((IEnumerable<MoonPhaseSelect>)other.moonPhaseSelects_);
			if (other.MoonPhaseSpReward)
			{
				MoonPhaseSpReward = other.MoonPhaseSpReward;
			}
			if (other.NowMoonParse != 0)
			{
				NowMoonParse = other.NowMoonParse;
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
				moonPhaseSelects_.AddEntriesFrom(ref input, _repeated_moonPhaseSelects_codec);
				break;
			case 16u:
				MoonPhaseSpReward = input.ReadBool();
				break;
			case 24u:
				NowMoonParse = input.ReadInt32();
				break;
			}
		}
	}
}
