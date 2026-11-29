using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class UiGameSheriffInferenceData : IMessage<UiGameSheriffInferenceData>, IMessage, IEquatable<UiGameSheriffInferenceData>, IDeepCloneable<UiGameSheriffInferenceData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ProgressIdFieldNumber = 1;

	private int progressId_;

	public const int EndingIdFieldNumber = 2;

	private int endingId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ProgressId
	{
		get
		{
			return progressId_;
		}
		set
		{
			progressId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EndingId
	{
		get
		{
			return endingId_;
		}
		set
		{
			endingId_ = value;
		}
	}

	public static UiGameSheriffInferenceData Create()
	{
		return new UiGameSheriffInferenceData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGameSheriffInferenceData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGameSheriffInferenceData(UiGameSheriffInferenceData other)
		: this()
	{
		progressId_ = other.progressId_;
		endingId_ = other.endingId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGameSheriffInferenceData Clone()
	{
		return new UiGameSheriffInferenceData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UiGameSheriffInferenceData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UiGameSheriffInferenceData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ProgressId != other.ProgressId)
		{
			return false;
		}
		if (EndingId != other.EndingId)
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
		if (ProgressId != 0)
		{
			num ^= ProgressId.GetHashCode();
		}
		if (EndingId != 0)
		{
			num ^= EndingId.GetHashCode();
		}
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
		if (ProgressId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ProgressId);
		}
		if (EndingId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EndingId);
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
		if (ProgressId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProgressId);
		}
		if (EndingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndingId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UiGameSheriffInferenceData other)
	{
		if (other != null)
		{
			if (other.ProgressId != 0)
			{
				ProgressId = other.ProgressId;
			}
			if (other.EndingId != 0)
			{
				EndingId = other.EndingId;
			}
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
				ProgressId = input.ReadInt32();
				break;
			case 16u:
				EndingId = input.ReadInt32();
				break;
			}
		}
	}
}
