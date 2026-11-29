using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewHandInItemRequest)]
public sealed class NewHandInItemRequest : IMessage<NewHandInItemRequest>, IMessage, IEquatable<NewHandInItemRequest>, IDeepCloneable<NewHandInItemRequest>, IBufferMessage
{
	public enum HandInfosOneofCase
	{
		None = 0,
		ProjectionMachine = 12
	}

	private UnknownFieldSet _unknownFields;

	public const int ProjectionMachineFieldNumber = 12;

	private object handInfos_;

	private HandInfosOneofCase handInfosCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewHandInItemsProjectionMachinePb ProjectionMachine
	{
		get
		{
			if (handInfosCase_ != HandInfosOneofCase.ProjectionMachine)
			{
				return null;
			}
			return (NewHandInItemsProjectionMachinePb)handInfos_;
		}
		set
		{
			handInfos_ = value;
			handInfosCase_ = ((value != null) ? HandInfosOneofCase.ProjectionMachine : HandInfosOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HandInfosOneofCase HandInfosCase => handInfosCase_;

	public static NewHandInItemRequest Create()
	{
		return new NewHandInItemRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewHandInItemRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewHandInItemRequest(NewHandInItemRequest other)
		: this()
	{
		if (other.HandInfosCase == HandInfosOneofCase.ProjectionMachine)
		{
			ProjectionMachine = other.ProjectionMachine.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewHandInItemRequest Clone()
	{
		return new NewHandInItemRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHandInfos()
	{
		handInfosCase_ = HandInfosOneofCase.None;
		handInfos_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewHandInItemRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewHandInItemRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ProjectionMachine, other.ProjectionMachine))
		{
			return false;
		}
		if (HandInfosCase != other.HandInfosCase)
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
		if (handInfosCase_ == HandInfosOneofCase.ProjectionMachine)
		{
			num ^= ProjectionMachine.GetHashCode();
		}
		num ^= (int)handInfosCase_;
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
		if (handInfosCase_ == HandInfosOneofCase.ProjectionMachine)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)ProjectionMachine);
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
		if (handInfosCase_ == HandInfosOneofCase.ProjectionMachine)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ProjectionMachine);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewHandInItemRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HandInfosCase == HandInfosOneofCase.ProjectionMachine)
		{
			if (ProjectionMachine == null)
			{
				ProjectionMachine = new NewHandInItemsProjectionMachinePb();
			}
			ProjectionMachine.MergeFrom(other.ProjectionMachine);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			NewHandInItemsProjectionMachinePb newHandInItemsProjectionMachinePb = new NewHandInItemsProjectionMachinePb();
			if (handInfosCase_ == HandInfosOneofCase.ProjectionMachine)
			{
				newHandInItemsProjectionMachinePb.MergeFrom(ProjectionMachine);
			}
			input.ReadMessage((IMessage)(object)newHandInItemsProjectionMachinePb);
			ProjectionMachine = newHandInItemsProjectionMachinePb;
		}
	}
}
