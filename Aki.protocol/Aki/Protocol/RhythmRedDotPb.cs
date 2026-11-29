using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RhythmRedDotPb : IMessage<RhythmRedDotPb>, IMessage, IEquatable<RhythmRedDotPb>, IDeepCloneable<RhythmRedDotPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReadPlanetFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_readPlanet_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> readPlanet_ = new RepeatedField<int>();

	public const int ReadSubLevelFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_readSubLevel_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> readSubLevel_ = new RepeatedField<int>();

	public const int ReadRoleFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_readRole_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> readRole_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ReadPlanet => readPlanet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ReadSubLevel => readSubLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ReadRole => readRole_;

	public static RhythmRedDotPb Create()
	{
		return new RhythmRedDotPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmRedDotPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmRedDotPb(RhythmRedDotPb other)
		: this()
	{
		readPlanet_ = other.readPlanet_.Clone();
		readSubLevel_ = other.readSubLevel_.Clone();
		readRole_ = other.readRole_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmRedDotPb Clone()
	{
		return new RhythmRedDotPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmRedDotPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmRedDotPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!readPlanet_.Equals(other.readPlanet_))
		{
			return false;
		}
		if (!readSubLevel_.Equals(other.readSubLevel_))
		{
			return false;
		}
		if (!readRole_.Equals(other.readRole_))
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
		num ^= ((object)readPlanet_).GetHashCode();
		num ^= ((object)readSubLevel_).GetHashCode();
		num ^= ((object)readRole_).GetHashCode();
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
		readPlanet_.WriteTo(ref output, _repeated_readPlanet_codec);
		readSubLevel_.WriteTo(ref output, _repeated_readSubLevel_codec);
		readRole_.WriteTo(ref output, _repeated_readRole_codec);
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
		num += readPlanet_.CalculateSize(_repeated_readPlanet_codec);
		num += readSubLevel_.CalculateSize(_repeated_readSubLevel_codec);
		num += readRole_.CalculateSize(_repeated_readRole_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmRedDotPb other)
	{
		if (other != null)
		{
			readPlanet_.Add((IEnumerable<int>)other.readPlanet_);
			readSubLevel_.Add((IEnumerable<int>)other.readSubLevel_);
			readRole_.Add((IEnumerable<int>)other.readRole_);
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
			case 16u:
			case 18u:
				readPlanet_.AddEntriesFrom(ref input, _repeated_readPlanet_codec);
				break;
			case 32u:
			case 34u:
				readSubLevel_.AddEntriesFrom(ref input, _repeated_readSubLevel_codec);
				break;
			case 40u:
			case 42u:
				readRole_.AddEntriesFrom(ref input, _repeated_readRole_codec);
				break;
			}
		}
	}
}
