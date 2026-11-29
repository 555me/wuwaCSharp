using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueWeeklyInstInfoNotify)]
public sealed class RogueWeeklyInstInfoNotify : IMessage<RogueWeeklyInstInfoNotify>, IMessage, IEquatable<RogueWeeklyInstInfoNotify>, IDeepCloneable<RogueWeeklyInstInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueWeeklyBuffsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_rogueWeeklyBuffs_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> rogueWeeklyBuffs_ = new RepeatedField<int>();

	public const int RogueWeeklyOptionsFieldNumber = 9;

	private static readonly Codec<int, RogueWeeklyOption> _map_rogueWeeklyOptions_codec = new Codec<int, RogueWeeklyOption>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<RogueWeeklyOption>(18u, RogueWeeklyOption.Parser), 74u);

	private readonly MapField<int, RogueWeeklyOption> rogueWeeklyOptions_ = new MapField<int, RogueWeeklyOption>();

	public const int ConfigIdFieldNumber = 13;

	private int configId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RogueWeeklyBuffs => rogueWeeklyBuffs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, RogueWeeklyOption> RogueWeeklyOptions => rogueWeeklyOptions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	public static RogueWeeklyInstInfoNotify Create()
	{
		return new RogueWeeklyInstInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyInstInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyInstInfoNotify(RogueWeeklyInstInfoNotify other)
		: this()
	{
		rogueWeeklyBuffs_ = other.rogueWeeklyBuffs_.Clone();
		rogueWeeklyOptions_ = other.rogueWeeklyOptions_.Clone();
		configId_ = other.configId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyInstInfoNotify Clone()
	{
		return new RogueWeeklyInstInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyInstInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyInstInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rogueWeeklyBuffs_.Equals(other.rogueWeeklyBuffs_))
		{
			return false;
		}
		if (!RogueWeeklyOptions.Equals(other.RogueWeeklyOptions))
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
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
		num ^= ((object)rogueWeeklyBuffs_).GetHashCode();
		num ^= ((object)RogueWeeklyOptions).GetHashCode();
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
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
		rogueWeeklyOptions_.WriteTo(ref output, _map_rogueWeeklyOptions_codec);
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ConfigId);
		}
		rogueWeeklyBuffs_.WriteTo(ref output, _repeated_rogueWeeklyBuffs_codec);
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
		num += rogueWeeklyBuffs_.CalculateSize(_repeated_rogueWeeklyBuffs_codec);
		num += rogueWeeklyOptions_.CalculateSize(_map_rogueWeeklyOptions_codec);
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyInstInfoNotify other)
	{
		if (other != null)
		{
			rogueWeeklyBuffs_.Add((IEnumerable<int>)other.rogueWeeklyBuffs_);
			rogueWeeklyOptions_.MergeFrom((IDictionary<int, RogueWeeklyOption>)other.rogueWeeklyOptions_);
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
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
			case 74u:
				rogueWeeklyOptions_.AddEntriesFrom(ref input, _map_rogueWeeklyOptions_codec);
				break;
			case 104u:
				ConfigId = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				rogueWeeklyBuffs_.AddEntriesFrom(ref input, _repeated_rogueWeeklyBuffs_codec);
				break;
			}
		}
	}
}
