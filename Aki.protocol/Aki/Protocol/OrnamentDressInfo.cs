using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OrnamentDressInfo : IMessage<OrnamentDressInfo>, IMessage, IEquatable<OrnamentDressInfo>, IDeepCloneable<OrnamentDressInfo>, IBufferMessage
{
	private static readonly MessageParser<OrnamentDressInfo> _parser = new MessageParser<OrnamentDressInfo>((Func<OrnamentDressInfo>)(() => new OrnamentDressInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleSkinIdFieldNumber = 1;

	private int roleSkinId_;

	public const int DressOrnamentIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_dressOrnamentIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> dressOrnamentIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OrnamentDressInfo> Parser => _parser;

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
	public RepeatedField<int> DressOrnamentIds => dressOrnamentIds_;

	public static OrnamentDressInfo Create()
	{
		return new OrnamentDressInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrnamentDressInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrnamentDressInfo(OrnamentDressInfo other)
		: this()
	{
		roleSkinId_ = other.roleSkinId_;
		dressOrnamentIds_ = other.dressOrnamentIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OrnamentDressInfo Clone()
	{
		return new OrnamentDressInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OrnamentDressInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OrnamentDressInfo other)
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
		if (!dressOrnamentIds_.Equals(other.dressOrnamentIds_))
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
		num ^= ((object)dressOrnamentIds_).GetHashCode();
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
		if (RoleSkinId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleSkinId);
		}
		dressOrnamentIds_.WriteTo(ref output, _repeated_dressOrnamentIds_codec);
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
		num += dressOrnamentIds_.CalculateSize(_repeated_dressOrnamentIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OrnamentDressInfo other)
	{
		if (other != null)
		{
			if (other.RoleSkinId != 0)
			{
				RoleSkinId = other.RoleSkinId;
			}
			dressOrnamentIds_.Add((IEnumerable<int>)other.dressOrnamentIds_);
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
				RoleSkinId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				dressOrnamentIds_.AddEntriesFrom(ref input, _repeated_dressOrnamentIds_codec);
				break;
			}
		}
	}
}
