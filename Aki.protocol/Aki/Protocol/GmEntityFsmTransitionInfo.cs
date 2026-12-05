using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GmEntityFsmTransitionInfo : IMessage<GmEntityFsmTransitionInfo>, IMessage, IEquatable<GmEntityFsmTransitionInfo>, IDeepCloneable<GmEntityFsmTransitionInfo>, IBufferMessage
{
	private static readonly MessageParser<GmEntityFsmTransitionInfo> _parser = new MessageParser<GmEntityFsmTransitionInfo>((Func<GmEntityFsmTransitionInfo>)(() => new GmEntityFsmTransitionInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ToStateIndexFieldNumber = 1;

	private int toStateIndex_;

	public const int GmEntityFsmConditionsFieldNumber = 2;

	private static readonly FieldCodec<bool> _repeated_gmEntityFsmConditions_codec = FieldCodec.ForBool(18u);

	private readonly RepeatedField<bool> gmEntityFsmConditions_ = new RepeatedField<bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GmEntityFsmTransitionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ToStateIndex
	{
		get
		{
			return toStateIndex_;
		}
		set
		{
			toStateIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<bool> GmEntityFsmConditions => gmEntityFsmConditions_;

	public static GmEntityFsmTransitionInfo Create()
	{
		return new GmEntityFsmTransitionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmTransitionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmTransitionInfo(GmEntityFsmTransitionInfo other)
		: this()
	{
		toStateIndex_ = other.toStateIndex_;
		gmEntityFsmConditions_ = other.gmEntityFsmConditions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmTransitionInfo Clone()
	{
		return new GmEntityFsmTransitionInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GmEntityFsmTransitionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GmEntityFsmTransitionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ToStateIndex != other.ToStateIndex)
		{
			return false;
		}
		if (!gmEntityFsmConditions_.Equals(other.gmEntityFsmConditions_))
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
		if (ToStateIndex != 0)
		{
			num ^= ToStateIndex.GetHashCode();
		}
		num ^= ((object)gmEntityFsmConditions_).GetHashCode();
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
		if (ToStateIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ToStateIndex);
		}
		gmEntityFsmConditions_.WriteTo(ref output, _repeated_gmEntityFsmConditions_codec);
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
		if (ToStateIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToStateIndex);
		}
		num += gmEntityFsmConditions_.CalculateSize(_repeated_gmEntityFsmConditions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GmEntityFsmTransitionInfo other)
	{
		if (other != null)
		{
			if (other.ToStateIndex != 0)
			{
				ToStateIndex = other.ToStateIndex;
			}
			gmEntityFsmConditions_.Add((IEnumerable<bool>)other.gmEntityFsmConditions_);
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
				ToStateIndex = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				gmEntityFsmConditions_.AddEntriesFrom(ref input, _repeated_gmEntityFsmConditions_codec);
				break;
			}
		}
	}
}
