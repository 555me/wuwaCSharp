using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolCharacterDataPb : IMessage<SolarSchoolCharacterDataPb>, IMessage, IEquatable<SolarSchoolCharacterDataPb>, IDeepCloneable<SolarSchoolCharacterDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NpcFieldNumber = 1;

	private static readonly FieldCodec<SolarSchoolNpcPb> _repeated_npc_codec = FieldCodec.ForMessage<SolarSchoolNpcPb>(10u, SolarSchoolNpcPb.Parser);

	private readonly RepeatedField<SolarSchoolNpcPb> npc_ = new RepeatedField<SolarSchoolNpcPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SolarSchoolNpcPb> Npc => npc_;

	public static SolarSchoolCharacterDataPb Create()
	{
		return new SolarSchoolCharacterDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolCharacterDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolCharacterDataPb(SolarSchoolCharacterDataPb other)
		: this()
	{
		npc_ = other.npc_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolCharacterDataPb Clone()
	{
		return new SolarSchoolCharacterDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolCharacterDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolCharacterDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!npc_.Equals(other.npc_))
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
		num ^= ((object)npc_).GetHashCode();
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
		npc_.WriteTo(ref output, _repeated_npc_codec);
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
		num += npc_.CalculateSize(_repeated_npc_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolCharacterDataPb other)
	{
		if (other != null)
		{
			npc_.Add((IEnumerable<SolarSchoolNpcPb>)other.npc_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				npc_.AddEntriesFrom(ref input, _repeated_npc_codec);
			}
		}
	}
}
