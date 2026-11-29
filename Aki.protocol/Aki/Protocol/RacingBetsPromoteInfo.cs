using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsPromoteInfo : IMessage<RacingBetsPromoteInfo>, IMessage, IEquatable<RacingBetsPromoteInfo>, IDeepCloneable<RacingBetsPromoteInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GroupMatchIdFieldNumber = 1;

	private int groupMatchId_;

	public const int DangoIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_dangoId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> dangoId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GroupMatchId
	{
		get
		{
			return groupMatchId_;
		}
		set
		{
			groupMatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DangoId => dangoId_;

	public static RacingBetsPromoteInfo Create()
	{
		return new RacingBetsPromoteInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsPromoteInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsPromoteInfo(RacingBetsPromoteInfo other)
		: this()
	{
		groupMatchId_ = other.groupMatchId_;
		dangoId_ = other.dangoId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsPromoteInfo Clone()
	{
		return new RacingBetsPromoteInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsPromoteInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsPromoteInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GroupMatchId != other.GroupMatchId)
		{
			return false;
		}
		if (!dangoId_.Equals(other.dangoId_))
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
		if (GroupMatchId != 0)
		{
			num ^= GroupMatchId.GetHashCode();
		}
		num ^= ((object)dangoId_).GetHashCode();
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
		if (GroupMatchId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GroupMatchId);
		}
		dangoId_.WriteTo(ref output, _repeated_dangoId_codec);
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
		if (GroupMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupMatchId);
		}
		num += dangoId_.CalculateSize(_repeated_dangoId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsPromoteInfo other)
	{
		if (other != null)
		{
			if (other.GroupMatchId != 0)
			{
				GroupMatchId = other.GroupMatchId;
			}
			dangoId_.Add((IEnumerable<int>)other.dangoId_);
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
				GroupMatchId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				dangoId_.AddEntriesFrom(ref input, _repeated_dangoId_codec);
				break;
			}
		}
	}
}
