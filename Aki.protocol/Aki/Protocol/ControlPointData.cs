using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ControlPointData : IMessage<ControlPointData>, IMessage, IEquatable<ControlPointData>, IDeepCloneable<ControlPointData>, IBufferMessage
{
	private static readonly MessageParser<ControlPointData> _parser = new MessageParser<ControlPointData>((Func<ControlPointData>)(() => new ControlPointData()));

	private UnknownFieldSet _unknownFields;

	public const int ControlPointIndexFieldNumber = 1;

	private int controlPointIndex_;

	public const int LeftEnableFieldNumber = 2;

	private bool leftEnable_;

	public const int RightEnableFieldNumber = 3;

	private bool rightEnable_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ControlPointData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ControlPointIndex
	{
		get
		{
			return controlPointIndex_;
		}
		set
		{
			controlPointIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LeftEnable
	{
		get
		{
			return leftEnable_;
		}
		set
		{
			leftEnable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RightEnable
	{
		get
		{
			return rightEnable_;
		}
		set
		{
			rightEnable_ = value;
		}
	}

	public static ControlPointData Create()
	{
		return new ControlPointData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlPointData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlPointData(ControlPointData other)
		: this()
	{
		controlPointIndex_ = other.controlPointIndex_;
		leftEnable_ = other.leftEnable_;
		rightEnable_ = other.rightEnable_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlPointData Clone()
	{
		return new ControlPointData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ControlPointData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ControlPointData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ControlPointIndex != other.ControlPointIndex)
		{
			return false;
		}
		if (LeftEnable != other.LeftEnable)
		{
			return false;
		}
		if (RightEnable != other.RightEnable)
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
		if (ControlPointIndex != 0)
		{
			num ^= ControlPointIndex.GetHashCode();
		}
		if (LeftEnable)
		{
			num ^= LeftEnable.GetHashCode();
		}
		if (RightEnable)
		{
			num ^= RightEnable.GetHashCode();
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
		if (ControlPointIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ControlPointIndex);
		}
		if (LeftEnable)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(LeftEnable);
		}
		if (RightEnable)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(RightEnable);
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
		if (ControlPointIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControlPointIndex);
		}
		if (LeftEnable)
		{
			num += 2;
		}
		if (RightEnable)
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
	public void MergeFrom(ControlPointData other)
	{
		if (other != null)
		{
			if (other.ControlPointIndex != 0)
			{
				ControlPointIndex = other.ControlPointIndex;
			}
			if (other.LeftEnable)
			{
				LeftEnable = other.LeftEnable;
			}
			if (other.RightEnable)
			{
				RightEnable = other.RightEnable;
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
				ControlPointIndex = input.ReadInt32();
				break;
			case 16u:
				LeftEnable = input.ReadBool();
				break;
			case 24u:
				RightEnable = input.ReadBool();
				break;
			}
		}
	}
}
