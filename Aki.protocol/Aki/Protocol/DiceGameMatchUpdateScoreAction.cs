using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchUpdateScoreAction : IMessage<DiceGameMatchUpdateScoreAction>, IMessage, IEquatable<DiceGameMatchUpdateScoreAction>, IDeepCloneable<DiceGameMatchUpdateScoreAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurScoreFieldNumber = 1;

	private int curScore_;

	public const int ScoreListFieldNumber = 2;

	private static readonly FieldCodec<DiceGameMatchScoreInfo> _repeated_scoreList_codec = FieldCodec.ForMessage<DiceGameMatchScoreInfo>(18u, DiceGameMatchScoreInfo.Parser);

	private readonly RepeatedField<DiceGameMatchScoreInfo> scoreList_ = new RepeatedField<DiceGameMatchScoreInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurScore
	{
		get
		{
			return curScore_;
		}
		set
		{
			curScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchScoreInfo> ScoreList => scoreList_;

	public static DiceGameMatchUpdateScoreAction Create()
	{
		return new DiceGameMatchUpdateScoreAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUpdateScoreAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUpdateScoreAction(DiceGameMatchUpdateScoreAction other)
		: this()
	{
		curScore_ = other.curScore_;
		scoreList_ = other.scoreList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUpdateScoreAction Clone()
	{
		return new DiceGameMatchUpdateScoreAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchUpdateScoreAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchUpdateScoreAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurScore != other.CurScore)
		{
			return false;
		}
		if (!scoreList_.Equals(other.scoreList_))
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
		if (CurScore != 0)
		{
			num ^= CurScore.GetHashCode();
		}
		num ^= ((object)scoreList_).GetHashCode();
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
		if (CurScore != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurScore);
		}
		scoreList_.WriteTo(ref output, _repeated_scoreList_codec);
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
		if (CurScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurScore);
		}
		num += scoreList_.CalculateSize(_repeated_scoreList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchUpdateScoreAction other)
	{
		if (other != null)
		{
			if (other.CurScore != 0)
			{
				CurScore = other.CurScore;
			}
			scoreList_.Add((IEnumerable<DiceGameMatchScoreInfo>)other.scoreList_);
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
				CurScore = input.ReadInt32();
				break;
			case 18u:
				scoreList_.AddEntriesFrom(ref input, _repeated_scoreList_codec);
				break;
			}
		}
	}
}
