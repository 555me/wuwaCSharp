using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameMatchSelectDiceResponse)]
public sealed class DiceGameMatchSelectDiceResponse : IMessage<DiceGameMatchSelectDiceResponse>, IMessage, IEquatable<DiceGameMatchSelectDiceResponse>, IDeepCloneable<DiceGameMatchSelectDiceResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

	public const int IsLegalFieldNumber = 12;

	private bool isLegal_;

	public const int PreviewScoreFieldNumber = 10;

	private int previewScore_;

	public const int ActionsFieldNumber = 14;

	private static readonly FieldCodec<DiceGameMatchActionMsg> _repeated_actions_codec = FieldCodec.ForMessage<DiceGameMatchActionMsg>(114u, DiceGameMatchActionMsg.Parser);

	private readonly RepeatedField<DiceGameMatchActionMsg> actions_ = new RepeatedField<DiceGameMatchActionMsg>();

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
	public bool IsLegal
	{
		get
		{
			return isLegal_;
		}
		set
		{
			isLegal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PreviewScore
	{
		get
		{
			return previewScore_;
		}
		set
		{
			previewScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchActionMsg> Actions => actions_;

	public static DiceGameMatchSelectDiceResponse Create()
	{
		return new DiceGameMatchSelectDiceResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSelectDiceResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSelectDiceResponse(DiceGameMatchSelectDiceResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		isLegal_ = other.isLegal_;
		previewScore_ = other.previewScore_;
		actions_ = other.actions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSelectDiceResponse Clone()
	{
		return new DiceGameMatchSelectDiceResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchSelectDiceResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchSelectDiceResponse other)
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
		if (IsLegal != other.IsLegal)
		{
			return false;
		}
		if (PreviewScore != other.PreviewScore)
		{
			return false;
		}
		if (!actions_.Equals(other.actions_))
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
		if (IsLegal)
		{
			num ^= IsLegal.GetHashCode();
		}
		if (PreviewScore != 0)
		{
			num ^= PreviewScore.GetHashCode();
		}
		num ^= ((object)actions_).GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		if (PreviewScore != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(PreviewScore);
		}
		if (IsLegal)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsLegal);
		}
		actions_.WriteTo(ref output, _repeated_actions_codec);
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
		if (IsLegal)
		{
			num += 2;
		}
		if (PreviewScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreviewScore);
		}
		num += actions_.CalculateSize(_repeated_actions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchSelectDiceResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.IsLegal)
			{
				IsLegal = other.IsLegal;
			}
			if (other.PreviewScore != 0)
			{
				PreviewScore = other.PreviewScore;
			}
			actions_.Add((IEnumerable<DiceGameMatchActionMsg>)other.actions_);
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
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 80u:
				PreviewScore = input.ReadInt32();
				break;
			case 96u:
				IsLegal = input.ReadBool();
				break;
			case 114u:
				actions_.AddEntriesFrom(ref input, _repeated_actions_codec);
				break;
			}
		}
	}
}
