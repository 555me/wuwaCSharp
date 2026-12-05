using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AbyssLikeNotify)]
public sealed class AbyssLikeNotify : IMessage<AbyssLikeNotify>, IMessage, IEquatable<AbyssLikeNotify>, IDeepCloneable<AbyssLikeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 12;

	private int playerId_;

	public const int LikeCountFieldNumber = 9;

	private int likeCount_;

	public const int LikeRecordFieldNumber = 4;

	private static readonly FieldCodec<AbyssLikeRecord> _repeated_likeRecord_codec = FieldCodec.ForMessage<AbyssLikeRecord>(34u, AbyssLikeRecord.Parser);

	private readonly RepeatedField<AbyssLikeRecord> likeRecord_ = new RepeatedField<AbyssLikeRecord>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LikeCount
	{
		get
		{
			return likeCount_;
		}
		set
		{
			likeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssLikeRecord> LikeRecord => likeRecord_;

	public static AbyssLikeNotify Create()
	{
		return new AbyssLikeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssLikeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssLikeNotify(AbyssLikeNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		likeCount_ = other.likeCount_;
		likeRecord_ = other.likeRecord_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssLikeNotify Clone()
	{
		return new AbyssLikeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssLikeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssLikeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (LikeCount != other.LikeCount)
		{
			return false;
		}
		if (!likeRecord_.Equals(other.likeRecord_))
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (LikeCount != 0)
		{
			num ^= LikeCount.GetHashCode();
		}
		num ^= ((object)likeRecord_).GetHashCode();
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
		likeRecord_.WriteTo(ref output, _repeated_likeRecord_codec);
		if (LikeCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(LikeCount);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(PlayerId);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (LikeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikeCount);
		}
		num += likeRecord_.CalculateSize(_repeated_likeRecord_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssLikeNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.LikeCount != 0)
			{
				LikeCount = other.LikeCount;
			}
			likeRecord_.Add((IEnumerable<AbyssLikeRecord>)other.likeRecord_);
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
			case 34u:
				likeRecord_.AddEntriesFrom(ref input, _repeated_likeRecord_codec);
				break;
			case 72u:
				LikeCount = input.ReadInt32();
				break;
			case 96u:
				PlayerId = input.ReadInt32();
				break;
			}
		}
	}
}
