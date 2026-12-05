using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BossPilingInstNotify)]
public sealed class BossPilingInstNotify : IMessage<BossPilingInstNotify>, IMessage, IEquatable<BossPilingInstNotify>, IDeepCloneable<BossPilingInstNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BossPilingLevelIdFieldNumber = 12;

	private int bossPilingLevelId_;

	public const int BossPilingBuffsFieldNumber = 1;

	private static readonly Codec<int, int> _map_bossPilingBuffs_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 10u);

	private readonly MapField<int, int> bossPilingBuffs_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BossPilingLevelId
	{
		get
		{
			return bossPilingLevelId_;
		}
		set
		{
			bossPilingLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> BossPilingBuffs => bossPilingBuffs_;

	public static BossPilingInstNotify Create()
	{
		return new BossPilingInstNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingInstNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingInstNotify(BossPilingInstNotify other)
		: this()
	{
		bossPilingLevelId_ = other.bossPilingLevelId_;
		bossPilingBuffs_ = other.bossPilingBuffs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossPilingInstNotify Clone()
	{
		return new BossPilingInstNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossPilingInstNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossPilingInstNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BossPilingLevelId != other.BossPilingLevelId)
		{
			return false;
		}
		if (!BossPilingBuffs.Equals(other.BossPilingBuffs))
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
		if (BossPilingLevelId != 0)
		{
			num ^= BossPilingLevelId.GetHashCode();
		}
		num ^= ((object)BossPilingBuffs).GetHashCode();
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
		bossPilingBuffs_.WriteTo(ref output, _map_bossPilingBuffs_codec);
		if (BossPilingLevelId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(BossPilingLevelId);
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
		if (BossPilingLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossPilingLevelId);
		}
		num += bossPilingBuffs_.CalculateSize(_map_bossPilingBuffs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossPilingInstNotify other)
	{
		if (other != null)
		{
			if (other.BossPilingLevelId != 0)
			{
				BossPilingLevelId = other.BossPilingLevelId;
			}
			bossPilingBuffs_.MergeFrom((IDictionary<int, int>)other.bossPilingBuffs_);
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
				bossPilingBuffs_.AddEntriesFrom(ref input, _map_bossPilingBuffs_codec);
				break;
			case 96u:
				BossPilingLevelId = input.ReadInt32();
				break;
			}
		}
	}
}
