using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GmEntityFsmStateInfo : IMessage<GmEntityFsmStateInfo>, IMessage, IEquatable<GmEntityFsmStateInfo>, IDeepCloneable<GmEntityFsmStateInfo>, IBufferMessage
{
	private static readonly MessageParser<GmEntityFsmStateInfo> _parser = new MessageParser<GmEntityFsmStateInfo>((Func<GmEntityFsmStateInfo>)(() => new GmEntityFsmStateInfo()));

	private UnknownFieldSet _unknownFields;

	public const int StateIndexFieldNumber = 1;

	private int stateIndex_;

	public const int GmEntityFsmTransitionInfosFieldNumber = 2;

	private static readonly FieldCodec<GmEntityFsmTransitionInfo> _repeated_gmEntityFsmTransitionInfos_codec = FieldCodec.ForMessage<GmEntityFsmTransitionInfo>(18u, GmEntityFsmTransitionInfo.Parser);

	private readonly RepeatedField<GmEntityFsmTransitionInfo> gmEntityFsmTransitionInfos_ = new RepeatedField<GmEntityFsmTransitionInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GmEntityFsmStateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StateIndex
	{
		get
		{
			return stateIndex_;
		}
		set
		{
			stateIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GmEntityFsmTransitionInfo> GmEntityFsmTransitionInfos => gmEntityFsmTransitionInfos_;

	public static GmEntityFsmStateInfo Create()
	{
		return new GmEntityFsmStateInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmStateInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmStateInfo(GmEntityFsmStateInfo other)
		: this()
	{
		stateIndex_ = other.stateIndex_;
		gmEntityFsmTransitionInfos_ = other.gmEntityFsmTransitionInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmStateInfo Clone()
	{
		return new GmEntityFsmStateInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GmEntityFsmStateInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GmEntityFsmStateInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StateIndex != other.StateIndex)
		{
			return false;
		}
		if (!gmEntityFsmTransitionInfos_.Equals(other.gmEntityFsmTransitionInfos_))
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
		if (StateIndex != 0)
		{
			num ^= StateIndex.GetHashCode();
		}
		num ^= ((object)gmEntityFsmTransitionInfos_).GetHashCode();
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
		if (StateIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(StateIndex);
		}
		gmEntityFsmTransitionInfos_.WriteTo(ref output, _repeated_gmEntityFsmTransitionInfos_codec);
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
		if (StateIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StateIndex);
		}
		num += gmEntityFsmTransitionInfos_.CalculateSize(_repeated_gmEntityFsmTransitionInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GmEntityFsmStateInfo other)
	{
		if (other != null)
		{
			if (other.StateIndex != 0)
			{
				StateIndex = other.StateIndex;
			}
			gmEntityFsmTransitionInfos_.Add((IEnumerable<GmEntityFsmTransitionInfo>)other.gmEntityFsmTransitionInfos_);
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
				StateIndex = input.ReadInt32();
				break;
			case 18u:
				gmEntityFsmTransitionInfos_.AddEntriesFrom(ref input, _repeated_gmEntityFsmTransitionInfos_codec);
				break;
			}
		}
	}
}
