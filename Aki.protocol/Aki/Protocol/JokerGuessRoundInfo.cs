using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class JokerGuessRoundInfo : IMessage<JokerGuessRoundInfo>, IMessage, IEquatable<JokerGuessRoundInfo>, IDeepCloneable<JokerGuessRoundInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoundNumFieldNumber = 1;

	private int roundNum_;

	public const int ChangeResultFieldNumber = 2;

	private int changeResult_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundNum
	{
		get
		{
			return roundNum_;
		}
		set
		{
			roundNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangeResult
	{
		get
		{
			return changeResult_;
		}
		set
		{
			changeResult_ = value;
		}
	}

	public static JokerGuessRoundInfo Create()
	{
		return new JokerGuessRoundInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessRoundInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessRoundInfo(JokerGuessRoundInfo other)
		: this()
	{
		roundNum_ = other.roundNum_;
		changeResult_ = other.changeResult_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JokerGuessRoundInfo Clone()
	{
		return new JokerGuessRoundInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as JokerGuessRoundInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JokerGuessRoundInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoundNum != other.RoundNum)
		{
			return false;
		}
		if (ChangeResult != other.ChangeResult)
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
		if (RoundNum != 0)
		{
			num ^= RoundNum.GetHashCode();
		}
		if (ChangeResult != 0)
		{
			num ^= ChangeResult.GetHashCode();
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
		if (RoundNum != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoundNum);
		}
		if (ChangeResult != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ChangeResult);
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
		if (RoundNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundNum);
		}
		if (ChangeResult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JokerGuessRoundInfo other)
	{
		if (other != null)
		{
			if (other.RoundNum != 0)
			{
				RoundNum = other.RoundNum;
			}
			if (other.ChangeResult != 0)
			{
				ChangeResult = other.ChangeResult;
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
				RoundNum = input.ReadInt32();
				break;
			case 16u:
				ChangeResult = input.ReadInt32();
				break;
			}
		}
	}
}
