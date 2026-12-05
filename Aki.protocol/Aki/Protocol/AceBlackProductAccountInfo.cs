using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AceBlackProductAccountInfo : IMessage<AceBlackProductAccountInfo>, IMessage, IEquatable<AceBlackProductAccountInfo>, IDeepCloneable<AceBlackProductAccountInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TdmDeviceIdFieldNumber = 1;

	private string tdmDeviceId_ = "";

	public const int IsRootFieldNumber = 2;

	private bool isRoot_;

	public const int IsSimulatorFieldNumber = 3;

	private bool isSimulator_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TdmDeviceId
	{
		get
		{
			return tdmDeviceId_;
		}
		set
		{
			tdmDeviceId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRoot
	{
		get
		{
			return isRoot_;
		}
		set
		{
			isRoot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSimulator
	{
		get
		{
			return isSimulator_;
		}
		set
		{
			isSimulator_ = value;
		}
	}

	public static AceBlackProductAccountInfo Create()
	{
		return new AceBlackProductAccountInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AceBlackProductAccountInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AceBlackProductAccountInfo(AceBlackProductAccountInfo other)
		: this()
	{
		tdmDeviceId_ = other.tdmDeviceId_;
		isRoot_ = other.isRoot_;
		isSimulator_ = other.isSimulator_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AceBlackProductAccountInfo Clone()
	{
		return new AceBlackProductAccountInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AceBlackProductAccountInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AceBlackProductAccountInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TdmDeviceId != other.TdmDeviceId)
		{
			return false;
		}
		if (IsRoot != other.IsRoot)
		{
			return false;
		}
		if (IsSimulator != other.IsSimulator)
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
		if (TdmDeviceId.Length != 0)
		{
			num ^= TdmDeviceId.GetHashCode();
		}
		if (IsRoot)
		{
			num ^= IsRoot.GetHashCode();
		}
		if (IsSimulator)
		{
			num ^= IsSimulator.GetHashCode();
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
		if (TdmDeviceId.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(TdmDeviceId);
		}
		if (IsRoot)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsRoot);
		}
		if (IsSimulator)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsSimulator);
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
		if (TdmDeviceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TdmDeviceId);
		}
		if (IsRoot)
		{
			num += 2;
		}
		if (IsSimulator)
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
	public void MergeFrom(AceBlackProductAccountInfo other)
	{
		if (other != null)
		{
			if (other.TdmDeviceId.Length != 0)
			{
				TdmDeviceId = other.TdmDeviceId;
			}
			if (other.IsRoot)
			{
				IsRoot = other.IsRoot;
			}
			if (other.IsSimulator)
			{
				IsSimulator = other.IsSimulator;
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
			case 10u:
				TdmDeviceId = input.ReadString();
				break;
			case 16u:
				IsRoot = input.ReadBool();
				break;
			case 24u:
				IsSimulator = input.ReadBool();
				break;
			}
		}
	}
}
