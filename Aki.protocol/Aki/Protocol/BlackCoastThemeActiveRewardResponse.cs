using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BlackCoastThemeActiveRewardResponse)]
public sealed class BlackCoastThemeActiveRewardResponse : IMessage<BlackCoastThemeActiveRewardResponse>, IMessage, IEquatable<BlackCoastThemeActiveRewardResponse>, IDeepCloneable<BlackCoastThemeActiveRewardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActiveRewardedIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_activeRewardedIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> activeRewardedIds_ = new RepeatedField<int>();

	public const int ErrorFieldNumber = 13;

	private ErrorCode error_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ActiveRewardedIds => activeRewardedIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Error
	{
		get
		{
			return error_;
		}
		set
		{
			error_ = value;
		}
	}

	public static BlackCoastThemeActiveRewardResponse Create()
	{
		return new BlackCoastThemeActiveRewardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackCoastThemeActiveRewardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackCoastThemeActiveRewardResponse(BlackCoastThemeActiveRewardResponse other)
		: this()
	{
		activeRewardedIds_ = other.activeRewardedIds_.Clone();
		error_ = other.error_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackCoastThemeActiveRewardResponse Clone()
	{
		return new BlackCoastThemeActiveRewardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BlackCoastThemeActiveRewardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BlackCoastThemeActiveRewardResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activeRewardedIds_.Equals(other.activeRewardedIds_))
		{
			return false;
		}
		if (Error != other.Error)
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
		num ^= ((object)activeRewardedIds_).GetHashCode();
		if (Error != ErrorCode.Success)
		{
			num ^= Error.GetHashCode();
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
		if (Error != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)Error);
		}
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
		num += activeRewardedIds_.CalculateSize(_repeated_activeRewardedIds_codec);
		if (Error != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Error);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BlackCoastThemeActiveRewardResponse other)
	{
		if (other != null)
		{
			activeRewardedIds_.Add((IEnumerable<int>)other.activeRewardedIds_);
			if (other.Error != ErrorCode.Success)
			{
				Error = other.Error;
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
			case 104u:
				Error = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
			case 122u:
				activeRewardedIds_.AddEntriesFrom(ref input, _repeated_activeRewardedIds_codec);
				break;
			}
		}
	}
}
