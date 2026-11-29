using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GravityFlipComponentPb : IMessage<GravityFlipComponentPb>, IMessage, IEquatable<GravityFlipComponentPb>, IDeepCloneable<GravityFlipComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurGravityFlipTypeFieldNumber = 1;

	private GravityFlipType curGravityFlipType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipType CurGravityFlipType
	{
		get
		{
			return curGravityFlipType_;
		}
		set
		{
			curGravityFlipType_ = value;
		}
	}

	public static GravityFlipComponentPb Create()
	{
		return new GravityFlipComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipComponentPb(GravityFlipComponentPb other)
		: this()
	{
		curGravityFlipType_ = other.curGravityFlipType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GravityFlipComponentPb Clone()
	{
		return new GravityFlipComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GravityFlipComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GravityFlipComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurGravityFlipType != other.CurGravityFlipType)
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
		if (CurGravityFlipType != GravityFlipType.GravityUp)
		{
			num ^= CurGravityFlipType.GetHashCode();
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
		if (CurGravityFlipType != GravityFlipType.GravityUp)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)CurGravityFlipType);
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
		if (CurGravityFlipType != GravityFlipType.GravityUp)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CurGravityFlipType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GravityFlipComponentPb other)
	{
		if (other != null)
		{
			if (other.CurGravityFlipType != GravityFlipType.GravityUp)
			{
				CurGravityFlipType = other.CurGravityFlipType;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				CurGravityFlipType = (GravityFlipType)input.ReadEnum();
			}
		}
	}
}
