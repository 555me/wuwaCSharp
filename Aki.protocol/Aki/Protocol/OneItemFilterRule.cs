using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneItemFilterRule : IMessage<OneItemFilterRule>, IMessage, IEquatable<OneItemFilterRule>, IDeepCloneable<OneItemFilterRule>, IBufferMessage
{
	private static readonly MessageParser<OneItemFilterRule> _parser = new MessageParser<OneItemFilterRule>((Func<OneItemFilterRule>)(() => new OneItemFilterRule()));

	private UnknownFieldSet _unknownFields;

	public const int FilterRuleIdFieldNumber = 1;

	private int filterRuleId_;

	public const int IdListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_idList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> idList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneItemFilterRule> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FilterRuleId
	{
		get
		{
			return filterRuleId_;
		}
		set
		{
			filterRuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> IdList => idList_;

	public static OneItemFilterRule Create()
	{
		return new OneItemFilterRule();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneItemFilterRule()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneItemFilterRule(OneItemFilterRule other)
		: this()
	{
		filterRuleId_ = other.filterRuleId_;
		idList_ = other.idList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneItemFilterRule Clone()
	{
		return new OneItemFilterRule(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneItemFilterRule);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneItemFilterRule other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FilterRuleId != other.FilterRuleId)
		{
			return false;
		}
		if (!idList_.Equals(other.idList_))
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
		if (FilterRuleId != 0)
		{
			num ^= FilterRuleId.GetHashCode();
		}
		num ^= ((object)idList_).GetHashCode();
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
		if (FilterRuleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FilterRuleId);
		}
		idList_.WriteTo(ref output, _repeated_idList_codec);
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
		if (FilterRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FilterRuleId);
		}
		num += idList_.CalculateSize(_repeated_idList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneItemFilterRule other)
	{
		if (other != null)
		{
			if (other.FilterRuleId != 0)
			{
				FilterRuleId = other.FilterRuleId;
			}
			idList_.Add((IEnumerable<int>)other.idList_);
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
				FilterRuleId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				idList_.AddEntriesFrom(ref input, _repeated_idList_codec);
				break;
			}
		}
	}
}
