using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DollGrabMachineComponentPb : IMessage<DollGrabMachineComponentPb>, IMessage, IEquatable<DollGrabMachineComponentPb>, IDeepCloneable<DollGrabMachineComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CanCapturedItemsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_canCapturedItems_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> canCapturedItems_ = new RepeatedField<int>();

	public const int HighScoreFieldNumber = 2;

	private int highScore_;

	public const int AccumulatedScoreFieldNumber = 3;

	private int accumulatedScore_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CanCapturedItems => canCapturedItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighScore
	{
		get
		{
			return highScore_;
		}
		set
		{
			highScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AccumulatedScore
	{
		get
		{
			return accumulatedScore_;
		}
		set
		{
			accumulatedScore_ = value;
		}
	}

	public static DollGrabMachineComponentPb Create()
	{
		return new DollGrabMachineComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabMachineComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabMachineComponentPb(DollGrabMachineComponentPb other)
		: this()
	{
		canCapturedItems_ = other.canCapturedItems_.Clone();
		highScore_ = other.highScore_;
		accumulatedScore_ = other.accumulatedScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabMachineComponentPb Clone()
	{
		return new DollGrabMachineComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DollGrabMachineComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DollGrabMachineComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!canCapturedItems_.Equals(other.canCapturedItems_))
		{
			return false;
		}
		if (HighScore != other.HighScore)
		{
			return false;
		}
		if (AccumulatedScore != other.AccumulatedScore)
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
		num ^= ((object)canCapturedItems_).GetHashCode();
		if (HighScore != 0)
		{
			num ^= HighScore.GetHashCode();
		}
		if (AccumulatedScore != 0)
		{
			num ^= AccumulatedScore.GetHashCode();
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
		canCapturedItems_.WriteTo(ref output, _repeated_canCapturedItems_codec);
		if (HighScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HighScore);
		}
		if (AccumulatedScore != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AccumulatedScore);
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
		num += canCapturedItems_.CalculateSize(_repeated_canCapturedItems_codec);
		if (HighScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighScore);
		}
		if (AccumulatedScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulatedScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DollGrabMachineComponentPb other)
	{
		if (other != null)
		{
			canCapturedItems_.Add((IEnumerable<int>)other.canCapturedItems_);
			if (other.HighScore != 0)
			{
				HighScore = other.HighScore;
			}
			if (other.AccumulatedScore != 0)
			{
				AccumulatedScore = other.AccumulatedScore;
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
			case 10u:
				canCapturedItems_.AddEntriesFrom(ref input, _repeated_canCapturedItems_codec);
				break;
			case 16u:
				HighScore = input.ReadInt32();
				break;
			case 24u:
				AccumulatedScore = input.ReadInt32();
				break;
			}
		}
	}
}
