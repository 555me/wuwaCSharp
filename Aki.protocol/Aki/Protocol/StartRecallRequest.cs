using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.StartRecallRequest)]
public sealed class StartRecallRequest : IMessage<StartRecallRequest>, IMessage, IEquatable<StartRecallRequest>, IDeepCloneable<StartRecallRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallIdFieldNumber = 6;

	private int recallId_;

	public const int ContinueFieldNumber = 15;

	private bool continue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecallId
	{
		get
		{
			return recallId_;
		}
		set
		{
			recallId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Continue
	{
		get
		{
			return continue_;
		}
		set
		{
			continue_ = value;
		}
	}

	public static StartRecallRequest Create()
	{
		return new StartRecallRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartRecallRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartRecallRequest(StartRecallRequest other)
		: this()
	{
		recallId_ = other.recallId_;
		continue_ = other.continue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StartRecallRequest Clone()
	{
		return new StartRecallRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as StartRecallRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(StartRecallRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RecallId != other.RecallId)
		{
			return false;
		}
		if (Continue != other.Continue)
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
		if (RecallId != 0)
		{
			num ^= RecallId.GetHashCode();
		}
		if (Continue)
		{
			num ^= Continue.GetHashCode();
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
		if (RecallId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(RecallId);
		}
		if (Continue)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(Continue);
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
		if (RecallId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallId);
		}
		if (Continue)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(StartRecallRequest other)
	{
		if (other != null)
		{
			if (other.RecallId != 0)
			{
				RecallId = other.RecallId;
			}
			if (other.Continue)
			{
				Continue = other.Continue;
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
			case 48u:
				RecallId = input.ReadInt32();
				break;
			case 120u:
				Continue = input.ReadBool();
				break;
			}
		}
	}
}
