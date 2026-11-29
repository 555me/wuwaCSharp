using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GmEntityFsmMachineInfo : IMessage<GmEntityFsmMachineInfo>, IMessage, IEquatable<GmEntityFsmMachineInfo>, IDeepCloneable<GmEntityFsmMachineInfo>, IBufferMessage
{
	private static readonly MessageParser<GmEntityFsmMachineInfo> _parser = new MessageParser<GmEntityFsmMachineInfo>((Func<GmEntityFsmMachineInfo>)(() => new GmEntityFsmMachineInfo()));

	private UnknownFieldSet _unknownFields;

	public const int StateIndexFieldNumber = 1;

	private int stateIndex_;

	public const int GmEntityFsmStateInfosFieldNumber = 2;

	private static readonly FieldCodec<GmEntityFsmStateInfo> _repeated_gmEntityFsmStateInfos_codec = FieldCodec.ForMessage<GmEntityFsmStateInfo>(18u, GmEntityFsmStateInfo.Parser);

	private readonly RepeatedField<GmEntityFsmStateInfo> gmEntityFsmStateInfos_ = new RepeatedField<GmEntityFsmStateInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GmEntityFsmMachineInfo> Parser => _parser;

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
	public RepeatedField<GmEntityFsmStateInfo> GmEntityFsmStateInfos => gmEntityFsmStateInfos_;

	public static GmEntityFsmMachineInfo Create()
	{
		return new GmEntityFsmMachineInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmMachineInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmMachineInfo(GmEntityFsmMachineInfo other)
		: this()
	{
		stateIndex_ = other.stateIndex_;
		gmEntityFsmStateInfos_ = other.gmEntityFsmStateInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GmEntityFsmMachineInfo Clone()
	{
		return new GmEntityFsmMachineInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GmEntityFsmMachineInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GmEntityFsmMachineInfo other)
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
		if (!gmEntityFsmStateInfos_.Equals(other.gmEntityFsmStateInfos_))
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
		num ^= ((object)gmEntityFsmStateInfos_).GetHashCode();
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
		gmEntityFsmStateInfos_.WriteTo(ref output, _repeated_gmEntityFsmStateInfos_codec);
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
		num += gmEntityFsmStateInfos_.CalculateSize(_repeated_gmEntityFsmStateInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GmEntityFsmMachineInfo other)
	{
		if (other != null)
		{
			if (other.StateIndex != 0)
			{
				StateIndex = other.StateIndex;
			}
			gmEntityFsmStateInfos_.Add((IEnumerable<GmEntityFsmStateInfo>)other.gmEntityFsmStateInfos_);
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
				gmEntityFsmStateInfos_.AddEntriesFrom(ref input, _repeated_gmEntityFsmStateInfos_codec);
				break;
			}
		}
	}
}
