using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaRoleDevelopInsCtx : IMessage<GachaRoleDevelopInsCtx>, IMessage, IEquatable<GachaRoleDevelopInsCtx>, IDeepCloneable<GachaRoleDevelopInsCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GachaRoleDevelopInsIdFieldNumber = 1;

	private int gachaRoleDevelopInsId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GachaRoleDevelopInsId
	{
		get
		{
			return gachaRoleDevelopInsId_;
		}
		set
		{
			gachaRoleDevelopInsId_ = value;
		}
	}

	public static GachaRoleDevelopInsCtx Create()
	{
		return new GachaRoleDevelopInsCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaRoleDevelopInsCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaRoleDevelopInsCtx(GachaRoleDevelopInsCtx other)
		: this()
	{
		gachaRoleDevelopInsId_ = other.gachaRoleDevelopInsId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaRoleDevelopInsCtx Clone()
	{
		return new GachaRoleDevelopInsCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaRoleDevelopInsCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaRoleDevelopInsCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GachaRoleDevelopInsId != other.GachaRoleDevelopInsId)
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
		if (GachaRoleDevelopInsId != 0)
		{
			num ^= GachaRoleDevelopInsId.GetHashCode();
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
		if (GachaRoleDevelopInsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GachaRoleDevelopInsId);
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
		if (GachaRoleDevelopInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GachaRoleDevelopInsId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaRoleDevelopInsCtx other)
	{
		if (other != null)
		{
			if (other.GachaRoleDevelopInsId != 0)
			{
				GachaRoleDevelopInsId = other.GachaRoleDevelopInsId;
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
				GachaRoleDevelopInsId = input.ReadInt32();
			}
		}
	}
}
