using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BossRushSelectBuffNotify)]
public sealed class BossRushSelectBuffNotify : IMessage<BossRushSelectBuffNotify>, IMessage, IEquatable<BossRushSelectBuffNotify>, IDeepCloneable<BossRushSelectBuffNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 14;

	private int activityId_;

	public const int InstIdFieldNumber = 10;

	private int instId_;

	public const int SelectBuffIndicesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_selectBuffIndices_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> selectBuffIndices_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectBuffIndices => selectBuffIndices_;

	public static BossRushSelectBuffNotify Create()
	{
		return new BossRushSelectBuffNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushSelectBuffNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushSelectBuffNotify(BossRushSelectBuffNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		instId_ = other.instId_;
		selectBuffIndices_ = other.selectBuffIndices_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushSelectBuffNotify Clone()
	{
		return new BossRushSelectBuffNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossRushSelectBuffNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossRushSelectBuffNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (!selectBuffIndices_.Equals(other.selectBuffIndices_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		num ^= ((object)selectBuffIndices_).GetHashCode();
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
		selectBuffIndices_.WriteTo(ref output, _repeated_selectBuffIndices_codec);
		if (InstId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(InstId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		num += selectBuffIndices_.CalculateSize(_repeated_selectBuffIndices_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossRushSelectBuffNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			selectBuffIndices_.Add((IEnumerable<int>)other.selectBuffIndices_);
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
			case 24u:
			case 26u:
				selectBuffIndices_.AddEntriesFrom(ref input, _repeated_selectBuffIndices_codec);
				break;
			case 80u:
				InstId = input.ReadInt32();
				break;
			case 112u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
