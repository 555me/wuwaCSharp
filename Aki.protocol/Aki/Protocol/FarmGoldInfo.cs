using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FarmGoldInfo : IMessage<FarmGoldInfo>, IMessage, IEquatable<FarmGoldInfo>, IDeepCloneable<FarmGoldInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PointsRewardGetFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_pointsRewardGet_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> pointsRewardGet_ = new RepeatedField<int>();

	public const int LevelPlayTasksFieldNumber = 2;

	private static readonly FieldCodec<FarmGoldLevelPlayInfo> _repeated_levelPlayTasks_codec = FieldCodec.ForMessage<FarmGoldLevelPlayInfo>(18u, FarmGoldLevelPlayInfo.Parser);

	private readonly RepeatedField<FarmGoldLevelPlayInfo> levelPlayTasks_ = new RepeatedField<FarmGoldLevelPlayInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PointsRewardGet => pointsRewardGet_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FarmGoldLevelPlayInfo> LevelPlayTasks => levelPlayTasks_;

	public static FarmGoldInfo Create()
	{
		return new FarmGoldInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldInfo(FarmGoldInfo other)
		: this()
	{
		pointsRewardGet_ = other.pointsRewardGet_.Clone();
		levelPlayTasks_ = other.levelPlayTasks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FarmGoldInfo Clone()
	{
		return new FarmGoldInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FarmGoldInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FarmGoldInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!pointsRewardGet_.Equals(other.pointsRewardGet_))
		{
			return false;
		}
		if (!levelPlayTasks_.Equals(other.levelPlayTasks_))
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
		num ^= ((object)pointsRewardGet_).GetHashCode();
		num ^= ((object)levelPlayTasks_).GetHashCode();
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
		pointsRewardGet_.WriteTo(ref output, _repeated_pointsRewardGet_codec);
		levelPlayTasks_.WriteTo(ref output, _repeated_levelPlayTasks_codec);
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
		num += pointsRewardGet_.CalculateSize(_repeated_pointsRewardGet_codec);
		num += levelPlayTasks_.CalculateSize(_repeated_levelPlayTasks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FarmGoldInfo other)
	{
		if (other != null)
		{
			pointsRewardGet_.Add((IEnumerable<int>)other.pointsRewardGet_);
			levelPlayTasks_.Add((IEnumerable<FarmGoldLevelPlayInfo>)other.levelPlayTasks_);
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
				pointsRewardGet_.AddEntriesFrom(ref input, _repeated_pointsRewardGet_codec);
				break;
			case 18u:
				levelPlayTasks_.AddEntriesFrom(ref input, _repeated_levelPlayTasks_codec);
				break;
			}
		}
	}
}
