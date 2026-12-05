using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InputSettingUpdateRequest)]
public sealed class InputSettingUpdateRequest : IMessage<InputSettingUpdateRequest>, IMessage, IEquatable<InputSettingUpdateRequest>, IDeepCloneable<InputSettingUpdateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InputSettingDataFieldNumber = 13;

	private InputSettingData inputSettingData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputSettingData InputSettingData
	{
		get
		{
			return inputSettingData_;
		}
		set
		{
			inputSettingData_ = value;
		}
	}

	public static InputSettingUpdateRequest Create()
	{
		return new InputSettingUpdateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputSettingUpdateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputSettingUpdateRequest(InputSettingUpdateRequest other)
		: this()
	{
		inputSettingData_ = ((other.inputSettingData_ != null) ? other.inputSettingData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputSettingUpdateRequest Clone()
	{
		return new InputSettingUpdateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InputSettingUpdateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InputSettingUpdateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(InputSettingData, other.InputSettingData))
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
		if (inputSettingData_ != null)
		{
			num ^= InputSettingData.GetHashCode();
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
		if (inputSettingData_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)InputSettingData);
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
		if (inputSettingData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InputSettingData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InputSettingUpdateRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.inputSettingData_ != null)
		{
			if (inputSettingData_ == null)
			{
				InputSettingData = new InputSettingData();
			}
			InputSettingData.MergeFrom(other.InputSettingData);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (inputSettingData_ == null)
			{
				InputSettingData = new InputSettingData();
			}
			input.ReadMessage((IMessage)(object)InputSettingData);
		}
	}
}
