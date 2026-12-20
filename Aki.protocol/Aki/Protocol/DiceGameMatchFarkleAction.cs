using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchFarkleAction : IMessage<DiceGameMatchFarkleAction>, IMessage, IEquatable<DiceGameMatchFarkleAction>, IDeepCloneable<DiceGameMatchFarkleAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LostScoreFieldNumber = 1;

	private int lostScore_;

	public const int GuideStepListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_guideStepList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> guideStepList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LostScore
	{
		get
		{
			return lostScore_;
		}
		set
		{
			lostScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GuideStepList => guideStepList_;

	public static DiceGameMatchFarkleAction Create()
	{
		return new DiceGameMatchFarkleAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchFarkleAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchFarkleAction(DiceGameMatchFarkleAction other)
		: this()
	{
		lostScore_ = other.lostScore_;
		guideStepList_ = other.guideStepList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchFarkleAction Clone()
	{
		return new DiceGameMatchFarkleAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchFarkleAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchFarkleAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LostScore != other.LostScore)
		{
			return false;
		}
		if (!guideStepList_.Equals(other.guideStepList_))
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
		if (LostScore != 0)
		{
			num ^= LostScore.GetHashCode();
		}
		num ^= ((object)guideStepList_).GetHashCode();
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
		if (LostScore != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LostScore);
		}
		guideStepList_.WriteTo(ref output, _repeated_guideStepList_codec);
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
		if (LostScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LostScore);
		}
		num += guideStepList_.CalculateSize(_repeated_guideStepList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchFarkleAction other)
	{
		if (other != null)
		{
			if (other.LostScore != 0)
			{
				LostScore = other.LostScore;
			}
			guideStepList_.Add((IEnumerable<int>)other.guideStepList_);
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
				LostScore = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				guideStepList_.AddEntriesFrom(ref input, _repeated_guideStepList_codec);
				break;
			}
		}
	}
}
