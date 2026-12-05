using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class UiGamePlayData : IMessage<UiGamePlayData>, IMessage, IEquatable<UiGamePlayData>, IDeepCloneable<UiGamePlayData>, IBufferMessage
{
	public enum DataOneofCase
	{
		None,
		SheriffInferenceData
	}

	private UnknownFieldSet _unknownFields;

	public const int SheriffInferenceDataFieldNumber = 1;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGameSheriffInferenceData SheriffInferenceData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SheriffInferenceData)
			{
				return null;
			}
			return (UiGameSheriffInferenceData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SheriffInferenceData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static UiGamePlayData Create()
	{
		return new UiGamePlayData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGamePlayData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGamePlayData(UiGamePlayData other)
		: this()
	{
		if (other.DataCase == DataOneofCase.SheriffInferenceData)
		{
			SheriffInferenceData = other.SheriffInferenceData.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UiGamePlayData Clone()
	{
		return new UiGamePlayData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UiGamePlayData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UiGamePlayData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SheriffInferenceData, other.SheriffInferenceData))
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (dataCase_ == DataOneofCase.SheriffInferenceData)
		{
			num ^= SheriffInferenceData.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (dataCase_ == DataOneofCase.SheriffInferenceData)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)SheriffInferenceData);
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
		if (dataCase_ == DataOneofCase.SheriffInferenceData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SheriffInferenceData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UiGamePlayData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.DataCase == DataOneofCase.SheriffInferenceData)
		{
			if (SheriffInferenceData == null)
			{
				SheriffInferenceData = new UiGameSheriffInferenceData();
			}
			SheriffInferenceData.MergeFrom(other.SheriffInferenceData);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			UiGameSheriffInferenceData uiGameSheriffInferenceData = new UiGameSheriffInferenceData();
			if (dataCase_ == DataOneofCase.SheriffInferenceData)
			{
				uiGameSheriffInferenceData.MergeFrom(SheriffInferenceData);
			}
			input.ReadMessage((IMessage)(object)uiGameSheriffInferenceData);
			SheriffInferenceData = uiGameSheriffInferenceData;
		}
	}
}
