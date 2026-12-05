using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MulAchievementReceiveResponse)]
public sealed class MulAchievementReceiveResponse : IMessage<MulAchievementReceiveResponse>, IMessage, IEquatable<MulAchievementReceiveResponse>, IDeepCloneable<MulAchievementReceiveResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int AchievementIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_achievementIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> achievementIds_ = new RepeatedField<int>();

	public const int AchievementGroupIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_achievementGroupIds_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> achievementGroupIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AchievementIds => achievementIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AchievementGroupIds => achievementGroupIds_;

	public static MulAchievementReceiveResponse Create()
	{
		return new MulAchievementReceiveResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulAchievementReceiveResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulAchievementReceiveResponse(MulAchievementReceiveResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		achievementIds_ = other.achievementIds_.Clone();
		achievementGroupIds_ = other.achievementGroupIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MulAchievementReceiveResponse Clone()
	{
		return new MulAchievementReceiveResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MulAchievementReceiveResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MulAchievementReceiveResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!achievementIds_.Equals(other.achievementIds_))
		{
			return false;
		}
		if (!achievementGroupIds_.Equals(other.achievementGroupIds_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)achievementIds_).GetHashCode();
		num ^= ((object)achievementGroupIds_).GetHashCode();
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
		achievementIds_.WriteTo(ref output, _repeated_achievementIds_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		achievementGroupIds_.WriteTo(ref output, _repeated_achievementGroupIds_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += achievementIds_.CalculateSize(_repeated_achievementIds_codec);
		num += achievementGroupIds_.CalculateSize(_repeated_achievementGroupIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MulAchievementReceiveResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			achievementIds_.Add((IEnumerable<int>)other.achievementIds_);
			achievementGroupIds_.Add((IEnumerable<int>)other.achievementGroupIds_);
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
			case 48u:
			case 50u:
				achievementIds_.AddEntriesFrom(ref input, _repeated_achievementIds_codec);
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 96u:
			case 98u:
				achievementGroupIds_.AddEntriesFrom(ref input, _repeated_achievementGroupIds_codec);
				break;
			}
		}
	}
}
