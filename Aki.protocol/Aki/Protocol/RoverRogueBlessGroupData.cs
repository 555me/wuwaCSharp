using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueBlessGroupData : IMessage<RoverRogueBlessGroupData>, IMessage, IEquatable<RoverRogueBlessGroupData>, IDeepCloneable<RoverRogueBlessGroupData>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueBlessGroupData> _parser = new MessageParser<RoverRogueBlessGroupData>((Func<RoverRogueBlessGroupData>)(() => new RoverRogueBlessGroupData()));

	private UnknownFieldSet _unknownFields;

	public const int BlessGroupIdFieldNumber = 2;

	private int blessGroupId_;

	public const int BlessIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_blessIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> blessIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueBlessGroupData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BlessGroupId
	{
		get
		{
			return blessGroupId_;
		}
		set
		{
			blessGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BlessIdList => blessIdList_;

	public static RoverRogueBlessGroupData Create()
	{
		return new RoverRogueBlessGroupData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueBlessGroupData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueBlessGroupData(RoverRogueBlessGroupData other)
		: this()
	{
		blessGroupId_ = other.blessGroupId_;
		blessIdList_ = other.blessIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueBlessGroupData Clone()
	{
		return new RoverRogueBlessGroupData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueBlessGroupData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueBlessGroupData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BlessGroupId != other.BlessGroupId)
		{
			return false;
		}
		if (!blessIdList_.Equals(other.blessIdList_))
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
		if (BlessGroupId != 0)
		{
			num ^= BlessGroupId.GetHashCode();
		}
		num ^= ((object)blessIdList_).GetHashCode();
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
		if (BlessGroupId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BlessGroupId);
		}
		blessIdList_.WriteTo(ref output, _repeated_blessIdList_codec);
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
		if (BlessGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlessGroupId);
		}
		num += blessIdList_.CalculateSize(_repeated_blessIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueBlessGroupData other)
	{
		if (other != null)
		{
			if (other.BlessGroupId != 0)
			{
				BlessGroupId = other.BlessGroupId;
			}
			blessIdList_.Add((IEnumerable<int>)other.blessIdList_);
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
				BlessGroupId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				blessIdList_.AddEntriesFrom(ref input, _repeated_blessIdList_codec);
				break;
			}
		}
	}
}
