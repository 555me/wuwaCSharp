using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomSkinChangeRequest)]
public sealed class PhantomSkinChangeRequest : IMessage<PhantomSkinChangeRequest>, IMessage, IEquatable<PhantomSkinChangeRequest>, IDeepCloneable<PhantomSkinChangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncrIdFieldNumber = 7;

	private int incrId_;

	public const int SkinIdFieldNumber = 11;

	private int skinId_;

	public const int ChangeDefaultFieldNumber = 6;

	private bool changeDefault_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncrId
	{
		get
		{
			return incrId_;
		}
		set
		{
			incrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ChangeDefault
	{
		get
		{
			return changeDefault_;
		}
		set
		{
			changeDefault_ = value;
		}
	}

	public static PhantomSkinChangeRequest Create()
	{
		return new PhantomSkinChangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSkinChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSkinChangeRequest(PhantomSkinChangeRequest other)
		: this()
	{
		incrId_ = other.incrId_;
		skinId_ = other.skinId_;
		changeDefault_ = other.changeDefault_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSkinChangeRequest Clone()
	{
		return new PhantomSkinChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomSkinChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomSkinChangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncrId != other.IncrId)
		{
			return false;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (ChangeDefault != other.ChangeDefault)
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
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (ChangeDefault)
		{
			num ^= ChangeDefault.GetHashCode();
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
		if (ChangeDefault)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(ChangeDefault);
		}
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(IncrId);
		}
		if (SkinId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SkinId);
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
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (ChangeDefault)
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
	public void MergeFrom(PhantomSkinChangeRequest other)
	{
		if (other != null)
		{
			if (other.IncrId != 0)
			{
				IncrId = other.IncrId;
			}
			if (other.SkinId != 0)
			{
				SkinId = other.SkinId;
			}
			if (other.ChangeDefault)
			{
				ChangeDefault = other.ChangeDefault;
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
			case 48u:
				ChangeDefault = input.ReadBool();
				break;
			case 56u:
				IncrId = input.ReadInt32();
				break;
			case 88u:
				SkinId = input.ReadInt32();
				break;
			}
		}
	}
}
