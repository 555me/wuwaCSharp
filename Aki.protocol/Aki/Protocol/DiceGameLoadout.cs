using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameLoadout : IMessage<DiceGameLoadout>, IMessage, IEquatable<DiceGameLoadout>, IDeepCloneable<DiceGameLoadout>, IBufferMessage
{
	private static readonly MessageParser<DiceGameLoadout> _parser = new MessageParser<DiceGameLoadout>((Func<DiceGameLoadout>)(() => new DiceGameLoadout()));

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string name_ = "";

	public const int CoreBadgeIdFieldNumber = 2;

	private int coreBadgeId_;

	public const int BadgeIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_badgeIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> badgeIds_ = new RepeatedField<int>();

	public const int DiceConfIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_diceConfIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> diceConfIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameLoadout> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CoreBadgeId
	{
		get
		{
			return coreBadgeId_;
		}
		set
		{
			coreBadgeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BadgeIds => badgeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DiceConfIds => diceConfIds_;

	public static DiceGameLoadout Create()
	{
		return new DiceGameLoadout();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLoadout()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLoadout(DiceGameLoadout other)
		: this()
	{
		name_ = other.name_;
		coreBadgeId_ = other.coreBadgeId_;
		badgeIds_ = other.badgeIds_.Clone();
		diceConfIds_ = other.diceConfIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLoadout Clone()
	{
		return new DiceGameLoadout(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameLoadout);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameLoadout other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (CoreBadgeId != other.CoreBadgeId)
		{
			return false;
		}
		if (!badgeIds_.Equals(other.badgeIds_))
		{
			return false;
		}
		if (!diceConfIds_.Equals(other.diceConfIds_))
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (CoreBadgeId != 0)
		{
			num ^= CoreBadgeId.GetHashCode();
		}
		num ^= ((object)badgeIds_).GetHashCode();
		num ^= ((object)diceConfIds_).GetHashCode();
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
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(Name);
		}
		if (CoreBadgeId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CoreBadgeId);
		}
		badgeIds_.WriteTo(ref output, _repeated_badgeIds_codec);
		diceConfIds_.WriteTo(ref output, _repeated_diceConfIds_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (CoreBadgeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CoreBadgeId);
		}
		num += badgeIds_.CalculateSize(_repeated_badgeIds_codec);
		num += diceConfIds_.CalculateSize(_repeated_diceConfIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameLoadout other)
	{
		if (other != null)
		{
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.CoreBadgeId != 0)
			{
				CoreBadgeId = other.CoreBadgeId;
			}
			badgeIds_.Add((IEnumerable<int>)other.badgeIds_);
			diceConfIds_.Add((IEnumerable<int>)other.diceConfIds_);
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
				Name = input.ReadString();
				break;
			case 16u:
				CoreBadgeId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				badgeIds_.AddEntriesFrom(ref input, _repeated_badgeIds_codec);
				break;
			case 32u:
			case 34u:
				diceConfIds_.AddEntriesFrom(ref input, _repeated_diceConfIds_codec);
				break;
			}
		}
	}
}
