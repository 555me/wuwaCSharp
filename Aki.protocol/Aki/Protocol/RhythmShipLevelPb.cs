using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RhythmShipLevelPb : IMessage<RhythmShipLevelPb>, IMessage, IEquatable<RhythmShipLevelPb>, IDeepCloneable<RhythmShipLevelPb>, IBufferMessage
{
	private static readonly MessageParser<RhythmShipLevelPb> _parser = new MessageParser<RhythmShipLevelPb>((Func<RhythmShipLevelPb>)(() => new RhythmShipLevelPb()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int RhythmSubLevelPbFieldNumber = 2;

	private static readonly FieldCodec<RhythmSubLevelPb> _repeated_rhythmSubLevelPb_codec = FieldCodec.ForMessage<RhythmSubLevelPb>(18u, Aki.Protocol.RhythmSubLevelPb.Parser);

	private readonly RepeatedField<RhythmSubLevelPb> rhythmSubLevelPb_ = new RepeatedField<RhythmSubLevelPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RhythmShipLevelPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RhythmSubLevelPb> RhythmSubLevelPb => rhythmSubLevelPb_;

	public static RhythmShipLevelPb Create()
	{
		return new RhythmShipLevelPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipLevelPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipLevelPb(RhythmShipLevelPb other)
		: this()
	{
		levelId_ = other.levelId_;
		rhythmSubLevelPb_ = other.rhythmSubLevelPb_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmShipLevelPb Clone()
	{
		return new RhythmShipLevelPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmShipLevelPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmShipLevelPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (!rhythmSubLevelPb_.Equals(other.rhythmSubLevelPb_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= ((object)rhythmSubLevelPb_).GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		rhythmSubLevelPb_.WriteTo(ref output, _repeated_rhythmSubLevelPb_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += rhythmSubLevelPb_.CalculateSize(_repeated_rhythmSubLevelPb_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmShipLevelPb other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			rhythmSubLevelPb_.Add((IEnumerable<RhythmSubLevelPb>)other.rhythmSubLevelPb_);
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
				LevelId = input.ReadInt32();
				break;
			case 18u:
				rhythmSubLevelPb_.AddEntriesFrom(ref input, _repeated_rhythmSubLevelPb_codec);
				break;
			}
		}
	}
}
