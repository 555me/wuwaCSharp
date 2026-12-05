using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BlackCoastThemeActivity : IMessage<BlackCoastThemeActivity>, IMessage, IEquatable<BlackCoastThemeActivity>, IDeepCloneable<BlackCoastThemeActivity>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StagesFieldNumber = 1;

	private static readonly FieldCodec<BlackCoastThemeStageInfo> _repeated_stages_codec = FieldCodec.ForMessage<BlackCoastThemeStageInfo>(10u, BlackCoastThemeStageInfo.Parser);

	private readonly RepeatedField<BlackCoastThemeStageInfo> stages_ = new RepeatedField<BlackCoastThemeStageInfo>();

	public const int ActiveRewardedIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_activeRewardedIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> activeRewardedIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BlackCoastThemeStageInfo> Stages => stages_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ActiveRewardedIds => activeRewardedIds_;

	public static BlackCoastThemeActivity Create()
	{
		return new BlackCoastThemeActivity();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackCoastThemeActivity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackCoastThemeActivity(BlackCoastThemeActivity other)
		: this()
	{
		stages_ = other.stages_.Clone();
		activeRewardedIds_ = other.activeRewardedIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackCoastThemeActivity Clone()
	{
		return new BlackCoastThemeActivity(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BlackCoastThemeActivity);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BlackCoastThemeActivity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!stages_.Equals(other.stages_))
		{
			return false;
		}
		if (!activeRewardedIds_.Equals(other.activeRewardedIds_))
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
		num ^= ((object)stages_).GetHashCode();
		num ^= ((object)activeRewardedIds_).GetHashCode();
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
		stages_.WriteTo(ref output, _repeated_stages_codec);
		activeRewardedIds_.WriteTo(ref output, _repeated_activeRewardedIds_codec);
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
		num += stages_.CalculateSize(_repeated_stages_codec);
		num += activeRewardedIds_.CalculateSize(_repeated_activeRewardedIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BlackCoastThemeActivity other)
	{
		if (other != null)
		{
			stages_.Add((IEnumerable<BlackCoastThemeStageInfo>)other.stages_);
			activeRewardedIds_.Add((IEnumerable<int>)other.activeRewardedIds_);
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
			case 10u:
				stages_.AddEntriesFrom(ref input, _repeated_stages_codec);
				break;
			case 16u:
			case 18u:
				activeRewardedIds_.AddEntriesFrom(ref input, _repeated_activeRewardedIds_codec);
				break;
			}
		}
	}
}
