using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OnePhantomSetting : IMessage<OnePhantomSetting>, IMessage, IEquatable<OnePhantomSetting>, IDeepCloneable<OnePhantomSetting>, IBufferMessage
{
	private static readonly MessageParser<OnePhantomSetting> _parser = new MessageParser<OnePhantomSetting>((Func<OnePhantomSetting>)(() => new OnePhantomSetting()));

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int OnFieldNumber = 2;

	private bool on_;

	public const int NameFieldNumber = 3;

	private string name_ = "";

	public const int RuleListFieldNumber = 4;

	private static readonly FieldCodec<OneItemFilterRule> _repeated_ruleList_codec = FieldCodec.ForMessage<OneItemFilterRule>(34u, OneItemFilterRule.Parser);

	private readonly RepeatedField<OneItemFilterRule> ruleList_ = new RepeatedField<OneItemFilterRule>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OnePhantomSetting> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool On
	{
		get
		{
			return on_;
		}
		set
		{
			on_ = value;
		}
	}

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
	public RepeatedField<OneItemFilterRule> RuleList => ruleList_;

	public static OnePhantomSetting Create()
	{
		return new OnePhantomSetting();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnePhantomSetting()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnePhantomSetting(OnePhantomSetting other)
		: this()
	{
		index_ = other.index_;
		on_ = other.on_;
		name_ = other.name_;
		ruleList_ = other.ruleList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnePhantomSetting Clone()
	{
		return new OnePhantomSetting(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OnePhantomSetting);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OnePhantomSetting other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (On != other.On)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (!ruleList_.Equals(other.ruleList_))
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (On)
		{
			num ^= On.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= ((object)ruleList_).GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Index);
		}
		if (On)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(On);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(Name);
		}
		ruleList_.WriteTo(ref output, _repeated_ruleList_codec);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (On)
		{
			num += 2;
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += ruleList_.CalculateSize(_repeated_ruleList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OnePhantomSetting other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.On)
			{
				On = other.On;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			ruleList_.Add((IEnumerable<OneItemFilterRule>)other.ruleList_);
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
				Index = input.ReadInt32();
				break;
			case 16u:
				On = input.ReadBool();
				break;
			case 26u:
				Name = input.ReadString();
				break;
			case 34u:
				ruleList_.AddEntriesFrom(ref input, _repeated_ruleList_codec);
				break;
			}
		}
	}
}
