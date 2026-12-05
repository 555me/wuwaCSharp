using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GiantActivityInfo : IMessage<GiantActivityInfo>, IMessage, IEquatable<GiantActivityInfo>, IDeepCloneable<GiantActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TotalStableValueFieldNumber = 1;

	private int totalStableValue_;

	public const int GotRewardIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_gotRewardIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> gotRewardIds_ = new RepeatedField<int>();

	public const int ActiveIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_activeIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> activeIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalStableValue
	{
		get
		{
			return totalStableValue_;
		}
		set
		{
			totalStableValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GotRewardIds => gotRewardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ActiveIds => activeIds_;

	public static GiantActivityInfo Create()
	{
		return new GiantActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantActivityInfo(GiantActivityInfo other)
		: this()
	{
		totalStableValue_ = other.totalStableValue_;
		gotRewardIds_ = other.gotRewardIds_.Clone();
		activeIds_ = other.activeIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantActivityInfo Clone()
	{
		return new GiantActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TotalStableValue != other.TotalStableValue)
		{
			return false;
		}
		if (!gotRewardIds_.Equals(other.gotRewardIds_))
		{
			return false;
		}
		if (!activeIds_.Equals(other.activeIds_))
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
		if (TotalStableValue != 0)
		{
			num ^= TotalStableValue.GetHashCode();
		}
		num ^= ((object)gotRewardIds_).GetHashCode();
		num ^= ((object)activeIds_).GetHashCode();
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
		if (TotalStableValue != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TotalStableValue);
		}
		gotRewardIds_.WriteTo(ref output, _repeated_gotRewardIds_codec);
		activeIds_.WriteTo(ref output, _repeated_activeIds_codec);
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
		if (TotalStableValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalStableValue);
		}
		num += gotRewardIds_.CalculateSize(_repeated_gotRewardIds_codec);
		num += activeIds_.CalculateSize(_repeated_activeIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantActivityInfo other)
	{
		if (other != null)
		{
			if (other.TotalStableValue != 0)
			{
				TotalStableValue = other.TotalStableValue;
			}
			gotRewardIds_.Add((IEnumerable<int>)other.gotRewardIds_);
			activeIds_.Add((IEnumerable<int>)other.activeIds_);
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
				TotalStableValue = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				gotRewardIds_.AddEntriesFrom(ref input, _repeated_gotRewardIds_codec);
				break;
			case 24u:
			case 26u:
				activeIds_.AddEntriesFrom(ref input, _repeated_activeIds_codec);
				break;
			}
		}
	}
}
