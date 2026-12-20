using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SelectDetectionTargetRequest)]
public sealed class SelectDetectionTargetRequest : IMessage<SelectDetectionTargetRequest>, IMessage, IEquatable<SelectDetectionTargetRequest>, IDeepCloneable<SelectDetectionTargetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SelectDetectionTargetFieldNumber = 8;

	private SelectDetectionTarget selectDetectionTarget_;

	public const int IsCancelSelectFieldNumber = 15;

	private bool isCancelSelect_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectDetectionTarget SelectDetectionTarget
	{
		get
		{
			return selectDetectionTarget_;
		}
		set
		{
			selectDetectionTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCancelSelect
	{
		get
		{
			return isCancelSelect_;
		}
		set
		{
			isCancelSelect_ = value;
		}
	}

	public static SelectDetectionTargetRequest Create()
	{
		return new SelectDetectionTargetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectDetectionTargetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectDetectionTargetRequest(SelectDetectionTargetRequest other)
		: this()
	{
		selectDetectionTarget_ = ((other.selectDetectionTarget_ != null) ? other.selectDetectionTarget_.Clone() : null);
		isCancelSelect_ = other.isCancelSelect_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectDetectionTargetRequest Clone()
	{
		return new SelectDetectionTargetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SelectDetectionTargetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SelectDetectionTargetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(SelectDetectionTarget, other.SelectDetectionTarget))
		{
			return false;
		}
		if (IsCancelSelect != other.IsCancelSelect)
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
		if (selectDetectionTarget_ != null)
		{
			num ^= SelectDetectionTarget.GetHashCode();
		}
		if (IsCancelSelect)
		{
			num ^= IsCancelSelect.GetHashCode();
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
		if (selectDetectionTarget_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)SelectDetectionTarget);
		}
		if (IsCancelSelect)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(IsCancelSelect);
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
		if (selectDetectionTarget_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SelectDetectionTarget);
		}
		if (IsCancelSelect)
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
	public void MergeFrom(SelectDetectionTargetRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.selectDetectionTarget_ != null)
		{
			if (selectDetectionTarget_ == null)
			{
				SelectDetectionTarget = new SelectDetectionTarget();
			}
			SelectDetectionTarget.MergeFrom(other.SelectDetectionTarget);
		}
		if (other.IsCancelSelect)
		{
			IsCancelSelect = other.IsCancelSelect;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 66u:
				if (selectDetectionTarget_ == null)
				{
					SelectDetectionTarget = new SelectDetectionTarget();
				}
				input.ReadMessage((IMessage)(object)SelectDetectionTarget);
				break;
			case 120u:
				IsCancelSelect = input.ReadBool();
				break;
			}
		}
	}
}
