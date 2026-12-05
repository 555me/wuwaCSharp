using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MatchChangePlayerUiStateRequest)]
public sealed class MatchChangePlayerUiStateRequest : IMessage<MatchChangePlayerUiStateRequest>, IMessage, IEquatable<MatchChangePlayerUiStateRequest>, IDeepCloneable<MatchChangePlayerUiStateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchUiStateFieldNumber = 11;

	private EMatchPlayerUiState matchUiState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMatchPlayerUiState MatchUiState
	{
		get
		{
			return matchUiState_;
		}
		set
		{
			matchUiState_ = value;
		}
	}

	public static MatchChangePlayerUiStateRequest Create()
	{
		return new MatchChangePlayerUiStateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangePlayerUiStateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangePlayerUiStateRequest(MatchChangePlayerUiStateRequest other)
		: this()
	{
		matchUiState_ = other.matchUiState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatchChangePlayerUiStateRequest Clone()
	{
		return new MatchChangePlayerUiStateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatchChangePlayerUiStateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatchChangePlayerUiStateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MatchUiState != other.MatchUiState)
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
		if (MatchUiState != EMatchPlayerUiState.Wait)
		{
			num ^= MatchUiState.GetHashCode();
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
		if (MatchUiState != EMatchPlayerUiState.Wait)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)MatchUiState);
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
		if (MatchUiState != EMatchPlayerUiState.Wait)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MatchUiState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MatchChangePlayerUiStateRequest other)
	{
		if (other != null)
		{
			if (other.MatchUiState != EMatchPlayerUiState.Wait)
			{
				MatchUiState = other.MatchUiState;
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
			if (num != 88)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				MatchUiState = (EMatchPlayerUiState)input.ReadEnum();
			}
		}
	}
}
