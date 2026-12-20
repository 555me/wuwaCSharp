using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueLootChangeNotify)]
public sealed class RoverRogueLootChangeNotify : IMessage<RoverRogueLootChangeNotify>, IMessage, IEquatable<RoverRogueLootChangeNotify>, IDeepCloneable<RoverRogueLootChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LootDataFieldNumber = 2;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_lootData_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(18u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> lootData_ = new RepeatedField<RoverRogueGainEntry>();

	public const int EnableUseFieldNumber = 11;

	private bool enableUse_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> LootData => lootData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableUse
	{
		get
		{
			return enableUse_;
		}
		set
		{
			enableUse_ = value;
		}
	}

	public static RoverRogueLootChangeNotify Create()
	{
		return new RoverRogueLootChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootChangeNotify(RoverRogueLootChangeNotify other)
		: this()
	{
		lootData_ = other.lootData_.Clone();
		enableUse_ = other.enableUse_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootChangeNotify Clone()
	{
		return new RoverRogueLootChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueLootChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueLootChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!lootData_.Equals(other.lootData_))
		{
			return false;
		}
		if (EnableUse != other.EnableUse)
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
		num ^= ((object)lootData_).GetHashCode();
		if (EnableUse)
		{
			num ^= EnableUse.GetHashCode();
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
		lootData_.WriteTo(ref output, _repeated_lootData_codec);
		if (EnableUse)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(EnableUse);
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
		num += lootData_.CalculateSize(_repeated_lootData_codec);
		if (EnableUse)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueLootChangeNotify other)
	{
		if (other != null)
		{
			lootData_.Add((IEnumerable<RoverRogueGainEntry>)other.lootData_);
			if (other.EnableUse)
			{
				EnableUse = other.EnableUse;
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
			case 18u:
				lootData_.AddEntriesFrom(ref input, _repeated_lootData_codec);
				break;
			case 88u:
				EnableUse = input.ReadBool();
				break;
			}
		}
	}
}
