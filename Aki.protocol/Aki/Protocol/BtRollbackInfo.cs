using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BtRollbackInfo : IMessage<BtRollbackInfo>, IMessage, IEquatable<BtRollbackInfo>, IDeepCloneable<BtRollbackInfo>, IBufferMessage
{
	public enum InfoOneofCase
	{
		None,
		FailRollbackData,
		ForceClosedRollbackData
	}

	private UnknownFieldSet _unknownFields;

	public const int FailRollbackDataFieldNumber = 1;

	public const int ForceClosedRollbackDataFieldNumber = 2;

	private object info_;

	private InfoOneofCase infoCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FailRollbackData FailRollbackData
	{
		get
		{
			if (infoCase_ != InfoOneofCase.FailRollbackData)
			{
				return null;
			}
			return (FailRollbackData)info_;
		}
		set
		{
			info_ = value;
			infoCase_ = ((value != null) ? InfoOneofCase.FailRollbackData : InfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ForceClosedRollbackData ForceClosedRollbackData
	{
		get
		{
			if (infoCase_ != InfoOneofCase.ForceClosedRollbackData)
			{
				return null;
			}
			return (ForceClosedRollbackData)info_;
		}
		set
		{
			info_ = value;
			infoCase_ = ((value != null) ? InfoOneofCase.ForceClosedRollbackData : InfoOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfoOneofCase InfoCase => infoCase_;

	public static BtRollbackInfo Create()
	{
		return new BtRollbackInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackInfo(BtRollbackInfo other)
		: this()
	{
		switch (other.InfoCase)
		{
		case InfoOneofCase.FailRollbackData:
			FailRollbackData = other.FailRollbackData.Clone();
			break;
		case InfoOneofCase.ForceClosedRollbackData:
			ForceClosedRollbackData = other.ForceClosedRollbackData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtRollbackInfo Clone()
	{
		return new BtRollbackInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInfo()
	{
		infoCase_ = InfoOneofCase.None;
		info_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BtRollbackInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BtRollbackInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FailRollbackData, other.FailRollbackData))
		{
			return false;
		}
		if (!object.Equals(ForceClosedRollbackData, other.ForceClosedRollbackData))
		{
			return false;
		}
		if (InfoCase != other.InfoCase)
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
		if (infoCase_ == InfoOneofCase.FailRollbackData)
		{
			num ^= FailRollbackData.GetHashCode();
		}
		if (infoCase_ == InfoOneofCase.ForceClosedRollbackData)
		{
			num ^= ForceClosedRollbackData.GetHashCode();
		}
		num ^= (int)infoCase_;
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
		if (infoCase_ == InfoOneofCase.FailRollbackData)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)FailRollbackData);
		}
		if (infoCase_ == InfoOneofCase.ForceClosedRollbackData)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ForceClosedRollbackData);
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
		if (infoCase_ == InfoOneofCase.FailRollbackData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FailRollbackData);
		}
		if (infoCase_ == InfoOneofCase.ForceClosedRollbackData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ForceClosedRollbackData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BtRollbackInfo other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.InfoCase)
		{
		case InfoOneofCase.FailRollbackData:
			if (FailRollbackData == null)
			{
				FailRollbackData = new FailRollbackData();
			}
			FailRollbackData.MergeFrom(other.FailRollbackData);
			break;
		case InfoOneofCase.ForceClosedRollbackData:
			if (ForceClosedRollbackData == null)
			{
				ForceClosedRollbackData = new ForceClosedRollbackData();
			}
			ForceClosedRollbackData.MergeFrom(other.ForceClosedRollbackData);
			break;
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
			case 10u:
			{
				FailRollbackData failRollbackData = new FailRollbackData();
				if (infoCase_ == InfoOneofCase.FailRollbackData)
				{
					failRollbackData.MergeFrom(FailRollbackData);
				}
				input.ReadMessage((IMessage)(object)failRollbackData);
				FailRollbackData = failRollbackData;
				break;
			}
			case 18u:
			{
				ForceClosedRollbackData forceClosedRollbackData = new ForceClosedRollbackData();
				if (infoCase_ == InfoOneofCase.ForceClosedRollbackData)
				{
					forceClosedRollbackData.MergeFrom(ForceClosedRollbackData);
				}
				input.ReadMessage((IMessage)(object)forceClosedRollbackData);
				ForceClosedRollbackData = forceClosedRollbackData;
				break;
			}
			}
		}
	}
}
