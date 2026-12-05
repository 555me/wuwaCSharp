using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BoneVisibleChangeRequest)]
public sealed class BoneVisibleChangeRequest : IMessage<BoneVisibleChangeRequest>, IMessage, IEquatable<BoneVisibleChangeRequest>, IDeepCloneable<BoneVisibleChangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BoneVisibleDataFieldNumber = 11;

	private BoneVisibleData boneVisibleData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoneVisibleData BoneVisibleData
	{
		get
		{
			return boneVisibleData_;
		}
		set
		{
			boneVisibleData_ = value;
		}
	}

	public static BoneVisibleChangeRequest Create()
	{
		return new BoneVisibleChangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoneVisibleChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoneVisibleChangeRequest(BoneVisibleChangeRequest other)
		: this()
	{
		boneVisibleData_ = ((other.boneVisibleData_ != null) ? other.boneVisibleData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoneVisibleChangeRequest Clone()
	{
		return new BoneVisibleChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoneVisibleChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoneVisibleChangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BoneVisibleData, other.BoneVisibleData))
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
		if (boneVisibleData_ != null)
		{
			num ^= BoneVisibleData.GetHashCode();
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
		if (boneVisibleData_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)BoneVisibleData);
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
		if (boneVisibleData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoneVisibleData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoneVisibleChangeRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.boneVisibleData_ != null)
		{
			if (boneVisibleData_ == null)
			{
				BoneVisibleData = new BoneVisibleData();
			}
			BoneVisibleData.MergeFrom(other.BoneVisibleData);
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
			if (num != 90)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (boneVisibleData_ == null)
			{
				BoneVisibleData = new BoneVisibleData();
			}
			input.ReadMessage((IMessage)(object)BoneVisibleData);
		}
	}
}
