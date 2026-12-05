using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangeOrnamentRequest)]
public sealed class ChangeOrnamentRequest : IMessage<ChangeOrnamentRequest>, IMessage, IEquatable<ChangeOrnamentRequest>, IDeepCloneable<ChangeOrnamentRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleSkinIdFieldNumber = 14;

	private int roleSkinId_;

	public const int OrnamentIdFieldNumber = 4;

	private int ornamentId_;

	public const int IsDressFieldNumber = 10;

	private bool isDress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleSkinId
	{
		get
		{
			return roleSkinId_;
		}
		set
		{
			roleSkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OrnamentId
	{
		get
		{
			return ornamentId_;
		}
		set
		{
			ornamentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDress
	{
		get
		{
			return isDress_;
		}
		set
		{
			isDress_ = value;
		}
	}

	public static ChangeOrnamentRequest Create()
	{
		return new ChangeOrnamentRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeOrnamentRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeOrnamentRequest(ChangeOrnamentRequest other)
		: this()
	{
		roleSkinId_ = other.roleSkinId_;
		ornamentId_ = other.ornamentId_;
		isDress_ = other.isDress_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeOrnamentRequest Clone()
	{
		return new ChangeOrnamentRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangeOrnamentRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangeOrnamentRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleSkinId != other.RoleSkinId)
		{
			return false;
		}
		if (OrnamentId != other.OrnamentId)
		{
			return false;
		}
		if (IsDress != other.IsDress)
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
		if (RoleSkinId != 0)
		{
			num ^= RoleSkinId.GetHashCode();
		}
		if (OrnamentId != 0)
		{
			num ^= OrnamentId.GetHashCode();
		}
		if (IsDress)
		{
			num ^= IsDress.GetHashCode();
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
		if (OrnamentId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(OrnamentId);
		}
		if (IsDress)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsDress);
		}
		if (RoleSkinId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(RoleSkinId);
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
		if (RoleSkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinId);
		}
		if (OrnamentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrnamentId);
		}
		if (IsDress)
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
	public void MergeFrom(ChangeOrnamentRequest other)
	{
		if (other != null)
		{
			if (other.RoleSkinId != 0)
			{
				RoleSkinId = other.RoleSkinId;
			}
			if (other.OrnamentId != 0)
			{
				OrnamentId = other.OrnamentId;
			}
			if (other.IsDress)
			{
				IsDress = other.IsDress;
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
			case 32u:
				OrnamentId = input.ReadInt32();
				break;
			case 80u:
				IsDress = input.ReadBool();
				break;
			case 112u:
				RoleSkinId = input.ReadInt32();
				break;
			}
		}
	}
}
