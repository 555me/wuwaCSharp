using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CalabashCfg : IMessage<CalabashCfg>, IMessage, IEquatable<CalabashCfg>, IDeepCloneable<CalabashCfg>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LevelUpExpFieldNumber = 1;

	private int levelUpExp_;

	public const int LevelUpConditionFieldNumber = 3;

	private int levelUpCondition_;

	public const int CatchGainFieldNumber = 4;

	private static readonly Codec<int, int> _map_catchGain_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<int, int> catchGain_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelUpExp
	{
		get
		{
			return levelUpExp_;
		}
		set
		{
			levelUpExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelUpCondition
	{
		get
		{
			return levelUpCondition_;
		}
		set
		{
			levelUpCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> CatchGain => catchGain_;

	public static CalabashCfg Create()
	{
		return new CalabashCfg();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashCfg()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashCfg(CalabashCfg other)
		: this()
	{
		levelUpExp_ = other.levelUpExp_;
		levelUpCondition_ = other.levelUpCondition_;
		catchGain_ = other.catchGain_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalabashCfg Clone()
	{
		return new CalabashCfg(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalabashCfg);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalabashCfg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelUpExp != other.LevelUpExp)
		{
			return false;
		}
		if (LevelUpCondition != other.LevelUpCondition)
		{
			return false;
		}
		if (!CatchGain.Equals(other.CatchGain))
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
		if (LevelUpExp != 0)
		{
			num ^= LevelUpExp.GetHashCode();
		}
		if (LevelUpCondition != 0)
		{
			num ^= LevelUpCondition.GetHashCode();
		}
		num ^= ((object)CatchGain).GetHashCode();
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
		if (LevelUpExp != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelUpExp);
		}
		if (LevelUpCondition != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(LevelUpCondition);
		}
		catchGain_.WriteTo(ref output, _map_catchGain_codec);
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
		if (LevelUpExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelUpExp);
		}
		if (LevelUpCondition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelUpCondition);
		}
		num += catchGain_.CalculateSize(_map_catchGain_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CalabashCfg other)
	{
		if (other != null)
		{
			if (other.LevelUpExp != 0)
			{
				LevelUpExp = other.LevelUpExp;
			}
			if (other.LevelUpCondition != 0)
			{
				LevelUpCondition = other.LevelUpCondition;
			}
			catchGain_.MergeFrom((IDictionary<int, int>)other.catchGain_);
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
				LevelUpExp = input.ReadInt32();
				break;
			case 24u:
				LevelUpCondition = input.ReadInt32();
				break;
			case 34u:
				catchGain_.AddEntriesFrom(ref input, _map_catchGain_codec);
				break;
			}
		}
	}
}
